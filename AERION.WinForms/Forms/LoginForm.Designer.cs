#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (logo.Image != null) logo.Image.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        left = new Panel();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        logo = new PictureBox();
        card = new Panel();
        label6 = new Label();
        label7 = new Label();
        label8 = new Label();
        username = new TextBox();
        label9 = new Label();
        password = new TextBox();
        message = new Label();
        login = new Button();
        left.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
        card.SuspendLayout();
        SuspendLayout();
        // 
        // left
        // 
        left.BackColor = Color.FromArgb(7, 22, 41);
        left.Controls.Add(label1);
        left.Controls.Add(label2);
        left.Controls.Add(label3);
        left.Controls.Add(label4);
        left.Controls.Add(label5);
        left.Controls.Add(logo);
        left.Location = new Point(0, 0);
        left.Name = "left";
        left.Size = new Size(430, 655);
        left.TabIndex = 0;
        // 
        // label1
        // 
        label1.AutoEllipsis = true;
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Manrope", 33F, FontStyle.Bold);
        label1.ForeColor = Color.White;
        label1.Location = new Point(123, 89);
        label1.Name = "label1";
        label1.Size = new Size(250, 68);
        label1.TabIndex = 1;
        label1.Text = "AERION";
        label1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label2
        // 
        label2.AutoEllipsis = true;
        label2.BackColor = Color.Transparent;
        label2.Font = new Font("DM Sans", 13F);
        label2.ForeColor = Color.FromArgb(169, 213, 242);
        label2.Location = new Point(52, 178);
        label2.Name = "label2";
        label2.Size = new Size(355, 25);
        label2.TabIndex = 2;
        label2.Text = "DRONE ANALYTICS SYSTEM";
        label2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label3
        // 
        label3.AutoEllipsis = true;
        label3.BackColor = Color.Transparent;
        label3.Font = new Font("Manrope", 18F, FontStyle.Bold);
        label3.ForeColor = Color.White;
        label3.Location = new Point(52, 308);
        label3.Name = "label3";
        label3.Size = new Size(355, 43);
        label3.TabIndex = 3;
        label3.Text = "Data driven insights for";
        label3.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label4
        // 
        label4.AutoEllipsis = true;
        label4.BackColor = Color.Transparent;
        label4.Font = new Font("Manrope", 18F, FontStyle.Bold);
        label4.ForeColor = Color.White;
        label4.Location = new Point(52, 349);
        label4.Name = "label4";
        label4.Size = new Size(345, 43);
        label4.TabIndex = 4;
        label4.Text = "drone operations";
        label4.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label5
        // 
        label5.AutoEllipsis = true;
        label5.BackColor = Color.Transparent;
        label5.Font = new Font("DM Sans", 11F);
        label5.ForeColor = Color.FromArgb(169, 213, 242);
        label5.Location = new Point(55, 402);
        label5.Name = "label5";
        label5.Size = new Size(342, 33);
        label5.TabIndex = 5;
        label5.Text = "Perceptoner Defence Systems";
        label5.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // logo
        // 
        logo.Image = (Image)resources.GetObject("logo.Image");
        logo.Location = new Point(45, 84);
        logo.Name = "logo";
        logo.Size = new Size(73, 73);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.TabIndex = 15;
        logo.TabStop = false;
        // 
        // card
        // 
        card.BackColor = Color.White;
        card.Controls.Add(label6);
        card.Controls.Add(label7);
        card.Controls.Add(label8);
        card.Controls.Add(username);
        card.Controls.Add(label9);
        card.Controls.Add(password);
        card.Controls.Add(message);
        card.Controls.Add(login);
        card.Location = new Point(535, 100);
        card.Name = "card";
        card.Size = new Size(460, 450);
        card.TabIndex = 6;
        // 
        // label6
        // 
        label6.AutoEllipsis = true;
        label6.BackColor = Color.Transparent;
        label6.Font = new Font("Manrope", 27F, FontStyle.Bold);
        label6.ForeColor = Color.FromArgb(7, 22, 41);
        label6.Location = new Point(42, 40);
        label6.Name = "label6";
        label6.Size = new Size(370, 52);
        label6.TabIndex = 7;
        label6.Text = "Welcome Back";
        label6.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label7
        // 
        label7.AutoEllipsis = true;
        label7.BackColor = Color.Transparent;
        label7.Font = new Font("DM Sans", 10F);
        label7.ForeColor = Color.FromArgb(99, 116, 139);
        label7.Location = new Point(43, 99);
        label7.Name = "label7";
        label7.Size = new Size(370, 28);
        label7.TabIndex = 8;
        label7.Text = "Sign in to continue to AERION";
        label7.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label8
        // 
        label8.AutoEllipsis = true;
        label8.BackColor = Color.Transparent;
        label8.Font = new Font("Manrope", 10F, FontStyle.Bold);
        label8.ForeColor = Color.FromArgb(18, 59, 104);
        label8.Location = new Point(44, 157);
        label8.Name = "label8";
        label8.Size = new Size(190, 23);
        label8.TabIndex = 9;
        label8.Text = "Username";
        label8.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // username
        // 
        username.BackColor = Color.White;
        username.BorderStyle = BorderStyle.FixedSingle;
        username.Font = new Font("Manrope", 10F);
        username.ForeColor = Color.FromArgb(17, 24, 39);
        username.Location = new Point(44, 189);
        username.Name = "username";
        username.Size = new Size(372, 30);
        username.TabIndex = 10;
        // 
        // label9
        // 
        label9.AutoEllipsis = true;
        label9.BackColor = Color.Transparent;
        label9.Font = new Font("Manrope", 10F, FontStyle.Bold);
        label9.ForeColor = Color.FromArgb(18, 59, 104);
        label9.Location = new Point(44, 238);
        label9.Name = "label9";
        label9.Size = new Size(190, 24);
        label9.TabIndex = 11;
        label9.Text = "Password";
        label9.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // password
        // 
        password.BackColor = Color.White;
        password.BorderStyle = BorderStyle.FixedSingle;
        password.Font = new Font("Manrope", 10F);
        password.ForeColor = Color.FromArgb(17, 24, 39);
        password.Location = new Point(44, 269);
        password.Name = "password";
        password.PasswordChar = '●';
        password.Size = new Size(372, 30);
        password.TabIndex = 12;
        // 
        // message
        // 
        message.AutoEllipsis = true;
        message.BackColor = Color.Transparent;
        message.Font = new Font("DM Sans", 9F);
        message.ForeColor = Color.Firebrick;
        message.Location = new Point(44, 310);
        message.Name = "message";
        message.Size = new Size(375, 29);
        message.TabIndex = 13;
        message.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // login
        // 
        login.BackColor = Color.FromArgb(57, 118, 168);
        login.Cursor = Cursors.Hand;
        login.FlatAppearance.BorderSize = 0;
        login.FlatStyle = FlatStyle.Flat;
        login.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        login.ForeColor = Color.White;
        login.Location = new Point(44, 351);
        login.Name = "login";
        login.Size = new Size(372, 44);
        login.TabIndex = 14;
        login.Text = "Log In";
        login.UseVisualStyleBackColor = false;
        // 
        // LoginForm
        // 
        AcceptButton = login;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(244, 247, 251);
        ClientSize = new Size(1060, 655);
        Controls.Add(left);
        Controls.Add(card);
        MinimumSize = new Size(1000, 650);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AERION | Login";
        left.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)logo).EndInit();
        card.ResumeLayout(false);
        card.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel left;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Panel card;
    private Label label6;
    private Label label7;
    private Label label8;
    private TextBox username;
    private Label label9;
    private TextBox password;
    private Label message;
    private Button login;
    private PictureBox logo;
}
