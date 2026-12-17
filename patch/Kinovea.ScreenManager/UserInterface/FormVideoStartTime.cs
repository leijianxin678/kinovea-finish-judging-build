#region License
/*
This file is part of Kinovea.

Kinovea is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License version 2
as published by the Free Software Foundation.

Kinovea is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with Kinovea. If not, see http://www.gnu.org/licenses/.
*/
#endregion
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Kinovea.ScreenManager
{
    /// <summary>
    /// Dialog used to define the wall clock time (Beijing time) of the first frame of the video.
    /// Once set, selecting the "WallClock" timecode format displays absolute clock times
    /// on the timeline, in the keyframe labels and in exports.
    /// This dialog is built in code, there is no designer file.
    /// </summary>
    public class FormVideoStartTime : Form
    {
        #region Members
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
        #endregion

        #region Constructor
        public FormVideoStartTime(Metadata metadata)
        {
            this.metadata = metadata;
            InitializeUI();
            LoadCurrentValue();
        }
        #endregion

        #region UI
        private void InitializeUI()
        {
            SuspendLayout();

            this.Text = "视频起始时间（北京时间）";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(470, 200);

            lblTitle = new Label();
            lblTitle.Text = "输入视频第 1 帧对应的北京时间。\r\n设置后，时间轴会显示为「时:分:秒.毫秒」的绝对时间。";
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
            lblHint.Text = "提示：日期部分只用于跨零点的比赛，时间轴只显示时分秒。";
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
            if (metadata.VideoStartTime.HasValue)
            {
                DateTime value = metadata.VideoStartTime.Value;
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
        #endregion

        #region Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            DateTime date = dtpStartTime.Value;
            metadata.VideoStartTime = new DateTime(
                date.Year, date.Month, date.Day,
                date.Hour, date.Minute, date.Second,
                (int)nudMilliseconds.Value);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            metadata.VideoStartTime = null;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion
    }
}
