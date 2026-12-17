#region License
/*
This file is part of Kinovea.

Kinovea is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License version 2
as published by the Free Software Foundation.
*/
#endregion

using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Kinovea.ScreenManager
{
    /// <summary>
    /// Small dialog used during finish-line judging to assign a bib number
    /// to an existing evaluation line.
    /// </summary>
    public class FormFinishBib : Form
    {
        private Label lblTitle;
        private Label lblTime;
        private Label lblBib;
        private TextBox tbBib;
        private Button btnOK;
        private Button btnNone;
        private Button btnCancel;

        public string Bib { get; private set; }

        public FormFinishBib(DateTime crossingTime, string currentBib)
        {
            Bib = currentBib ?? "";
            InitializeUI(crossingTime);
        }

        private void InitializeUI(DateTime crossingTime)
        {
            SuspendLayout();

            this.Text = "输入参赛号";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(360, 190);

            lblTitle = new Label();
            lblTitle.Text = "判读线将只显示参赛号，时间显示在右侧判读面板。";
            lblTitle.Location = new Point(16, 14);
            lblTitle.Size = new Size(330, 36);

            lblTime = new Label();
            lblTime.Text = "当前判读时间：" + crossingTime.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
            lblTime.Location = new Point(16, 58);
            lblTime.Size = new Size(330, 20);
            lblTime.ForeColor = SystemColors.GrayText;

            lblBib = new Label();
            lblBib.Text = "参赛号：";
            lblBib.Location = new Point(16, 92);
            lblBib.Size = new Size(64, 20);
            lblBib.TextAlign = ContentAlignment.MiddleLeft;

            tbBib = new TextBox();
            tbBib.Location = new Point(84, 89);
            tbBib.Size = new Size(260, 26);
            tbBib.MaxLength = 20;
            tbBib.Text = Bib;

            btnOK = new Button();
            btnOK.Text = "确定";
            btnOK.Location = new Point(84, 140);
            btnOK.Size = new Size(84, 30);
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Click += btnOK_Click;

            btnNone = new Button();
            btnNone.Text = "无号码";
            btnNone.Location = new Point(176, 140);
            btnNone.Size = new Size(84, 30);
            btnNone.DialogResult = DialogResult.OK;
            btnNone.Click += btnNone_Click;

            btnCancel = new Button();
            btnCancel.Text = "取消";
            btnCancel.Location = new Point(268, 140);
            btnCancel.Size = new Size(76, 30);
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblTime);
            this.Controls.Add(lblBib);
            this.Controls.Add(tbBib);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnNone);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;

            ResumeLayout(false);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Bib = tbBib.Text.Trim();
        }

        private void btnNone_Click(object sender, EventArgs e)
        {
            Bib = "";
        }
    }
}
