<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SubjectSidebar.ascx.cs" Inherits="Learning_System.Common.SubjectSidebar" %>
<%-- Semester menu built from dbo.Subject.
     Admin portals:  <uc:SubjectSidebar runat="server" DepartmentCode="BIT" AdminFolder="Bit_Admin" />
     Student notes:  <uc:SubjectSidebar runat="server" DepartmentCode="BIT" NotesFolder="Bit_Notes" />  (inside the sidebar <ul>) --%>

<asp:PlaceHolder ID="phAdmin" runat="server">
    <asp:Repeater ID="rptSemesters" runat="server">
        <ItemTemplate>
            <div class="sem-item" data-sem="<%# Eval("Key") %>">
                <div class="sem-header" onclick="bitToggleSem(this)">
                    <span class="sem-badge"><%# Eval("Semester") %></span><span class="sem-name"><%# Eval("Label") %></span>
                    <i class="ti ti-chevron-down sem-chevron"></i>
                </div>
                <div class="sem-submenu">
                    <asp:Repeater ID="rptLinks" runat="server" DataSource='<%# Eval("Subjects") %>'>
                        <ItemTemplate>
                            <a href="<%#: Eval("Url") %>"><%#: Eval("Title") %></a>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:PlaceHolder>

<asp:PlaceHolder ID="phNotes" runat="server" Visible="false">
    <asp:Repeater ID="rptNotesSemesters" runat="server">
        <ItemTemplate>
            <li>
                <a href="#" onclick="toggleSubmenu(event, '<%# Eval("Key") %>')">
                    <span class="submenu-toggle"><span class="sem-badge"><%# Eval("Semester") %></span><span class="sem-name"><%# Eval("ShortLabel") %></span> <i class="fas fa-caret-down <%# Eval("Key") %>"></i></span>
                </a>
                <div id="<%# Eval("Key") %>-submenu" class="submenu">
                    <ul>
                        <asp:Repeater ID="rptNotesLinks" runat="server" DataSource='<%# Eval("Subjects") %>'>
                            <ItemTemplate>
                                <li><a href="<%#: Eval("Url") %>"><%#: Eval("Title") %></a></li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </div>
            </li>
        </ItemTemplate>
    </asp:Repeater>
</asp:PlaceHolder>
