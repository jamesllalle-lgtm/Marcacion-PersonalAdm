using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient; 

/// <summary>
/// Descripción breve de clsExaProceso
/// </summary>
public class clsExaProceso :clsDataManager,IDisposable
    
{
	public clsExaProceso()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    public DataTable Get_Persona_For_DNI(string cDINNumero)
    {

        try
        {
            string SQLQuery = "SELECT P.cPerApellido + ' ' + P.cPerNombre AS Nombre " +
                                "FROM Persona P " +
                                "   INNER JOIN PerIdentifica PI ON PI.cPerCodigo = P.cPerCodigo " +
                                "WHERE PI.cPerIdeNumero = '" + cDINNumero + 
                                "'    AND PI.nPerIdeTipo = 25";

            using(SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                return Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public Examen Exam(String cEvaCodigo)
    {
         try
            {
                String SQLQuery = "SELECT CE.cEvaCodigo, CE.cEvaTitulo AS cEvaDescripcion,  CE.dEvaFecha, CEN.nUniOrgCodigo AS nTiempo, GETDATE() AS dFecServer, " +
                                "DATEDIFF(MI,  GETDATE(), DATEADD(MI,CEN.nUniOrgCodigo, CE.dEvaFecha)) AS nResTiempo " +
                                "FROM Cam_Evaluacion CE " +
	                            "   INNER JOIN Cam_EvaNivel CEN ON CEN.cEvaCodigo = CE.cEvaCodigo AND CEN.nCurGruCodigo = 1008 " +
                                "WHERE CE.cEvaCodigo = '"+ cEvaCodigo +"'";

                Examen Exa = new Examen();
                using (SqlCommand CMD = new SqlCommand(SQLQuery))
                {
                    DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);

                    if (dt.Rows.Count > 0)
                    {
                        Exa.cEvaCodigo = (String)dt.Rows[0]["cEvaCodigo"];
                        Exa.cEvaDescripcion = (String)dt.Rows[0]["cEvaDescripcion"];
                        Exa.dFecha = (DateTime)dt.Rows[0]["dEvaFecha"];
                        Exa.dFecServer = (DateTime)dt.Rows[0]["dFecServer"];
                        Exa.nTiempo = (int)dt.Rows[0]["nTiempo"];
                        Exa.nResTiempo = (int)dt.Rows[0]["nResTiempo"];
                    }
                }
                return Exa;
            }
        catch (Exception)
            {
                throw;
            }
    }


    public List<Pregunta> Preg(String cEvaCodigo)
    {
        String SQLQuery = "SELECT CEP.cEvaPreCodigo, CEP.nEvaPreForma, CEPD.cEvaPreDescripcion " +
                    "FROM Cam_EvaPregunta CEP WITH(NOLOCK) " +
                        "INNER JOIN Cam_EvaPreDescribe CEPD WITH(NOLOCK) ON CEPD.cEvaPreCodigo = CEP.cEvaPreCodigo " +
                    "WHERE cEvaCodigo = '" + cEvaCodigo + "'";

        List<Pregunta> APre = new List<Pregunta>();
        try
        {
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Pregunta Pre = new Pregunta();

                    Pre.cEvaCodigo = cEvaCodigo;
                    Pre.sPreCodigo = (String)dt.Rows[i]["cEvaPreCodigo"];
                    Pre.nPreTipo = (short)(dt.Rows[i]["nEvaPreForma"]);
                    Pre.sPreDescripcion = (String)dt.Rows[i]["cEvaPreDescripcion"];

                    APre.Add(Pre);

                }

            }

            return APre;
        }
        catch (Exception)
        {
            
            throw;
        }
    }

