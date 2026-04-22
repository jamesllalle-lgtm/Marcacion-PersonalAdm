using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;

[WebService(Namespace = "http://localhost/WebServise",Name="wsExamenOL",Description="Examen en Línea")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que este servicio Web se llame desde un script, mediante ASP.NET AJAX, quite el comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]

public class Service : System.Web.Services.WebService
{
    public Service () {

        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }


    [WebMethod(MessageName = "Examen_en_Linea_SEUSS")] //Se puede utilizar MessageName para diferenciar los métoso sobregargados
    public Examen Get_Examen(String cEvaCodigo, String cPerCodigo)
    {
        try
        {
            Examen Exa = new Examen();
            using (clsExaProceso ExaPro = new clsExaProceso())
            {
                Exa = ExaPro.Exam(cEvaCodigo);
                List<Pregunta> APre = ExaPro.Preg(cEvaCodigo);
                foreach (Pregunta Pre in APre)
                {
                    List<PreDetalle> APreDet = ExaPro.PreDet(Pre.sPreCodigo,cPerCodigo);
                    Pre.PreDet = APreDet;
                }
                Exa.Pre = APre;
            }

            return Exa;
        }
        catch (Exception)
        {
            throw;
        }
    }
    [WebMethod(MessageName="Examen_Programado")]
    public List<ExaProgramado> Get_ExaProgramado(String cPerCodigo, String cExaTipo)
    {
        try
        {
            
            using(clsExaProceso ExaPro = new clsExaProceso())
            {
                List<ExaProgramado> EP = ExaPro.ExaPro(cPerCodigo, cExaTipo);
                return EP;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName="Login_Usuario")]
    public PerUsuario Get_Usuario(String cPerUsuCodigo, String cPerUsuClave)
    {
        try
        {

            using (clsExaProceso ExaPro = new clsExaProceso())
            {
                String sIp = HttpContext.Current.Request.UserHostAddress;
                ExaPro.Ins_Query_Examen("INSERT INTO Periodico..AccesIP(cIP, cUserCode) VALUES('" + sIp + "', '" + cPerUsuCodigo + "')");

                //if (sIp != "192.168.13.25" & sIp != "128.1.2.95")
                //{
                //    cPerUsuCodigo = String.Empty;
                //    cPerUsuClave = string.Empty;
                //}

                PerUsuario PU = ExaPro.PerUsu(cPerUsuCodigo,cPerUsuClave);
                return PU;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName = "Ins_Query")]
    public long  Ins_Query(string SQLQuery, String Key)
    {
        try
        {
            using (clsExaProceso ExaPro = new clsExaProceso())
            {
             return   ExaPro.Ins_Query_Examen(SQLQuery);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName = "Ins_PerSysHabilita")]
    public long Ins_PerSysHabilita(String cPerCodigo, int nSysCodigo, int nPerSysHabEstado, String cPerSysHabObsv)
    {
        try
        {
            using (clsInsert Ins= new clsInsert())
            {
                return Ins.Ins_PerSysHabilita(cPerCodigo, nSysCodigo, nPerSysHabEstado, cPerSysHabObsv);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName = "Upd_PerExamen")]
    public long Upd_PerExamen(String cPerCodigo, String cEvaCodigo, int nEvaPerIntento)
    {
        try
        {
            using (clsInsert Ins = new clsInsert())
            {
                return Ins.Upd_Cam_PerEvaluacion(cPerCodigo, cEvaCodigo, nEvaPerIntento);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName="Exa_Estado")]
    public int Get_ExaEstado(String cPerCodigo, String cEvaCodigo)
    {
        try
        {
            using (clsExaProceso Exa = new clsExaProceso())
            {
                return Exa.Get_ExaPerEstado(cEvaCodigo, cPerCodigo);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName = "moodle_Test")]
    public long MoodleTest(String name)
    {
        try
        {
            using (clsInsert Ins = new clsInsert())
            {
                Ins.TestMoodle(name);
                return 100;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }


    //STRINGS GENERICOS

    [WebMethod(MessageName = "Version")]
    public String Get_Exa_Version()
    {
        String sVersion = "WinExaSEUSS_1.0.0.0.3";
        String sDesRuta = "http://campus.uss.edu.pe/NewCampus/ExaOnLine.Rar";

        return sVersion + "*" + sDesRuta;
    }

    [WebMethod(MessageName = "ApagarFinExamen")]
    public String Get_Exa_Apagar_Fin()
    {
        return "True";
    }

    [WebMethod(MessageName = "Descarga_Ruta")]
    public String Get_Exa_Des_Ruta()
    {
        return "www.uss.edu.pe";
    }

    [WebMethod(MessageName = "Server_Hora")]
    public String Get_Server_Hora()
    {
        DateTime dFechaHora;
        String sHoraFinal = String.Empty;
        String sHora;
        String sMinuto;
        String sSegundo;

        dFechaHora = DateTime.Now;

        sHora = Microsoft.VisualBasic.Strings.Right("0" + Convert.ToString(dFechaHora.Hour),2) ;
        sMinuto = Microsoft.VisualBasic.Strings.Right("0" + Convert.ToString(dFechaHora.Minute), 2);
        sSegundo = Microsoft.VisualBasic.Strings.Right("0" + Convert.ToString(dFechaHora.Second), 2);

        sHoraFinal = sHora + ":" + sMinuto + ":" + sSegundo;

        return sHoraFinal;
    }
}