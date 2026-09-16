using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoNEHS._3_OutReport.P2_ResultDetailFactory
{
    public static class ResultDetailFactory
    {
        static IResultDetailState state;
        public static P2_ResultDetail Create(string type, string file_no, string srvy_id)
        {
            
            switch (type)
            {
                case "View":
                    state = new LabelResultDetail();
                    break;
                case "Edit":
                    state = new TextBoxResultDetail();
                    break;
                default:
                    throw new ArgumentException("Invalid control type", nameof(type));
            }

            return new ConcreteResultDetail(file_no, srvy_id, state);
        }

        public static IResultDetailState GetState() => state;
            
    }

    public class ConcreteResultDetail : P2_ResultDetail
    {
        public ConcreteResultDetail(string file_no, string srvy_id, IResultDetailState state)
            : base(file_no, srvy_id, state) { }
    }
}
