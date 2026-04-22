using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de clsDataManager
/// </summary>
public class clsDataManager
{
	public clsDataManager()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}


    public DataTable Get_SP_DataTable_With_Connexion(SqlCommand CMD, SqlConnection Cnx , SqlTransaction Transx , CommandType poCommandType)
    {
        try
        {
            DataTable dt = new DataTable();
            if (Cnx == null)
            {
                using (SqlConnection Cn = new SqlConnection(clsGenerarCodigos.cConexion))
                {
                    Cn.Open();
                    try
                    {
                        CMD.Connection = Cn;
                        CMD.CommandType = poCommandType;
                        dt.Load(CMD.ExecuteReader());

                        Cn.Close();
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            else
            {
                try
                {
                    CMD.Connection = Cnx;
                    CMD.CommandType = poCommandType;

                    if ((Transx != null))
                    {
                        CMD.Transaction = Transx;
                    }

                    dt.Load(CMD.ExecuteReader());

                }
                catch (Exception)
                {
                    CMD.Transaction.Rollback();
                    throw;
                }
            }
            return dt;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public long Ins_SP_With_Connexion(SqlCommand CMD, SqlConnection Cnx, SqlTransaction Transx, CommandType poCommandType)
    {
        long nRowAfec = 0;
        try
        {
            if (Cnx == null)
            {
                using (SqlConnection Cn = new SqlConnection(clsGenerarCodigos.cConexion))
                {
                    Cn.Open();
                    try
                    {
                        CMD.Connection = Cn;
                        CMD.CommandType = poCommandType;
                        nRowAfec = CMD.ExecuteNonQuery(); 
                        Cn.Close();
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            else
            {
                try
                {
                    CMD.Connection = Cnx;
                    CMD.CommandType = poCommandType;

                    if ((Transx != null))
                    {
                        CMD.Transaction = Transx;
                    }

                    nRowAfec = CMD.ExecuteNonQuery(); 

                }
                catch (Exception)
                {
                    CMD.Transaction.Rollback();
                    throw;
                }
            }
            return nRowAfec;
        }
        catch (Exception)
        {
            throw;
        }
    }
}