<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegisterStudents.aspx.cs" Inherits="Learning_System.RegisterStudents" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register Students</title>
    <link rel="stylesheet"
      href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
    :root {
        --primary:#2B397D;
        --primary-dark:#1e2a5e;
        --indigo:#6366f1;
        --violet:#7c3aed;
        --danger:#dc2626;
        --green:#16a34a;
        --warning:#d97706;
        --text:#1e293b;
        --muted:#64748b;
        --border:#c7d2fe;
    }

    * {
        box-sizing:border-box;
    }

    .register-page {
        min-height:100vh;
        padding:0 28px 40px;
        background:linear-gradient(
            135deg,
            #f0f4ff 0%,
            #faf5ff 50%,
            #f0fdf4 100%
        );
        font-family:'Segoe UI',system-ui,sans-serif;
        color:var(--text);
    }

    .page-header {
        margin-bottom:24px;
    }

    .page-header h1 {
        margin:0;
        font-size:28px;
        font-weight:900;
        background:linear-gradient(
            135deg,
            #1e3a8a,
            var(--violet)
        );
        -webkit-background-clip:text;
        -webkit-text-fill-color:transparent;
        background-clip:text;
    }

    .page-header p {
        margin:6px 0 0;
        color:var(--muted);
        font-size:14px;
        font-weight:500;
    }

    .register-card {
        padding:28px;
        margin-bottom:24px;
        background:rgba(255,255,255,.75);
        backdrop-filter:blur(16px);
        -webkit-backdrop-filter:blur(16px);
        border:1px solid rgba(255,255,255,.85);
        border-radius:22px;
        box-shadow:
            0 8px 32px rgba(31,38,135,.09),
            inset 0 1px 0 rgba(255,255,255,.9);
    }

    .card-title {
        display:flex;
        align-items:center;
        gap:9px;
        margin-bottom:22px;
        color:var(--primary);
        font-size:16px;
        font-weight:900;
    }

    .card-title i {
        color:var(--violet);
    }

    .step-progress {
        display:flex;
        justify-content:center;
        align-items:center;
        margin-bottom:28px;
    }

    .step-item {
        min-width:140px;
        text-align:center;
    }

    .step-circle {
        width:42px;
        height:42px;
        margin:0 auto 8px;
        display:flex;
        align-items:center;
        justify-content:center;
        border:2px solid #cbd5e1;
        border-radius:50%;
        background:#fff;
        color:#94a3b8;
        font-weight:900;
    }

    .step-label {
        color:#94a3b8;
        font-size:13px;
        font-weight:800;
    }

    .step-item.active .step-circle {
        border-color:var(--primary);
        background:var(--primary);
        color:#fff;
    }

    .step-item.active .step-label {
        color:var(--primary);
    }

    .step-item.completed .step-circle {
        border-color:var(--green);
        background:var(--green);
        color:#fff;
    }

    .step-item.completed .step-label {
        color:var(--green);
    }

    .step-line {
        flex:1;
        max-width:100px;
        height:2px;
        margin:0 12px 24px;
        background:#e2e8f0;
    }

    .form-grid {
        display:grid;
        grid-template-columns:1fr 1fr;
        gap:18px;
    }

    .full {
        grid-column:1 / -1;
    }

    .section-header {
        grid-column:1 / -1;
        padding-bottom:10px;
        border-bottom:2px solid rgba(43,57,125,.14);
    }

    .section-header h5 {
        display:flex;
        align-items:center;
        gap:8px;
        margin:0;
        color:var(--primary);
        font-size:14px;
        font-weight:900;
    }

    .form-group {
        display:flex;
        flex-direction:column;
        gap:6px;
    }

    .form-label {
        margin:0;
        color:#475569;
        font-size:11px;
        font-weight:900;
        letter-spacing:.6px;
        text-transform:uppercase;
    }

    .input-wrap {
        display:flex;
        align-items:stretch;
        position:relative;
        overflow:hidden;
        border:1.8px solid var(--border);
        border-radius:13px;
        background:#f5f7ff;
        box-shadow:0 2px 6px rgba(99,102,241,.07);
        transition:.18s ease;
    }

    .input-wrap:focus-within {
        border-color:var(--indigo);
        background:#fff;
        box-shadow:
            0 0 0 4px rgba(99,102,241,.13),
            0 2px 8px rgba(99,102,241,.10);
    }

    .input-icon {
        display:flex;
        align-items:center;
        flex-shrink:0;
        padding:0 16px;
        color:#a5b4fc;
        font-size:17px;
    }

    .input-wrap:focus-within .input-icon {
        color:var(--indigo);
    }

    .form-control,
    .form-select {
        flex:1;
        min-width:0;
        padding:15px 10px 15px 0;
        border:0 !important;
        outline:0 !important;
        box-shadow:none !important;
        background:transparent !important;
        color:#1e1b4b;
        font-family:inherit;
        font-size:15px;
        font-weight:500;
    }

    textarea.form-control {
        min-height:86px;
        resize:vertical;
    }

    .form-control::placeholder {
        color:#a5b4fc;
    }

    .generated-field {
        background:#eef2ff !important;
        color:#3730a3 !important;
        font-weight:800 !important;
    }

    .toggle-password {
        display:flex;
        align-items:center;
        justify-content:center;
        flex-shrink:0;
        padding:0 14px;
        border:0;
        background:transparent;
        color:#818cf8;
        font-size:17px;
        cursor:pointer;
    }

    .toggle-password:hover {
        color:var(--primary);
    }

    .field-help {
        color:var(--muted);
        font-size:11px;
        line-height:1.5;
    }

    .credentials-info {
        grid-column:1 / -1;
        display:flex;
        align-items:flex-start;
        gap:10px;
        padding:14px 16px;
        border:1px solid #bfdbfe;
        border-radius:12px;
        background:#eff6ff;
        color:#1e40af;
        font-size:13px;
        font-weight:600;
        line-height:1.55;
    }

    .credentials-info i {
        margin-top:2px;
        font-size:17px;
    }

    .subjects-box {
        padding:16px;
        border:1px solid rgba(148,163,184,.35);
        border-radius:12px;
        background:rgba(255,255,255,.75);
    }

    .subject-list {
        width:100%;
    }

    .subject-list td {
        padding:7px 14px 7px 0;
    }

    .subject-list input {
        margin-right:7px;
        accent-color:var(--primary);
    }

    .subject-message {
        display:block;
        margin-top:9px;
        color:var(--muted);
        font-size:12px;
    }

    .email-notice {
        display:flex;
        align-items:center;
        gap:10px;
        margin-top:20px;
        padding:14px 16px;
        border:1px solid #bbf7d0;
        border-radius:12px;
        background:#f0fdf4;
        color:#166534;
        font-size:13px;
        font-weight:800;
    }

    .email-notice i {
        font-size:18px;
    }

    .text-danger {
        color:var(--danger) !important;
        font-size:12px;
        font-weight:600;
    }

    .validation-summary {
        display:block;
        margin-bottom:20px;
        padding:14px 18px;
        border:1px solid #fca5a5;
        border-radius:12px;
        background:#fee2e2;
        color:var(--danger);
        font-size:13px;
    }

    .button-row {
        display:flex;
        justify-content:center;
        gap:12px;
        flex-wrap:wrap;
        margin-top:28px;
    }

    .action-button {
        display:inline-flex;
        align-items:center;
        justify-content:center;
        gap:8px;
        padding:13px 28px;
        border:0;
        border-radius:14px;
        background:var(--primary);
        color:#fff !important;
        font-size:14px;
        font-weight:900;
        text-decoration:none;
        cursor:pointer;
        box-shadow:0 4px 18px rgba(43,57,125,.3);
        transition:.18s ease;
    }

    .action-button:hover {
        transform:translateY(-2px);
        background:var(--primary-dark);
        box-shadow:0 9px 26px rgba(43,57,125,.35);
    }

    .register-button {
        background:var(--green);
        box-shadow:0 4px 18px rgba(22,163,74,.3);
    }

    .register-button:hover {
        background:#15803d;
    }

    .qr-grid {
        display:grid;
        grid-template-columns:1fr 1fr;
        gap:24px;
        align-items:center;
    }

    .qr-detail-row {
        padding:10px 0;
        border-bottom:1px solid #e2e8f0;
    }

    .qr-detail-label {
        margin-bottom:3px;
        color:var(--muted);
        font-size:10px;
        font-weight:900;
        letter-spacing:.6px;
        text-transform:uppercase;
    }

    .qr-detail-value {
        color:var(--text);
        font-size:14px;
        font-weight:800;
    }

    .qr-image-wrap {
        display:flex;
        align-items:center;
        justify-content:center;
        padding:18px;
        border:2px solid rgba(43,57,125,.12);
        border-radius:16px;
        background:#fff;
        box-shadow:0 4px 18px rgba(31,38,135,.08);
    }

    @media(max-width:768px) {
        .form-grid,
        .qr-grid {
            grid-template-columns:1fr;
        }

        .full,
        .section-header,
        .credentials-info {
            grid-column:auto;
        }

        .step-item {
            min-width:95px;
        }

        .subject-list td {
            display:block;
        }
    }

    @media(max-width:640px) {
        .register-page {
            padding:0 14px 28px;
        }

        .register-card {
            padding:18px;
            border-radius:18px;
        }

        .button-row,
        .action-button {
            width:100%;
        }
    }
