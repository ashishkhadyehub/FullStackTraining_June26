using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebFormApp_Training
{
    public partial class RepeaterExample : System.Web.UI.Page
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connstr"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                showgalleryphotos();
            }
        }

        protected void showgalleryphotos()
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("Select Srno,PhotoPath from DBPhotos", conn))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            rgallery.DataSource = dt;
                            rgallery.DataBind();
                        }
                    }
                }
            }
            catch (Exception es)
            {

            }
        }

        protected void lbtndelete_Click(object sender, EventArgs e)
        {
            //to identify repeater item
            RepeaterItem a = (sender as LinkButton).Parent as RepeaterItem;

            //to get photoid of selected item
            int photoid = int.Parse((a.FindControl("photoid") as Label).Text.ToString());

            //delete file
            con.Close();
            string qrys = "Select PhotoPath from DBPhotos where Srno=" + photoid;
            con.Open();
            SqlCommand cmd1 = new SqlCommand(qrys, con);
            SqlDataReader sdr = cmd1.ExecuteReader();
            if (sdr.HasRows)
            {
                sdr.Read();
                string photopath = sdr.GetValue(0).ToString();

                System.IO.File.Delete(Server.MapPath(photopath));
            }

            //delete db record
            con.Close();
            string qry = "delete from DBPhotos where Srno=" + photoid;
            SqlCommand cmd = new SqlCommand(qry, con);
            con.Open();
            cmd.ExecuteNonQuery();

            showgalleryphotos();
        }
    }
}