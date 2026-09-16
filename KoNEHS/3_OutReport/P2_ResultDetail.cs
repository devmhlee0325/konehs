using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using KoNEHS._3_OutReport.P2_ResultDetailFactory;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class P2_ResultDetail : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string FILE_NO { get; set; }
        private string SRVY_ID { get; set; }

        private Control[] labelList_VAL, labelList_CN, labelList_OP;
                                 //labelList_MIN, labelList_MAX, labelList_HBM1, labelList_HBM2, labelList_UNIT,

        //private Label[] labelList_No, labelList_A, labelList_B, labelList_MD, labelList_No2, labelList_MD2, 
        //    labelList_CD, labelList_MIN, labelList_MAX, labelList_HBM1, labelList_HBM2, labelList_UNIT;
        private Label[] labelList_No, labelList_A, labelList_B, labelList_MD, labelList_No2, labelList_MD2,
    labelList_CD, labelList_MAX, labelList_UNIT;

        public byte isUpdateState { get; set; } = 0x00;

        public P2_ResultDetail(string file_no, string srvy_id, IResultDetailState state)
        {
            InitializeComponent();
            FILE_NO = file_no;
            SRVY_ID = srvy_id;
            _state = state;
            SimpleButton[] button = { Btn_Edit, Btn_Preview, Btn_PrintReport };
            SimpleButton[] buttons2 = { Btn_Save, Btn_Cancel };
            SrvyInfoControlSet();
            _state.SetSaveButtonVisibility(button, buttons2);

            if (_state.GetType() == typeof(TextBoxResultDetail))
            {
                pictureBox4.Visible = false;
                TLP_DET02.Visible = false;
            }
        }
        private Control cName, cGender, cAge, cUrCode, cZip, cAddress, cUrAt, cUrQy, cBlAt, cBlQy;
        private void SrvyInfoControlSet()
        {
            if (_state.GetType() == typeof(LabelResultDetail))
            {
                cName = new Label();
                cGender = new Label();
                cAge = new Label();
                cUrCode = new Label();
                cZip = new Label();
                //cAddress = new Label();
                richTextBox1.ReadOnly = true;
                richTextBox1.BackColor = Color.White;
                cUrAt = new Label();
                cUrQy = new Label();
                cBlAt = new Label();
                cBlQy = new Label();
            }
            else if (_state.GetType() == typeof(TextBoxResultDetail))
            {
                cName = new TextBox();
                cGender = new TextBox();
                cAge = new TextBox();
                cUrCode = CreateSubjectGroupComboBox();
                cZip = new TextBox();
                //cAddress = new TextBox();
                //((TextBox)cAddress).Multiline = true;
                richTextBox1.ReadOnly = false;
                cUrAt = new TextBox();
                cUrQy = new TextBox();
                cBlAt = new TextBox();
                cBlQy = new TextBox();
            }

            TLP_INFO02.Controls.Add(cName, 1, 0);
            TLP_INFO02.Controls.Add(cGender, 3, 0);
            TLP_INFO02.Controls.Add(cAge, 5, 0);
            AddSubjectGroupControl();
            TLP_INFO02.Controls.Add(cZip, 1, 1);
            //tableLayoutPanel5.Controls.Add(cAddress, 0, 0);
            TLP_INFO03.Controls.Add(cUrAt, 1, 0);
            TLP_INFO03.Controls.Add(cUrQy, 3, 0);
            TLP_INFO03.Controls.Add(cBlAt, 5, 0);
            TLP_INFO03.Controls.Add(cBlQy, 7, 0);



            DecorControl(cName);
            DecorControl(cGender);
            DecorControl(cAge);
            DecorControl(cUrCode);
            DecorControl(cZip);
            //DecorControl(cAddress);
            DecorControl(cUrAt);
            DecorControl(cUrQy);
            DecorControl(cBlAt);
            DecorControl(cBlQy);
        }

        private void AddSubjectGroupControl()
        {
            if (TLP_INFO02.ColumnCount < 8)
            {
                TLP_INFO02.ColumnCount = 8;
                TLP_INFO02.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
                TLP_INFO02.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

                // 주소 입력란이 새로 늘어난 컬럼까지 채우도록 ColumnSpan 확장
                TLP_INFO02.SetColumnSpan(tableLayoutPanel5, 5);
            }

            Label labelUrCode = new Label
            {
                Text = "\uB300\uC0C1\uC790 \uAD6C\uBD84",
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(10, 0, 0, 0),
                BackColor = Color.WhiteSmoke,
                Font = new Font("맑은 고딕", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            TLP_INFO02.Controls.Add(labelUrCode, 6, 0);
            TLP_INFO02.Controls.Add(cUrCode, 7, 0);
        }

        private void DecorControl(Control control)
        {
            if (control is Label label)
            {
                label.Dock = DockStyle.Fill;
                label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                label.Padding = new Padding(5);
                label.Margin = new Padding(0);
                label.Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.AutoSize = true;
            }

            if (control is TextBox textBox)
            {
                //textBox.Dock = DockStyle.Fill;
                textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                textBox.Margin = new Padding(5, 5, 8, 0);
                textBox.Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                textBox.TextAlign = HorizontalAlignment.Left;
                textBox.BorderStyle = BorderStyle.None;

            }

            if (control is System.Windows.Forms.ComboBox comboBox)
            {
                comboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                comboBox.Margin = new Padding(5, 3, 8, 0);
                comboBox.Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            }
        }

        private System.Windows.Forms.ComboBox CreateSubjectGroupComboBox()
        {
            System.Windows.Forms.ComboBox comboBox = new System.Windows.Forms.ComboBox();
            comboBox.DataSource = Models.SQL.GetUrSubjectGroups();
            comboBox.ValueMember = "CODE";
            comboBox.DisplayMember = "DESC_KOR";
            comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            return comboBox;
        }

        private IResultDetailState _state;
        protected Control CreateControl() => _state.CreateControl();
        protected void DecorateControl(Control control) => _state.DecorateControl(control);

        private void P2_ResultDetail_Load(object sender, EventArgs e)
        {
            DevExpressHelper.Loading.Open();
            Init_ListBox();
            Init_ResultDetail();

            // 이벤트 추가
            Btn_PrintReport.Click += new EventHandler(Btn_PrintReport_Click);
            Btn_Preview.Click += new EventHandler(Btn_Preview_Click);
            Btn_Edit.Click += new EventHandler(Btn_Edit_Click);
            Btn_Save.Click += new EventHandler(Btn_Save_Click);
            Btn_Cancel.Click += new EventHandler(Btn_Cancel_Click);
            DevExpressHelper.Loading.Close();
        }

        private void Init_ListBox()
        {
            labelList_No = new Label[] { };
            labelList_A = new Label[] { };
            labelList_B = new Label[] { };
            labelList_MD = new Label[] { };
            labelList_CD = new Label[] { };
            labelList_VAL = new Control[] { };
            //labelList_MIN = new Label[] { };
            labelList_MAX = new Label[] { };
            //labelList_HBM1 = new Label[] { };
            //labelList_HBM2 = new Label[] { };
            labelList_UNIT = new Label[] { };

            labelList_No2 = new Label[] { };
            labelList_MD2 = new Label[] { };
            labelList_CN = new Control[] { };
            labelList_OP = new Control[] { };
        }

        private void Init_ResultDetail()
        {
            string sql_list = "";
            DataSet ds_list;

            // 기본정보
            sql_list = Models.SQL.SRVY_INFO(SRVY_ID, FILE_NO);
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            L_FILE_NAME.Text = ds_list.Tables[0].Rows[0]["FILE_NAME"].ToString();
            L_SRVY_DATE.Text = ds_list.Tables[0].Rows[0]["SRVY_DATE"].ToString();
            L_SRVY_ID.Text = ds_list.Tables[0].Rows[0]["SRVY_ID"].ToString();

            cName.Text = ds_list.Tables[0].Rows[0]["NAME"].ToString();
            cGender.Text = ds_list.Tables[0].Rows[0]["GENDER"].ToString();
            cAge.Text = ds_list.Tables[0].Rows[0]["AGE"].ToString();
            string urCode = Models.SQL.GetUrCodeBySubject(ds_list.Tables[0].Rows[0]["UR_CODE"].ToString(), cAge.Text);
            SetSubjectGroupValue(urCode);
            cZip.Text = ds_list.Tables[0].Rows[0]["ZIP"].ToString();

            //string addr = ds_list.Tables[0].Rows[0]["ADDRESS"].ToString();

            //if (addr.Length > 62)
            //{
            //    for (int cnt = 62; cnt > 0; cnt--)
            //    {
            //        if (addr[cnt] == ' ')
            //        {
            //            addr = addr.Insert(cnt + 1, "\n");
            //            break; // 공백을 찾았으면 개행 삽입 후 루프 종료
            //        }
            //    }

            //}

            richTextBox1.Text = ds_list.Tables[0].Rows[0]["ADDRESS"].ToString();
            cBlAt.Text = ds_list.Tables[0].Rows[0]["BL_AT"].ToString();
            cBlQy.Text = ds_list.Tables[0].Rows[0]["BL_QY"].ToString();
            cUrAt.Text = ds_list.Tables[0].Rows[0]["UR_AT"].ToString();
            cUrQy.Text = ds_list.Tables[0].Rows[0]["UR_QY"].ToString();

            // 결과정보 및
            ds_list = null;
            sql_list = Models.SQL.SRVY_REPORT(SRVY_ID, FILE_NO, urCode);
            ds_list = (DataSet)conn.LoadQuery(sql_list);
            for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            {
                // TABLE ROW 추가 / 데이터 입력
                fn_AddPanelRow1(TLP_DET01, row);
                labelList_No[row].Text = $"{row + 1}";
                labelList_A[row].Text = ds_list.Tables[0].Rows[row]["MTRL_CLS_A"].ToString();
                labelList_B[row].Text = ds_list.Tables[0].Rows[row]["MTRL_CLS_B"].ToString();
                labelList_MD[row].Text = ds_list.Tables[0].Rows[row]["MTRL_MEDIA"].ToString();
                labelList_CD[row].Text = ds_list.Tables[0].Rows[row]["MTRL_NAME"].ToString();
                labelList_VAL[row].Text = ds_list.Tables[0].Rows[row]["VAL"].ToString();
                //labelList_MIN[row].Text = ds_list.Tables[0].Rows[row]["STD_MIN"].ToString();
                labelList_MAX[row].Text = ds_list.Tables[0].Rows[row]["STD_MAX"].ToString();
                //labelList_HBM1[row].Text = ds_list.Tables[0].Rows[row]["STD_HBM1"].ToString();
                //labelList_HBM2[row].Text = ds_list.Tables[0].Rows[row]["STD_HBM2"].ToString();
                labelList_UNIT[row].Text = ds_list.Tables[0].Rows[row]["UNIT"].ToString();
            }




            ////// PANEL 높이 설정
            //if (_state.GetType() == typeof(TextBoxResultDetail))
            //    pictureBox_PanelHeight.Height = TLP_DET01.Location.Y + TLP_DET01.Height + 20;
            //else if (_state.GetType() == typeof(LabelResultDetail))
            //{
            //    string sql = "SELECT * FROM " + Variable.T_MTRL_OPIN;
            //    var opinTable = (DataTable)conn.LoadQueryTable(sql);

            //    string[] opin = new string[ds_list.Tables[0].Rows.Count];
            //    for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            //    {
            //        var selectOpin = opinTable.Select($"MTRL_CODE = '{ds_list.Tables[0].Rows[row]["MTRL_CODE"]}' AND MTRL_MEDIA = '{ds_list.Tables[0].Rows[row]["MTRL_MEDIA_CD"]}'");

            //        double value = double.Parse(labelList_VAL[row].Text);
            //        double targetVal = 0;
            //        ////1. HBM1 값이 있을 때
            //        //if (labelList_HBM1[row].Text != "-" && labelList_HBM2[row].Text == "-")
            //        //{
            //        //    targetVal = double.Parse(labelList_HBM1[row].Text);

            //        //    //HBM1 미만 => OPIN_MIN_HBM1
            //        //    if (value < targetVal)
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM1");
            //        //    //HBM1 이상 => OPIN_MIN_HBM2
            //        //    else if (value >= targetVal)
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM2");
            //        //}
            //        ////2. HBM2 값이 있을 때
            //        //else if (labelList_HBM1[row].Text == "-" && labelList_HBM2[row].Text != "-")
            //        //{
            //        //    targetVal = double.Parse(labelList_HBM2[row].Text);

            //        //    //HBM2 미만 => OPIN_MIN_HBM1
            //        //    if (value < targetVal)                        
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM1");
            //        //    //HBM2 이상 => OPIN_MAX_HBM2
            //        //    else if (value >= targetVal)                        
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MAX_HBM2");

            //        //}
            //        ////3. HBM1, HBM2 값이 있을 때
            //        //else if (labelList_HBM1[row].Text != "-" && labelList_HBM2[row].Text != "-")
            //        //{
            //        //    double hbm1Val = double.Parse(labelList_HBM1[row].Text);
            //        //    double hbm2Val = double.Parse(labelList_HBM2[row].Text);

            //        //    //HBM1 미만 => OPIN_MIN_HBM1
            //        //    if (value < hbm1Val)
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM1");
            //        //    //HBM1 이상&HBM2 미만 => OPIN_MIN_HBM2
            //        //    else if (value >= hbm1Val && value < hbm2Val)
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MIN_HBM2");
            //        //    //HBM2 이상 => OPIN_MAX_HBM2
            //        //    else if (value >= hbm2Val)
            //        //        opin[row] = selectOpin[0].Field<string>("OPIN_MAX_HBM2");
            //        //}
            //        //4. 95백분위수값 있을 때
            //        if (labelList_MAX[row].Text != "-")
            //        {
            //            targetVal = double.Parse(labelList_MAX[row].Text);

            //            //미만 => OPIN_MID
            //            if (value < targetVal)
            //                opin[row] = selectOpin[0].Field<string>("OPIN_MID");
            //            //이상 => OPIN_MAX
            //            else if (value >= targetVal)
            //                opin[row] = selectOpin[0].Field<string>("OPIN_MAX");
            //        }
            //    }


            //    if (opin.All(x => string.IsNullOrEmpty(x)))
            //    {
            //        // 위치값 설정
            //        TLP_DET02.Location = new Point(TLP_DET02.Location.X, TLP_DET01.Location.Y + TLP_DET01.Height + 10);

            //        // TABLE ROW 추가 / 데이터 입력
            //        fn_AddPanelRow2(TLP_DET02, 0);
            //        labelList_No2[0].Text = $"{1}";
            //        labelList_MD2[0].Text = "-";
            //        labelList_CN[0].Text = "-";
            //        labelList_OP[0].Text = "귀하의 경우 환경유해물질이 검출되었으나 일반인의 대부분(95%)에서 나타나는 범위에 속합니다.";
            //    }
            //    else
            //    {
            //        // 위치값 설정
            //        TLP_DET02.Location = new Point(TLP_DET02.Location.X, TLP_DET01.Location.Y + TLP_DET01.Height + 10);

            //        for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            //        {
            //            // TABLE ROW 추가 / 데이터 입력
            //            fn_AddPanelRow2(TLP_DET02, row);
            //            labelList_No2[row].Text = $"{row + 1}";
            //            labelList_MD2[row].Text = ds_list.Tables[0].Rows[row]["MTRL_MEDIA"].ToString();
            //            labelList_CN[row].Text = ds_list.Tables[0].Rows[row]["MTRL_NAME"].ToString();
            //            labelList_OP[row].Text = opin[row];
            //        }
            //    }
            //    pictureBox_PanelHeight.Height = TLP_DET02.Location.Y + TLP_DET02.Height + 20;
            //}


            
        }

        private string OpinCondition(DataRow[] data)
        {
            string opin = "";



            return opin;
        }

        private void UpdateStateChange(byte curState)
        {
            if (curState == 0x00)
            {
                Btn_Save.Visible = false;
                Btn_Edit.Visible = true;
                Btn_Preview.Visible = true;
                Btn_PrintReport.Visible = true;
            }
            else if(curState == 0x01)
            {
                Btn_Save.Visible = true;
                Btn_Edit.Visible = false;
                Btn_Preview.Visible = false;
                Btn_PrintReport.Visible = false;
            }
        }

        private void fn_AddPanelRow1(TableLayoutPanel panel, int row)
        {
            // TABLE ROW 추가
            int TableRow_Height = 30;
            panel.Height += TableRow_Height;
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, TableRow_Height - 1));

            // 배열 ROWSIZE 추가
            Array.Resize(ref labelList_No, row + 1);
            Array.Resize(ref labelList_A, row + 1);
            Array.Resize(ref labelList_B, row + 1);
            Array.Resize(ref labelList_MD, row + 1);
            Array.Resize(ref labelList_CD, row + 1);
            Array.Resize(ref labelList_VAL, row + 1);
            //Array.Resize(ref labelList_MIN, row + 1);
            Array.Resize(ref labelList_MAX, row + 1);
            //Array.Resize(ref labelList_HBM1, row + 1);
            //Array.Resize(ref labelList_HBM2, row + 1);
            Array.Resize(ref labelList_UNIT, row + 1);

            labelList_No[row] = new Label
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(5),
                Margin = new Padding(0),
                Font = new Font("맑은 고딕", 9, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter
            };

            labelList_No[row].Parent = panel;

            labelList_A[row] = new Label();
            DecorateControl(labelList_A[row]);
            labelList_A[row].Parent = panel;

            labelList_B[row] = new Label();
            DecorateControl(labelList_B[row]);
            labelList_B[row].Parent = panel;

            labelList_MD[row] = new Label();
            DecorateControl(labelList_MD[row]);
            labelList_MD[row].Parent = panel;

            labelList_CD[row] = new Label();
            DecorateControl(labelList_CD[row]);
            labelList_CD[row].Parent = panel;

            fn_AddBoxPosition(panel, labelList_VAL, row);

            //labelList_MIN[row] = new Label();
            //DecorateControl(labelList_MIN[row]);
            //labelList_MIN[row].Parent = panel;

            labelList_MAX[row] = new Label();
            DecorateControl(labelList_MAX[row]);
            labelList_MAX[row].Parent = panel;

            //labelList_HBM1[row] = new Label();
            //DecorateControl(labelList_HBM1[row]);
            //labelList_HBM1[row].Parent = panel;
            //labelList_HBM2[row] = new Label();
            //DecorateControl(labelList_HBM2[row]);
            //labelList_HBM2[row].Parent = panel;

            labelList_UNIT[row] = new Label();
            DecorateControl(labelList_UNIT[row]);
            labelList_UNIT[row].Parent = panel;
        }

        private void fn_AddPanelRow2(TableLayoutPanel panel, int row)
        {
            // TABLE ROW 추가
            int TableRow_Height = 60;
            panel.Height += TableRow_Height;
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, TableRow_Height - 1));

            // 배열 ROWSIZE 추가
            Array.Resize(ref labelList_No2, row + 1);
            Array.Resize(ref labelList_MD2, row + 1);
            Array.Resize(ref labelList_CN, row + 1);
            Array.Resize(ref labelList_OP, row + 1);

            labelList_No2[row] = new Label
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(5),
                Margin = new Padding(0),
                Font = new Font("맑은 고딕", 9, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter
            };
            labelList_No2[row].Parent = panel;

            labelList_MD2[row] = new Label();
            DecorateControl(labelList_MD2[row]);
            labelList_MD2[row].Parent = panel;

            fn_AddBoxPosition(panel, labelList_CN, row);
            fn_AddBoxPosition(panel, labelList_OP, row);

        }

        //private void fn_AddBoxPosition(TableLayoutPanel panel, Label[] labelList, int row)
        //{
        //    labelList[row] = new Label(); // 배열 ROW 추가
        //    fn_AddBoxDecor(labelList[row]); // BOX DECOR 설정
        //    labelList[row].Parent = panel; // BOX PARENT 지정
        //}

        //private void fn_AddBoxDecor(Object box)
        //{
        //    if (box.GetType() == typeof(Label))
        //    {
        //        ((Label)box).Dock = DockStyle.Fill;
        //        ((Label)box).Padding = new Padding(5);
        //        ((Label)box).Margin = new Padding(0);
        //        ((Label)box).Font = new Font("맑은 고딕", 9, FontStyle.Regular);
        //        ((Label)box).TextAlign = ContentAlignment.MiddleLeft;
        //    }
        //}

        private void fn_AddBoxPosition(TableLayoutPanel panel, Control[] controlList, int row)
        {
            controlList[row] = CreateControl();
            DecorateControl(controlList[row]);
            controlList[row].Parent = panel;
        }

        private void Btn_PrintReport_Click(object sender, EventArgs e)
        {
            R1_Report report = new R1_Report(FILE_NO, SRVY_ID);
            //var reportResult = new R4_ResultReport(FILE_NO, SRVY_ID);
            report.CreateDocument();
            //reportResult.CreateDocument();
            //report.ModifyDocument(x => { x.AddPages(reportResult.Pages); });
            report.ShowPreview();
        }

        private void Btn_Preview_Click(object sender, EventArgs e)
        {
            P_OutReport P0 = (P_OutReport)this.Parent.Parent;
            P1_Preview report = new P1_Preview(FILE_NO, SRVY_ID);
            P0.GoPanel(report, 2);
        }

        private void Btn_Edit_Click(object sender, EventArgs e)
        {
            P_OutReport P0 = (P_OutReport)this.Parent.Parent;
            P2_ResultDetail result = ResultDetailFactory.Create("Edit", FILE_NO, SRVY_ID);
            P0.GoPanel(result, 1);
        }

        private void Btn_Save_Click(object sender, EventArgs e)
        {
            var msg = MessageBox.Show("저장하시겠습니까?", "알림", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (msg == DialogResult.Yes)
            {                //기본정보
                if (!SrvyInfoSave())
                    return;
                //결과
                SrvyDetSave();
                //
                P_OutReport P0 = (P_OutReport)this.Parent.Parent;
                P2_ResultDetail result = ResultDetailFactory.Create("View", FILE_NO, SRVY_ID);
                P0.GoPanel(result, 1);

            }

        }

        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("수정을 취소하시겠습니까?", "알림", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if(result == DialogResult.Yes)
            {
                P_OutReport P0 = (P_OutReport)this.Parent.Parent;
                P2_ResultDetail detail = ResultDetailFactory.Create("View", FILE_NO, SRVY_ID);
                P0.GoPanel(detail, 1);
            }
        }

        private bool SrvyInfoSave()
        {
            string name = cName.Text;
            string gender = cGender.Text;
            string age = cAge.Text;
            string urCode = GetSelectedSubjectGroupCode(age);
            if (urCode == "S00")
            {
                MessageBox.Show("대상자 구분은 영유아, 초등학생, 중고등학생, 성인 또는 S06, S03, S04, S05 중 하나로 입력해 주세요.", "알림");
                return false;
            }
            string zip = cZip.Text;
            string addr = richTextBox1.Text;
            string blat = cBlAt.Text;
            string blqy = cBlQy.Text;
            string urat = cUrAt.Text;
            string urqy = cUrQy.Text;

            string query = $" UPDATE T_SRVY_INF SET NAME = '{SqlText(name)}', AGE = '{SqlText(age)}', UR_CODE = '{SqlText(urCode)}', GENDER = '{SqlText(gender)}', ZIP = '{SqlText(zip)}', ADDRESS = '{SqlText(addr)}', BL_AT = '{SqlText(blat)}', BL_QY = '{SqlText(blqy)}', UR_AT = '{SqlText(urat)}', UR_QY = '{SqlText(urqy)}' WHERE FILE_NO = '{FILE_NO}' AND SRVY_ID = '{SRVY_ID}' ";
            conn.SaveQuery(query);
            return true;
        }

        private void SrvyDetSave()
        {
            var sql_list = " SELECT * FROM T_MTRL_MST ";
            var ds_list = (DataTable)conn.LoadQueryTable(sql_list);

            string urCode = GetSelectedSubjectGroupCode(cAge.Text);

            string infoQuery = Models.SQL.SRVY_REPORT(SRVY_ID, FILE_NO, urCode);
            var ds_info = (DataTable)conn.LoadQueryTable(infoQuery);

            //string query = " INSERT OR REPLACE INTO T_MTRL_STD (MTRL_CODE, MTRL_MEDIA, UR_CODE, UNIT, STD_HBM1, STD_HBM2, STD_MIN, STD_MAX, DEL_FLAG) VALUES ";
            string srvyDetQuery = " INSERT OR REPLACE INTO T_SRVY_DET (FILE_NO, FILE_STAGE, SRVY_ID, MTRL_CODE, VALUE, DEL_FLAG, MTRL_MEDIA ) VALUES ";
            for (int row = 0; row < labelList_A.Length; row++)
            {
                var mtrlClsA = ds_list.Select($"MODULE = 'MTRL_CLS_A' AND DESC_KOR = '{labelList_A[row].Text}'");
                var mtrlClsB = ds_list.Select($"MODULE = 'MTRL_CLS_B' AND DESC_KOR = '{labelList_B[row].Text}'");
                var mtrlMedia = ds_list.Select($"MODULE = 'MTRL_MEDIA' AND DESC_KOR = '{labelList_MD[row].Text}'");

                //string clsA = mtrlClsA[0].ItemArray[1].ToString();
                //string clsB = mtrlClsB[0].ItemArray[2].ToString();
                //string media = mtrlMedia[0].ItemArray[4].ToString();

                var mtrlCode = ds_list.Select($"MODULE = 'MTRL_CODE' AND MTRL_CLS_A = '{mtrlClsA[0].ItemArray[1]}' AND MTRL_CLS_B = '{mtrlClsB[0].ItemArray[2]}' AND MTRL_MEDIA = '{mtrlMedia[0].ItemArray[4]}' AND DESC_KOR = '{labelList_CD[row].Text}'");

                string code = mtrlCode[0].ItemArray[3].ToString();
                string media = mtrlMedia[0].ItemArray[4].ToString();

                //query += "( " 
                //    + $" '{code}', "
                //    + $" '{media}', "
                //    + $" '{ds_info.Rows[row]["UR_CODE"]}', "
                //    + $" '{labelList_UNIT[row].Text}', "
                //    + $" '{labelList_HBM1[row].Text}', "
                //    + $" '{labelList_HBM2[row].Text}', "
                //    + $" '{labelList_MIN[row].Text}', "
                //    + $" '{labelList_MAX[row].Text}', "
                //    + " 'N' "
                //    + "),";

                srvyDetQuery += "( "
                    + $" '{FILE_NO}', "
                    + $" '{ds_info.Rows[row]["FILE_STAGE"]}', "
                    + $" '{SRVY_ID}', "
                    + $" '{code}', "
                    + $" '{labelList_VAL[row].Text}', "
                    + $" 'N', " 
                    + $" '{media}' "
                    + "),";
            }

            //query = query.Substring(0, query.Length - 1);
            //conn.SaveQuery(query);

            srvyDetQuery = srvyDetQuery.Substring(0, srvyDetQuery.Length - 1);
            conn.SaveQuery(srvyDetQuery);


        }

        private string SqlText(string value)
        {
            return (value ?? "").Replace("'", "''");
        }

        private void SetSubjectGroupValue(string urCode)
        {
            if (cUrCode is System.Windows.Forms.ComboBox comboBox)
            {
                comboBox.SelectedValue = urCode;
                return;
            }

            cUrCode.Text = Models.SQL.GetUrName(urCode);
        }

        private string GetSelectedSubjectGroupCode(string age)
        {
            if (cUrCode is System.Windows.Forms.ComboBox comboBox && comboBox.SelectedValue != null)
                return comboBox.SelectedValue.ToString();

            return Models.SQL.GetUrCodeBySubject(cUrCode.Text, age);
        }
    }
}
