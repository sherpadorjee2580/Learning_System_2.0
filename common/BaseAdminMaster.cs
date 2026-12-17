using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Learning_System.Common
{
    // Any dynamically-loaded section control implements this so LoadSection() knows to
    // trigger its initial data load right after adding it to the tree.
    public interface IDynamicSection
    {
        void LoadInitialData();
    }

    public abstract class BaseAdminMaster : MasterPage
    {
        protected abstract PlaceHolder DynamicPlaceHolder { get; }

        public string ActivePage { get; set; } = "";

        private string SessionKey => "ActiveSection_" + GetType().Name;

        protected bool HasActiveSection => Session[SessionKey] != null;

        private const string DynamicControlId = "dynamicSection";

        protected void LoadSection(string sectionKey, string controlVirtualPath)
        {
            Session[SessionKey] = Tuple.Create(sectionKey, controlVirtualPath);
            DynamicPlaceHolder.Controls.Clear();
            var ctrl = LoadControl(controlVirtualPath);
            ctrl.ID = DynamicControlId;
            DynamicPlaceHolder.Controls.Add(ctrl);
            ActivePage = sectionKey;

            // Fresh load (user just clicked the nav link) — fetch data now.
            if (ctrl is IDynamicSection section)
                section.LoadInitialData();
        }

        // Call from Page_Init on every postback so the dynamically loaded
        // control gets re-added to the tree before ViewState is processed.
        protected bool RestoreSection()
        {
            if (Session[SessionKey] is Tuple<string, string> saved)
            {
                DynamicPlaceHolder.Controls.Clear();
                var ctrl = LoadControl(saved.Item2);
                ctrl.ID = DynamicControlId; // must match the ID used when first loaded
                DynamicPlaceHolder.Controls.Add(ctrl);
                ActivePage = saved.Item1;
                return true;
            }
            return false;
        }

        // Forget the saved section. Call on a normal (non-postback) page load so that a
        // later postback on that page (e.g. uploading notes) doesn't re-open an old section.
        protected void ClearSection()
        {
            Session.Remove(SessionKey);
            DynamicPlaceHolder.Controls.Clear();
            ActivePage = "";
        }

        protected string GetNavClass(string key)
        {
            return key == ActivePage ? "c-nav-link active" : "c-nav-link";
        }
    }
}