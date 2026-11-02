using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public class clsApplicationTypeData
    {
        public static DataTable GetAll()
        {
            string Query = $"Select * from ApplicationTypes";

            SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = Query;
            command.Connection = Connection;

            DataTable dt = new DataTable();

            try
            {
                Connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch
            {
                string SourceName = "DVLD App";
                if (!EventLog.Exists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, "Application");
                }

                EventLog.WriteEntry(SourceName, "Error : Failed to get all Application types", EventLogEntryType.Error);

                return null;
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }
        public static bool FindByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref float ApplicationFees)
        {

            string Query = $"SELECT top 1 * FROM ApplicationTypes where ApplicationTypeID = @ApplicationTypeID";



            SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString);

            SqlCommand command = new SqlCommand(Query, Connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            Connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            try
            {
                if (reader.Read())
                {
                    ApplicationTypeTitle = Convert.ToString(reader["ApplicationTypeTitle"]);
                    ApplicationFees = Convert.ToSingle(reader["ApplicationFees"]);


                    return true;
                }
                else
                {
                    reader.Close();
                    Connection.Close();
                    return false;
                }
            }
            catch
            {
                string SourceName = "DVLD App";
                if (!EventLog.Exists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, "Application");
                }

                EventLog.WriteEntry(SourceName, "Error : Failed to find an Application type", EventLogEntryType.Error);

                return false;
            }
            finally
            {
                reader.Close();
                Connection.Close();
            }

        }

        public static bool FindByApplicationTypeTitle(string ApplicationTypeTitle, ref int ApplicationTypeID, ref float ApplicationFees)
        {
            string Query = $"SELECT * FROM ApplicationTypes where ApplicationTypeTitle = @ApplicationTypeTitle";



            SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString);

            SqlCommand command = new SqlCommand(Query, Connection);

            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);

            Connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            try
            {
                if (reader.Read())
                {
                    ApplicationTypeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                    ApplicationFees = Convert.ToSingle(reader["ApplicationFees"]);


                    return true;
                }
                else
                {
                    reader.Close();
                    Connection.Close();
                    return false;
                }
            }
            catch
            {
                string SourceName = "DVLD App";
                if (!EventLog.Exists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, "Application");
                }

                EventLog.WriteEntry(SourceName, "Error : Failed to find an Application type by type title", EventLogEntryType.Error);

                return false;
            }
            finally
            {
                reader.Close();
                Connection.Close();
            }
        }
        public static bool Update(int ApplicationTypeID, string ApplicationTypeTitle, float ApplicationFees)
        {
            int RowsAffected = 0;

            string NonQuery = $"UPDATE ApplicationTypes" +
                $" SET   ApplicationTypeTitle = @ApplicationTypeTitle" +
                $"      ,ApplicationFees = @ApplicationFees" +
                $" WHERE ApplicationTypeID = @ApplicationTypeID;";

            SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString);

            SqlCommand command = new SqlCommand(NonQuery, Connection);

            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                Connection.Open();

                RowsAffected = command.ExecuteNonQuery();
            }
            catch
            {
                string SourceName = "DVLD App";
                if (!EventLog.Exists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, "Application");
                }

                EventLog.WriteEntry(SourceName, "Error : Failed to update an Application Type", EventLogEntryType.Error);

            }
            finally
            {
                Connection.Close();
            }

            return (RowsAffected > 0);

        }

    }
}

