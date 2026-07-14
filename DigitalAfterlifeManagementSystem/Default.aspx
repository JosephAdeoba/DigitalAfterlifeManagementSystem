<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DigitalAfterlifeManagementSystem._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="hero-section">
        <h1>LegacyLink</h1>
        <p class="lead">
            A secure digital afterlife management system for organising digital assets,
            trusted contacts, legacy instructions, and access requests.
        </p>

        <a href="Register.aspx" class="btn btn-primary btn-lg">Create Account</a>
        <a href="Login.aspx" class="btn btn-outline-primary btn-lg">Login</a>
    </div>

    <hr />

    <div class="row homepage-cards">
        <div class="col-md-4">
            <div class="custom-card">
                <h3>Manage Digital Assets</h3>
                <p>
                    Record important online accounts, platforms, subscriptions, cloud storage,
                    and personal digital information in one organised system.
                </p>
            </div>
        </div>

        <div class="col-md-4">
            <div class="custom-card">
                <h3>Assign Trusted Contacts</h3>
                <p>
                    Nominate trusted people and assign selected digital assets and instructions
                    to them for future access.
                </p>
            </div>
        </div>

        <div class="col-md-4">
            <div class="custom-card">
                <h3>Controlled Access</h3>
                <p>
                    Trusted contacts can request access, while administrators review and approve
                    requests before any information is released.
                </p>
            </div>
        </div>
    </div>

</asp:Content>