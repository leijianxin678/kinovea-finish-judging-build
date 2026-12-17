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
using System.Windows.Forms;

namespace Kinovea.ScreenManager
{
    /// <summary>
    /// Dialog used to define the race start time (Beijing time).
    /// Built in code, no designer file.
    /// </summary>
    public class FormRaceStartTime : Form
    {
        private Metadata metadata;
        private Label lblTitle;
        private Label lblDateTime;
        private Label lblMilliseconds;
        private Label lblHint;
        private DateTimePicker dtpStartTime;
        private NumericUpDown nudMilliseconds;
        private Button btnClear;
        private Button btnOK;
        private Button btnCancel;

        public FormRaceStartTime(Metadata metadata)
        {
            this.metadata = metadata;
            InitializeUI();
            LoadCurrentValue();
        }

        private void InitializeUI()
        {
            SuspendLayout();

            this.Text = "出发时间（北京时间）";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(470, 200);

            lblTitle = new Label();
            lblTitle.Text = "输入比赛出发或发令瞬间的北京时间。\r\n净成绩 = 判读线冲线时间 - 出发时间。";
            lblTitle.Location = new Point(16, 14);
            lblTitle.Size = new Size(438, 40);

            lblDateTime = new Label();
            lblDateTime.Text = "日期时间：";
            lblDateTime.Location = new Point(16, 70);
            lblDateTime.Size = new Size(72, 20);
            lblDateTime.TextAlign = ContentAlignment.MiddleLeft;

            dtpStartTime = new DateTimePicker();
            dtpStartTime.Location = new Point(92, 67);
            dtpStartTime.Size = new Size(220, 24);
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "yyyy-MM-dd  HH:mm:ss";
            dtpStartTime.ShowUpDown = false;

            lblMilliseconds = new Label();
            lblMilliseconds.Text = "毫秒：";
            lblMilliseconds.Location = new Point(324, 70);
            lblMilliseconds.Size = new Size(44, 20);
            lblMilliseconds.TextAlign = ContentAlignment.MiddleLeft;

            nudMilliseconds = new NumericUpDown();
            nudMilliseconds.Location = new Point(370, 67);
            nudMilliseconds.Size = new Size(60, 24);
            nudMilliseconds.Minimum = 0;
            nudMilliseconds.Maximum = 999;
            nudMilliseconds.Value = 0;

            lblHint = new Label();
            lblHint.Text = "该时间只用于净成绩计算，不会写到画面标注上。";
            lblHint.Location = new Point(16, 102);
            lblHint.Size = new Size(438, 20);
            lblHint.ForeColor = SystemColors.GrayText;

            btnClear = new Button();
            btnClear.Text = "清除";
            btnClear.Location = new Point(16, 150);
            btnClear.Size = new Size(84, 30);
            btnClear.Click += btnClear_Click;

            btnOK = new Button();
            btnOK.Text = "确定";
            btnOK.Location = new Point(276, 150);
            btnOK.Size = new Size(84, 30);
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Click += btnOK_Click;

            btnCancel = new Button();
            btnCancel.Text = "取消";
            btnCancel.Location = new Point(368, 150);
            btnCancel.Size = new Size(84, 30);
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDateTime);
            this.Controls.Add(dtpStartTime);
            this.Controls.Add(lblMilliseconds);
            this.Controls.Add(nudMilliseconds);
            this.Controls.Add(lblHint);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;

            ResumeLayout(false);
        }

        private void LoadCurrentValue()
        {
            if (metadata.RaceStartTime.HasValue)
            {
                DateTime value = metadata.RaceStartTime.Value;
                dtpStartTime.Value = new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second);
                nudMilliseconds.Value = value.Millisecond;
            }
            else
            {
                DateTime now = DateTime.Now;
                dtpStartTime.Value = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
                nudMilliseconds.Value = 0;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DateTime date = dtpStartTime.Value;
            metadata.RaceStartTime = new DateTime(
                date.Year, date.Month, date.Day,
                date.Hour, date.Minute, date.Second,
                (int)nudMilliseconds.Value);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            metadata.RaceStartTime = null;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
