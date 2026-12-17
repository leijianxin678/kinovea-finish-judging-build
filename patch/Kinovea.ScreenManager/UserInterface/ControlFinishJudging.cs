#region License
/*
This file is part of Kinovea.

Kinovea is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License version 2
as published by the Free Software Foundation.
*/
#endregion

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Kinovea.ScreenManager
{
    /// <summary>
    /// Right-side panel for finish-line judging.
    /// Times are shown here only; drawings on the image only carry the bib number.
    /// </summary>
    public class ControlFinishJudging : UserControl
    {
        private Label lblCurrent;
        private Label lblCurrentValue;
        private Label lblVideoStart;
        private Label lblVideoStartValue;
        private Label lblRaceStart;
        private Label lblRaceStartValue;
        private Label lblResults;
        private DataGridView grid;

        public ControlFinishJudging()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            SuspendLayout();
            this.BackColor = SystemColors.Control;

            lblCurrent = CreateLabel("当前帧：", 8, 8, 60);
            lblCurrentValue = CreateValueLabel(68, 8, 200);
            lblVideoStart = CreateLabel("视频起始：", 8, 32, 60);
            lblVideoStartValue = CreateValueLabel(68, 32, 200);
            lblRaceStart = CreateLabel("出发时间：", 8, 56, 60);
            lblRaceStartValue = CreateValueLabel(68, 56, 200);
            lblResults = CreateLabel("判读结果：", 8, 86, 120);

            grid = new DataGridView();
            grid.Location = new Point(8, 106);
            grid.Size = new Size(280, 360);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = SystemColors.Window;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            grid.Columns.Add("Order", "序");
            grid.Columns.Add("Bib", "参赛号");
            grid.Columns.Add("Crossing", "冲线");
            grid.Columns.Add("Net", "净时");
            grid.Columns[0].Width = 30;
            grid.Columns[1].Width = 70;
            grid.Columns[2].Width = 95;
            grid.Columns[3].Width = 85;

            this.Controls.Add(lblCurrent);
            this.Controls.Add(lblCurrentValue);
            this.Controls.Add(lblVideoStart);
            this.Controls.Add(lblVideoStartValue);
            this.Controls.Add(lblRaceStart);
            this.Controls.Add(lblRaceStartValue);
            this.Controls.Add(lblResults);
            this.Controls.Add(grid);

            ResumeLayout(false);
        }

        private Label CreateLabel(string text, int x, int y, int width)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(width, 20);
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }

        private Label CreateValueLabel(int x, int y, int width)
        {
            Label label = CreateLabel("", x, y, width);
            label.Font = new Font(FontFamily.GenericMonospace, 9f);
            return label;
        }

        public void SetData(DateTime? currentTime, DateTime? videoStartTime, DateTime? raceStartTime, IEnumerable<FinishMarkRecord> marks)
        {
            lblCurrentValue.Text = FormatTime(currentTime);
            lblVideoStartValue.Text = FormatTime(videoStartTime);
            lblRaceStartValue.Text = FormatTime(raceStartTime);

            grid.Rows.Clear();
            if (marks == null)
                return;

            int order = 1;
            foreach (FinishMarkRecord mark in marks)
            {
                string bib = string.IsNullOrEmpty(mark.Bib) ? "待填" : mark.Bib;
                string crossing = mark.CrossingTime.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
                string net = raceStartTime.HasValue ? FormatNet(mark.CrossingTime - raceStartTime.Value) : "";
                grid.Rows.Add(order.ToString(), bib, crossing, net);
                order++;
            }
        }

        private static string FormatTime(DateTime? value)
        {
            if (!value.HasValue)
                return "未设置";

            return value.Value.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        private static string FormatNet(TimeSpan span)
        {
            bool negative = span.Ticks < 0;
            TimeSpan value = negative ? span.Negate() : span;
            string text = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}.{2:000}",
                (int)value.TotalMinutes, value.Seconds, value.Milliseconds);
            return negative ? "-" + text : text;
        }
    }
}
