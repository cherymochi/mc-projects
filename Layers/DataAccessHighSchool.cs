// Programmer : Nathalea Evans
// Project : MC Lab Test 2
// Date : Nov 3, 2024

// Added Libraries
using System;
using System.Web;
using System.Data;
using System.Linq;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace mc_class
{
    public class DataAccessHighSchool
    {
        // Method to Verify Login
        public DataTable VerifyLogin(string user, string pass)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Verify_Login", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@user_id", SqlDbType.NVarChar).Value = user;
            SQLDBCommand.Parameters.Add("@password", SqlDbType.NVarChar).Value = pass;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        // Get Head Student
        public DataTable GetHeadStudent(int school)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Get_Single_Student", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@school_num", SqlDbType.NVarChar).Value = school;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        // Get Head Student
        public DataTable GetSchools()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Get_High_Schools", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        // Connection String
        public String ConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
        }
    }
}