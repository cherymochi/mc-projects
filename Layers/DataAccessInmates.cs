// Programmer : Nathalea Evans
// Project : MC Lab Test 3
// Date : Dec 1, 2024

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
    public class DataAccessInmates
    {
        // Connection String
        public String ConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
        }

        // Method to get all blocks
        public DataTable GetAllBlocks()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getAllBlocks", SQLConnection_DBcnn);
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

        public DataTable GetInmateBlock(int num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getInmateBlocks", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@block_num", SqlDbType.Int).Value = num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public DataTable GetInmateDetails(int num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getInmateDetails", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@inmate_num", SqlDbType.Int).Value = num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public DataTable GetBlockName()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getBlockName", SQLConnection_DBcnn);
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

        public DataTable GetBlockNameFemale()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getBlockNameFemale", SQLConnection_DBcnn);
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

        public DataTable GetOffenceName()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getOffenceName", SQLConnection_DBcnn);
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

        public void AddInmate(string last, string first, bool male, int block_num, int year_in, int off_num, int year_out)
        {
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            SqlCommand SQLCommand = new SqlCommand("addInmate", SQLConnection_DBcnn);

            SQLCommand.CommandType = CommandType.StoredProcedure;
            SQLCommand.Parameters.AddWithValue("@last_name", last);
            SQLCommand.Parameters.AddWithValue("@first_name", first);
            SQLCommand.Parameters.AddWithValue("@male", male);
            SQLCommand.Parameters.AddWithValue("@block_num", block_num);
            SQLCommand.Parameters.AddWithValue("@year_in", year_in);
            SQLCommand.Parameters.AddWithValue("@offence_num", off_num);
            SQLCommand.Parameters.AddWithValue("@year_out", year_out);

            SQLConnection_DBcnn.Open();
            SQLCommand.ExecuteNonQuery();

            SQLConnection_DBcnn.Close();

            SQLCommand.Dispose();
            SQLConnection_DBcnn.Close();
        }

        public DataTable GetAllInmates()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getAllInmates", SQLConnection_DBcnn);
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

        public DataTable GetGender(int num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getGender", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@inmate_num", SqlDbType.Int).Value = num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public DataTable GetGenderBlocks(int num)
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getGenderBlocks", SQLConnection_DBcnn);
            DataTable_DTable = new DataTable("type");

            SQLConnection_DBcnn.Open();
            SqlDataAdapter_SQLda.SelectCommand = SQLDBCommand;
            SQLDBCommand.CommandType = CommandType.StoredProcedure;
            SQLDBCommand.Parameters.Add("@inmate_num", SqlDbType.Int).Value = num;
            SqlDataAdapter_SQLda.Fill(DataTable_DTable);

            // Garbage Collection
            SQLConnection_DBcnn.Close();
            SqlDataAdapter_SQLda.Dispose();

            return DataTable_DTable;
        }

        public DataTable GetMaleBlocks()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getMaleBlocks", SQLConnection_DBcnn);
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

        public DataTable GetFemaleBlocks()
        {
            // Establish Connection
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            DataTable DataTable_DTable;
            SqlDataAdapter SqlDataAdapter_SQLda = new SqlDataAdapter();
            SqlCommand SQLDBCommand = new SqlCommand("getFemaleBlocks", SQLConnection_DBcnn);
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

        public void UpdateInmate(int inmate_num, int block_num)
        {
            SqlConnection SQLConnection_DBcnn = new SqlConnection(ConnectionString());
            SqlCommand SQLCommand = new SqlCommand("updateInmate", SQLConnection_DBcnn);

            SQLCommand.CommandType = CommandType.StoredProcedure;
            SQLCommand.Parameters.AddWithValue("@inmate_num", inmate_num);
            SQLCommand.Parameters.AddWithValue("@block_num", block_num);

            SQLConnection_DBcnn.Open();
            SQLCommand.ExecuteNonQuery();

            SQLConnection_DBcnn.Close();

            SQLCommand.Dispose();
            SQLConnection_DBcnn.Close();
        }
    }
}