</style>




</head>
<body>
    <form id="form1" runat="server">
        <div class="register-page">

    <div class="page-header">
        <h1>Register New Student</h1>
        <p>
            Complete the student details. Login credentials will be generated
            and emailed automatically.
        </p>
    </div>

    <div class="register-card">

        <div class="card-title">
            <i class="fas fa-user-plus"></i>
            Student Registration
        </div>

        <div class="step-progress">

            <div id="stepHeader1"
                 runat="server"
                 class="step-item active">
                <div class="step-circle">1</div>
                <div class="step-label">General Details</div>
            </div>

            <div class="step-line"></div>

            <div id="stepHeader2"
                 runat="server"
                 class="step-item">
                <div class="step-circle">2</div>
                <div class="step-label">Academic Details</div>
            </div>

        </div>

        <asp:ValidationSummary
            ID="vsRegister"
            runat="server"
            CssClass="validation-summary"
            HeaderText="Please correct these errors:"
            DisplayMode="BulletList" />

        <asp:Panel ID="pnlStep1" runat="server">

            <div class="form-grid">

                <div class="section-header">
                    <h5>
                        <i class="fas fa-user-circle"></i>
                        Personal Information
                    </h5>
                </div>

                <div class="form-group">
                    <label class="form-label">First Name *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-user"></i>
                        </span>

                        <asp:TextBox
                            ID="txtFirstName"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="50"
                            placeholder="Enter first name" />
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvFirstName"
                        runat="server"
                        ControlToValidate="txtFirstName"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="First name is required." />

                    <asp:RegularExpressionValidator
                        ID="revFirstName"
                        runat="server"
                        ControlToValidate="txtFirstName"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidationExpression="^[a-zA-Z\s\-']{2,50}$"
                        ErrorMessage="Enter a valid first name." />
                </div>

                <div class="form-group">
                    <label class="form-label">Last Name *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-user"></i>
                        </span>

                        <asp:TextBox
                            ID="txtLastName"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="50"
                            placeholder="Enter last name" />
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvLastName"
                        runat="server"
                        ControlToValidate="txtLastName"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="Last name is required." />

                    <asp:RegularExpressionValidator
                        ID="revLastName"
                        runat="server"
                        ControlToValidate="txtLastName"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidationExpression="^[a-zA-Z\s\-']{2,50}$"
                        ErrorMessage="Enter a valid last name." />
                </div>

                <div class="form-group">
                    <label class="form-label">Date of Birth</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-calendar-alt"></i>
                        </span>

                        <asp:TextBox
                            ID="txtDateOfBirth"
                            runat="server"
                            TextMode="Date"
                            CssClass="form-control" />
                    </div>

                    <asp:RangeValidator
                        ID="rvDateOfBirth"
                        runat="server"
                        ControlToValidate="txtDateOfBirth"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        Type="Date"
                        MinimumValue="1900-01-01"
                        MaximumValue="2020-12-31"
                        ErrorMessage="Enter a valid date of birth." />
                </div>

                <div class="form-group">
                    <label class="form-label">Gender</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-venus-mars"></i>
                        </span>

                        <asp:DropDownList
                            ID="ddlGender"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Value="">Select Gender</asp:ListItem>
                            <asp:ListItem Value="Male">Male</asp:ListItem>
                            <asp:ListItem Value="Female">Female</asp:ListItem>
                            <asp:ListItem Value="Other">Other</asp:ListItem>

                        </asp:DropDownList>
                    </div>
                </div>

                <div class="section-header">
                    <h5>
                        <i class="fas fa-id-card"></i>
                        Student Identity
                    </h5>
                </div>

                <div class="form-group full">
                    <label class="form-label">Roll Number *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-id-card"></i>
                        </span>

                        <asp:TextBox
                            ID="txtRollNumber"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="20"
                            placeholder="Enter roll number" />
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvRollNumber"
                        runat="server"
                        ControlToValidate="txtRollNumber"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="Roll number is required." />

                    <asp:RegularExpressionValidator
                        ID="revRollNumber"
                        runat="server"
                        ControlToValidate="txtRollNumber"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidationExpression="^[a-zA-Z0-9\-_]{3,20}$"
                        ErrorMessage="Roll number contains invalid characters." />

                    <asp:CustomValidator
                        ID="cvRollNumber"
                        runat="server"
                        ControlToValidate="txtRollNumber"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidateEmptyText="false"
                        OnServerValidate="ValidateRollNumber"
                        ErrorMessage="Roll number already exists." />
                </div>

                <div class="section-header">
                    <h5>
                        <i class="fas fa-address-book"></i>
                        Contact Information
                    </h5>
                </div>

                <div class="form-group">
                    <label class="form-label">Email Address *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-envelope"></i>
                        </span>

                        <asp:TextBox
                            ID="txtEmail"
                            runat="server"
                            TextMode="Email"
                            CssClass="form-control"
                            MaxLength="50"
                            placeholder="student@gmail.com" />
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvEmail"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="Email address is required." />

                    <asp:RegularExpressionValidator
                        ID="revEmail"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                        ErrorMessage="Enter a valid email address." />

                    <asp:CustomValidator
                        ID="cvEmail"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidateEmptyText="false"
                        OnServerValidate="ValidateEmail"
                        ErrorMessage="Email address already exists." />
                </div>

                <div class="form-group">
                    <label class="form-label">Phone Number *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-phone"></i>
                        </span>

                        <asp:TextBox
                            ID="txtPhone"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="15"
                            placeholder="Enter phone number" />
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvPhone"
                        runat="server"
                        ControlToValidate="txtPhone"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="Phone number is required." />

                    <asp:RegularExpressionValidator
                        ID="revPhone"
                        runat="server"
                        ControlToValidate="txtPhone"
                        ValidationGroup="Step1"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ValidationExpression="^[0-9]{10,15}$"
                        ErrorMessage="Phone must contain 10 to 15 digits." />
                </div>

                <div class="form-group full">
                    <label class="form-label">Address</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-home"></i>
                        </span>

                        <asp:TextBox
                            ID="txtAddress"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="3"
                            CssClass="form-control"
                            MaxLength="200"
                            placeholder="Enter full address" />
                    </div>
                </div>

                <div class="section-header">
                    <h5>
                        <i class="fas fa-key"></i>
                        Automatically Generated Credentials
                    </h5>
                </div>

                <div class="credentials-info">
                    <i class="fas fa-circle-info"></i>

                    <div>
                        Username is generated from the email address and ends
                        with <strong>-texas</strong>. Password is generated from
                        the first name and ends with <strong>@2026#</strong>.
                    </div>
                </div>

                <div class="form-group">
                    <label class="form-label">Generated Username</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-user-circle"></i>
                        </span>

                        <asp:TextBox
                            ID="txtUsername"
                            runat="server"
                            CssClass="form-control generated-field"
                            MaxLength="30"
                            ReadOnly="true"
                            placeholder="Generated from email" />
                    </div>
                </div>

                <div class="form-group">
                    <label class="form-label">Generated Password</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-lock"></i>
                        </span>

                        <asp:TextBox
                            ID="txtPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-control generated-field"
                            MaxLength="20"
                            ReadOnly="true"
                            placeholder="Generated from first name" />

                        <button type="button"
                                class="toggle-password"
                                id="btnTogglePassword"
                                aria-label="Show or hide password">
                            <i class="fas fa-eye"
                               id="eyeIconPassword"></i>
                        </button>
                    </div>

                    <span class="field-help">
                        This password will be emailed to the student.
                    </span>
                </div>

                <div class="form-group full">
                    <label class="form-label">Confirm Generated Password</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-lock"></i>
                        </span>

                        <asp:TextBox
                            ID="txtConfirmPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-control generated-field"
                            MaxLength="20"
                            ReadOnly="true"
                            placeholder="Generated automatically" />

                        <button type="button"
                                class="toggle-password"
                                id="btnToggleConfirmPassword"
                                aria-label="Show or hide confirm password">
                            <i class="fas fa-eye"
                               id="eyeIconConfirm"></i>
                        </button>
                    </div>
                </div>

            </div>

        </asp:Panel>

        <asp:Panel
            ID="pnlStep2"
            runat="server"
            Visible="false">

            <div class="form-grid">

                <div class="section-header">
                    <h5>
                        <i class="fas fa-graduation-cap"></i>
                        Academic Information
                    </h5>
                </div>

                <div class="form-group">
                    <label class="form-label">Department *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-building"></i>
                        </span>

                        <asp:DropDownList
                            ID="ddlDepartment"
                            runat="server"
                            CssClass="form-select"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">

                            <asp:ListItem Value="">Select Department</asp:ListItem>
                            <asp:ListItem Value="BIT">BIT</asp:ListItem>
                            <asp:ListItem Value="BCS">BCS</asp:ListItem>
                            <asp:ListItem Value="BHM">BHM</asp:ListItem>
                            <asp:ListItem Value="BBS">BBS</asp:ListItem>
                            <asp:ListItem Value="BBA">BBA</asp:ListItem>
                            <asp:ListItem Value="MCS">MCS</asp:ListItem>

                        </asp:DropDownList>
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvDepartment"
                        runat="server"
                        ControlToValidate="ddlDepartment"
                        InitialValue=""
                        ValidationGroup="Step2"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="Department is required." />
                </div>

                <div class="form-group">
                    <label class="form-label">Semester *</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-calendar"></i>
                        </span>

                        <asp:DropDownList
                            ID="ddlSemester"
                            runat="server"
                            CssClass="form-select"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlSemester_SelectedIndexChanged">

                            <asp:ListItem Value="">Select Semester</asp:ListItem>
                            <asp:ListItem Value="1">Semester 1</asp:ListItem>
                            <asp:ListItem Value="2">Semester 2</asp:ListItem>
                            <asp:ListItem Value="3">Semester 3</asp:ListItem>
                            <asp:ListItem Value="4">Semester 4</asp:ListItem>
                            <asp:ListItem Value="5">Semester 5</asp:ListItem>
                            <asp:ListItem Value="6">Semester 6</asp:ListItem>
                            <asp:ListItem Value="7">Semester 7</asp:ListItem>
                            <asp:ListItem Value="8">Semester 8</asp:ListItem>

                        </asp:DropDownList>
                    </div>

                    <asp:RequiredFieldValidator
                        ID="rfvSemester"
                        runat="server"
                        ControlToValidate="ddlSemester"
                        InitialValue=""
                        ValidationGroup="Step2"
                        Display="Dynamic"
                        CssClass="text-danger"
                        ErrorMessage="Semester is required." />
                </div>

                <div class="form-group">
                    <label class="form-label">Section</label>

                    <div class="input-wrap">
                        <span class="input-icon">
                            <i class="fas fa-users"></i>
                        </span>

                        <asp:DropDownList
                            ID="ddlSection"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Value="">Select Section</asp:ListItem>
                            <asp:ListItem Value="A">Section A</asp:ListItem>
                            <asp:ListItem Value="B">Section B</asp:ListItem>
                            <asp:ListItem Value="C">Section C</asp:ListItem>
                            <asp:ListItem Value="D">Section D</asp:ListItem>
                            <asp:ListItem Value="E">Section E</asp:ListItem>
                            <asp:ListItem Value="F">Section F</asp:ListItem>
                            <asp:ListItem Value="G">Section G</asp:ListItem>
                            <asp:ListItem Value="H">Section H</asp:ListItem>
                            <asp:ListItem Value="I">Section I</asp:ListItem>
                            <asp:ListItem Value="J">Section J</asp:ListItem>

                        </asp:DropDownList>
                    </div>
                </div>

                <div class="form-group full">
                    <label class="form-label">Subjects *</label>

                    <div class="subjects-box">

                        <asp:CheckBoxList
                            ID="cblSubjects"
                            runat="server"
                            RepeatColumns="2"
                            RepeatDirection="Vertical"
                            CssClass="subject-list" />

                        <asp:Label
                            ID="lblSubjectsMessage"
                            runat="server"
                            CssClass="subject-message" />

                    </div>
                </div>

            </div>

        </asp:Panel>

        <div class="email-notice">
            <i class="fas fa-envelope-circle-check"></i>
            Login credentials will automatically be sent to the student after
            registration.
        </div>

        <div class="button-row">

            <asp:Button
                ID="btnNext"
                runat="server"
                Text="Next →"
                CssClass="action-button"
                CausesValidation="false"
                OnClientClick="generateDefaultCredentials();"
                OnClick="btnNext_Click" />

            <asp:Button
                ID="btnPrevious"
                runat="server"
                Text="← Previous"
                CssClass="action-button"
                CausesValidation="false"
                Visible="false"
                OnClick="btnPrevious_Click" />

            <asp:Button
                ID="btnRegister"
                runat="server"
                Text="✓ Register Student"
                CssClass="action-button register-button"
                ValidationGroup="Step2"
                Visible="false"
                OnClick="btnRegister_Click" />

        </div>

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block"
            Style="margin-top:16px;" />

    </div>

    <div id="qrCard"
         runat="server"
         visible="false"
         class="register-card">

        <div class="card-title">
            <i class="fas fa-qrcode"></i>
            Student QR Code
        </div>

        <div class="qr-grid">

            <div>

                <div class="qr-detail-row">
                    <div class="qr-detail-label">Student Name</div>
                    <div class="qr-detail-value">
                        <asp:Label ID="lblStudentName" runat="server" />
                    </div>
                </div>

                <div class="qr-detail-row">
                    <div class="qr-detail-label">Roll Number</div>
                    <div class="qr-detail-value">
                        <asp:Label ID="lblStudentRoll" runat="server" />
                    </div>
                </div>

                <div class="qr-detail-row">
                    <div class="qr-detail-label">Department</div>
                    <div class="qr-detail-value">
                        <asp:Label ID="lblStudentDepartment" runat="server" />
                    </div>
                </div>

                <div class="qr-detail-row">
                    <div class="qr-detail-label">QR Generated</div>
                    <div class="qr-detail-value">
                        <asp:Label ID="lblQRGenerated" runat="server" />
                    </div>
                </div>

                <div class="qr-detail-row">
                    <div class="qr-detail-label">QR Expires</div>
                    <div class="qr-detail-value">
                        <asp:Label ID="lblQRExpiry" runat="server" />
                    </div>
                </div>

            </div>

            <div class="qr-image-wrap">
                <asp:Image
                    ID="imgQRCode"
                    runat="server"
                    AlternateText="Student QR Code"
                    Style="max-width:220px;height:auto;" />
            </div>

        </div>

    </div>

