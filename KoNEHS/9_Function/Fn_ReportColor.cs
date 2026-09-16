using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace KoNEHS
{
    class Fn_ReportColor
    {
        public Color TableColor(string group, bool flag_main = true)
        {
            Color MainColor = Color.White;
            Color SubColor = Color.White;
            switch (group)
            {
                case "중금속류": MainColor = Color.FromArgb(20, 170, 240); SubColor = Color.FromArgb(105, 185, 240); break;
                case "환경성페놀류": MainColor = Color.ForestGreen; SubColor = Color.DarkSeaGreen; break;
                case "프탈레이트류": MainColor = Color.FromArgb(225, 170, 85); ; SubColor = Color.FromArgb(225, 185, 120); break;
                case "환경담배연기": MainColor = Color.Brown; SubColor = Color.IndianRed; break;
                case "파라벤류": MainColor = Color.DarkOrchid; SubColor = Color.MediumOrchid; break;
                case "다환방향족탄화수소류": MainColor = Color.Gray; SubColor = Color.Silver; break;
                case "농약류": MainColor = Color.Red; SubColor = Color.LightCoral; break;
                case "휘발성유기화합물류": MainColor = Color.Peru; SubColor = Color.Tan; break;
                case "과불화화합물": MainColor = Color.Gold; SubColor = Color.Khaki; break;
                case "유기염소계농약류": MainColor = Color.LimeGreen; SubColor = Color.YellowGreen; break;
                case "폴리염화바이페닐류": MainColor = Color.MediumTurquoise; SubColor = Color.Turquoise; break;
                case "브롬화난연제류": MainColor = Color.DarkCyan; SubColor = Color.CadetBlue; break;
                case "혈액학검사": MainColor = Color.Tomato; SubColor = Color.Salmon; break;
                case "일반화학검사": MainColor = Color.BlueViolet; SubColor = Color.MediumPurple; break;
                case "혈장단백검사": MainColor = Color.LightPink; SubColor = Color.Pink; break;
                case "지질검사": MainColor = Color.BurlyWood; SubColor = Color.Wheat; break;
            }

            // 색상 반환
            if (flag_main) { return MainColor; } else { return SubColor; }
        }
    }
}
