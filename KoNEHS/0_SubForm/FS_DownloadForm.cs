using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoNEHS
{
    public partial class FS_DownloadForm : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);
        private int excelBaseColumnCount = 0;

        public FS_DownloadForm()
        {
            InitializeComponent();
        }

        private void FS_DownloadForm_Load(object sender, EventArgs e)
        {
            Init_TreeList();

            // 컨트롤 이벤트
            Btn_AddItem.Click += new EventHandler(Btn_AddItem_Click);
            Btn_Form.Click += new EventHandler(Btn_Form_Click);
            Btn_Reset.Click += new EventHandler(Btn_Reset_Click);
            Btn_Close.Click += new EventHandler(Image_Exit_Click);
            Image_Exit.Click += new EventHandler(Image_Exit_Click);
            Btn_CheckAll.Click += new EventHandler(Btn_CheckAll_Click);

            // 컨트롤(TREEVIEW) 이벤트
            new WinFormHelper.Control.TreeViewHelper(treeView_MTRL).CheckTree();
            new WinFormHelper.Control.TreeViewHelper(treeView_Excel).CheckTree();
            treeView_Excel.BeforeCheck += new TreeViewCancelEventHandler(treeView_Result_BeforeCheck);
            treeView_Excel.AfterCheck += new TreeViewEventHandler(treeView_Result_AfterCheck);            
        }

        private void Init_TreeList()
        {
            //Init_MTRLList();
            Init_ExcelList();
        }

        //private void Init_MTRLList()
        //{
        //    TreeView tree = treeView_MTRL;
        //    TreeNode node_main, node_sub1, node_sub2;
        //    string sql_list = "";

        //    // TreeView 초기화
        //    tree.Nodes.Clear();

        //    // DEPTH1: 구분
        //    sql_list = " SELECT MTRL_CLS_A, DESC_KOR, ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " "
        //             + " WHERE MODULE = 'MTRL_CLS_A' AND DEL_FLAG = 'N' "
        //             + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
        //    DataTable dt_listA = (DataTable)conn.LoadQueryTable(sql_list);

        //    // DEPTH2: 분류
        //    sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, DESC_KOR, ATTRIBUTE1  FROM " + Variable.T_MTRL_INF + " "
        //             + " WHERE MODULE = 'MTRL_CLS_B' AND DEL_FLAG = 'N' "
        //             + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
        //    DataTable dt_listB = (DataTable)conn.LoadQueryTable(sql_list);

        //    //// DEPTH3: 시료구분
        //    //sql_list = " SELECT * FROM ("
        //    //         + "  SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
        //    //         + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA)"
        //    //         + "  FROM " + Variable.T_MTRL_INF + " M "
        //    //         + "  WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' "
        //    //         + " ) T "
        //    //         + " GROUP BY MTRL_CLS_A, MTRL_CLS_B, MTRL_MEDIA ";
        //    //DataTable dt_listC = (DataTable)conn.LoadQueryTable(sql_list);

        //    //// DEPTH4: 물질
        //    //sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, DESC_KOR, DESC_ENG, DESC_SHT, ATTRIBUTE1 "
        //    //         + " FROM " + Variable.T_MTRL_INF + " "
        //    //         + " WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' ";
        //    //DataTable dt_listD = (DataTable)conn.LoadQueryTable(sql_list);

        //    // DEPTH3: 시료구분
        //    sql_list = " SELECT * FROM ("
        //             + "  SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
        //             + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA)"
        //             + "  FROM " + Variable.T_MTRL_INF + " M "
        //             + "  WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' "
        //             + "  EXCEPT "
        //             + "  SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
        //             + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA)"
        //             + "  FROM " + Variable.T_MTRL_MSR + " MR "
        //             + " ) T "
        //             + " GROUP BY MTRL_CLS_A, MTRL_CLS_B, MTRL_MEDIA ";
        //    DataTable dt_listC = (DataTable)conn.LoadQueryTable(sql_list);

        //    // DEPTH4: 물질
        //    sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, DESC_KOR, DESC_ENG, DESC_SHT, ATTRIBUTE1 "
        //             + " FROM " + Variable.T_MTRL_INF + " "
        //             + " WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' "
        //             + " EXCEPT "
        //             + " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
        //             + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
        //             + "  (SELECT DESC_ENG FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
        //             + "  (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
        //             + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA) "
        //             + " FROM " + Variable.T_MTRL_MSR + " MR ";
        //    DataTable dt_listD = (DataTable)conn.LoadQueryTable(sql_list);

        //    var dr_listA = dt_listA.Select();
        //    foreach (DataRow drA in dr_listA)
        //    {
        //        // DEPTH1: 구분 입력
        //        var dr_listB = dt_listB.Select("MTRL_CLS_A LIKE '" + drA.ItemArray[0].ToString() + "%'");
        //        foreach (DataRow drB in dr_listB)
        //        {
        //            // DEPTH2: 분류 입력
        //            var dr_listC = dt_listC.Select("MTRL_CLS_A = '" + drA.ItemArray[0] + "' AND MTRL_CLS_B = '" + drB.ItemArray[1] + "'");
        //            node_main = tree.Nodes.Add(drB.ItemArray[2].ToString() + "(" + dr_listC.Length + ")");
        //            foreach (DataRow drC in dr_listC)
        //            {
        //                // DEPTH3: 시료구분 입력
        //                var dr_listD = dt_listD.Select("MTRL_CLS_A = '" + drA.ItemArray[0] + "' AND MTRL_CLS_B = '" + drB.ItemArray[1] + "' AND MTRL_MEDIA = '" + drC.ItemArray[3] + "'");
        //                node_sub1 = node_main.Nodes.Add(drC.ItemArray[4].ToString() + "(" + dr_listD.Length + ")");
        //                foreach (DataRow drD in dr_listD)
        //                {
        //                    // DEPTH4: 물질 입력
        //                    //string codes = drD.ItemArray[2].ToString() + "/" + drD.ItemArray[3].ToString();
        //                    //node_sub2 = node_sub1.Nodes.Add(codes, drD.ItemArray[4].ToString());
        //                    //node_sub2.Tag = codes;
        //                    string attr = drD.ItemArray[7].ToString();
        //                    node_sub2 = node_sub1.Nodes.Add(attr, drD.ItemArray[4].ToString());
        //                    node_sub2.Tag = attr;
        //                }
        //            }
        //        }
        //    }
        //}

        private void Init_ExcelList()
        {
            TreeView tree = treeView_Excel;
            TreeNode node_main, node_sub2;
            string sql_list = "";

            // TreeView 초기화
            tree.Nodes.Clear();

            sql_list = " SELECT CODE, DESC_KOR FROM " + Variable.T_CD_MST 
                     + " WHERE MODULE = 'SRVY_EXCEL_NAME' AND DEL_FLAG = 'N' " 
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER)";
            DataTable dt = (DataTable)conn.LoadQueryTable(sql_list);
            excelBaseColumnCount = dt.Rows.Count;
            
            var dr_list = dt.Select();
            int row = 0;
            foreach(DataRow dr in dr_list)
            {
                node_main = tree.Nodes.Add(dr.ItemArray[1].ToString());
                node_main.Tag = dr.ItemArray[0].ToString();
                tree.Nodes[row].Checked = true;
                row++;
            }

            // DEPTH1: 구분
            sql_list = " SELECT M.MTRL_CLS_A, M.DESC_KOR||' 항목', M.ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " M "
                     + " WHERE M.MODULE = 'MTRL_CLS_A' AND M.DEL_FLAG = 'N' "
                     + " GROUP BY M.MTRL_CLS_A "
                     + " ORDER BY CAST(M.SORT_ORDER AS INTEGER) ";
            DataTable dt_listA = (DataTable)conn.LoadQueryTable(sql_list);

            // DEPTH2: 분류
            sql_list = " SELECT M.MTRL_CLS_A, M.MTRL_CLS_B, M.DESC_KOR, M.ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " M "
                     + " INNER JOIN " + Variable.T_MTRL_MSR + " MR ON M.MTRL_CLS_B = MR.MTRL_CLS_B AND MR.DEL_FLAG = 'N' "
                     + " WHERE M.MODULE = 'MTRL_CLS_B' AND M.DEL_FLAG = 'N' "
                     + " GROUP BY M.MTRL_CLS_B "
                     + " ORDER BY CAST(M.SORT_ORDER AS INTEGER) ";
            DataTable dt_listB = (DataTable)conn.LoadQueryTable(sql_list);

            // DEPTH3: 시료구분
            sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA)"
                     + " FROM " + Variable.T_MTRL_MSR + " MR "
                     + " GROUP BY MTRL_CLS_A, MTRL_CLS_B, MTRL_MEDIA ";
            DataTable dt_listC = (DataTable)conn.LoadQueryTable(sql_list);

            // DEPTH4: 물질
            sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "                     
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_ENG FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + " (SELECT DESC_KOR FROM T_MTRL_MST WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA) "
                     + " FROM " + Variable.T_MTRL_MSR + " MR ";
            DataTable dt_listD = (DataTable)conn.LoadQueryTable(sql_list);

            var dr_listA = dt_listA.Select();
            foreach (DataRow drA in dr_listA)
            {
                // DEPTH1: 구분 입력
                var dr_listB = dt_listB.Select("MTRL_CLS_A LIKE '" + drA.ItemArray[0].ToString() + "%'");
                foreach (DataRow drB in dr_listB)
                {
                    // DEPTH2: 분류 입력
                    var dr_listC = dt_listC.Select("MTRL_CLS_A = '" + drA.ItemArray[0] + "' AND MTRL_CLS_B = '" + drB.ItemArray[1] + "'");
                    //node_main = tree.Nodes.Add(drB.ItemArray[2].ToString() + "(" + dr_listC.Length + ")");
                    foreach (DataRow drC in dr_listC)
                    {
                        // DEPTH3: 시료구분 입력
                        var dr_listD = dt_listD.Select("MTRL_CLS_A = '" + drA.ItemArray[0] + "' AND MTRL_CLS_B = '" + drB.ItemArray[1] + "' AND MTRL_MEDIA = '" + drC.ItemArray[3] + "'");
                        //node_sub1 = node_main.Nodes.Add(drC.ItemArray[4].ToString() + "(" + dr_listD.Length + ")");
                        foreach (DataRow drD in dr_listD)
                        {
                            // DEPTH4: 물질 입력
                            //string codes = drD.ItemArray[2].ToString() + "/" + drD.ItemArray[3].ToString();
                            //node_sub2 = node_sub1.Nodes.Add(codes, drD.ItemArray[4].ToString());
                            string codes = drD.ItemArray[2].ToString();
                            string value = $"{drD.ItemArray[6]}({drD.ItemArray[8]}_{drD.ItemArray[4]})";
                            //node_sub2 = tree.Nodes.Add(codes, drD.ItemArray[7].ToString());
                            node_sub2 = tree.Nodes.Add(codes, value);
                            tree.Nodes[row].Checked = true;
                            node_sub2.Tag = codes;
                            row++;
                        }
                    }
                }
            }

            // COUNT 초기화: 체크항목 Count
            label_CountValue.Text = new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth().ToString();

            // TREEVIEW 펼치기
            tree.ExpandAll();
        }

        private void Btn_AddItem_Click(object sender, EventArgs e)
        {
            TreeView tree = treeView_MTRL;
            TreeNode node_add;

            // 항목 미선택 예외처리: 체크항목 Count
            if (new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth() == 0) { MessageBox.Show("선택된 항목이 없습니다", "알림"); return; }

            // 다운로드 양식 항목 추가
            for (int dep1 = 0; dep1 < tree.Nodes.Count; dep1++)
            {
                for (int dep2 = 0; dep2 < tree.Nodes[dep1].Nodes.Count; dep2++)
                {
                    // 항목 추가
                    for (int dep3 = 0; dep3 < tree.Nodes[dep1].Nodes[dep2].Nodes.Count; dep3++)
                    {
                        if (tree.Nodes[dep1].Nodes[dep2].Nodes[dep3].Checked)
                        {
                            node_add = treeView_Excel.Nodes.Add(tree.Nodes[dep1].Nodes[dep2].Nodes[dep3].Tag.ToString());
                        }
                    }

                    // 추가된 항목 삭제(DEP3)
                    bool check = true;
                    for (int dep3 = 0; dep3 < tree.Nodes[dep1].Nodes[dep2].Nodes.Count; dep3++)
                    {
                        if (!tree.Nodes[dep1].Nodes[dep2].Nodes[dep3].Checked) { check = false; }
                        else { tree.Nodes.Remove(tree.Nodes[dep1].Nodes[dep2].Nodes[dep3]); dep3--; }
                    }

                    // 추가된 항목 삭제(DEP2)
                    if (check) { tree.Nodes.Remove(tree.Nodes[dep1].Nodes[dep2]); dep2--; }
                }
            }

        }

        private void Btn_Reset_Click(object sender, EventArgs e)
        {
            // 초기화
            Init_TreeList();
        }
        public struct ExcelFormat
        {
            public string Code { get; set; }
            public string Summary { get; set; }
            public string Name { get; set; }
        }
        private void Btn_Form_Click(object sender, EventArgs e)
        {
            string sql_list = "";
            //DataSet ds_xlsx;
            TreeView tree = treeView_Excel;

            // 스프레드 생성
            FarPoint.Win.Spread.FpSpread xlsx = new FarPoint.Win.Spread.FpSpread();
            FarPoint.Win.Spread.SheetView sheetview = new FarPoint.Win.Spread.SheetView();

            List<ExcelFormat> list = new List<ExcelFormat>();
            // 엑셀 데이터 추출
            sql_list = " SELECT ";
            for (int row = 0; row < tree.Nodes.Count; row++)
            {
                if (row >= excelBaseColumnCount)
                {
                    if (tree.Nodes[row].Checked)
                    {
                        string[] str = treeView_Excel.Nodes[row].Text.Split('(');
                        string[] codes = str[1].Replace(")", "").Split('_');

                        if (str.Length > 2)
                            codes[1] = codes[1] + "(" + str[2];

                        string sql = " select * from T_MTRL_MST ";
                        var ds = (DataTable)conn.LoadQueryTable(sql);

                        //string sql = " select ('('||mm2.DESC_KOR ||') '|| mm.DESC_KOR) AS MTRL_NAME from T_MTRL_MST mm "
                        //        + " left outer join T_MTRL_MST mm2 on mm2.MODULE = 'MTRL_MEDIA' and mm.MTRL_MEDIA = mm2.MTRL_MEDIA "
                        //        + $" where mm.MODULE = 'MTRL_CODE' and mm.ATTRIBUTE1 = '{treeView_Excel.Nodes[row].Text}' ";
                        //var ds = (DataSet)conn.LoadQuery(sql);
                        var ds_media = ds.Select($"MODULE = 'MTRL_MEDIA' AND DESC_KOR = '{codes[0]}' ");
                        var ds_mtrl = ds.Select($"MODULE = 'MTRL_CODE' AND MTRL_MEDIA = '{ds_media[0].ItemArray[4]}' AND MTRL_CODE = '{treeView_Excel.Nodes[row].Tag}' ");

                        ExcelFormat format = new ExcelFormat
                        {
                            Code = $"{ds_media[0].ItemArray[4]}_{treeView_Excel.Nodes[row].Tag}",
                            Summary = $"{ds_media[0].ItemArray[4]}_{ds_mtrl[0].ItemArray[7]}",
                            Name = treeView_Excel.Nodes[row].Text
                        };

                        list.Add(format);
                    }
                }
                else
                {
                    ExcelFormat format = new ExcelFormat
                    {
                        Code = treeView_Excel.Nodes[row].Tag.ToString(),
                        Summary = treeView_Excel.Nodes[row].Text,
                        Name = treeView_Excel.Nodes[row].Text
                    };

                    list.Add(format);
                }
            }

            DataTable excelDataTable = new DataTable();

            foreach (var formatItem in list)            
                excelDataTable.Columns.Add(formatItem.Code, typeof(string));
            

            if (list.Count > 0)
            {
                DataRow summaryRow = excelDataTable.NewRow();
                foreach (var formatItem in list)
                    summaryRow[formatItem.Code] = formatItem.Summary;
                
                excelDataTable.Rows.Add(summaryRow);

                DataRow nameRow = excelDataTable.NewRow();
                foreach (var formatItem in list)
                    nameRow[formatItem.Code] = formatItem.Name;

                excelDataTable.Rows.Add(nameRow);
            }

            xlsx.Sheets.Add(sheetview);
            xlsx.DataSource = excelDataTable;

            // 엑셀 출력
            string file_name = "KoNEHS 데이터 양식";
            string str_alert = new SpreadHelper.ExportHelper().ExcelSaveDialog(xlsx, file_name);
            if (string.IsNullOrEmpty(str_alert) == false) { MessageBox.Show("저장되었습니다", "알림"); }
        }

        private void Image_Exit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }
        private void treeView_Result_BeforeCheck(object sender, TreeViewCancelEventArgs e)
        {
            TreeView tree = (TreeView)sender;

            if (e.Node.Index < excelBaseColumnCount)            
                e.Cancel = true;
        }
        
        private void treeView_Result_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeView tree = (TreeView)sender;

            // 체크건수 반영: 체크항목 Count
            label_CountValue.Text = new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth().ToString();
        }

        bool isAllChecked = false;
        private void Btn_CheckAll_Click(object sender, EventArgs e)
        {
            isAllChecked = !isAllChecked;

            if (isAllChecked)
            {
                Btn_CheckAll.Text = "전체해제";
                Btn_CheckAll.ImageOptions.Image = Properties.Resources.ChangeLabel_16x16;
            }
            else
            {
                Btn_CheckAll.Text = "전체선택";
                Btn_CheckAll.ImageOptions.Image = Properties.Resources.Task_16x16;
            }

            TreeView tree = treeView_Excel;

            // 전체항목 선택
            CheckAll(tree, isAllChecked);
        }

        public void CheckAll(TreeView treeview, bool chk)
        {
            for (int row = 0; row < treeview.Nodes.Count; row++)
            {
                treeview.Nodes[row].Checked = chk;
                CheckLowDepth(treeview.Nodes[row], chk);
            }
        }

        private void CheckLowDepth(TreeNode node, bool flag_check)
        {
            // 하위 노드가 있으면 실행
            if (node.GetNodeCount(false) > 0)
            {
                foreach (TreeNode childnode in node.Nodes)
                {
                    // 재귀함수: 하위의 모든 Node 체크
                    CheckLowDepth(childnode, flag_check);
                    childnode.Checked = flag_check;
                }
                //if (flag_check) { node.ExpandAll(); } else { node.Toggle(); }
            }
        }
    }
}