</div>
    </form>
    <script>
        function cleanEmailLocalPart(email) {
            var atPosition = email.indexOf('@');

            if (atPosition <= 0) {
                return '';
            }

            return email
                .substring(0, atPosition)
                .toLowerCase()
                .replace(/[^a-z0-9]/g, '')
                .substring(0, 24);
        }

        function cleanFirstName(firstName) {
            var value = firstName
                .replace(/[^a-zA-Z0-9]/g, '')
                .substring(0, 14);

            if (!value) {
                return '';
            }

            return value.charAt(0).toUpperCase() +
                value.substring(1).toLowerCase();
        }

        function generateDefaultCredentials() {
            var email =
                document.getElementById('<%= txtEmail.ClientID %>');

        var firstName =
            document.getElementById('<%= txtFirstName.ClientID %>');

        var username =
            document.getElementById('<%= txtUsername.ClientID %>');

        var password =
            document.getElementById('<%= txtPassword.ClientID %>');

        var confirmPassword =
            document.getElementById('<%= txtConfirmPassword.ClientID %>');

        if (!email ||
            !firstName ||
            !username ||
            !password ||
            !confirmPassword) {
            return true;
        }

        var localPart =
            cleanEmailLocalPart(email.value.trim());

        var passwordName =
            cleanFirstName(firstName.value.trim());

        username.value =
            localPart ? localPart + '-texas' : '';

        password.value =
            passwordName ? passwordName + '@2026#' : '';

        confirmPassword.value =
            password.value;

        return true;
    }

    function setupPasswordToggle(buttonId, inputId, iconId) {
        var button = document.getElementById(buttonId);
        var input = document.getElementById(inputId);
        var icon = document.getElementById(iconId);

        if (!button || !input || !icon) {
            return;
        }

        button.onclick = function () {
            var shouldShow =
                input.type === 'password';

            input.type =
                shouldShow ? 'text' : 'password';

            icon.className =
                shouldShow
                    ? 'fas fa-eye-slash'
                    : 'fas fa-eye';
        };
    }

    function initializeRegisterPage() {
        setupPasswordToggle(
            'btnTogglePassword',
            '<%= txtPassword.ClientID %>',
            'eyeIconPassword'
        );

        setupPasswordToggle(
            'btnToggleConfirmPassword',
            '<%= txtConfirmPassword.ClientID %>',
            'eyeIconConfirm'
        );

        var email =
            document.getElementById('<%= txtEmail.ClientID %>');

        var firstName =
            document.getElementById('<%= txtFirstName.ClientID %>');

        var phone =
            document.getElementById('<%= txtPhone.ClientID %>');

            if (email) {
                email.oninput =
                    generateDefaultCredentials;
            }

            if (firstName) {
                firstName.oninput =
                    generateDefaultCredentials;
            }

            if (phone) {
                phone.oninput = function () {
                    this.value =
                        this.value
                            .replace(/\D/g, '')
                            .substring(0, 15);
                };
            }

            generateDefaultCredentials();
        }

        document.addEventListener(
            'DOMContentLoaded',
            initializeRegisterPage
        );

        if (typeof Sys !== 'undefined' &&
            Sys.WebForms &&
            Sys.WebForms.PageRequestManager) {

            Sys.WebForms.PageRequestManager
                .getInstance()
                .add_endRequest(
                    initializeRegisterPage
                );
        }
    </script>
</body>
</html>
