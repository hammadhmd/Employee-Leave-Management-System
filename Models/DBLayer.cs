using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace LeaveManagementMVC.Models
{
    public class DBLayer
    {
        SqlConnection con;
        SqlCommand cmd;

        // create connection using connection string from Web.config
        public DBLayer()
        {
            con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["constr"].ConnectionString);
        }

        // prepare command for stored procedure
        private void PrepareCommand(string proc_name, params SqlParameter[] parameters)
        {
            cmd = new SqlCommand(proc_name, con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
        }

        // method used to SELECT
        public DataTable ExecuteSelect(string proc_name, params SqlParameter[] parameters)
        {
            PrepareCommand(proc_name, parameters);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            con.Open();
            da.Fill(dt);
            con.Close();

            return dt;
        }

        // method used for insert / update / delete
        public int ExecuteDML(string proc_name, params SqlParameter[] parameters)
        {
            PrepareCommand(proc_name, parameters);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result;
        }
    }
}