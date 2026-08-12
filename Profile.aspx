<%@ Page Title="Profile" Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="uattendance.Student.StudentProfile" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Profile</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        :root {
            --navy: #0B1F66;
            --pink: #E91E8C;
            --bg: #f3f6fc;
            --text: #20242c;
            --soft-blue: #eef3ff;
            --soft-pink: #ffe8f4;
            --danger: #dc2626;
        }

        * {
            box-sizing: border-box;
        }

        html, body {
            overflow-x: hidden !important;
        }

        body {
            background: var(--bg) !important;
            margin: 0;
            padding: 0;
        }

        .profile-page {
            min-height: 100vh;
            padding: 18px 10px 108px;
            background: var(--bg);
            font-family: 'Segoe UI', system-ui, sans-serif;
            color: var(--text);
        }

        .profile-wrap {
            width: 100%;
            max-width: 430px;
            margin: 0 auto;
        }

        .alert-box {
            margin-bottom: 14px;
            padding: 12px 14px;
            border-radius: 14px;
            font-size: 13px;
            font-weight: 750;
            line-height: 1.4;
        }

        .alert-success {
            background: #e8fff0;
            color: #166534;
            border: 1px solid #bbf7d0;
        }

        .alert-error {
            background: #fff1f2;
            color: #be123c;
            border: 1px solid #fecdd3;
        }

        /* HERO */
        .profile-hero {
            background: var(--navy);
            border-radius: 15px;
            padding: 24px 18px;
            min-height: 148px;
            display: grid;
            grid-template-columns: 112px minmax(0,1fr);
            gap: 14px;
            align-items: center;
            box-shadow: 0 8px 22px rgba(11,31,102,.18);
            margin-bottom: 26px;
        }

        .avatar-circle {
            width: 94px;
            height: 94px;
            border-radius: 50%;
            overflow: hidden;
            border: 3px solid rgba(255,255,255,.9);
            background: #e9eef8;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .avatar-img {
            width: 100%;
            height: 100%;
            object-fit: cover;
            display: none;
        }

        .avatar-initials {
            color: var(--navy);
            font-size: 27px;
            font-weight: 900;
        }

        .hero-info {
            min-width: 0;
        }

        .hero-name {
            color: #fff;
            font-size: 16px;
            font-weight: 900;
            line-height: 1.25;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }

        .hero-sub {
            margin-top: 5px;
            color: rgba(255,255,255,.78);
            font-size: 13px;
            font-weight: 650;
            line-height: 1.3;
        }

        .roll-chip {
            margin-top: 10px;
            display: inline-flex;
            min-height: 24px;
            padding: 3px 13px;
            background: #fff;
            color: #222;
            border: 1.7px solid var(--pink);
            border-radius: 7px;
            font-size: 12.5px;
            font-weight: 900;
            max-width: 100%;
        }

        /* INFO */
        .info-card {
            background: #fff;
            border: 1px solid rgba(31,41,55,.22);
            border-radius: 14px;
            padding: 15px 15px 16px;
            margin-bottom: 18px;
        }

        .card-title {
            margin: 0 0 14px;
            font-size: 16px;
            font-weight: 900;
            color: #1f2933;
        }

        .info-list {
            display: flex;
            flex-direction: column;
            gap: 15px;
        }

        .info-item {
            display: grid;
            grid-template-columns: 38px minmax(0,1fr);
            gap: 12px;
            align-items: flex-start;
        }

        .info-icon {
            width: 24px;
            height: 24px;
            border-radius: 4px;
            background: var(--soft-blue);
            color: var(--navy);
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 13px;
        }

        .info-label {
            color: #6b7280;
            font-size: 13px;
            font-weight: 600;
        }

        .info-value {
            margin-top: 3px;
            color: #222;
            font-size: 13.5px;
            font-weight: 800;
            line-height: 1.25;
            overflow-wrap: anywhere;
        }

        /* ACTION */
        .action-row {
            width: 100%;
            min-height: 48px;
            padding: 0 15px 0 16px;
            border: 1px solid rgba(31,41,55,.24);
            border-radius: 13px;
            background: #fff;
            color: #1f2933 !important;
            text-decoration: none !important;
            display: grid;
            grid-template-columns: 34px minmax(0,1fr) 18px;
            align-items: center;
            gap: 8px;
            box-shadow: 0 2px 7px rgba(15,23,42,.035);
            cursor: pointer;
            font-size: 14px;
            font-weight: 750;
        }

        .action-row:hover {
            background: #fbfcff;
        }

        .action-icon {
            width: 25px;
            height: 25px;
            border-radius: 4px;
            background: var(--soft-pink);
            color: var(--pink);
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 13px;
        }

        .action-arrow {
            color: #111827;
            font-size: 14px;
            text-align: right;
        }

        /* EDIT */
        .panel-card {
            background: #fff;
            border: 1px solid rgba(31,41,55,.18);
            border-radius: 16px;
            padding: 16px;
            box-shadow: 0 4px 14px rgba(15,23,42,.04);
        }

        .panel-head {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 15px;
        }

        .panel-title {
            margin: 0;
            color: var(--navy);
            font-size: 18px;
            font-weight: 900;
        }

        .back-link {
            border: 0;
            background: transparent;
            color: var(--pink) !important;
            font-size: 13px;
            font-weight: 850;
            text-decoration: none !important;
            cursor: pointer;
        }

        .required-note {
            margin: 0 0 12px;
            color: #6b7280;
            font-size: 12px;
            line-height: 1.4;
        }

        .req {
            color: var(--danger);
            font-weight: 900;
            margin-left: 3px;
        }

        .upload-box {
            padding: 14px;
            border: 1px dashed #cbd5e1;
            border-radius: 14px;
            background: #f8fafc;
            margin-bottom: 16px;
        }

        .upload-title {
            color: #111827;
            font-size: 14px;
            font-weight: 900;
            margin-bottom: 8px;
        }

        .file-input {
            width: 100%;
            padding: 10px;
            background: #fff;
            border: 1px solid #d7dce5;
            border-radius: 11px;
            font-size: 13px;
        }

        .upload-btn {
            margin-top: 10px;
            width: 100%;
            min-height: 40px;
            border: 0;
            border-radius: 11px;
            background: var(--navy);
            color: #fff;
            font-size: 13px;
            font-weight: 850;
            cursor: pointer;
        }

        .current-photo {
            display: block;
            margin-top: 8px;
            color: #6b7280;
            font-size: 12px;
            line-height: 1.4;
        }

        .form-grid {
            display: grid;
            grid-template-columns: 1fr;
            gap: 12px;
        }

        .field {
            display: flex;
            flex-direction: column;
            gap: 6px;
        }

        .field label {
            color: #374151;
            font-size: 12px;
            font-weight: 850;
        }

        .input,
        .select {
            width: 100%;
            min-height: 42px;
            border: 1px solid #d7dce5;
            border-radius: 11px;
            background: #fff;
            padding: 0 12px;
            color: #111827;
            font-size: 13.5px;
            outline: none;
        }

        .input:focus,
        .select:focus {
            border-color: var(--navy);
            box-shadow: 0 0 0 3px rgba(11,31,102,.08);
        }

        textarea.input {
            min-height: 72px;
            padding-top: 10px;
            resize: vertical;
        }

        .btn-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
            margin-top: 15px;
        }

        .main-btn,
        .ghost-btn {
            min-height: 42px;
            border-radius: 12px;
            font-size: 13.5px;
            font-weight: 900;
            cursor: pointer;
        }

        .main-btn {
            border: 0;
            background: var(--pink);
            color: #fff;
        }

        .main-btn:disabled {
            background: #d1d5db !important;
            color: #6b7280 !important;
            cursor: not-allowed !important;
        }

        .ghost-btn {
            border: 1px solid #d1d5db;
            background: #fff;
            color: #374151;
        }

        .hidden-lite {
            display: none !important;
        }

        @media(min-width:721px) {
            .profile-page {
                padding-bottom: 32px;
            }
        }

        @media(max-width:390px) {
            .profile-page {
                padding: 18px 7px 110px;
            }

            .profile-hero {
                grid-template-columns: 104px minmax(0,1fr);
                padding: 22px 17px;
                gap: 10px;
            }

            .avatar-circle {
                width: 88px;
                height: 88px;
            }

            .hero-name {
                font-size: 15.5px;
            }

            .hero-sub {
                font-size: 12.5px;
            }

            .roll-chip {
                font-size: 12px;
                padding-left: 11px;
                padding-right: 11px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="profile-page">
            <div class="profile-wrap">

                <asp:Panel ID="pnlAlert" runat="server" Visible="false" />

                <asp:Panel ID="pnlProfileView" runat="server">
                    <div class="profile-hero">
                        <div class="avatar-circle">
                            <asp:Image ID="imgProfileHero" runat="server"
                                CssClass="avatar-img"
                                AlternateText="Profile Photo" />

                            <asp:Label ID="lblInitials" runat="server"
                                CssClass="avatar-initials"
                                Text="ST" />
                        </div>

                        <div class="hero-info">
                            <div class="hero-name">
                                <asp:Label ID="lblHeroName" runat="server" Text="Student Name" />
                            </div>

                            <div class="hero-sub">
                                <asp:Label ID="lblHeroSem" runat="server" Text="BIT 2nd Semester" />
                            </div>

                            <div class="roll-chip">
                                <asp:Label ID="lblHeroRoll" runat="server" Text="LC000000000" />
                            </div>
                        </div>
                    </div>

                    <div class="info-card">
                        <h2 class="card-title">Personal Information</h2>

                        <div class="info-list">
                            <div class="info-item">
                                <div class="info-icon"><i class="far fa-envelope"></i></div>
                                <div>
                                    <div class="info-label">Email</div>
                                    <div class="info-value">
                                        <asp:Label ID="lblViewEmail" runat="server" Text="student@example.com" />
                                    </div>
                                </div>
                            </div>

                            <div class="info-item">
                                <div class="info-icon"><i class="fas fa-school"></i></div>
                                <div>
                                    <div class="info-label">College</div>
                                    <div class="info-value">
                                        <asp:Label ID="lblViewCollege" runat="server" Text="Texas College of Management and IT" />
                                    </div>
                                </div>
                            </div>

                            <div class="info-item">
                                <div class="info-icon"><i class="fas fa-graduation-cap"></i></div>
                                <div>
                                    <div class="info-label">Program</div>
                                    <div class="info-value">
                                        <asp:Label ID="lblViewProgram" runat="server" Text="BIT" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:LinkButton ID="btnEditProfile" runat="server"
                        CssClass="action-row"
                        CausesValidation="false"
                        OnClick="btnOpenEdit_Click">
                        <span class="action-icon"><i class="fas fa-user-pen"></i></span>
                        <span>Edit Profile</span>
                        <span class="action-arrow"><i class="fas fa-chevron-right"></i></span>
                    </asp:LinkButton>
                </asp:Panel>

                <asp:Panel ID="pnlEditProfile" runat="server" Visible="false">
                    <div class="panel-card">

                        <div class="panel-head">
                            <h2 class="panel-title">Edit Profile</h2>

                            <asp:LinkButton ID="btnCancelEdit" runat="server"
                                CssClass="back-link"
                                CausesValidation="false"
                                OnClick="btnBackToProfile_Click">
                                Back
                            </asp:LinkButton>
                        </div>

                        <p class="required-note">
                            Fields marked with <span class="req">*</span> are required before saving.
                        </p>

                        <div class="upload-box">
                            <div class="upload-title">Profile Photo</div>

                            <asp:FileUpload ID="fuPhoto" runat="server" CssClass="file-input" />

                            <asp:Button ID="btnUploadPhoto" runat="server"
                                Text="Upload Photo"
                                CssClass="upload-btn"
                                CausesValidation="false"
                                OnClick="btnUploadPhoto_Click" />

                            <asp:Label ID="lblCurrentPhoto" runat="server"
                                CssClass="current-photo"
                                Text="No photo uploaded yet." />

                            <asp:Label ID="lblUploadMsg" runat="server" Visible="false" />
                        </div>

                        <div class="form-grid">
                            <div class="field">
                                <label>Full Name <span class="req">*</span></label>
                                <asp:TextBox ID="txtFullName" runat="server"
                                    CssClass="input"
                                    ClientIDMode="Static"
                                    MaxLength="120" />
                            </div>

                            <div class="field">
                                <label>Email <span class="req">*</span></label>
                                <asp:TextBox ID="txtEmail" runat="server"
                                    CssClass="input"
                                    ClientIDMode="Static"
                                    TextMode="Email"
                                    MaxLength="150" />
                            </div>

                            <div class="field">
                                <label>Gender <span class="req">*</span></label>
                                <asp:DropDownList ID="ddlGender" runat="server"
                                    CssClass="select"
                                    ClientIDMode="Static">
                                    <asp:ListItem Value="">Select Gender</asp:ListItem>
                                    <asp:ListItem Value="Male">Male</asp:ListItem>
                                    <asp:ListItem Value="Female">Female</asp:ListItem>
                                    <asp:ListItem Value="Other">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="field">
                                <label>Phone Number <span class="req">*</span></label>
                                <asp:TextBox ID="txtPhone" runat="server"
                                    CssClass="input"
                                    ClientIDMode="Static"
                                    MaxLength="20" />
                            </div>

                            <div class="field">
                                <label>Address <span class="req">*</span></label>
                                <asp:TextBox ID="txtAddress" runat="server"
                                    CssClass="input"
                                    ClientIDMode="Static"
                                    TextMode="MultiLine" />
                            </div>

                            <div class="field">
                                <label>Date of Birth</label>
                                <asp:TextBox ID="txtDOB" runat="server"
                                    CssClass="input"
                                    TextMode="Date" />
                            </div>

                            <div class="field">
                                <label>City</label>
                                <asp:TextBox ID="txtCity" runat="server"
                                    CssClass="input"
                                    MaxLength="80" />
                            </div>

                            <div class="field">
                                <label>Province</label>
                                <asp:DropDownList ID="ddlProvince" runat="server" CssClass="select">
                                    <asp:ListItem Value="">Select Province</asp:ListItem>
                                    <asp:ListItem Value="Koshi">Koshi</asp:ListItem>
                                    <asp:ListItem Value="Madhesh">Madhesh</asp:ListItem>
                                    <asp:ListItem Value="Bagmati">Bagmati</asp:ListItem>
                                    <asp:ListItem Value="Gandaki">Gandaki</asp:ListItem>
                                    <asp:ListItem Value="Lumbini">Lumbini</asp:ListItem>
                                    <asp:ListItem Value="Karnali">Karnali</asp:ListItem>
                                    <asp:ListItem Value="Sudurpashchim">Sudurpashchim</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="field">
                                <label>School</label>
                                <asp:TextBox ID="txtSchool" runat="server" CssClass="input" MaxLength="150" />
                            </div>

                            <div class="field">
                                <label>College</label>
                                <asp:TextBox ID="txtCollege" runat="server" CssClass="input" MaxLength="150" />
                            </div>

                            <div class="field">
                                <label>Background</label>
                                <asp:DropDownList ID="ddlBackground" runat="server" CssClass="select">
                                    <asp:ListItem Value="">Select Background</asp:ListItem>
                                    <asp:ListItem Value="+2 Science">+2 Science</asp:ListItem>
                                    <asp:ListItem Value="+2 Management">+2 Management</asp:ListItem>
                                    <asp:ListItem Value="+2 Humanities">+2 Humanities</asp:ListItem>
                                    <asp:ListItem Value="Diploma">Diploma</asp:ListItem>
                                    <asp:ListItem Value="Other">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="field">
                                <label>Parent First Name</label>
                                <asp:TextBox ID="txtParentFirst" runat="server" CssClass="input" MaxLength="80" />
                            </div>

                            <div class="field">
                                <label>Parent Last Name</label>
                                <asp:TextBox ID="txtParentLast" runat="server" CssClass="input" MaxLength="80" />
                            </div>

                            <div class="field">
                                <label>Parent Phone</label>
                                <asp:TextBox ID="txtParentPhone" runat="server" CssClass="input" MaxLength="20" />
                            </div>

                            <div class="field">
                                <label>Parent Email</label>
                                <asp:TextBox ID="txtParentEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="150" />
                            </div>

                            <div class="field">
                                <label>Ethnicity</label>
                                <asp:DropDownList ID="ddlEthnicity" runat="server" CssClass="select">
                                    <asp:ListItem Value="">Select Ethnicity</asp:ListItem>
                                    <asp:ListItem Value="Brahmin/Chhetri">Brahmin/Chhetri</asp:ListItem>
                                    <asp:ListItem Value="Janajati">Janajati</asp:ListItem>
                                    <asp:ListItem Value="Madhesi">Madhesi</asp:ListItem>
                                    <asp:ListItem Value="Dalit">Dalit</asp:ListItem>
                                    <asp:ListItem Value="Muslim">Muslim</asp:ListItem>
                                    <asp:ListItem Value="Other">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="btn-row">
                            <asp:Button ID="btnSave" runat="server"
                                Text="Save Profile"
                                CssClass="main-btn"
                                ClientIDMode="Static"
                                OnClick="btnSave_Click" />

                            <asp:Button ID="btnReset" runat="server"
                                Text="Reset"
                                CssClass="ghost-btn"
                                CausesValidation="false"
                                OnClick="btnReset_Click" />
                        </div>
                    </div>
                </asp:Panel>

                <div class="hidden-lite">
                    <asp:Label ID="lblHeroEmail" runat="server" />
                    <asp:Label ID="lblHeroDept" runat="server" />
                    <asp:Label ID="lblHeroSection" runat="server" />
                    <asp:Label ID="lblInfoRoll" runat="server" />
                    <asp:Label ID="lblInfoDept" runat="server" />
                    <asp:Label ID="lblInfoSem" runat="server" />
                    <asp:Label ID="lblInfoSection" runat="server" />
                </div>

            </div>
        </div>
    </form>

    <script>
        (function () {
            function byId(id) {
                return document.getElementById(id);
            }

            function isEmail(v) {
                return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(v);
            }

            function validateRequired() {
                var name = byId('txtFullName');
                var email = byId('txtEmail');
                var gender = byId('ddlGender');
                var phone = byId('txtPhone');
                var address = byId('txtAddress');
                var save = byId('btnSave');

                if (!save) return;

                var ok =
                    name && name.value.trim().length >= 2 &&
                    email && isEmail(email.value.trim()) &&
                    gender && gender.value.trim() !== '' &&
                    phone && phone.value.trim().length >= 7 &&
                    address && address.value.trim().length >= 3;

                save.disabled = !ok;
            }

            ['txtFullName', 'txtEmail', 'ddlGender', 'txtPhone', 'txtAddress'].forEach(function (id) {
                var el = byId(id);
                if (!el) return;
                el.addEventListener('input', validateRequired);
                el.addEventListener('change', validateRequired);
            });

            validateRequired();
        }());
    </script>
</body>
</html>