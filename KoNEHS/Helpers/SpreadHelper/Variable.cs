using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpreadHelper
{
    public class Variable
    {
        // SHEET SKIN 관련
        /// <summary>
        /// Sheet 기본 Skins
        /// </summary>
        public static FarPoint.Win.Spread.SheetSkin SHEET_SKINS { get; set; } = FarPoint.Win.Spread.DefaultSkins.Simple2; // FarPoint.Win.Spread.DefaultSkins.Default;

        // SYSTEM COLOR
        /// <summary>
        /// Sheet Corner 배경 색상
        /// </summary>
        public static System.Drawing.Color BACKCOLOR_CORNER { get; set; }
        /// <summary>
        /// Sheet Column Header 배경 색상
        /// </summary>
        public static System.Drawing.Color BACKCOLOR_COLUMN { get; set; }
        /// <summary>
        /// Sheet Column Header 글자 색상
        /// </summary>
        public static System.Drawing.Color FORECOLOR_COLUMN { get; set; }
        /// <summary>
        /// Sheet Row Header 배경 색상
        /// </summary>
        public static System.Drawing.Color BACKCOLOR_ROW { get; set; }
        /// <summary>
        /// Sheet Row Header 글자 색상
        /// </summary>
        public static System.Drawing.Color FORECOLOR_ROW { get; set; }
        /// <summary>
        /// Sheet Row Cell 배경 색상
        /// </summary>
        public static System.Drawing.Color BACKCOLOR_CHECKROW { get; set; } = System.Drawing.Color.WhiteSmoke;
        /// <summary>
        /// Sheet Row Cell 글자 색상
        /// </summary>
        public static System.Drawing.Color FORECOLOR_CHECKROW { get; set; } = System.Drawing.Color.Black;

        /// <summary>
        /// Sheet Column Header 폰트
        /// </summary>
        public static System.Drawing.Font FONT_COLHEAD { get; set; }
        /// <summary>
        /// Sheet Row Header 폰트
        /// </summary>
        public static System.Drawing.Font FONT_ROWHEAD { get; set; }
        /// <summary>
        /// Sheet Cell 폰트
        /// </summary>
        public static System.Drawing.Font FONT_CELL { get; set; }

        // SHEET TYPE 관련
        public const string TYPE_NCT = "NumberCellType";
        public const string TYPE_PCT = "PercentCellType";
        public const string TYPE_GCT = "GeneralCellType";
        public const string TYPE_TCT = "TextCellType";
    }
}
