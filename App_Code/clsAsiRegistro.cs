using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de clsAsiRegistro
/// </summary>
public class clsAsiRegistro : clsDataManager, IDisposable
{
    public clsAsiRegistro()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public List<Asistencia> Asistencia(String cPerCodigo)
    {
        try
        {
            String SQLQuery = "SELECT sUserName, sUserID, sEmail, sIP, sMAC, dFecRegistro FROM Periodico.dbo.TB_EVENT_LOG_TRASF_APLICATION WHERE CONVERT(DATE,dFecRegistro, 101) = CONVERT(DATE,GETDATE(), 101) AND sUserID = '" + cPerCodigo + "' ORDER BY dFecRegistro DESC ";

            Asistencia Asi;
            List<Asistencia> lAsistencia = new List<Asistencia>(); 
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Asi = new Asistencia(); 
                    Asi.sUserName = (String)dt.Rows[i]["sUserName"];
                    Asi.sUserID = (String)dt.Rows[i]["sUserID"];
                    Asi.sEmail = (String)dt.Rows[i]["sEmail"];
                    Asi.sIP = (String)dt.Rows[i]["sIP"];
                    Asi.sMAC = (String)dt.Rows[i]["sMAC"];
                    Asi.dFecRegistro = Convert.ToString(dt.Rows[i]["dFecRegistro"]);

                    lAsistencia.Add(Asi);  
                }
            }

            //lAsistencia.OrderBy(dFecRegistro => dFecRegistro).ToList();
            List<Asistencia> usersByMar = lAsistencia.OrderBy(Asistencia => Asistencia.dFecRegistro).ToList();

            return usersByMar;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public List<Horario> Horario(String cPerCodigo)
    {
        try
        {
            String SQLQuery = "SELECT nHorCodigo, sHorario FROM Periodico.dbo.TB_EVENT_HOR_SCHEDULE WHERE cPerCodigo = '" + cPerCodigo + "' ORDER BY Item ASC ";

            Horario Hor;
            List<Horario> lHorario = new List<Horario>();
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Hor = new Horario();
                    Hor.nHorCodigo = (long)dt.Rows[i]["nHorCodigo"];
                    Hor.sHorario = (String)dt.Rows[i]["sHorario"];
                    lHorario.Add(Hor);
                }
            }

            List<Horario> usersByMar = lHorario.OrderBy(Horario => Horario.nHorCodigo).ToList();

            return usersByMar;

            //return List<Horario> ;//(cPerCodigo);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public List<Asistencia> Set_Marcacion(Asistencia Asi, String cPerCodigo)
    {
        String sqlQuery = String.Empty;

        Asi.dFecRegistro = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");

        sqlQuery += " INSERT INTO  Periodico..TB_EVENT_LOG_TRASF_APLICATION(nDateTime, nReaderIdn, nEventIdn, nUserID, nIsLog, nTNAEvent, nIsUseTA, nType, nSedCodigo, sUserName, sUserID, sEmail, sIP, sMAC, dFecRegistro) " +
            " VALUES(" + Convert.ToString(Asi.nDateTime) + "," + Convert.ToString(Asi.nReaderIdn) + "," +
                        Convert.ToString(Asi.nEventIdn) + "," + Convert.ToString(Asi.nUserID) + "," +
                        Convert.ToString(Asi.nIsLog) + "," + Convert.ToString(Asi.nTNAEvent) + "," + Convert.ToString(Asi.nIsUseTA) + "," +
                        Convert.ToString(Asi.nType) + "," + Convert.ToString(Asi.nSedCodigo) + ",'" + Convert.ToString(Asi.sUserName).Replace("'", "") + "','" + Convert.ToString(Asi.sUserID) + "','" + Convert.ToString(Asi.sEmail) + "', '" +
                        Convert.ToString(Asi.sIP) + "','" + Convert.ToString(Asi.sMAC) + "','" + Convert.ToString(Asi.dFecRegistro) + "')";


        //if (sqlQuery != string.Empty)
        //{
        //    using (SqlCommand CMD = new SqlCommand(sqlQuery))
        //    {
        //        using (SqlConnection Cn = new SqlConnection(clsGenerarCodigos.cConexion))
        //        {
        //            Cn.Open();
        //            SqlTransaction MyTrans = Cn.BeginTransaction();

        //            try
        //            {
        //                Ins_SP_With_Connexion(CMD, Cn, MyTrans, CommandType.Text);
        //                MyTrans.Commit();
        //                Cn.Close();
        //            }
        //            catch
        //            {
        //                MyTrans.Rollback();
        //                Cn.Close();
        //            }

        //        }

        //    }
        //}


        if (sqlQuery != string.Empty)
        {
            using (SqlCommand CMD = new SqlCommand("Periodico..usp_Marcaciones_Set_Aplicativo"))
            {

                CMD.Parameters.Add("@pcPerCodigo", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sEmail);
                CMD.Parameters.Add("@pcUserName", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sUserName).Replace("'", "");
                CMD.Parameters.Add("@psUserID", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sUserID);
                CMD.Parameters.Add("@psIP", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sIP);
                CMD.Parameters.Add("@psMAC", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sMAC);
                CMD.Parameters.Add("@psFecha", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.dFecRegistro);

                using (SqlConnection Cn = new SqlConnection(clsGenerarCodigos.cConexion))
                {
                    Cn.Open();
                    SqlTransaction MyTrans = Cn.BeginTransaction();

                    try
                    {
                        Ins_SP_With_Connexion(CMD, Cn, MyTrans, CommandType.StoredProcedure);
                        MyTrans.Commit();
                        Cn.Close();
                    }
                    catch (Exception x)
                    {
                        MyTrans.Rollback();
                        Cn.Close();
                    }

                }

            }
        }
        return Asistencia(cPerCodigo);
    }

