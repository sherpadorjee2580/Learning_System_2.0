<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SubjectManage.ascx.cs" Inherits="Learning_System.SubjectManageControl" %>

<!--
  Shared variables (colors, c-main, c-topbar …) come from styles/AdminStyles.css,
  which every admin master already links. Only this control's own layout lives here.
-->
<style>
    .c-msg { padding: 12px 16px; border-radius: 12px; font-size: 13px; font-weight: 600; margin-bottom: 18px; display: block; }
    .c-msg.ok  { background: rgba(16,185,129,.10); color: #047857; border: 1px solid rgba(16,185,129,.25); }
    .c-msg.err { background: rgba(239,68,68,.08); color: #b91c1c; border: 1px solid rgba(239,68,68,.25); }

    .s-form-card {
        background: #fff; border: 1px solid var(--border-color); border-radius: 16px;
        padding: 24px 28px; margin-bottom: 22px; box-shadow: 0 1px 2px rgba(11,31,102,0.03);
    }
    .s-form-title { font-size: 11px; font-weight: 800; letter-spacing: 1.4px; color: var(--primary); text-transform: uppercase; margin-bottom: 16px; }
    .s-form-grid { display: grid; grid-template-columns: 1.3fr .9fr 1.1fr .7fr 2fr; gap: 14px; }
    .s-field label { display: block; font-size: 12.5px; font-weight: 700; color: var(--primary); margin-bottom: 6px; }
    .s-field label .req { color: var(--pink); }
    .s-input {
        width: 100%; box-sizing: border-box; height: 44px; padding: 0 14px; border-radius: 10px;
        border: 1px solid rgba(11,31,102,0.15); background: #fff; font: inherit; font-size: 13.5px; color: var(--primary);
    }
    .s-input:focus { outline: none; border-color: var(--pink); box-shadow: 0 0 0 3px var(--pink-light); }
    .s-input[disabled] { background: var(--gray-bg); color: var(--text-muted); }
    .s-hint { font-size: 11px; color: var(--text-muted); margin-top: 5px; }
    .s-actions { display: flex; gap: 10px; margin-top: 18px; flex-wrap: wrap; }
    .s-btn {
        display: inline-flex; align-items: center; gap: 8px; height: 42px; padding: 0 20px; border-radius: 10px;
        border: none; cursor: pointer; font: inherit; font-size: 13px; font-weight: 800; letter-spacing: .4px; text-decoration: none;
    }
    .s-btn-primary { background: var(--pink); color: #fff; }
    .s-btn-primary:hover { background: var(--pink-hover); color: #fff; }
    .s-btn-ghost { background: var(--gray-bg); color: var(--primary); border: 1px solid var(--border-color); }

    .c-dept-panel {
        background: #ffffff; border: 1px solid var(--border-color); border-radius: 16px;
        padding: 26px 28px; margin-bottom: 20px; box-shadow: 0 1px 2px rgba(11,31,102,0.03);
    }
    .c-dept-header {
        display: flex; align-items: center; justify-content: space-between;
        margin-bottom: 18px; padding-bottom: 14px; border-bottom: 1px solid var(--border-color); flex-wrap: wrap; gap: 8px;
    }
    .c-dept-title { display: flex; align-items: center; gap: 12px; }
    .c-dept-icon {
        width: 38px; height: 38px; border-radius: 11px; background: var(--icon-blue-bg); color: var(--icon-blue);
        display: flex; align-items: center; justify-content: center; font-size: 1.1rem; flex: none;
    }
    .c-dept-name { font-size: 15px; font-weight: 800; color: var(--primary); }
    .c-dept-code { font-size: 11.5px; color: var(--text-muted); font-weight: 600; }
    .c-dept-count { font-size: 12px; font-weight: 700; color: var(--pink); background: var(--pink-light); padding: 4px 12px; border-radius: 50px; }

    .c-sem-block { margin-bottom: 14px; }
    .c-sem-block:last-child { margin-bottom: 0; }
    .c-sem-label {
        font-size: 10.5px; font-weight: 800; letter-spacing: 1.1px; color: var(--text-muted);
        text-transform: uppercase; margin-bottom: 8px; display: flex; align-items: center; gap: 8px;
    }
    .c-sem-badge {
        width: 20px; height: 20px; border-radius: 6px; background: var(--icon-purple-bg); color: var(--icon-purple);
        display: inline-flex; align-items: center; justify-content: center; font-size: 10.5px; font-weight: 800;
    }

    .c-subject-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: 10px; }
    .c-subject-chip {
        display: flex; flex-direction: column; gap: 4px; padding: 11px 14px; border-radius: 10px;
        background: var(--gray-bg); border: 1px solid var(--border-color);
    }
    .c-subject-chip.inactive { opacity: .55; border-style: dashed; }
    .c-subject-title { font-size: 12.5px; font-weight: 700; color: var(--primary); line-height: 1.3; }
    .c-subject-meta { font-size: 10.5px; color: var(--text-muted); font-family: monospace; }
    .c-subject-tools { display: flex; gap: 12px; margin-top: 4px; }
    .c-subject-tools a { font-size: 11.5px; font-weight: 700; color: var(--pink); text-decoration: none; }
    .c-subject-tools a:hover { text-decoration: underline; }
    .c-subject-tools a.muted { color: var(--text-muted); }
    .c-tag-hidden { font-size: 10px; font-weight: 800; color: #b45309; background: var(--icon-amber-bg); padding: 1px 7px; border-radius: 50px; align-self: flex-start; }

    @media (max-width: 1100px) { .s-form-grid { grid-template-columns: 1fr 1fr 1fr; } }
    @media (max-width: 900px) { .s-form-grid { grid-template-columns: 1fr 1fr; } }
    @media (max-width: 640px) {
        .c-dept-panel, .s-form-card { padding: 18px; border-radius: 14px; }
        .c-subject-grid { grid-template-columns: 1fr; gap: 8px; }
        .s-form-grid { grid-template-columns: 1fr; }
    }
</style>

<main class="c-main">

    <div class="c-topbar c-fade-up">
        <div>
            <h1>Subjects</h1>
            <p>Add subjects and edit their full names. New subjects appear in the semester menu, where you upload their notes.</p>
        </div>
    </div>

    <asp:Label ID="lblMsg" runat="server" Visible="false" EnableViewState="false" />

    <!-- ── Add / edit form ── -->
    <div class="s-form-card c-fade-up">
        <div class="s-form-title"><asp:Literal ID="litFormTitle" runat="server" Text="Add New Subject" /></div>
        <asp:HiddenField ID="hfEditId" runat="server" />

        <div class="s-form-grid">
            <div class="s-field">
                <label>Department <span class="req">*</span></label>
                <asp:DropDownList ID="ddlDept" runat="server" CssClass="s-input" />
            </div>
            <div class="s-field">
                <label>Semester <span class="req">*</span></label>
                <asp:DropDownList ID="ddlSemester" runat="server" CssClass="s-input" />
            </div>
            <div class="s-field">
                <label>Subject Code <span class="req">*</span></label>
                <asp:TextBox ID="txtUniCode" runat="server" CssClass="s-input" MaxLength="20" placeholder="e.g. BIT6013" />
                <div class="s-hint">University code, unique in the department</div>
            </div>
            <div class="s-field">
                <label>Credits</label>
                <asp:TextBox ID="txtCredit" runat="server" CssClass="s-input" MaxLength="2" TextMode="Number" min="1" max="12" placeholder="e.g. 3" />
                <div class="s-hint">Hours = credits × 16</div>
            </div>
            <div class="s-field">
                <label>Full Subject Name <span class="req">*</span></label>
                <asp:TextBox ID="txtSubjectName" runat="server" CssClass="s-input" MaxLength="200" placeholder="e.g. Data Structure and Algorithm" />
                <div class="s-hint">This is the name shown in the web portal and the mobile app</div>
            </div>
        </div>

        <div class="s-actions">
            <asp:LinkButton ID="btnSave" runat="server" CssClass="s-btn s-btn-primary" OnClick="btnSave_Click">
                <i class="ti ti-device-floppy"></i> <asp:Literal ID="litSaveText" runat="server" Text="Add Subject" />
            </asp:LinkButton>
            <asp:LinkButton ID="btnCancel" runat="server" CssClass="s-btn s-btn-ghost" OnClick="btnCancel_Click" Visible="false" CausesValidation="false">
                Cancel
            </asp:LinkButton>
        </div>
    </div>

    <!-- ── Subject list ── -->
    <asp:Repeater ID="rptDepartments" runat="server">
        <ItemTemplate>
            <div class="c-dept-panel c-fade-up">
                <div class="c-dept-header">
                    <div class="c-dept-title">
                        <div class="c-dept-icon"><i class="ti ti-building"></i></div>
                        <div>
                            <div class="c-dept-name"><%#: Eval("DepartmentName") %></div>
                            <div class="c-dept-code"><%#: Eval("DepartmentCode") %></div>
                        </div>
                    </div>
                    <div class="c-dept-count"><%# Eval("SubjectCount") %> subjects</div>
                </div>

                <asp:Repeater ID="rptSemesters" runat="server" DataSource='<%# Eval("Semesters") %>'>
                    <ItemTemplate>
                        <div class="c-sem-block">
                            <div class="c-sem-label">
                                <span class="c-sem-badge"><%# Eval("Semester") %></span>
                                Semester <%# Eval("Semester") %>
                            </div>
                            <div class="c-subject-grid">
                                <asp:Repeater ID="rptSubjects" runat="server" DataSource='<%# Eval("Subjects") %>' OnItemCommand="rptSubjects_ItemCommand">
                                    <ItemTemplate>
                                        <div class='c-subject-chip <%# (bool)Eval("IsActive") ? "" : "inactive" %>'>
                                            <span class="c-subject-title"><%#: Eval("Title") %></span>
                                            <span class="c-subject-meta"><%#: Eval("UniCode") %> &middot; <%#: Eval("CreditText") %></span>
                                            <asp:PlaceHolder runat="server" Visible='<%# !(bool)Eval("IsActive") %>'>
                                                <span class="c-tag-hidden">Hidden</span>
                                            </asp:PlaceHolder>
                                            <div class="c-subject-tools">
                                                <asp:LinkButton runat="server" CommandName="EditSubject" CommandArgument='<%# Eval("Id") %>' CausesValidation="false">
                                                    <i class="ti ti-pencil"></i> Edit
                                                </asp:LinkButton>
                                                <asp:LinkButton runat="server" CssClass="muted" CommandName="ToggleActive" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                                    OnClientClick='<%# (bool)Eval("IsActive") ? "return confirm(\"Hide this subject from the web menu? Notes are kept.\");" : "" %>'>
                                                    <%# (bool)Eval("IsActive") ? "<i class=\"ti ti-eye-off\"></i> Hide" : "<i class=\"ti ti-eye\"></i> Show" %>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </ItemTemplate>
    </asp:Repeater>

</main>
