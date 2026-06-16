using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebFormApp_Training
{
    public partial class ShowDataFromDB : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connstr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            ShowTopUser();
        }

        void ShowTopUser()
        {
            con.Close();
            SqlCommand cmd = new SqlCommand("select top 1 * from UserData order by Srno DESC", con);
            con.Open();
            SqlDataReader sdr =cmd.ExecuteReader();
            if(sdr.HasRows)
            {
                sdr.Read();
                lblName.Text=sdr.GetValue(1).ToString();
                lblEmail.Text=sdr.GetValue(2).ToString();
                lblContact.Text=sdr.GetValue(3).ToString();
                lblCity.Text=sdr.GetValue(4).ToString();
            }
        }
    }
}