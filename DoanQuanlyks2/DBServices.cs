using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoanQuanlyks2
{
    internal class DBServices
    {
        private string connStr = @"Data Source=SONCT\SQL2019; Initial catalog=Bookrental; Integrated security=true";
        private SqlConnection myConnection;
        public DBServices()
        {
            myConnection = new SqlConnection(connStr);
        }
        public DataTable GetData(string sql, SqlParameter[] parametes = null)
        {
            try
            {
                DataTable dt = new DataTable();
                SqlCommand myCommand = new SqlCommand(sql, myConnection);
                if (parametes != null)
                {
                    myCommand.Parameters.AddRange(parametes);
                }
                SqlDataAdapter myDA = new SqlDataAdapter(myCommand);
                myDA.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
        public void RunQuery(string sql, SqlParameter[] parameters = null)
        {
            try
            {
                myConnection.Open();
                SqlCommand mycommand = new SqlCommand(sql, myConnection);
                if (parameters != null)
                {
                    mycommand.Parameters.AddRange(parameters);
                }
                mycommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                myConnection.Close();
            }
        }
    }
}