    public List<Asistencia> Set_Marcacion_Ext(Asistencia Asi, String cPerCodigo)
    {
        String sqlQuery = String.Empty;

        Asi.dFecRegistro = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");

        sqlQuery += " INSERT INTO  Periodico..TB_EVENT_LOG_TRASF_APLICATION(nDateTime, nReaderIdn, nEventIdn, nUserID, nIsLog, nTNAEvent, nIsUseTA, nType, nSedCodigo, sUserName, sUserID, sEmail, sIP, sMAC, dFecRegistro) " +
            " VALUES(" + Convert.ToString(Asi.nDateTime) + "," + Convert.ToString(Asi.nReaderIdn) + "," +
                        Convert.ToString(Asi.nEventIdn) + "," + Convert.ToString(Asi.nUserID) + "," +
                        Convert.ToString(Asi.nIsLog) + "," + Convert.ToString(Asi.nTNAEvent) + "," + Convert.ToString(Asi.nIsUseTA) + "," +
                        Convert.ToString(Asi.nType) + "," + Convert.ToString(Asi.nSedCodigo) + ",'" + Convert.ToString(Asi.sUserName).Replace("'", "") + "','" + Convert.ToString(Asi.sUserID) + "','" + Convert.ToString(Asi.sEmail) + "', '" +
                        Convert.ToString(Asi.sIP) + "','" + Convert.ToString(Asi.sMAC) + "','" + Convert.ToString(Asi.dFecRegistro) + "')";

        if (sqlQuery != string.Empty)
        {
            using (SqlCommand CMD = new SqlCommand("Periodico..usp_Marcaciones_Set_Aplicativo_Hor_Aca"))
            {

                CMD.Parameters.Add("@pcPerCodigo", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sEmail);
                CMD.Parameters.Add("@pcUserName", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sUserName).Replace("'", "");
                CMD.Parameters.Add("@psUserID", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sUserID);
                CMD.Parameters.Add("@psIP", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sIP);
                CMD.Parameters.Add("@psMAC", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.sMAC);
                CMD.Parameters.Add("@psFecha", System.Data.SqlDbType.VarChar).Value = Convert.ToString(Asi.dFecRegistro);

                using (SqlConnection Cn = new SqlConnection(clsGenerarCodigos.cConexion))
                {
                    Cn.Open();
                    SqlTransaction MyTrans = Cn.BeginTransaction();

                    try
                    {
                        Ins_SP_With_Connexion(CMD, Cn, MyTrans, CommandType.StoredProcedure);
                        MyTrans.Commit();
                        Cn.Close();
                    }
                    catch (Exception x)
                    {
                        MyTrans.Rollback();
                        Cn.Close();
                    }
                }

            }
        }
        return Asistencia(cPerCodigo);
    }
    
#region "Idisponsable"
    // Para detectar llamadas redundantes
    private bool disposedValue = false;

    // IDisposable
    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposedValue)
        {
            if (disposing)
            {
                // TODO: Liberar recursos administrados cuando se llamen explícitamente
            }

            // TODO: Liberar recursos no administrados compartidos
        }
        this.disposedValue = true;
    }

    #region " IDisposable Support "
    // Visual Basic agregó este código para implementar correctamente el modelo descartable.
    public void Dispose()
    {
        // No cambie este código. Coloque el código de limpieza en Dispose (ByVal que se dispone como Boolean).
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    #endregion
    #endregion
}