    public List<PreDetalle> PreDet(String cEvaPreCodigo, String cPerCodigo)
    {
        try
        {
            List<PreDetalle> APreDet = new List<PreDetalle>();

            String SQLQuery = "SELECT CEP.cEvaCodigo, CEP.cEvaPreCodigo, CEP.nEvaPreForma, " +
                                "ISNULL(CEPI.nEvaPreItem, '') AS nEvaPreItem,	" +
                                "ISNULL(CEPI.cEvaPreItedescribe, '') AS cEvaPreItedescribe, " +	
                                "ISNULL(CEPI.nEvaPreIteTipo, '') AS nEvaPreIteTipo , " +
                                "ISNULL(CPE.nEvaPerRpta, -1) AS nEvaPerRpta, " +
                                "ISNULL(CPE.cEvaPerRpta, '') AS cEvaPerRpta " +
                            "FROM Cam_EvaPregunta CEP WITH(NOLOCK) " +
                                "LEFT OUTER JOIN Cam_EvaPreItem CEPI WITH(NOLOCK) ON CEPI.cEvaPreCodigo = CEP.cEvaPreCodigo " +
                                "LEFT OUTER JOIN Cam_PerEvaluacion CPE WITH(NOLOCK) ON CPE.cEvaPreCodigo = CEP.cEvaPreCodigo " +
                                    "AND (CPE.nEvaPreItem = 6 OR CPE.nEvaPerRpta = ISNULL(CEPI.nEvaPreItem, 0)) " +
                                    "AND CPE.cEvaCodigo = CEP.cEvaCodigo " +
                                    "AND CPE.cPerCodigo = '" + cPerCodigo + "' " +
                            "WHERE CEP.cEvaPreCodigo = '" + cEvaPreCodigo + "'";

            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    PreDetalle PD = new PreDetalle();
                    PD.sPreCodigo = cEvaPreCodigo;
                    PD.nPreDetCodigo = (int)dt.Rows[i]["nEvaPreItem"];
                    PD.sPreDetDescripcon = (String)dt.Rows[i]["cEvaPreIteDescribe"];
                    PD.nEvaPerRpta = (short)dt.Rows[i]["nEvaPerRpta"];
                    PD.cEvaPerRpta = (String)dt.Rows[i]["cEvaPerRpta"];
                    APreDet.Add(PD);

                }

            }
            return APreDet;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public List<ExaProgramado> ExaPro(String cPerCodigo, String cExaTipo)
    {
        try
        {
            List<ExaProgramado> AExaPro = new List<ExaProgramado>();
            //String SQLQuery = "EXEC CnSeuss.USP_CV_ExaOnLine_Get_ExaActivo	@cPerCodigo ='" + cPerCodigo + "', @cExaTipo='" + cExaTipo + "', @bEvaDisFiltro=0";
            //String SQLQuery = "EXEC CnSeuss.USP_Get_Examen_Activo_By_PerTipo	@cPerCodigo ='" + cPerCodigo + "', @nPerRelacion=1, @cEvaCodigo='336C4577-CEF0-4A'";
            String SQLQuery = "EXEC dbo.usp_CampusVirtual_Get_ExamenActivo_By_Persona	@pcPerCodigo ='" + cPerCodigo + "'";
            
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ExaProgramado EP = new ExaProgramado();

                    if (cExaTipo == "EXA_SIMPLE")
                    {

                        EP.cEvaCodigo = (String)dt.Rows[i]["cEvaCodigo"];
                        EP.cEvaTitulo = (String)dt.Rows[i]["cEvaTitulo"];
                        EP.cAsiDescripcion = (String)dt.Rows[i]["cAsiDescripcion"];
                        EP.dEvaFecha = (DateTime)dt.Rows[i]["dEvaFecha"];
                        EP.sFecha = (String)dt.Rows[i]["Fecha"];
                        EP.sHora = (String)dt.Rows[i]["Hora"];
                        EP.nTiempo = (int)dt.Rows[i]["Tiempo"];
                    }
                    else
                    {
                        EP.cEvaCodigo = "XX";
                        EP.cEvaTitulo = ((String)dt.Rows[i]["cHelDescripcion"]).Trim();
                        EP.cAsiDescripcion = ((String)dt.Rows[i]["cAsiDescripcion"]).Trim();
                        EP.dEvaFecha = (DateTime)dt.Rows[i]["dHelFecha"];
                        EP.sFecha = "XX";
                        EP.sHora = "XX";
                        EP.nTiempo = 0;
                    }

                    AExaPro.Add(EP);
                }

            }
            return AExaPro;
        }
        catch (Exception)
        {
            
            throw;
        }
    }

    public PerUsuario PerUsu(String cPerUsuCodigo, String cPerUsuClave)
    {
        try
        {
            String SQLQuery = "SELECT P.cPerCodigo, PU.cPerUsuCodigo, PU.cPerUsuClave, P.cPerApellido + ' ' + P.cPerNombre AS cPerNombre " +
                        "FROM Persona P WITH(NOLOCK) " +
                        "	INNER JOIN PerUsuario PU WITH(NOLOCK) ON PU.cPerCodigo = P.cPerCodigo " +
                        "WHERE PU.cPerUsuCodigo = '" + cPerUsuCodigo + "' AND PU.cPerUsuClave=(SELECT dbo.SeussEncrypt('" + cPerUsuClave + "', '" + cPerUsuCodigo + "')) "; //AND " +
                        //" EXISTS(SELECT PA.cPerCodigo FROM Periodico..TB_PER_MAR_AUT_APLICATION PA WHERE PA.cPerCodigo COLLATE SQL_Latin1_General_CP1_CI_AS = PU.cPerCodigo AND PA.nMarAutEstado = 1)";

            PerUsuario PU = new PerUsuario();
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);
                if (dt.Rows.Count > 0)
                {
                    PU.cPerCodigo = (String)dt.Rows[0]["cPerCodigo"];
                    PU.cPerUsuClave = (String)dt.Rows[0]["cPerUsuClave"];
                    PU.cPerUsuCodigo = (String)dt.Rows[0]["cPerUsuCodigo"];
                    PU.cPerNombre = (String)dt.Rows[0]["cPerNombre"];
                }
                else
                {
                    PU.cPerCodigo = "";
                    PU.cPerUsuClave = "";
                    PU.cPerUsuCodigo = "";
                    PU.cPerNombre = "";
                }
            }

            return PU;
        }
        catch (Exception)
        {
            
            throw;
        }
    }

    //Para marcaciones externas
    public PerUsuario PerUsu(String cPerUsuCodigo, String cPerUsuClave, Boolean bMarcacion)
    {
        try
        {
            String SQLQuery = "SELECT P.cPerCodigo, PU.cPerUsuCodigo, PU.cPerUsuClave, P.cPerApellido + ' ' + P.cPerNombre AS cPerNombre " +
                        "FROM Persona P WITH(NOLOCK) " +
                        "	INNER JOIN PerUsuario PU WITH(NOLOCK) ON PU.cPerCodigo = P.cPerCodigo " +
                        "WHERE PU.cPerUsuCodigo = '" + cPerUsuCodigo + "' AND PU.cPerUsuClave=(SELECT dbo.SeussEncrypt('" + cPerUsuClave + "', '" + cPerUsuCodigo + "')) AND " +
            " EXISTS(SELECT PA.cPerCodigo FROM Periodico..TB_PER_MAR_AUT_APLICATION PA WHERE PA.cPerCodigo COLLATE SQL_Latin1_General_CP1_CI_AS = PU.cPerCodigo AND PA.nMarAutEstado = 1)";

            PerUsuario PU = new PerUsuario();
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);
                if (dt.Rows.Count > 0)
                //& DateTime.Now.Date.Day != 29   
                {
                    PU.cPerCodigo = (String)dt.Rows[0]["cPerCodigo"];
                    PU.cPerUsuClave = (String)dt.Rows[0]["cPerUsuClave"];
                    PU.cPerUsuCodigo = (String)dt.Rows[0]["cPerUsuCodigo"];
                    PU.cPerNombre = (String)dt.Rows[0]["cPerNombre"];
                }
                else
                {
                    PU.cPerCodigo = "";
                    PU.cPerUsuClave = "";
                    PU.cPerUsuCodigo = "";
                    PU.cPerNombre = "";
                }
            }

            return PU;
        }
        catch (Exception)
        {

            throw;
        }
    }

    //Para marcaciones externas
    public PerUsuario PerUsuExt(String cPerUsuCodigo, String cPerUsuClave, Boolean bMarcacion, String IP)
    {
        try
        {
            String SQLQuery = "SELECT P.cPerCodigo, PU.cPerUsuCodigo, PU.cPerUsuClave, P.cPerApellido + ' ' + P.cPerNombre AS cPerNombre " +
                        "FROM Persona P WITH(NOLOCK) " +
                        "	INNER JOIN PerUsuario PU WITH(NOLOCK) ON PU.cPerCodigo = P.cPerCodigo " +
                        "WHERE PU.cPerUsuCodigo = '" + cPerUsuCodigo + "' AND PU.cPerUsuClave=(SELECT dbo.SeussEncrypt('" + cPerUsuClave + "', '" + cPerUsuCodigo + "')) AND " +
            " EXISTS(SELECT PA.cPerCodigo FROM Periodico..TB_PER_MAR_AUT_APLICATION PA WHERE PA.cPerCodigo COLLATE SQL_Latin1_General_CP1_CI_AS = PU.cPerCodigo AND PA.nMarAutEstado = 1) " +
                //" AND EXISTS(SELECT * FROM Periodico..TB_EVENT_IP PA WHERE PA.IP ='" + IP + "')";
            " AND EXISTS (SELECT cPerCodigo FROM Periodico..HorAcaCntDiario PA WHERE PA.cPerCodigo COLLATE SQL_Latin1_General_CP1_CI_AS = PU.cPerCodigo AND ISNULL(mCnt,0) <> 0) ";

            PerUsuario PU = new PerUsuario();
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);
                if (dt.Rows.Count > 0)
                //& DateTime.Now.Date.Day != 29   
                {
                    PU.cPerCodigo = (String)dt.Rows[0]["cPerCodigo"];
                    PU.cPerUsuClave = (String)dt.Rows[0]["cPerUsuClave"];
                    PU.cPerUsuCodigo = (String)dt.Rows[0]["cPerUsuCodigo"];
                    PU.cPerNombre = (String)dt.Rows[0]["cPerNombre"];
                }
                else
                {
                    PU.cPerCodigo = "";
                    PU.cPerUsuClave = "";
                    PU.cPerUsuCodigo = "";
                    PU.cPerNombre = "";
                }
            }

            return PU;
        }
        catch (Exception)
        {

            throw;
        }
    }


    public int  Get_ExaPerEstado(String cEvaCodigo, String cPerCodogo)
    {
        String SQLQuery = "CnSeuss.spweb_CVExamen @nOptCodigo = 45, @cEvaCodigo ='" + cEvaCodigo + "' , @cPerCodigo = '"+ cPerCodogo +"'";
        int  nEstado = 0;
        try
        {
            using (SqlCommand CMD = new SqlCommand(SQLQuery))
            {
                DataTable dt = Get_SP_DataTable_With_Connexion(CMD, null, null, CommandType.Text);
                if (dt.Rows.Count > 0)
                {

                    nEstado = (int)dt.Rows[0][0];
                    if (nEstado != 0)
                    {
                        //Insertar Transacción de Ver Examen
                        using (clsInsert objIns = new clsInsert())
                        {
                            String cTraCodigo = clsGenerarCodigos.Get_DocCodigoNew();
                            objIns.InsertOnLineOperacion(cTraCodigo, 10, cPerCodogo, string.Format("{0:M/d/yyyy HH:mm:ss}", DateTime.Now), "Ver Examen webservice", "");
                            objIns.InsertOnLineTipo(cTraCodigo, 10, cEvaCodigo);
                        }
                    }
                }
                return nEstado;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }


    public long Ins_Query_Examen(String SQLQuery)
    {
        using (SqlCommand CMD = new SqlCommand(SQLQuery))
        {
            return Ins_SP_With_Connexion(CMD,null, null,CommandType.Text);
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