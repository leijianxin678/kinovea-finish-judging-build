#region License
/*
This file is part of Kinovea.

Kinovea is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License version 2
as published by the Free Software Foundation.

Kinovea is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU General Public License for more details.
*/
#endregion

using System;

namespace Kinovea.ScreenManager
{
    /// <summary>
    /// One finish-line judging mark. The line and the label are regular
    /// Kinovea drawings, this record keeps the judging-specific data together.
    /// </summary>
    public class FinishMarkRecord
    {
        public Guid LineId { get; set; }
        public Guid LabelId { get; set; }
        public string Bib { get; set; }
        public long FrameTimestamp { get; set; }
        public DateTime CrossingTime { get; set; }

        public FinishMarkRecord()
        {
            Bib = "";
        }
    }
}
