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
    public partial class FileUploadExample : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connstr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {

        }



        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                //default size limit - 4MB
                //shree.jpg
                foreach (var file in fuPhoto.PostedFiles)
                {
                    string ext = System.IO.Path.GetExtension(file.FileName);
                    //898989-GYYHH-IIIII
                    Guid g = Guid.NewGuid();
                    //UserImg898989-GYYHH-IIIII.jpg
                    string imgName = "UserImg" + g + ext;
                    //Photos/UserImg898989-GYYHH-IIIII.jpg
                    string imgPath = "Photos/" + imgName;

                    file.SaveAs(Server.MapPath(imgPath));

                    con.Close();
                    SqlCommand cmdinsertpath = new SqlCommand("insert into DBPhotos values (@path,@dt)",con);
                    cmdinsertpath.Parameters.AddWithValue("@path", imgPath);
                    cmdinsertpath.Parameters.AddWithValue("@dt",DateTime.Now);
                    con.Open();
                    cmdinsertpath.ExecuteNonQuery();


                }

                Response.Write("<script>alert('Photos Uploaded..!')</script>");
            }
            catch (Exception es)
            {

            }
            finally
            {
               
            }
        }
    }
}