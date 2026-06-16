using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebFormApp_Training
{
    public partial class GridviewExample : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connstr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                gvdata.DataSource = getData();
                gvdata.DataBind();
            }
        }

        DataSet getData()
        {
            con.Close();
            SqlCommand cmd = new SqlCommand("select * from Students order by Srno",con);
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            return ds;
        }
        

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            con.Close();
            SqlCommand cmd = new SqlCommand("insert into Students values (@name,@city)",con);
            cmd.Parameters.AddWithValue("@name",txtname.Text);
            cmd.Parameters.AddWithValue("@city",txtcity.Text);
            con.Open();
            cmd.ExecuteNonQuery();

            gvdata.DataSource = getData();
            gvdata.DataBind();

            txtcity.Text = "";
            txtname.Text = "";


        }

        protected void gvdata_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvdata.EditIndex = e.NewEditIndex;
            gvdata.DataSource = getData();
            gvdata.DataBind();
        }

        protected void gvdata_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                con.Close();
                GridViewRow row = gvdata.Rows[e.RowIndex];
                string name = (row.FindControl("txteName") as TextBox).Text;
                string city = (row.FindControl("txteCity") as TextBox).Text;

                SqlCommand cmd = new SqlCommand("Update Students set Name='" + name + "',City='" + city + "' where Srno='" + gvdata.DataKeys[e.RowIndex].Value + "'", con);
                cmd.Parameters.AddWithValue("@Date", DateTime.Today.ToShortDateString());
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                gvdata.EditIndex = -1;

                gvdata.DataSource = getData();
                gvdata.DataBind();
                
            }
            catch (Exception es)
            {

            }

        }

        protected void gvdata_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvdata.EditIndex = -1;
            gvdata.DataSource = getData();
            gvdata.DataBind();
        }

        protected void gvdata_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            

            con.Close();
            SqlCommand cmd = new SqlCommand("Delete from Students where Srno='" + gvdata.DataKeys[e.RowIndex].Value + "'", con);
            
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            gvdata.EditIndex = -1;

            gvdata.DataSource = getData();
            gvdata.DataBind();
            
        }

        protected void gvdata_RowCancelingEdit1(object sender, GridViewCancelEditEventArgs e)
        {

        }
    }
}