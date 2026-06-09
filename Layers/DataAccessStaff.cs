// Programmer : Nathalea Evans
// Project : MC Lab Test 1
// Date : Oct 6, 2024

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
    public class DataAccessStaff
    {

        public DataTable GetDepartments()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Get_Departments", SQLConnection_DBcnn);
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

        public DataTable GetStaffNames(int dept_num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Get_Staff", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@dept_int", SqlDbType.Int).Value = dept_num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);


            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public DataTable GetStaffInfo(int mem_num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Get_Staff_Info", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@mem_num", SqlDbType.Int).Value = mem_num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);


            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public DataTable GetCountriesVisited(int mem_num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("MC_Get_COuntries", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@mem_num", SqlDbType.Int).Value = mem_num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);


            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public String ConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
        }
    }
}