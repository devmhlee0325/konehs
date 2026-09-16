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
    public partial class FS_SetMeasure : Form
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);
        private string str_SearchItem = "항목명, 약어 검색";
        public FS_SetMeasure()
        {
            InitializeComponent();
        }

        private void FS_SetMeasure_Load(object sender, EventArgs e)
        {
            // 전체 TreeView 초기화
            Init_TreeList();

            // 컨트롤 설정
            new WinFormHelper.Control.TextBoxHelper().Hint(textBox_SearchItem, str_SearchItem);
            Btn_Add.Visible = false;
            Btn_Apply.Visible = false;

            // Form 명칭
            this.Text = label_TITLE_MAIN.Text;

            // 컨트롤 이벤트
            new WinFormHelper.Event.FormMoveHelper(this, Image_Header);
            Image_Search.Click += new EventHandler(Image_Search_Click);
            textBox_SearchItem.KeyPress += new KeyPressEventHandler(textBox_SearchItem_KeyPress);
            Btn_AddItem1.Click += new EventHandler(Btn_AddItem1_Click);
            Btn_AddItem2.Click += new EventHandler(Btn_AddItem2_Click);
            Btn_CheckAll.Click += new EventHandler(Btn_CheckAll_Click);
            Btn_CheckDel.Click += new EventHandler(Btn_CheckDel_Click);
            Btn_Close.Click += new EventHandler(Btn_Close_Click);
            Image_Exit.Click += new EventHandler(Btn_Close_Click);

            // 컨트롤(TREEVIEW) 이벤트
            new WinFormHelper.Control.TreeViewHelper(treeView_Group).CheckTree();
            new WinFormHelper.Control.TreeViewHelper(treeView_Search).CheckTree();
            new WinFormHelper.Control.TreeViewHelper(treeView_Result).CheckTree();
            treeView_Result.AfterCheck += new TreeViewEventHandler(treeView_Result_AfterCheck);
        }

        private void Init_TreeList()
        {
            Init_TreeGroupList();
            Init_TreeSearchList();
            Init_TreeResultList();
        }

        private void Init_TreeGroupList()
        {
            TreeView tree = treeView_Group;
            TreeNode node_main, node_sub1, node_sub2;
            string sql_list = "";

            // TreeView 초기화
            tree.Nodes.Clear();

            // DEPTH1: 구분
            sql_list = " SELECT MTRL_CLS_A, DESC_KOR, ATTRIBUTE1 FROM " + Variable.T_MTRL_INF + " "
                     + " WHERE MODULE = 'MTRL_CLS_A' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            DataTable dt_listA = (DataTable)conn.LoadQueryTable(sql_list);

            // DEPTH2: 분류
            sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, DESC_KOR, ATTRIBUTE1  FROM " + Variable.T_MTRL_INF + " "
                     + " WHERE MODULE = 'MTRL_CLS_B' AND DEL_FLAG = 'N' "
                     + " ORDER BY CAST(SORT_ORDER AS INTEGER) ";
            DataTable dt_listB = (DataTable)conn.LoadQueryTable(sql_list);

            // DEPTH3: 시료구분
            sql_list = " SELECT * FROM ("
                     + "  SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
                     + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA)"
                     + "  FROM " + Variable.T_MTRL_INF + " M "
                     + "  WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' "
                     + "  EXCEPT "
                     + "  SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
                     + "   (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA)"
                     + "  FROM " + Variable.T_MTRL_MSR + " MR "
                     + " ) T "
                     + " GROUP BY MTRL_CLS_A, MTRL_CLS_B, MTRL_MEDIA ";
            DataTable dt_listC = (DataTable)conn.LoadQueryTable(sql_list);

            // DEPTH4: 물질
            sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, DESC_KOR, DESC_ENG, DESC_SHT "
                     + " FROM " + Variable.T_MTRL_INF + " "
                     + " WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' "
                     + " EXCEPT "
                     + " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_ENG FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA) "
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
                    node_main = tree.Nodes.Add(drB.ItemArray[2].ToString() + "(" + dr_listC.Length + ")");
                    foreach (DataRow drC in dr_listC)
                    {
                        // DEPTH3: 시료구분 입력
                        var dr_listD = dt_listD.Select("MTRL_CLS_A = '" + drA.ItemArray[0] + "' AND MTRL_CLS_B = '" + drB.ItemArray[1] + "' AND MTRL_MEDIA = '" + drC.ItemArray[3] + "'");
                        node_sub1 = node_main.Nodes.Add(drC.ItemArray[4].ToString() + "(" + dr_listD.Length + ")");
                        foreach(DataRow drD in dr_listD)
                        {
                            // DEPTH4: 물질 입력
                            string codes = drD.ItemArray[2].ToString() + "/" + drD.ItemArray[3].ToString();
                            node_sub2 = node_sub1.Nodes.Add(codes, drD.ItemArray[4].ToString());
                            node_sub2.Tag = codes;
                        }
                    }
                }
            }
        }

        private void Init_TreeSearchList(string str_search = null)
        {
            TreeView tree = treeView_Search;
            TreeNode node_main;
            string sql_list = "";

            // TreeView 초기화
            tree.Nodes.Clear();

            // DEPTH1: 물질
            sql_list = " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, DESC_KOR, DESC_ENG, DESC_SHT, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = M.MTRL_MEDIA) "
                     + " FROM " + Variable.T_MTRL_INF + " M "
                     + " WHERE MODULE = 'MTRL_CODE' AND DEL_FLAG = 'N' "
                     + " EXCEPT "
                     + " SELECT MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_ENG FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA), "
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MODULE = 'MTRL_MEDIA' AND MTRL_MEDIA = MR.MTRL_MEDIA) "
                     + " FROM " + Variable.T_MTRL_MSR + " MR ";
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);

            var dr_list = dt_list.Select("DESC_KOR LIKE '%" + str_search + "%' OR DESC_ENG LIKE '%" + str_search + "%' OR DESC_SHT LIKE '%" + str_search + "%'");
            foreach (DataRow dr in dr_list)
            {
                // 물질 입력
                string codes = dr.ItemArray[2].ToString() + "/" + dr.ItemArray[3].ToString();
                node_main = tree.Nodes.Add(codes, dr.ItemArray[4].ToString() + "(" + dr.ItemArray[7].ToString() + ")");
                node_main.Tag = codes;
            }
        }

        private void Init_TreeResultList()
        {
            TreeView tree = treeView_Result;
            TreeNode node_main, node_sub1, node_sub2;
            string sql_list = "";

            // TreeView 초기화
            tree.Nodes.Clear();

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
                     + "  (SELECT DESC_KOR FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA AND DEL_FLAG = 'N'), "
                     + "  (SELECT DESC_ENG FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA AND DEL_FLAG = 'N'), "
                     + "  (SELECT DESC_SHT FROM " + Variable.T_MTRL_INF + " WHERE MTRL_CODE = MR.MTRL_CODE AND MTRL_MEDIA = MR.MTRL_MEDIA AND DEL_FLAG = 'N') "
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
                    node_main = tree.Nodes.Add(drB.ItemArray[2].ToString() + "(" + dr_listC.Length + ")");
                    foreach (DataRow drC in dr_listC)
                    {
                        // DEPTH3: 시료구분 입력
                        var dr_listD = dt_listD.Select("MTRL_CLS_A = '" + drA.ItemArray[0] + "' AND MTRL_CLS_B = '" + drB.ItemArray[1] + "' AND MTRL_MEDIA = '" + drC.ItemArray[3] + "'");
                        node_sub1 = node_main.Nodes.Add(drC.ItemArray[4].ToString() + "(" + dr_listD.Length + ")");
                        foreach (DataRow drD in dr_listD)
                        {
                            // DEPTH4: 물질 입력
                            string codes = drD.ItemArray[2].ToString() + "/" + drD.ItemArray[3].ToString();
                            node_sub2 = node_sub1.Nodes.Add(codes, drD.ItemArray[4].ToString());
                            node_sub2.Tag = codes;
                        }
                    }
                }
            }

            // COUNT 초기화: 체크항목 Count
            label_CountValue.Text = new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth().ToString();

            // TREEVIEW 펼치기
            tree.ExpandAll();
        }

        private string fn_StrCheckTreeViewCD(TreeView tree)
        {
            string sql_str = "";
            for (int row = 0; row < tree.Nodes.Count; row++)
            {
                try { sql_str += fn_StrCheckNodeCD(tree.Nodes[row]); } catch { }
            }
            if (sql_str.Length > 0) { sql_str = sql_str.Substring(0, sql_str.Length - 1); }

            return sql_str;
        }

        private string fn_StrCheckTreeViewMD(TreeView tree)
        {
            string sql_str = "";
            for (int row = 0; row < tree.Nodes.Count; row++)
            {
                try { sql_str += fn_StrCheckNodeMD(tree.Nodes[row]); } catch { }
            }
            if (sql_str.Length > 0) { sql_str = sql_str.Substring(0, sql_str.Length - 1); }

            return sql_str;
        }

        private string fn_StrCheckNodeCD(TreeNode node)
        {
            string sql_cd = "";
            string[] codes;

            // 하위 노드가 있으면 재귀함수 실행
            if (node.GetNodeCount(false) > 0)
            {
                foreach (TreeNode childnode in node.Nodes)
                {
                    try { sql_cd += fn_StrCheckNodeCD(childnode); } catch { }
                }
            }
            if (node.Nodes.Count == 0 && node.Checked == true)
            {
                codes = node.Tag.ToString().Split('/');
                sql_cd += "'" + codes[0] + "',";
            }

            return sql_cd;
        }

        private string fn_StrCheckNodeMD(TreeNode node)
        {
            string sql_md = "";
            string[] codes;

            // 하위 노드가 있으면 재귀함수 실행
            if (node.GetNodeCount(false) > 0)
            {
                foreach (TreeNode childnode in node.Nodes)
                {
                    try { sql_md += fn_StrCheckNodeMD(childnode); } catch { }
                }
            }
            if (node.Nodes.Count == 0 && node.Checked == true)
            {
                codes = node.Tag.ToString().Split('/');
                sql_md += "'" + codes[1] + "',";
            }

            return sql_md;
        }

        private void treeView_Result_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeView tree = (TreeView)sender;

            // 체크건수 반영: 체크항목 Count
            label_CountValue.Text = new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth().ToString();
        }

        private void Image_Search_Click(object sender, EventArgs e)
        {
            TextBox box = textBox_SearchItem;

            // 기본값 검색 취소
            if (box.Text == str_SearchItem) { Init_TreeSearchList(); }
            else { Init_TreeSearchList(box.Text); }
        }

        private void textBox_SearchItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Int32)Keys.Enter)
            {
                Image_Search_Click(sender, e);
            }
        }

        private void Btn_AddItem1_Click(object sender, EventArgs e)
        {
            TreeView tree = treeView_Group;
            string sql_save = "";

            // 항목 미선택 예외처리: 체크항목 Count
            if (new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth() == 0) { MessageBox.Show("선택된 항목이 없습니다", "알림"); return; }

            // 입력 쿼리문
            sql_save = " INSERT OR REPLACE INTO " + Variable.T_MTRL_MSR
                     + " SELECT '', MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, REMARKS, SORT_ORDER, 'N', NULL, NULL "
                     + " FROM " + Variable.T_MTRL_INF
                     + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE IN (" + fn_StrCheckTreeViewCD(tree) + ") AND MTRL_MEDIA IN (" + fn_StrCheckTreeViewMD(tree) + "); ";
            conn.SaveQuery(sql_save);

            // 전체 TreeView 초기화
            Init_TreeList();
        }

        private void Btn_AddItem2_Click(object sender, EventArgs e)
        {
            TreeView tree = treeView_Search;
            string sql_save = "";

            // 항목 미선택 예외처리: 체크항목 Count
            if (new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth() == 0) { MessageBox.Show("선택된 항목이 없습니다", "알림"); return; }

            // 입력 쿼리문
            sql_save = " INSERT OR REPLACE INTO " + Variable.T_MTRL_MSR
                     + " SELECT '', MTRL_CLS_A, MTRL_CLS_B, MTRL_CODE, MTRL_MEDIA, REMARKS, SORT_ORDER, 'N', NULL, NULL "
                     + " FROM " + Variable.T_MTRL_INF
                     + " WHERE MODULE = 'MTRL_CODE' AND MTRL_CODE IN (" + fn_StrCheckTreeViewCD(tree) + ") AND MTRL_MEDIA IN (" + fn_StrCheckTreeViewMD(tree) + "); ";
            conn.SaveQuery(sql_save);

            // 전체 TreeView 초기화
            Init_TreeList();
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

            TreeView tree = treeView_Result;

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

        private void Btn_CheckDel_Click(object sender, EventArgs e)
        {
            TreeView tree = treeView_Result;
            string sql_save = "";
            int CountLowDepth = new WinFormHelper.Control.TreeViewHelper(tree).CountLowDepth(); // 체크항목 Count

            // 항목 미선택 예외처리
            if (CountLowDepth == 0) { MessageBox.Show("선택된 항목이 없습니다", "알림"); return; }

            DialogResult dr = MessageBox.Show(CountLowDepth + "건을 삭제하시겠습니까?", "알림", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                sql_save = " DELETE FROM " + Variable.T_MTRL_MSR
                         + " WHERE MTRL_CODE IN (" + fn_StrCheckTreeViewCD(tree) + ") AND MTRL_MEDIA IN (" + fn_StrCheckTreeViewMD(tree) + ") ";
                conn.SaveQuery(sql_save);

                // 전체 TreeView 초기화
                Init_TreeList();
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
