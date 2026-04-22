using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de clsInsert
/// </summary>
public class clsInsert:clsDataManager, IDisposable
{
	public clsInsert()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    public long Ins_PerSysHabilita(String cPerCodigo, int nSysCodigo, int nPerSysHabEstado, String cPerSysHabObsv)
    {

        String sCodigo = clsGenerarCodigos.Get_DocCodigoNew();
        String SqlQuery = " " +
                           "INSERT INTO Periodico..PerSysHabilita(cPerSysHabCodigo, cPerCodigo, nSysCodigo, nPerSysHabEstado, cPerSysHabObsv) " +
                            "VALUES('" + sCodigo + "', '" + cPerCodigo + "', " + nSysCodigo + ", " + nPerSysHabEstado + ", '" + cPerSysHabObsv + "') ";

        using (SqlCommand CMD = new SqlCommand(SqlQuery))
        {
            try
            {
                return this.Ins_SP_With_Connexion(CMD, null, null, System.Data.CommandType.Text); 
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    public long Upd_Cam_PerEvaluacion(String cPerCodigo, String cEvaCodigo, int nEvaPerIntento)
    {

        String sCodigo = clsGenerarCodigos.Get_DocCodigoNew();
        String SqlQuery = " " +
                           "IF EXISTS(SELECT cEvaCodigo FROM Cam_PerEvaluacion WHERE cEvaCodigo = '" + cEvaCodigo + "' AND cPerCodigo = '" + cPerCodigo + "') " +
                            "BEGIN " +
                                "UPDATE Cam_PerEvaluacion SET nEvaPerIntento = " + nEvaPerIntento + " WHERE cEvaCodigo = '" + cEvaCodigo + "' AND cPerCodigo = '" + cPerCodigo + "' " +
                            "END ";

        using (SqlCommand CMD = new SqlCommand(SqlQuery))
        {
            try
            {
                return this.Ins_SP_With_Connexion(CMD, null, null, System.Data.CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    public long InsertOnLineOperacion(String cOnLinOpeCodigo, int nOpeCodigo, String cPerCodigo,
                                            String cOnLinOpeFecha, String cOnLinOpeDescripcion, String cOnLinOpeObs)
    {

        String SqlQuery = " " +
                            "INSERT INTO OnLineOperacion(cOnLinOpeCodigo, nOpeCodigo, cPerCodigo, dOnLinOpeFecha, cOnLinOpeDescripcion, cOnLinOpeObs) " +
                            "VALUES('" + cOnLinOpeCodigo + "', " + nOpeCodigo + ", '" + cPerCodigo + "', Convert(DateTime,'" + cOnLinOpeFecha + "',120), '" + cOnLinOpeDescripcion + "', '" + cOnLinOpeObs + "')";

        using (SqlCommand CMD = new SqlCommand(SqlQuery))
        {
            try
            {
                return this.Ins_SP_With_Connexion(CMD, null, null, System.Data.CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    public long InsertOnLineTipo(String cOnLinOpeCodigo, long nObjTipo, String cObjCodigo)
    {
        String SqlQuery = " " +
                            "INSERT INTO OnLineTipo(cOnLinOpeCodigo, nObjTipo, cObjCodigo)" +
                            "VALUES('" + cOnLinOpeCodigo + "', " + nObjTipo + ", '" + cObjCodigo + "')";

        using (SqlCommand CMD = new SqlCommand(SqlQuery))
        {
            try
            {
                return this.Ins_SP_With_Connexion(CMD, null, null, System.Data.CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    public long TestMoodle(String name)
    {
        String SqlQuery = " " +
                           "INSERT INTO Periodico..moodle(name) VALUES('" + name + "')";

        using (SqlCommand CMD = new SqlCommand(SqlQuery))
        {
            try
            {
                return this.Ins_SP_With_Connexion(CMD, null, null, System.Data.CommandType.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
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