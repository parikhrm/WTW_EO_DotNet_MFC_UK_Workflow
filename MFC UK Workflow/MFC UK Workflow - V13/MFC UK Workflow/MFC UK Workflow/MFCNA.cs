using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MFC_UK_Workflow
{
    public partial class MFCNA : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public MFCNA()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dRDDataSet4.tbl_mfcuk_daily_dotnet' table. You can move, or remove it, as needed.
            //this.tbl_mfcuk_daily_dotnetTableAdapter.Fill(this.dRDDataSet4.tbl_mfcuk_daily_dotnet);
            // TODO: This line of code loads data into the 'dRDDataSet3.tbl_mfcuk_daily_dotnet' table. You can move, or remove it, as needed.
           
            // TODO: This line of code loads data into the 'dRDDataSet2.tbl_mfcuk_daily_dotnet' table. You can move, or remove it, as needed.
            
            //commented on 23rd May
            /*
            System.Windows.Forms.Timer timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 3000000;//5 mins
            timer1.Tick += new System.EventHandler(timer1_Tick);
            timer1.Start();
            */
            //segmentname_list();
            //businessunit_list();
            //partylocation_list();
            //system_list();
            //roletype_list();
            //processtype_list();
            //activitytype_list();
            //associatenamefirstcheck_list();
            //associatenamefirstcheckspoe_list();
            //queryremarks_list();
            //queryresolvedby_list();
            //encodecompletedby_list();
            //worktype_list();
            //requeryremarks1_list();
            //requeryremarks2_list();
            //requeryremarks3_list();
            //escalationhandledby_list();
            //categories_qc_list();
            //subcategories_qc_list();
            //qcdoneby_list();
            //requestorlocation_list();
            //querycategory_list();
            //requerycategory1_list();
            //requerycategory2_list();
            //requerycategory3_list();
            //emp_details_list();
            //requeststatus_list();
            //reportstatus_list();
            //reason_list();
            //ActivityType obj_activitytype = new ActivityType();
            //AssociateNameFirstCheck obj_associatenamefirstcheck = new AssociateNameFirstCheck();
            //BusinessUnit obj_businessunit = new BusinessUnit();
            //Categories_QC obj_categoriesqc = new Categories_QC();
            //EncodeCompletedBy obj_encodedcompletedby = new EncodeCompletedBy();
            //EscalationHandledBy obj_escalationhandledby = new EscalationHandledBy();
            //PartyLocation obj_partylocation = new PartyLocation();
            //ProcessType obj_processtype = new ProcessType();
            //QCDoneBy obj_qcdoneby = new QCDoneBy();
            //QueryRemarks obj_queryremarks = new QueryRemarks();
            //ReQueryRemarks1 obj_requeryremakrs1 = new ReQueryRemarks1();
            //RequeryRemarks2 obj_requeryremarks2 = new RequeryRemarks2();
            //ReQueryRemarks3 obj_requeryremarks3 = new ReQueryRemarks3();
            //RoleType obj_roletype = new RoleType();
            //SegmentName obj_segmentname = new SegmentName();
            //SubCategories_QC obj_subcategoriesqc = new SubCategories_QC();
            //SystemList obj_systemlist = new SystemList();
            //Worktype obj_worktype = new Worktype();
            //RequestorLocation obj_requestorlocation = new RequestorLocation();
            segmentname_list();
            partylocation_list();
            roletype_list();
            activitytype_list();
            worktype_list();
            categories_qc_list();
            subcategories_qc_list();
            requestorlocation_list();
            emp_details_list();
            requeststatus_list();
            reset_overall();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }


        private void receiveddate_ValueChanged(object sender, EventArgs e)
        {
            receiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void receiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receiveddate.CustomFormat = " ";
            }
        }



        private void receivedtime_MouseDown(object sender, MouseEventArgs e)
        {
            receivedtime.Text = DateTime.Now.ToLongTimeString();
            receivedtime.CustomFormat = "HH:mm:ss";
            
        }

        private void receivedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receivedtime.CustomFormat = " ";
            }
        }

        //Firstcheckcompletiondate
        private void firstcheckcompletiondate_ValueChanged(object sender, EventArgs e)
        {
            completiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void firstcheckcompletiondate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completiondate.CustomFormat = " ";
            }
        }

        //FirstCheckCompletionTime
        private void firstcheckcompletiontime_MouseDown(object sender, MouseEventArgs e)
        {
            completiontime.Text = DateTime.Now.ToLongTimeString();
            completiontime.CustomFormat = "HH:mm:ss";
        }

        private void firstcheckcompletiontime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completiontime.CustomFormat = " ";
            }
        }


        private void queryraiseddate_ValueChanged_1(object sender, EventArgs e)
        {
            queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
        }

        

        private void queryraiseddate_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraiseddate.CustomFormat = " ";
            }
        }
        //QueryRaisedTime
        private void queryraisedtime_MouseDown_1(object sender, MouseEventArgs e)
        {
            queryraisedtime.Text = DateTime.Now.ToLongTimeString();
            queryraisedtime.CustomFormat = "HH:mm:ss";
        }

        private void queryraisedtime_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraisedtime.CustomFormat = " ";
            }
        }


        //QueryResolvedDate

        private void queryresolveddate_ValueChanged_1(object sender, EventArgs e)
        {
            queryresolveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryresolveddate_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryresolveddate.CustomFormat = " ";
            }
        }

       //QueryResolvedTime

        private void queryresolvedtime_MouseDown_1(object sender, MouseEventArgs e)
        {
            queryresolvedtime.Text = DateTime.Now.ToLongTimeString();
            queryresolvedtime.CustomFormat = "HH:mm:ss";
        }
        private void queryresolvedtime_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryresolvedtime.CustomFormat = " ";
            }
        }
       
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                querycategory_list();
                queryraisedby_list();
                queryraiseddate.Enabled = true;
                queryraisedtime.Enabled = true;
                querycategory.Enabled = true;
                querycategory.SelectedIndex = -1;
                queriedfor.Enabled = true;
                queriedfor.SelectedIndex = -1;
                queryraisedby.SelectedIndex = -1;
                queryraisedby.Enabled = true;
                
            }
            else
            {
                queryraiseddate.Enabled = false;
                queryraisedtime.Enabled = false;
                querycategory.Enabled = false;
                querycategory.SelectedIndex = -1;
                queriedfor.Enabled = false;
                queriedfor.SelectedIndex = -1;
                queryraiseddate.CustomFormat = " ";
                queryraisedtime.CustomFormat = " ";
                queriedfor.SelectedIndex = -1;
                queryraisedby.SelectedIndex = -1;
                queryraisedby.Enabled = false;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                //emp_details_list_queryresolved_by();
                queryresolveddate.Enabled = true;
                queryresolvedtime.Enabled = true;
            }
            else
            {
                queryresolveddate.Enabled = false;
                queryresolvedtime.Enabled = false;

                queryresolveddate.CustomFormat = " ";
                queryresolvedtime.CustomFormat = " ";

            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        public void reset_overall()
        {
            datagridview_click.Enabled = false;
            datagridview_click.Visible = false;
            isdeleted.Visible = false;
            isdeleted.Value = 0;
            volumes.Value = 1;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
            requestid.Text = string.Empty;
            worktype.SelectedIndex = -1;
            requestid.Enabled = false;
            receiveddate.CustomFormat = " ";
            receivedtime.CustomFormat = " ";
            requestoremailaddress.Text = string.Empty;
            segmentname.SelectedIndex = -1;
            businessunit.SelectedIndex = -1;
            partyname.Text = string.Empty;
            partylocation.SelectedIndex = -1;
            roletype.SelectedIndex = -1;
            activitytype.SelectedIndex = -1;
            firstcheckassociatename.SelectedIndex = -1;
            completiondate.CustomFormat = " ";
            completiontime.CustomFormat = " ";
            queryraiseddate.Enabled = false;
            queryraiseddate.CustomFormat = " ";
            queryraisedtime.Enabled = false;
            queryraisedtime.CustomFormat = " ";
            queryremarks.Visible = false;
            querycategory.SelectedIndex = -1;
            querycategory.Enabled = false;
            queriedfor.SelectedIndex = -1;
            queriedfor.Enabled = false;
            requery1date.CustomFormat = " ";
            requery1time.CustomFormat = " ";
            requeryremarks1.Visible = false;
            requerycategory1.SelectedIndex = -1;
            requery1date.Enabled = false;
            requery1time.Enabled = false;
            requerycategory1.Enabled = false;
            requery2date.CustomFormat = " ";
            requery2time.CustomFormat = " ";
            requerycategory2.SelectedIndex = -1;
            requeryremarks2.Visible = false;
            requery2date.Enabled = false;
            requery2time.Enabled = false;
            requerycategory2.Enabled = false;
            requeryremarks3.Visible = false;
            queryresolveddate.Enabled = false;
            queryresolveddate.CustomFormat = " ";
            queryresolvedtime.Enabled = false;
            queryresolvedtime.CustomFormat = " ";
            comments.Text = string.Empty;
            update.Enabled = false;
            todaydate.Visible = false;
            todaydate.Text = DateTime.Now.ToLongDateString();
            datagridview1_displayoverall_currentyear();
            insert.Enabled = true;
            update.Enabled = false;
            requeststatus.SelectedIndex = -1;
            searchbypartyname.Text = string.Empty;
            searchbyrequeststatus.Text = string.Empty;
            textbox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            textBox4.Enabled = false;
            textBox5.Enabled = false;
            textBox6.Enabled = false;
            textBox7.Enabled = false;
            textBox8.Enabled = false;
            textBox9.Enabled = false;
            textBox10.Enabled = false;
            requeststatus.Enabled = false;
            categories_qc.SelectedIndex = -1;
            subcategories_qc.SelectedIndex = -1;
            qcdoneby.SelectedIndex = -1;
            qcdate.CustomFormat = " ";
            requestorlocation.SelectedIndex = -1;
            label20.Visible = false;
            label32.Visible = false;
            label33.Visible = false;
            label34.Visible = false;
            unhide_fields();
            requeried1_by.SelectedIndex = -1;
            requeried1_by.Enabled = false;
            requeried2_by.SelectedIndex = -1;
            requeried2_by.Enabled = false;
            newname_address.SelectedIndex = -1;
            dnbinvestigation_ref.Text = string.Empty;
            dnbinvestigation_ref.Enabled = false;
            dnbinvestigation_required.SelectedIndex = -1;
            dnbinvestigation_required.Enabled = false;
            reportreceiveddate.CustomFormat = " ";
            reportreceiveddate.Enabled = false;
            reportstatus.SelectedIndex = -1;
            reportstatus.Enabled = false;
            reason.SelectedIndex = -1;
            reason.Enabled = false;
            label14.Visible = false;
            label28.Visible = false;
            label47.Visible = false;
            requery2date.Visible = false;
            requery2time.Visible = false;
            requerycategory2.Visible = false;
            requeryremarks2.Visible = false;
            checkBox7.Visible = false;
            label47.Visible = false;
            requerycategory2.Visible = false;
            requeried2_by.Visible = false;
            label14.Visible = false;
            queryraisedby.SelectedIndex = -1;
            versionscreeningcounts.Value = 0;
            versionscreeningcounts.Visible = false;
            label17.Visible = false;
            queryraisedby.Enabled = false;
        }

        public void autopopulate_fields()
        {
            if (worktype.Text == "LORS Code")
            {
                partyname.Text = "LORS Code";
                receiveddate.Text = DateTime.Now.ToLongDateString();
                receiveddate.CustomFormat = "dd-MMMM-yyyy";
                receivedtime.Text = DateTime.Now.ToLongTimeString();
                receivedtime.CustomFormat = "HH:mm:ss";
                partylocation.Text = "NA";
                roletype.Text = "NA";
                activitytype.Text = "NA";
            }
            else if (worktype.Text == "ROE")
            {
                partyname.Text = "ROE";
                receiveddate.Text = DateTime.Now.ToLongDateString();
                receiveddate.CustomFormat = "dd-MMMM-yyyy";
                receivedtime.Text = DateTime.Now.ToLongTimeString();
                receivedtime.CustomFormat = "HH:mm:ss";
                requestoremailaddress.Text = "UKAppSupp-Eclipse@willistowerswatson.com";
                partylocation.Text = "NA";
                roletype.Text = "NA";
                activitytype.Text = "NA";
            }
            else if (worktype.Text == "Catastrophic Code")
            {
                partyname.Text = "Catastrophic Code";
                receiveddate.Text = DateTime.Now.ToLongDateString();
                receiveddate.CustomFormat = "dd-MMMM-yyyy";
                receivedtime.Text = DateTime.Now.ToLongTimeString();
                receivedtime.CustomFormat = "HH:mm:ss";
                requestoremailaddress.Text = "sm.sm.MarketCommunications@dxc.com";
                partylocation.Text = "NA";
                roletype.Text = "NA";
                activitytype.Text = "NA";
            }
        }

        public void see_all_fields()
        {
            queryraiseddate.Visible = true;
            queryraisedtime.Visible = true;
            querycategory.Visible = true;
            queriedfor.Visible = true;
            requery1date.Visible = true;
            requery1time.Visible = true;
            requerycategory1.Visible = true;
            queryresolveddate.Visible = true;
            queryresolvedtime.Visible = true;
            queryraisedby.Visible = true;
            checkBox3.Visible = true;
            checkBox6.Visible = true;
            checkBox4.Visible = true;
            label19.Visible = true;
            label44.Visible = true;
            label45.Visible = true;
            label46.Visible = true;
            label27.Visible = true;
            label21.Visible = true;
            label9.Visible = true;
            label2.Visible = true;
            requeried1_by.Visible = true;
        }

        public void see_fields_filter()
        {
            queryraiseddate.Visible = true;
            queryraisedtime.Visible = true;
            querycategory.Visible = true;
            queriedfor.Visible = true;
            requery1date.Visible = true;
            requery1time.Visible = true;
            requerycategory1.Visible = true;
            queryresolveddate.Visible = true;
            queryresolvedtime.Visible = true;
            queryraisedby.Visible = true;
            checkBox3.Visible = true;
            checkBox6.Visible = true;
            checkBox4.Visible = true;
            label19.Visible = true;
            label27.Visible = true;
            label21.Visible = true;
            label44.Visible = true;
            label45.Visible = true;
            label46.Visible = true;
            label9.Visible = true;
            label2.Visible = true;
            requeried1_by.Visible = true;
        }

        public void see_fields_filter1()
        {
            queryraiseddate.Visible = false;
            queryraisedtime.Visible = false;
            querycategory.Visible = false;
            queriedfor.Visible = false;
            requery1date.Visible = false;
            requery1time.Visible = false;
            requerycategory1.Visible = false;
            queryresolveddate.Visible = false;
            queryresolvedtime.Visible = false;
            queryraisedby.Visible = false;
            checkBox3.Visible = false;
            checkBox6.Visible = false;
            checkBox4.Visible = false;
            label19.Visible = false;
            label27.Visible = false;
            label21.Visible = false;
            label44.Visible = false;
            label45.Visible = false;
            label46.Visible = false;
            label9.Visible = false;
            label2.Visible = false;
            requeried1_by.Visible = false;
        }

        public void hide_fields_filter()
        {
            queryraiseddate.Visible = false;
            queryraisedtime.Visible = false;
            querycategory.Visible = false;
            queriedfor.Visible = false;
            requery1date.Visible = false;
            requery1time.Visible = false;
            requerycategory1.Visible = false;
            queryresolveddate.Visible = false;
            queryresolvedtime.Visible = false;
            queryraisedby.Visible = false;
            checkBox3.Visible = false;
            checkBox6.Visible = false;
            checkBox4.Visible = false;
            label19.Visible = false;
            label27.Visible = false;
            label44.Visible = false;
            label45.Visible = false;
            label46.Visible = false;
            label21.Visible = false;
            label9.Visible = false;
            label2.Visible = false;
            requeried1_by.Visible = false;
            
        }

        public void hide_newfields() //added on 16th April 2024
        {
            newname_address.Visible = false;
            label31.Visible = false;
            dnbinvestigation_required.Visible = false;
            label37.Visible = false;
            dnbinvestigation_ref.Visible = false;
            label38.Visible = false;
            reportreceiveddate.Visible = false;
            label48.Visible = false;
            reportstatus.Visible = false;
            label49.Visible = false;
            reason.Visible = false;
            label50.Visible = false;
        }

        public void unhide_newfields() //added on 16th April 2024
        {
            newname_address.Visible = true;
            label31.Visible = true;
            dnbinvestigation_required.Visible = true;
            label37.Visible = true;
            dnbinvestigation_ref.Visible = true;
            label38.Visible = true;
            reportreceiveddate.Visible = true;
            label48.Visible = true;
            reportstatus.Visible = true;
            label49.Visible = true;
            reason.Visible = true;
            label50.Visible = true;
        }

        

        public void unhide_fields()
        {
           
            if (worktype.Text == "LORS Code" )
            {
                see_fields_filter1();
            }
            else if (worktype.Text == "ROE" )
            {
                see_fields_filter1();
            }
            else if (worktype.Text == "Catastrophic Code")
            {
                see_fields_filter1();
            }
            else if (worktype.Text == "MFCUK")
            {
                see_fields_filter();
            }
            else if (worktype.Text == "Project")
            {
                see_fields_filter();
            }
            
            else
            {
                hide_fields_filter();
            }
        }

        private void insert_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_mfcuk_insert_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@WorkType", worktype.Text);
                cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                cmd.Parameters.AddWithValue("@RequestorEmailAddress", requestoremailaddress.Text);
                cmd.Parameters.AddWithValue("@SegmentName", segmentname.Text);
                cmd.Parameters.AddWithValue("@RequestorLocation", requestorlocation.Text);
                cmd.Parameters.AddWithValue("@BusinessUnit", businessunit.Text);
                cmd.Parameters.AddWithValue("@PartyName", partyname.Text);
                cmd.Parameters.AddWithValue("@RequestStatus", requeststatus.Text);
                cmd.Parameters.AddWithValue("@PartyLocation", partylocation.Text);
                //cmd.Parameters.AddWithValue("@Systemparam", system.Text);
                cmd.Parameters.AddWithValue("@RoleType", roletype.Text);
                cmd.Parameters.AddWithValue("@ActivityType", activitytype.Text);
                cmd.Parameters.AddWithValue("@Volumes", volumes.Value);
                cmd.Parameters.AddWithValue("@VersionScreeningCounts",versionscreeningcounts.Value);
                if (string.IsNullOrEmpty(firstcheckassociatename.Text))
                {
                    cmd.Parameters.AddWithValue("@FirstCheckAssociateName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FirstCheckAssociateName", firstcheckassociatename.Text);
                }
                if (completiondate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionDate", completiondate.Value.Date);
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionTime", completiontime.Value.ToLongTimeString());
                }
                
                if (checkBox3.Checked)
                {

                    cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@QueryCategory", querycategory.Text);
                    cmd.Parameters.AddWithValue("@QueriedFor", queriedfor.Text);
                    cmd.Parameters.AddWithValue("@QueryRaisedBy", queryraisedby.Text);

                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                    //cmd.Parameters.AddWithValue("@QueryRemarksparam", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryCategory", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueriedFor", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedBy",DBNull.Value);
                }
                if (checkBox4.Checked)
                {

                    cmd.Parameters.AddWithValue("@QueryResolvedDate", queryresolveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", queryresolvedtime.Value.ToLongTimeString());
                    
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", DBNull.Value);
                }
               
                
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                if (checkBox6.Checked)
                {
                    cmd.Parameters.AddWithValue("@ReQuery1Date", requery1date.Value.Date);
                    cmd.Parameters.AddWithValue("@ReQuery1Time", requery1time.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ReQueryCategory1", requerycategory1.Text);
                    cmd.Parameters.AddWithValue("@ReQuery1_By",requeried1_by.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReQuery1Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery1Time", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQueryCategory1", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery1_By", DBNull.Value);
                }

                if (checkBox7.Checked)
                {
                    cmd.Parameters.AddWithValue("@ReQuery2Date", requery2date.Value.Date);
                    cmd.Parameters.AddWithValue("@ReQuery2Time", requery2time.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ReQueryCategory2", requerycategory2.Text);
                    cmd.Parameters.AddWithValue("@ReQuery2_By",requeried2_by.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReQuery2Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery2Time", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQueryCategory2", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery2_By", DBNull.Value);
                }

                
                if (string.IsNullOrEmpty(categories_qc.Text))
                {
                    cmd.Parameters.AddWithValue("@Categories_QC", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Categories_QC", categories_qc.Text);
                }
                if (string.IsNullOrEmpty(subcategories_qc.Text))
                {
                    cmd.Parameters.AddWithValue("@SubCategories_QC", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SubCategories_QC", subcategories_qc.Text);
                }
                if (string.IsNullOrEmpty(qcdoneby.Text))
                {
                    cmd.Parameters.AddWithValue("@QCDoneBy", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QCDoneBy", qcdoneby.Text);
                }
                if (qcdate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QCDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QCDate", qcdate.Value.Date);
                }
                if (string.IsNullOrEmpty(newname_address.Text))
                {
                    cmd.Parameters.AddWithValue("@NewName_Address",DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@NewName_Address", newname_address.Text);
                }
                if (string.IsNullOrEmpty(dnbinvestigation_required.Text))
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Required", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Required", dnbinvestigation_required.Text);
                }
                if (string.IsNullOrEmpty(dnbinvestigation_ref.Text))
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Ref",DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Ref", dnbinvestigation_ref.Text);
                }
                if (reportreceiveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@ReportReceivedDate",DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReportReceivedDate", reportreceiveddate.Value.Date);
                }
                if (string.IsNullOrEmpty(reportstatus.Text))
                {
                    cmd.Parameters.AddWithValue("@ReportStatus",DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReportStatus", reportstatus.Text);
                }
                if (string.IsNullOrEmpty(reason.Text))
                {
                    cmd.Parameters.AddWithValue("@Reason", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Reason",reason.Text);
                }


                //If Conditions
                if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (string.IsNullOrEmpty(worktype.Text))
                {
                    MessageBox.Show("Please update Work type");
                }
                else if (string.IsNullOrEmpty(requeststatus.Text))
                {
                    MessageBox.Show("Please update Request Status");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (string.IsNullOrEmpty(requestoremailaddress.Text))
                {
                    MessageBox.Show("Please update Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(segmentname.Text))
                {
                    MessageBox.Show("Please update Segment Name");
                }
                else if (string.IsNullOrEmpty(requestorlocation.Text))
                {
                    MessageBox.Show("Please update Requestor Location");
                }
                else if (string.IsNullOrEmpty(businessunit.Text))
                {
                    MessageBox.Show("Please update Business Unit");
                }
                else if (string.IsNullOrEmpty(partyname.Text))
                {
                    MessageBox.Show("Please update Party Name");
                }
                else if (string.IsNullOrEmpty(partylocation.Text))
                {
                    MessageBox.Show("Please update Party Location");
                }
                else if (string.IsNullOrEmpty(roletype.Text))
                {
                    MessageBox.Show("Please update Role Type");
                }
                else if (string.IsNullOrEmpty(activitytype.Text))
                {
                    MessageBox.Show("Please update Activity Type");
                }
                //else if (string.IsNullOrEmpty(firstcheckassociatename.Text))
                //{
                //    MessageBox.Show("Please update Associte Name");
                //}
                //else if (completiondate.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Date");
                //}
                //else if (completiontime.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Time");
                //}
                else if (receiveddate.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Received Date cannnot be greater then Today's date");
                }
                else if (completiondate.Value.Date > todaydate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be greater then Today's Date");
                }
                else if (receiveddate.Value.Date > completiondate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please check Received Date and Completion Date");
                }
                else if (checkBox3.Checked && queryraiseddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (checkBox3.Checked && string.IsNullOrEmpty(queryraisedby.Text))
                {
                    MessageBox.Show("Please update Query Raised By");
                }
                else if (checkBox3.Checked && queryraiseddate.Value.Date < receiveddate.Value.Date)
                {
                    MessageBox.Show("Please check Received Date and Query Raised Date");
                }
                else if (checkBox3.Checked && queryraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Time");
                }
                else if (checkBox3.Checked && string.IsNullOrEmpty(querycategory.Text))
                {
                    MessageBox.Show("Please update Query Category");
                }
                else if (checkBox3.Checked && !string.IsNullOrEmpty(querycategory.Text) && string.IsNullOrEmpty(queriedfor.Text))
                {
                    MessageBox.Show("Please update QueriedFor");
                }
                else if (checkBox4.Checked && queryresolveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (checkBox4.Checked && checkBox3.Checked && queryraiseddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Please check Query Raised Date and Query Resolved Date");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && queryresolveddate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (checkBox4.Checked && queryresolvedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Time");
                }
                else if (checkBox6.Checked && string.IsNullOrEmpty(requerycategory1.Text))
                {
                    MessageBox.Show("Please update Re-Query Category1");
                }
                else if (checkBox6.Checked && requery1date.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query1 Date");
                }
                else if (checkBox6.Checked && requery1time.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query1 Time");
                }
                else if (checkBox7.Checked && string.IsNullOrEmpty(requerycategory2.Text))
                {
                    MessageBox.Show("Please update Re-Query Category2");
                }
                else if (checkBox7.Checked && requery2date.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query2 Date");
                }
                else if (checkBox7.Checked && requery2time.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query2 Time");
                }
                else if (checkBox6.Checked && !checkBox3.Checked)
                {
                    MessageBox.Show("Please upate Query Raised Date details");
                }
                else if (checkBox7.Checked && !checkBox3.Checked)
                {
                    MessageBox.Show("Please upate Query Raised Date details");
                }
                else if (checkBox7.Checked && !checkBox6.Checked)
                {
                    MessageBox.Show("Please update Re-Query1 details");
                }
                else if (requery1date.Value.Date < queryraiseddate.Value.Date && checkBox3.Checked && checkBox6.Checked)
                {
                    MessageBox.Show("Please check Query Raised Date and ReQuery1 date");
                }
                else if (requery2date.Value.Date < queryraiseddate.Value.Date && checkBox3.Checked && checkBox7.Checked)
                {
                    MessageBox.Show("Please check Query Raised Date and ReQuery2 date");
                }
                else if (requery2date.Value.Date < requery1date.Value.Date && checkBox6.Checked && checkBox7.Checked)
                {
                    MessageBox.Show("Please check Requery1 and Requery2 dates");
                }
                else if (checkBox6.Checked && requery1date.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Requery1 date cannot be greater than Today's date");
                }
                else if (checkBox7.Checked && requery2date.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Requery2 date cannot be greater than Today's date");
                }
                else if (checkBox3.Checked && queryremarks.Text == "Multiple" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox3.Checked && queryremarks.Text == "Others" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox6.Checked && requeryremarks1.Text == "Multiple" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox6.Checked && requeryremarks1.Text == "Others" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox7.Checked && requeryremarks2.Text == "Multiple" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox7.Checked && requeryremarks2.Text == "Others" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (qcdate.Value.Date > todaydate.Value.Date && qcdate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("QCDate cannot be more than Today's date");
                }
                else if (dnbinvestigation_required.Text == "Yes" && string.IsNullOrEmpty(dnbinvestigation_ref.Text))
                {
                    MessageBox.Show("Please update D&B Investigation Ref");
                }
                else if (reportreceiveddate.Text.Trim() != string.Empty && string.IsNullOrEmpty(reportstatus.Text))
                {
                    MessageBox.Show("Please update Report Status");
                }
                else if (dnbinvestigation_required.Text == "No" && string.IsNullOrEmpty(reason.Text))
                {
                    MessageBox.Show("Please update Reason field");
                }
                else if(completiondate.Text.Trim() != string.Empty && requeststatus.Text != "Completed")
                {
                    MessageBox.Show("Request Status should be completed");
                }
                else if (requeststatus.Text == "Completed" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryresolveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void firstcheckspoecompletiontime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
            datagridview1_displayoverall();
        }

        private void orgid_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }

        public void worktype_list()
        {
            
            //try
            //{
            //    if (conn.State == ConnectionState.Open)
            //    {
            //        conn.Close();
            //    }

            //    SqlDataAdapter sda = new SqlDataAdapter();
            //    DataTable dt = new DataTable();
            //    conn.ConnectionString = connectionstringtxt;
            //    cmd.Connection = conn;
            //    conn.Open();
            //    cmd.Parameters.Clear();
            //    cmd.CommandText = "select * from tbl_mfcuk_worktype_dotnet with(nolock) order by worktype asc";
            //    sda.SelectCommand = cmd;
            //    sda.Fill(dt);
            //    worktype.DataSource = dt;
            //    worktype.DisplayMember = "WorkType";
            //    conn.Close();
            //    worktype.SelectedIndex = -1;
            //}
            //catch (Exception ab)
            //{
            //    MessageBox.Show("Error Generated Details :" + ab.ToString());
            //}

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Worktype obj_worktype = new Worktype();
                DataTable dtaa = new DataTable();
                obj_worktype.worktype_list (dtaa);
                worktype.DataSource = dtaa;
                worktype.DisplayMember = "WorkType";
                conn.Close();
                worktype.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void requeststatus_list()
        {

            
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RequestStatus obj_requeststatus = new RequestStatus();
                DataTable dtaa = new DataTable();
                obj_requeststatus.requestorstatus_list(dtaa);
                searchbyrequeststatus.DataSource = dtaa;
                searchbyrequeststatus.DisplayMember = "RequestStatus";
                conn.Close();
                searchbyrequeststatus.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void reason_list()
        {

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Reason obj_reason = new Reason();
                DataTable dtaa = new DataTable();
                obj_reason.reason_list (dtaa);
                reason.DataSource = dtaa;
                reason.DisplayMember = "Reason";
                conn.Close();
                reason.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void requeststatus_mfcuk_list()
        {
            
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from dbo.tbl_mfcuk_requeststatus_dotnet with(nolock)  order by RequestStatus asc";
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                requeststatus.DataSource = dt;
                requeststatus.DisplayMember = "RequestStatus";
                conn.Close();
                requeststatus.SelectedIndex = -1;
                requeststatus.Enabled = true;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void requeststatus_nonmfcuk_list()
        {

            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from dbo.tbl_mfcuk_requeststatus_dotnet with(nolock) where requeststatus = 'Completed' order by RequestStatus asc";
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                requeststatus.DataSource = dt;
                requeststatus.DisplayMember = "RequestStatus";
                conn.Close();
                requeststatus.SelectedIndex = -1;
                requeststatus.Enabled = true;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }
        
        public void segmentname_list()
        {
            
            //try
            //{
            //    if (conn.State == ConnectionState.Open)
            //    {
            //        conn.Close();
            //    }

            //    SqlDataAdapter sda = new SqlDataAdapter();
            //    DataTable dt = new DataTable();
            //    conn.ConnectionString = connectionstringtxt;
            //    cmd.Connection = conn;
            //    conn.Open();
            //    cmd.Parameters.Clear();
            //    cmd.CommandText = "select * from tbl_mfcuk_segment_dotnet with(nolock) order by SegmentName";
            //    sda.SelectCommand = cmd;
            //    sda.Fill(dt);
            //    segmentname.DataSource = dt;
            //    segmentname.DisplayMember = "SegmentName";
            //    conn.Close();
            //    segmentname.SelectedIndex = -1;
            //}
            //catch (Exception ab)
            //{
            //    MessageBox.Show("Error Generated Details :" + ab.ToString());
            //}
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                SegmentName obj_segmentname = new SegmentName();
                DataTable dtaa = new DataTable();
                obj_segmentname.segmentname_list (dtaa);
                segmentname.DataSource = dtaa;
                segmentname.DisplayMember = "SegmentName";
                conn.Close();
                segmentname.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void reportstatus_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                ReportStatus obj_reportstatus = new ReportStatus();
                DataTable dtaa = new DataTable();
                obj_reportstatus.reportstatus_list(dtaa);
                reportstatus.DataSource = dtaa;
                reportstatus.DisplayMember = "ReportStatus";
                conn.Close();
                reportstatus.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void emp_details_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Emp_Details obj_empdetails = new Emp_Details();

                DataTable dtaa_associatename = new DataTable();
                DataTable dtaa_associatenamespoe = new DataTable();
                //DataTable dtaa_escalationhandledby = new DataTable();
                DataTable dtaa_encodeassicatename = new DataTable();
                DataTable dtaa_encodeassicatename_new = new DataTable();
                DataTable dtaa_qcdoneby = new DataTable();
                
                obj_empdetails.associatename_list(dtaa_associatename);
                obj_empdetails.associatename_spoe_list(dtaa_associatenamespoe);
                //obj_empdetails.escalationhandledby_list(dtaa_escalationhandledby);
                obj_empdetails.encode_associatename_list(dtaa_encodeassicatename);
                obj_empdetails.encode_associatename_list_new(dtaa_encodeassicatename_new,Environment.UserName.ToString());
                obj_empdetails.qcdoneby_list(dtaa_qcdoneby);
                
                firstcheckassociatename.DataSource = dtaa_associatename;
                firstcheckassociatename.DisplayMember = "EmpName";


                //escalationhandledby.DataSource = dtaa_escalationhandledby;
                //escalationhandledby.DisplayMember = "EmpName";


                if (worktype.Text == "LORS Code")
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename_new;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }
                else if (worktype.Text == "ROE")
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename_new;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }
                else if (worktype.Text == "Catastrophic Code")
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename_new;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }
                else
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }

                qcdoneby.DataSource = dtaa_qcdoneby;
                qcdoneby.DisplayMember = "EmpName";

                
                firstcheckassociatename.SelectedIndex = -1;
                qcdoneby.SelectedIndex = -1;
                 
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
            
        }

        

        public void emp_details_list_requeried1_by()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Emp_Details obj_empdetails = new Emp_Details();
                DataTable dtaa_requery1_by = new DataTable();
                obj_empdetails.requery1_by_list(dtaa_requery1_by);
                
                
                requeried1_by.DataSource = dtaa_requery1_by;
                requeried1_by.DisplayMember = "EmpName";
                requeried1_by.SelectedIndex = -1;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
            

        }

        public void emp_details_list_encode_completion_new()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Emp_Details obj_empdetails = new Emp_Details();

                DataTable dtaa_encodeassicatename = new DataTable();
                DataTable dtaa_encodeassicatename_new = new DataTable();

                obj_empdetails.encode_associatename_list(dtaa_encodeassicatename);
                obj_empdetails.encode_associatename_list_new(dtaa_encodeassicatename_new, Environment.UserName.ToString());
                
                if (worktype.Text == "LORS Code")
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename_new;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }
                else if (worktype.Text == "ROE")
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename_new;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }
                else if (worktype.Text == "Catastrophic Code")
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename_new;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }
                else
                {
                    //encodingcompletedassociatename.DataSource = dtaa_encodeassicatename;
                    //encodingcompletedassociatename.DisplayMember = "EmpName";
                }

                
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }
        

        public void requestorlocation_list()
        {

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RequestorLocation obj_requestorlocation = new RequestorLocation();
                DataTable dtaa = new DataTable();
                obj_requestorlocation.requestorlocation_list (dtaa);
                requestorlocation.DataSource = dtaa;
                requestorlocation.DisplayMember = "Requestor Location";
                conn.Close();
                requestorlocation.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void queryraisedby_list()
        {

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QueryRaisedBy obj_queryraisedby = new QueryRaisedBy();
                DataTable dtaa = new DataTable();
                obj_queryraisedby.queryraisedby_list (dtaa);
                queryraisedby.DataSource = dtaa;
                queryraisedby.DisplayMember = "ProcessedBy";
                conn.Close();
                queryraisedby.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }


        public void querycategory_list()
        {

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QueryCategory obj_querycategory = new QueryCategory();
                DataTable dtaa = new DataTable();
                obj_querycategory.querycategory_list(dtaa);
                querycategory.DataSource = dtaa;
                querycategory.DisplayMember = "QueryCategory";
                conn.Close();
                querycategory.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void requerycategory1_list()
        {

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QueryCategory obj_querycategory = new QueryCategory();
                DataTable dtaa = new DataTable();
                obj_querycategory.querycategory_list(dtaa);
                requerycategory1.DataSource = dtaa;
                requerycategory1.DisplayMember = "QueryCategory";
                conn.Close();
                requerycategory1.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void requerycategory2_list()
        {

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QueryCategory obj_querycategory = new QueryCategory();
                DataTable dtaa = new DataTable();
                obj_querycategory.querycategory_list(dtaa);
                requerycategory2.DataSource = dtaa;
                requerycategory2.DisplayMember = "QueryCategory";
                conn.Close();
                requerycategory2.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        

        public void businessunit_list()
        {
            
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                BusinessUnit obj_businessunit = new BusinessUnit();
                DataTable dtaa = new DataTable();
                obj_businessunit.businessunit_list(dtaa);
                businessunit.DataSource = dtaa;
                businessunit.DisplayMember = "BusinessUnit";
                conn.Close();
                businessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void partylocation_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                PartyLocation obj_partylocation = new PartyLocation();
                DataTable dtaa = new DataTable();
                obj_partylocation.partylocation_list (dtaa);
                partylocation.DataSource = dtaa;
                partylocation.DisplayMember = "Party Location";
                conn.Close();
                partylocation.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        

        public void roletype_list()
        {
            
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RoleType obj_roletype = new RoleType();
                DataTable dtaa = new DataTable();
                obj_roletype.roletype_list(dtaa);
                roletype.DataSource = dtaa;
                roletype.DisplayMember = "roletype";
                conn.Close();
                roletype.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        //public void processtype_list()
        //{
            
        //    if (conn.State == ConnectionState.Open)
        //    {
        //        conn.Close();
        //    }

        //    try
        //    {
        //        ProcessType obj_processtype = new ProcessType();
        //        DataTable dtaa = new DataTable();
        //        obj_processtype.processtype_list (dtaa);
        //        processtype.DataSource = dtaa;
        //        processtype.DisplayMember = "processtype";
        //        conn.Close();
        //        processtype.SelectedIndex = -1;
        //    }
        //    catch (Exception ab)
        //    {
        //        MessageBox.Show("Error Generated Details: " + ab.ToString());
        //    }
        //}

        public void activitytype_list()
        {
            
            //if (conn.State == ConnectionState.Open)
            //{
            //    conn.Close();
            //}

            //try
            //{
            //    ActivityType obj_activitytype = new ActivityType();
            //    DataTable dtaa = new DataTable();
            //    string processtype1 = processtype.Text;
            //    obj_activitytype.activitytype_list(dtaa,processtype1);
            //    activitytype.DataSource = dtaa;
            //    activitytype.DisplayMember = "activitytype";
            //    conn.Close();
            //    activitytype.SelectedIndex = -1;
            //}
            //catch (Exception ab)
            //{
            //    MessageBox.Show("Error Generated Details: " + ab.ToString());
            //}

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                ActivityType obj_activitytype = new ActivityType();
                DataTable dtaa = new DataTable();
                obj_activitytype.activitytype_V1_list (dtaa);
                activitytype.DataSource = dtaa;
                activitytype.DisplayMember = "activitytype";
                conn.Close();
                activitytype.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void associatenamefirstcheck_list()
        {
            
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                AssociateNameFirstCheck obj_associatenamefirstcheck = new AssociateNameFirstCheck();
                DataTable dtaa = new DataTable();
                obj_associatenamefirstcheck.associatenamefirstcheck_list (dtaa);
                firstcheckassociatename.DataSource = dtaa;
                firstcheckassociatename.DisplayMember = "Processedby";
                conn.Close();
                firstcheckassociatename.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        
        public void categories_qc_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                Categories_QC obj_categoriesqc = new Categories_QC();
                DataTable dtaa = new DataTable();
                obj_categoriesqc.categories_qc_list(dtaa);
                categories_qc.DataSource = dtaa;
                categories_qc.DisplayMember = "Categories";
                conn.Close();
                categories_qc.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void subcategories_qc_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                SubCategories_QC obj_subcategoriesqc = new SubCategories_QC();
                DataTable dtaa = new DataTable();
                obj_subcategoriesqc.subcategories_qc_list(dtaa);
                subcategories_qc.DataSource = dtaa;
                subcategories_qc.DisplayMember = "SubCategories";
                conn.Close();
                subcategories_qc.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void qcdoneby_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QCDoneBy obj_qcdoneby = new QCDoneBy();
                DataTable dtaa = new DataTable();
                obj_qcdoneby.qcdoneby_list (dtaa);
                qcdoneby.DataSource = dtaa;
                qcdoneby.DisplayMember = "QCDoneBy";
                conn.Close();
                qcdoneby.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }


        public void datagridview1_displayoverall()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                if (string.IsNullOrEmpty(searchbypartyname.Text) && string.IsNullOrEmpty(searchbyrequeststatus.Text) && string.IsNullOrEmpty(searchbyrequestid.Text))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select top 10 a.RequestID,a.WorkType,a.ReceivedDate,a.ReceivedTime,a.RequestorEmailAddress,a.SegmentName,a.RequestorLocation,a.BusinessUnit,a.PartyName,a.RequestStatus,a.PartyLocation,a.RoleType,a.ActivityType,a.Volumes,a.EncodingCompletedAssociateName as FirstCheckAssociateName,a.EncodingCompletionDate as FirstCheckCompletionDate,a.EncodingCompletionTime as FirstCheckCompletionTime,a.QueryRaisedDate,a.QueryRaisedTime,a.QueryCategory,a.QueriedFor,a.QueryResolvedDate,a.QueryResolvedTime,a.ReQuery1Date,a.ReQuery1Time,a.ReQueryCategory1,a.ReQuery1_By,a.ReQuery2Date,a.ReQuery2Time,a.ReQueryCategory2,a.ReQuery2_By,a.Comments,a.Categories_QC,a.SubCategories_QC,a.QCDoneBy,a.QCDate,a.NewName_Address,a.DNBInvestigation_Required,a.DNBInvestigation_Ref,a.ReportReceivedDate,a.ReportStatus,a.Reason,isnull(b.TATMissCases,'False') as TATMissCases,a.QueryRaisedBy,a.VersionScreeningCounts from dbo.vw_mfcuk_datagridview_display_dotnet a left join dbo.vw_mfcuk_tat_dotnet b on a.RequestID = b.RequestID where convert(date,a.receiveddate) >= '2023-06-01' and a.IsArchive = 0 and a.IsForcedClosed = 0";
                }
                else 
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_mfcukworkflow_datagridview_search_dotnet";
                    if (string.IsNullOrEmpty(searchbyrequestid.Text))
                    {
                        cmd.Parameters.AddWithValue("@requestid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requestid", searchbyrequestid.Text);
                    }
                    if (string.IsNullOrEmpty(searchbypartyname.Text))
                    {
                        cmd.Parameters.AddWithValue("@partyname", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@partyname", searchbypartyname.Text);
                    }
                    if (string.IsNullOrEmpty(searchbyrequeststatus.Text))
                    {
                        cmd.Parameters.AddWithValue("@requeststatus", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requeststatus", searchbyrequeststatus.Text);
                    }

                }
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void datagridview1_displayoverall_currentyear()
        {
            
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                if (string.IsNullOrEmpty(searchbypartyname.Text) && string.IsNullOrEmpty(searchbyrequeststatus.Text) && string.IsNullOrEmpty(searchbyrequestid.Text))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select top 10 a.RequestID,a.WorkType,a.ReceivedDate,a.ReceivedTime,a.RequestorEmailAddress,a.SegmentName,a.RequestorLocation,a.BusinessUnit,a.PartyName,a.RequestStatus,a.PartyLocation,a.RoleType,a.ActivityType,a.Volumes,a.EncodingCompletedAssociateName as FirstCheckAssociateName,a.EncodingCompletionDate as FirstCheckCompletionDate,a.EncodingCompletionTime as FirstCheckCompletionTime,a.QueryRaisedDate,a.QueryRaisedTime,a.QueryCategory,a.QueriedFor,a.QueryResolvedDate,a.QueryResolvedTime,a.ReQuery1Date,a.ReQuery1Time,a.ReQueryCategory1,a.ReQuery1_By,a.ReQuery2Date,a.ReQuery2Time,a.ReQueryCategory2,a.ReQuery2_By,a.Comments,a.Categories_QC,a.SubCategories_QC,a.QCDoneBy,a.QCDate,a.NewName_Address,a.DNBInvestigation_Required,a.DNBInvestigation_Ref,a.ReportReceivedDate,a.ReportStatus,a.Reason,isnull(b.TATMissCases,'False') as TATMissCases,a.QueryRaisedBy,a.VersionScreeningCounts from dbo.vw_mfcuk_datagridview_display_dotnet a left join dbo.vw_mfcuk_tat_dotnet b on a.RequestID = b.RequestID where /*year(a.ReceivedDate) = year(getdate())*/ convert(date,a.receiveddate) >= dateadd(mm,-3,getdate()) /*and convert(date,a.receiveddate) >= '2023-06-01'*/ and a.IsArchive = 0 and a.IsForcedClosed = 0";
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_mfcukworkflow_datagridview_search_dotnet_currentyear";
                    if (string.IsNullOrEmpty(searchbyrequestid.Text))
                    {
                        cmd.Parameters.AddWithValue("@requestid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requestid", searchbyrequestid.Text);
                    }
                    if (string.IsNullOrEmpty(searchbypartyname.Text))
                    {
                        cmd.Parameters.AddWithValue("@partyname", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@partyname", searchbypartyname.Text);
                    }
                    if (string.IsNullOrEmpty(searchbyrequeststatus.Text))
                    {
                        cmd.Parameters.AddWithValue("@requeststatus", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requeststatus", searchbyrequeststatus.Text);
                    }

                }
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
             
            
        }

        

        private void searchbypartyname_TextChanged(object sender, EventArgs e)
        {
            datagridview1_displayoverall();
            
        }

       
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            foreach (DataGridViewRow myrow in dataGridView1.Rows)
            {
                
                if (myrow.Cells["txtRequestStatus"].Value.ToString() == "Completed" && myrow.Cells["txtTATMissCases"].Value.ToString() == "False" )
                {
                    myrow.DefaultCellStyle.BackColor = Color.LimeGreen;
                    //myrow.DefaultCellStyle.ForeColor = Color.White;
                }
                if (myrow.Cells["txtRequestStatus"].Value.ToString() == "Completed" && myrow.Cells["txtTATMissCases"].Value.ToString() == "True")
                {
                    myrow.DefaultCellStyle.BackColor = Color.OrangeRed;
                    //myrow.DefaultCellStyle.ForeColor = Color.White;
                }
                if (myrow.Cells["txtRequestStatus"].Value.ToString() == "Pending Encoding")
                {
                    myrow.DefaultCellStyle.BackColor = Color.Orange;
                    myrow.DefaultCellStyle.ForeColor = Color.White;
                }
                if (myrow.Cells["txtRequestStatus"].Value.ToString() == "Pending Internal Checks")
                {
                    myrow.DefaultCellStyle.BackColor = Color.DodgerBlue;
                }
                if (myrow.Cells["txtRequestStatus"].Value.ToString() == "Pending Query")
                {
                    myrow.DefaultCellStyle.BackColor = Color.Yellow;
                }
                if (myrow.Cells["txtRequestStatus"].Value.ToString() == "Pending SPOE")
                {
                    myrow.DefaultCellStyle.BackColor = Color.Purple;
                    myrow.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        private void requery1date_ValueChanged(object sender, EventArgs e)
        {
            requery1date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requery1date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requery1date.CustomFormat = " ";
            }
        }

        private void requery1time_MouseDown(object sender, MouseEventArgs e)
        {
            requery1time.CustomFormat = "HH:mm:ss";
        }

        private void requery1time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requery1time.CustomFormat = " ";
            }
        }

        private void requery2date_ValueChanged(object sender, EventArgs e)
        {
            requery2date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requery2date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requery2time.CustomFormat = " ";
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                requerycategory1_list();
                emp_details_list_requeried1_by();
                //requeryremarks1.Enabled = true;
                //requeryremarks1.SelectedIndex = -1;
                requerycategory1.Enabled = true;
                requerycategory1.SelectedIndex = -1;
                requery1date.Enabled = true;
                requery1time.Enabled = true;
                requeried1_by.Enabled = true;
                requeried1_by.SelectedIndex = -1;
                
            }
            else
            {
                //requeryremarks1.Enabled = false;
                //requeryremarks1.SelectedIndex = -1;
                requerycategory1.Enabled = false;
                requerycategory1.SelectedIndex = -1;
                requery1date.Enabled = false;
                requery1date.CustomFormat = " ";
                requery1time.Enabled = false;
                requery1time.CustomFormat = " ";
                requeried1_by.Enabled = false;
                requeried1_by.SelectedIndex = -1;
            }
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox7.Checked)
            {
                //requeryremarks2.Enabled = true;
                //requeryremarks2.SelectedIndex = -1;
                requerycategory2.Enabled = true;
                requerycategory2.SelectedIndex = -1;
                requery2date.Enabled = true;
                requery2time.Enabled = true;
                requeried2_by.Enabled = true;
                requeried2_by.SelectedIndex = -1;
            }
            else
            {
                //requeryremarks2.Enabled = false;
                //requeryremarks2.SelectedIndex = -1;
                requerycategory2.Enabled = false;
                requerycategory2.SelectedIndex = -1;
                requery2date.Enabled = false;
                requery2date.CustomFormat = " ";
                requery2time.Enabled = false;
                requery2time.CustomFormat = " ";
                requeried2_by.Enabled = false;
                requeried2_by.SelectedIndex = -1;
            }
        }

        

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void requery2time_MouseDown(object sender, MouseEventArgs e)
        {
            requery2time.CustomFormat = "HH:mm:ss";
        }

        private void requery2time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requery2time.CustomFormat = " ";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                datagridview_click.Enabled = true;
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    requestid.Text = row.Cells["txtRequestID"].Value.ToString();
                    worktype.Text = row.Cells["txtWorkType"].Value.ToString();
                    receiveddate.CustomFormat = "dd-MMMM-yyyy";
                    receiveddate.Text = row.Cells["txtReceivedDate"].Value.ToString();
                    receivedtime.CustomFormat = "HH:mm:ss";
                    receivedtime.Text = row.Cells["txtReceivedTime"].Value.ToString();
                    requestoremailaddress.Text = row.Cells["txtRequestorEmailAddress"].Value.ToString();
                    segmentname.Text = row.Cells["txtSegmentName"].Value.ToString();
                    requestorlocation.Text = row.Cells["txtRequestorLocation"].Value.ToString();
                    businessunit.Text = row.Cells["txtBusinessUnit"].Value.ToString();
                    partyname.Text = row.Cells["txtPartyName"].Value.ToString();
                    requeststatus.Text = row.Cells["txtRequestStatus"].Value.ToString();
                    partylocation.Text = row.Cells["txtPartyLocation"].Value.ToString();
                    //system.Text = row.Cells["txtSystem"].Value.ToString();
                    roletype.Text = row.Cells["txtRoleType"].Value.ToString();
                    activitytype.Text = row.Cells["txtActivityType"].Value.ToString();
                    firstcheckassociatename.Text = row.Cells["txtFirstCheckAssociateName"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txtFirstCheckCompletionDate"].Value.ToString()))
                    {
                        completiondate.CustomFormat = " ";
                        completiontime.CustomFormat = " ";
                    }
                    else
                    {
                        completiondate.Text = row.Cells["txtFirstCheckCompletionDate"].Value.ToString();
                        completiondate.CustomFormat = "dd-MMMM-yyyy";
                        completiontime.Text = row.Cells["txtFirstCheckCompletionTime"].Value.ToString();
                        completiontime.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQueryRaisedDate"].Value.ToString()))
                    {
                        checkBox3.Checked = false;
                    }
                    else
                    {
                        checkBox3.Checked = true;
                        queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
                        queryraiseddate.Text = row.Cells["txtQueryRaisedDate"].Value.ToString();
                        queryraisedtime.CustomFormat = "HH:mm:ss";
                        queryraisedtime.Text = row.Cells["txtQueryRaisedTime"].Value.ToString();
                        querycategory.Text = row.Cells["txtQueryCategory"].Value.ToString();
                        queriedfor.Text = row.Cells["txtQueriedFor"].Value.ToString();
                        queryraisedby.Text = row.Cells["txtQueryRaisedBy"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQueryResolvedDate"].Value.ToString()))
                    {
                        checkBox4.Checked = false;
                    }
                    else
                    {
                        checkBox4.Checked = true;
                        queryresolveddate.CustomFormat = "dd-MMMM-yyyy";
                        queryresolveddate.Text = row.Cells["txtQueryResolvedDate"].Value.ToString();
                        queryresolvedtime.CustomFormat = "HH:mm:ss";
                        queryresolvedtime.Text = row.Cells["txtQueryResolvedTime"].Value.ToString();
                        
                    }
                    
                    
                    comments.Text = row.Cells["txtComments"].Value.ToString();
                    volumes.Value = Convert.ToInt32(row.Cells["txtVolumes"].Value);
                    versionscreeningcounts.Value = Convert.ToInt32(row.Cells["txtVersionScreeningCounts"].Value);
                    if (string.IsNullOrEmpty(row.Cells["txtReQuery1Date"].Value.ToString()))
                    {
                        checkBox6.Checked = false;
                    }
                    else
                    {
                        checkBox6.Checked = true;
                        requery1date.CustomFormat = "dd-MMMM-yyyy";
                        requery1date.Text = row.Cells["txtReQuery1Date"].Value.ToString();
                        requery1time.CustomFormat = "HH:mm:ss";
                        requery1time.Text = row.Cells["txtReQuery1Time"].Value.ToString();
                        requerycategory1.Text = row.Cells["txtReQueryCategory1"].Value.ToString();
                        requeried1_by.Text = row.Cells["txtReQuery1_By"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtCategories_QC"].Value.ToString()))
                    {
                        categories_qc.SelectedIndex = -1;
                    }
                    else
                    {
                        categories_qc.Text = row.Cells["txtCategories_QC"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtSubCategories_QC"].Value.ToString()))
                    {
                        subcategories_qc.SelectedIndex = -1;
                    }
                    else
                    {
                        subcategories_qc.Text = row.Cells["txtSubCategories_QC"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQCDoneBy"].Value.ToString()))
                    {
                        qcdoneby.SelectedIndex = -1;
                    }
                    else
                    {
                        qcdoneby.Text = row.Cells["txtQCDoneBy"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQCDate"].Value.ToString()))
                    {
                        qcdate.CustomFormat = " ";
                    }
                    else
                    {
                        qcdate.Text = row.Cells["txtQCDate"].Value.ToString();
                        qcdate.CustomFormat = "dd-MMMM-yyyy";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtNewName_Address"].Value.ToString()))
                    {
                        newname_address.SelectedIndex = -1;
                    }
                    else
                    {
                        newname_address.Text = row.Cells["txtNewName_Address"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtDNBInvestigation_Required"].Value.ToString()))
                    {
                        dnbinvestigation_required.SelectedIndex = -1;
                    }
                    else
                    {
                        dnbinvestigation_required.Text = row.Cells["txtDNBInvestigation_Required"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtDNBInvestigation_Ref"].Value.ToString()))
                    {
                        dnbinvestigation_ref.Text = string.Empty;
                    }
                    else
                    {
                        dnbinvestigation_ref.Text = row.Cells["txtDNBInvestigation_Ref"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtReportReceivedDate"].Value.ToString()))
                    {
                        reportreceiveddate.CustomFormat = " ";
                    }
                    else
                    {
                        reportreceiveddate.Text = row.Cells["txtReportReceivedDate"].Value.ToString();
                        reportreceiveddate.CustomFormat = "dd-MMMM-yyyy";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtReportStatus"].Value.ToString()))
                    {
                        reportstatus.SelectedIndex = -1;
                    }
                    else
                    {
                        reportstatus.Text = row.Cells["txtReportStatus"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtReason"].Value.ToString()))
                    {
                        reason.SelectedIndex = -1;
                    }
                    else
                    {
                        reason.Text = row.Cells["txtReason"].Value.ToString();
                    }

                    if (worktype.Text == "MFCUK")
                    {
                        insert.Enabled = true;
                        update.Enabled = true;
                    }
                    else
                    {
                        insert.Enabled = false;
                        update.Enabled = true;
                    }
                }
            }
            else
            {
                requestid.Focus();
            }

        }

        private void update_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_mfcuk_update_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@RequestID", requestid.Text);
                cmd.Parameters.AddWithValue("@WorkType", worktype.Text);
                cmd.Parameters.AddWithValue("@ReceivedDate", receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@ReceivedTime", receivedtime.Value.ToLongTimeString());
                cmd.Parameters.AddWithValue("@RequestorEmailAddress", requestoremailaddress.Text);
                cmd.Parameters.AddWithValue("@SegmentName", segmentname.Text);
                cmd.Parameters.AddWithValue("@RequestorLocation", requestorlocation.Text);
                cmd.Parameters.AddWithValue("@BusinessUnit", businessunit.Text);
                cmd.Parameters.AddWithValue("@PartyName", partyname.Text);
                cmd.Parameters.AddWithValue("@RequestStatus", requeststatus.Text);
                cmd.Parameters.AddWithValue("@PartyLocation", partylocation.Text);
                //cmd.Parameters.AddWithValue("@Systemparam", system.Text);
                cmd.Parameters.AddWithValue("@RoleType", roletype.Text);
                cmd.Parameters.AddWithValue("@ActivityType", activitytype.Text);
                cmd.Parameters.AddWithValue("@Volumes", volumes.Value);
                cmd.Parameters.AddWithValue("@VersionScreeningCounts", versionscreeningcounts.Value);
                if (string.IsNullOrEmpty(firstcheckassociatename.Text))
                {
                    cmd.Parameters.AddWithValue("@FirstCheckAssociateName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FirstCheckAssociateName", firstcheckassociatename.Text);
                }
                if (completiondate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionDate", completiondate.Value.Date);
                    cmd.Parameters.AddWithValue("@FirstCheckCompletionTime", completiontime.Value.ToLongTimeString());
                }
                
                if (checkBox3.Checked)
                {

                    cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                    //cmd.Parameters.AddWithValue("@QueryRemarksparam", queryremarks.Text);
                    cmd.Parameters.AddWithValue("@QueryCategory", querycategory.Text);
                    cmd.Parameters.AddWithValue("@QueriedFor", queriedfor.Text);
                    cmd.Parameters.AddWithValue("@QueryRaisedBy",queryraisedby.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                    //cmd.Parameters.AddWithValue("@QueryRemarksparam", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryCategory", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueriedFor", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedBy", DBNull.Value);
                }
                if (checkBox4.Checked)
                {

                    cmd.Parameters.AddWithValue("@QueryResolvedDate", queryresolveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", queryresolvedtime.Value.ToLongTimeString());
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", DBNull.Value);
                }
                
                
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                
                if (checkBox6.Checked)
                {
                    cmd.Parameters.AddWithValue("@ReQuery1Date", requery1date.Value.Date);
                    cmd.Parameters.AddWithValue("@ReQuery1Time", requery1time.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ReQueryCategory1", requerycategory1.Text);
                    cmd.Parameters.AddWithValue("@ReQuery1_By",requeried1_by.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReQuery1Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery1Time", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQueryCategory1", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery1_By", DBNull.Value);
                }

                if (checkBox7.Checked)
                {
                    cmd.Parameters.AddWithValue("@ReQuery2Date", requery2date.Value.Date);
                    cmd.Parameters.AddWithValue("@ReQuery2Time", requery2time.Value.ToLongTimeString());
                    cmd.Parameters.AddWithValue("@ReQueryCategory2", requerycategory2.Text);
                    cmd.Parameters.AddWithValue("@ReQuery2_By",requeried2_by.Text);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReQuery2Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery2Time", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQueryCategory2", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReQuery2_By", DBNull.Value);
                }

                if (string.IsNullOrEmpty(categories_qc.Text))
                {
                    cmd.Parameters.AddWithValue("@Categories_QC", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Categories_QC", categories_qc.Text);
                }
                if (string.IsNullOrEmpty(subcategories_qc.Text))
                {
                    cmd.Parameters.AddWithValue("@SubCategories_QC", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SubCategories_QC", subcategories_qc.Text);
                }
                if (string.IsNullOrEmpty(qcdoneby.Text))
                {
                    cmd.Parameters.AddWithValue("@QCDoneBy", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QCDoneBy", qcdoneby.Text);
                }
                if (qcdate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QCDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QCDate", qcdate.Value.Date);
                }
                if (string.IsNullOrEmpty(newname_address.Text))
                {
                    cmd.Parameters.AddWithValue("@NewName_Address", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@NewName_Address", newname_address.Text);
                }
                if (string.IsNullOrEmpty(dnbinvestigation_required.Text))
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Required", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Required", dnbinvestigation_required.Text);
                }
                if (string.IsNullOrEmpty(dnbinvestigation_ref.Text))
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Ref", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DNBInvestigation_Ref", dnbinvestigation_ref.Text);
                }
                if (reportreceiveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@ReportReceivedDate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReportReceivedDate", reportreceiveddate.Value.Date);
                }
                if (string.IsNullOrEmpty(reportstatus.Text))
                {
                    cmd.Parameters.AddWithValue("@ReportStatus", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ReportStatus", reportstatus.Text);
                }
                if (string.IsNullOrEmpty(reason.Text))
                {
                    cmd.Parameters.AddWithValue("@Reason", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Reason", reason.Text);
                }

                //If Conditions
                if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (qcdate.Value.Date > todaydate.Value.Date && qcdate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("QC Date cannot be greater than Today's date");
                }
                else if (string.IsNullOrEmpty(worktype.Text))
                {
                    MessageBox.Show("Please update Work type");
                }
                else if (string.IsNullOrEmpty(requeststatus.Text))
                {
                    MessageBox.Show("Please update Request Status");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (string.IsNullOrEmpty(requestoremailaddress.Text))
                {
                    MessageBox.Show("Please update Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(segmentname.Text))
                {
                    MessageBox.Show("Please update Segment Name");
                }
                else if (string.IsNullOrEmpty(requestorlocation.Text))
                {
                    MessageBox.Show("Please update Requestor Location");
                }
                else if (string.IsNullOrEmpty(businessunit.Text))
                {
                    MessageBox.Show("Please update Business Unit");
                }
                else if (string.IsNullOrEmpty(partyname.Text))
                {
                    MessageBox.Show("Please update Party Name");
                }
                else if (string.IsNullOrEmpty(partylocation.Text))
                {
                    MessageBox.Show("Please update Party Location");
                }
                
                else if (string.IsNullOrEmpty(roletype.Text))
                {
                    MessageBox.Show("Please update Role Type");
                }
                else if (string.IsNullOrEmpty(activitytype.Text))
                {
                    MessageBox.Show("Please update Activity Type");
                }
                //else if (string.IsNullOrEmpty(firstcheckassociatename.Text))
                //{
                //    MessageBox.Show("Please update Associte Name");
                //}
                //else if (completiondate.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Date");
                //}
                //else if (completiontime.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Time");
                //}
                else if (receiveddate.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Received Date cannnot be greater then Today's date");
                }
                else if (completiondate.Value.Date > todaydate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be greater then Today's Date");
                }
                else if (receiveddate.Value.Date > completiondate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please check Received Date and Completion Date");
                }
                else if (checkBox3.Checked && queryraiseddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (checkBox3.Checked && string.IsNullOrEmpty(queryraisedby.Text))
                {
                    MessageBox.Show("Please update Query Raised By");
                }
                else if (checkBox3.Checked && queryraiseddate.Value.Date < receiveddate.Value.Date)
                {
                    MessageBox.Show("Please check Received Date and Query Raised Date");
                }
                else if (checkBox3.Checked && queryraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Time");
                }
                else if (checkBox3.Checked && string.IsNullOrEmpty(querycategory.Text))
                {
                    MessageBox.Show("Please update Query Category");
                }
                else if (checkBox3.Checked && !string.IsNullOrEmpty(querycategory.Text) && string.IsNullOrEmpty(queriedfor.Text))
                {
                    MessageBox.Show("Please update Queried For");
                }
                else if (checkBox4.Checked && queryresolveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (checkBox4.Checked && checkBox3.Checked && queryraiseddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Please check Query Raised Date and Query Resolved Date");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && queryresolveddate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (checkBox4.Checked && queryresolvedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Time");
                }
                else if (checkBox6.Checked && string.IsNullOrEmpty(requerycategory1.Text))
                {
                    MessageBox.Show("Please update Re-Query Category1");
                }
                else if (checkBox6.Checked && requery1date.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query1 Date");
                }
                else if (checkBox6.Checked && requery1time.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query1 Time");
                }
                else if (checkBox7.Checked && string.IsNullOrEmpty(requerycategory2.Text))
                {
                    MessageBox.Show("Please update Re-Query Category2");
                }
                else if (checkBox7.Checked && requery2date.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query2 Date");
                }
                else if (checkBox7.Checked && requery2time.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Re-Query2 Time");
                }
                else if (checkBox6.Checked && !checkBox3.Checked)
                {
                    MessageBox.Show("Please upate Query Raised Date details");
                }
                else if (checkBox7.Checked && !checkBox3.Checked)
                {
                    MessageBox.Show("Please upate Query Raised Date details");
                }
                else if (checkBox7.Checked && !checkBox6.Checked)
                {
                    MessageBox.Show("Please update Re-Query1 details");
                }
                else if (requery1date.Value.Date < queryraiseddate.Value.Date && checkBox3.Checked && checkBox6.Checked)
                {
                    MessageBox.Show("Please check Query Raised Date and ReQuery1 date");
                }
                else if (requery2date.Value.Date < queryraiseddate.Value.Date && checkBox3.Checked && checkBox7.Checked)
                {
                    MessageBox.Show("Please check Query Raised Date and ReQuery2 date");
                }
                else if (requery2date.Value.Date < requery1date.Value.Date && checkBox6.Checked && checkBox7.Checked)
                {
                    MessageBox.Show("Please check Requery1 and Requery2 dates");
                }
                else if (checkBox6.Checked && requery1date.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Requery1 date cannot be greater than Today's date");
                }
                else if (checkBox7.Checked && requery2date.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Requery2 date cannot be greater than Today's date");
                }
                else if (checkBox3.Checked && queryremarks.Text == "Multiple" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox3.Checked && queryremarks.Text == "Others" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox6.Checked && requeryremarks1.Text == "Multiple" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox6.Checked && requeryremarks1.Text == "Others" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox7.Checked && requeryremarks2.Text == "Multiple" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                else if (checkBox7.Checked && requeryremarks2.Text == "Others" && string.IsNullOrEmpty(comments.Text))
                {
                    MessageBox.Show("Please update Comments");
                }
                
                else if (qcdate.Value.Date > todaydate.Value.Date && qcdate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("QCDate cannot be more than Today's date");
                }
                else if (dnbinvestigation_required.Text == "Yes" && string.IsNullOrEmpty(dnbinvestigation_ref.Text))
                {
                    MessageBox.Show("Please update D&B Investigation Ref");
                }
                else if (reportreceiveddate.Text.Trim() != string.Empty && string.IsNullOrEmpty(reportstatus.Text))
                {
                    MessageBox.Show("Please update Report Status");
                }
                else if (dnbinvestigation_required.Text == "No" && string.IsNullOrEmpty(reason.Text))
                {
                    MessageBox.Show("Please update Reason field");
                }
                else if (completiondate.Text.Trim() != string.Empty && requeststatus.Text != "Completed")
                {
                    MessageBox.Show("Request Status should be completed");
                }
                else if (requeststatus.Text == "Completed" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryresolveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void worktype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                worktype.SelectedIndex = -1;
            }
        }

        private void segmentname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                segmentname.SelectedIndex = -1;
            }
        }

        private void businessunit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                businessunit.SelectedIndex = -1;
            }
        }

        private void requestoremailaddress_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void partyname_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void requeststatus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requeststatus.SelectedIndex = -1;
            }
        }

        private void partylocation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                partylocation.SelectedIndex = -1;
            }
        }

        private void roletype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                roletype.SelectedIndex = -1;
            }
        }

      

        private void activitytype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                activitytype.SelectedIndex = -1;
            }
        }

        private void firstcheckassociatename_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                firstcheckassociatename.SelectedIndex = -1;
            }
        }

        private void comments_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                linkLabel1.LinkVisited = true;
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_MFCUK_TATDaily_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void worktype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (worktype.Text == "MFCUK")
            {
                requeststatus_mfcuk_list();
            }
            else if (worktype.Text == "Project")
            {
                requeststatus_mfcuk_list();
            }
            else
            {
                requeststatus_nonmfcuk_list();
            }
            unhide_fields();
            autopopulate_fields();
            if (worktype.Text == "LORS Code")
            {
                emp_details_list_encode_completion_new();
            }
            else if (worktype.Text == "ROE")
            {
                emp_details_list_encode_completion_new();
            }
            else if (worktype.Text == "Catastrophic Code")
            {
                emp_details_list_encode_completion_new();
            }
            else
            {
                emp_details_list();
            }
        }

       
        private void qcdate_ValueChanged(object sender, EventArgs e)
        {
            qcdate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void qcdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                qcdate.CustomFormat = " ";
            }
        }

        private void categories_qc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                categories_qc.SelectedIndex = -1;
            }
        }

        private void subcategories_qc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                subcategories_qc.SelectedIndex = -1;
            }
        }

        private void qcdoneby_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                qcdoneby.SelectedIndex = -1;
            }
        }

        public void autopopulate_segment()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "exec dbo.usp_mfcukworkflow_segment_autopopulate_dotnet @RequestorEmailAddressparam";
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                segmentname.DataSource = dt;
                segmentname.DisplayMember = "Segment";
                //segmentname.ValueMember = "ID";
                conn.Close();
                segmentname.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void autopopulate_businessunit()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "exec dbo.usp_mfcukworkflow_businessunit_autopopulate_dotnet @RequestorEmailAddressparam";
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                businessunit.DataSource = dt;
                businessunit.DisplayMember = "BusinessUnit";
                //segmentname.ValueMember = "ID";
                conn.Close();
                businessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void autopopulate_requestorlocation()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "exec dbo.usp_mfcukworkflow_requestorlocation_autopopulate_dotnet @RequestorEmailAddressparam";
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                requestorlocation.DataSource = dt;
                requestorlocation.DisplayMember = "RequestorLocation";
                //requestorlocation.ValueMember = "ID";
                conn.Close();
                requestorlocation.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void autopopulate_queriedfor_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                QueryCategory obj_querycategory = new QueryCategory();
                DataTable dtaa = new DataTable();
                string querycategoryvalue = querycategory.Text;
                obj_querycategory.queriedfor_list(dtaa, querycategoryvalue);
                queriedfor.DataSource = dtaa;
                queriedfor.DisplayMember = "QueriedFor";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }


        private void requestoremailaddress_TextChanged(object sender, EventArgs e)
        {
            if (datagridview_click.Enabled == false)
            {
                autopopulate_segment();
                autopopulate_requestorlocation();
                autopopulate_businessunit();
            }
        }

        private void querycategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(querycategory.Text))
            {
                autopopulate_queriedfor_list();
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void requestorlocation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

      

        private void searchbyrequeststatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridview1_displayoverall();
        }

        private void searchbyrequestid_TextChanged(object sender, EventArgs e)
        {
            datagridview1_displayoverall();
        }

        private void searchbyrequeststatus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                searchbyrequeststatus.SelectedIndex = -1;
            }
        }

        private void reportreceiveddate_ValueChanged(object sender, EventArgs e)
        {
            reportreceiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void reportreceiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                reportreceiveddate.CustomFormat = " ";
            }
        }

        private void newname_address_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (newname_address.Text == "No")
            {
                dnbinvestigation_required.Enabled = true;
                reason.Enabled = true;
                reason_list();
            }
            else
            {
                dnbinvestigation_required.Enabled = false;
                reason.Enabled = false;
            }
        }

        private void activitytype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (activitytype.Text == "Address Change")
            {
                unhide_newfields();
            }
            else if (activitytype.Text == "Name Change")
            {
                unhide_newfields();
            }
            else if (activitytype.Text == "Reactivate Organisation")
            {
                unhide_newfields();
            }
            else
            {
                hide_newfields();
            }

            if (activitytype.Text == "Add New Version")
            {
                versionscreeningcounts.Visible = true;
                label17.Visible = true;
            }
            else if (activitytype.Text == "Amend Version")
            {
                versionscreeningcounts.Visible = true;
                label17.Visible = true;
            }
            else
            {
                versionscreeningcounts.Visible = false;
                versionscreeningcounts.Value = 0;
                label17.Visible = false;
            }
        }

        private void label50_Click(object sender, EventArgs e)
        {

        }

        private void dnbinvestigation_required_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dnbinvestigation_required.Text == "Yes")
            {
                dnbinvestigation_ref.Enabled = true;
                reportreceiveddate.Enabled = true;
                reportstatus.Enabled = true;
                reportstatus_list();
            }
            else
            {
                dnbinvestigation_ref.Enabled = false;
                reportreceiveddate.Enabled = false;
                reportstatus.Enabled = false;
            }
        }

       
        
    }
}
