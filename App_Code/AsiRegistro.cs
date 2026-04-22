using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Descripción breve de AsiRegistro
/// </summary>
[WebService(Namespace = "http://campus.uss.edu.pe", Name = "wsAsiRegistro", Description = "Registro de asistencias")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class AsiRegistro : System.Web.Services.WebService {

    public AsiRegistro () {

        //Elimine la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    [WebMethod(MessageName = "Login_Usuario_AP")]
    public PerUsuario Get_Usuario_AP(String cPerUsuCodigo, String cPerUsuClave, String sHostName)
    {
        try
        {

            using (clsExaProceso ExaPro = new clsExaProceso())
            {
                String sIp = HttpContext.Current.Request.UserHostAddress;
                
                ExaPro.Ins_Query_Examen("INSERT INTO Periodico..AccesIP(cIP, cType, cUserCode, sHostName) VALUES('" + sIp + "', 'AsiRegistro_P' , '" + cPerUsuCodigo + "', '"+sHostName +"')");

                //if (sIp != "192.168.13.25")
                //{
                //    cPerUsuCodigo = String.Empty;
                //    cPerUsuClave = string.Empty;
                //}

                PerUsuario PU = ExaPro.PerUsu(cPerUsuCodigo, cPerUsuClave,true);
                return PU;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName = "Login_Usuario_APExt")]
    public PerUsuario Get_Usuario_APExt(String cPerUsuCodigo, String cPerUsuClave, String sHostName, String IP)
    {
        try
        {

            using (clsExaProceso ExaPro = new clsExaProceso())
            {
                String sIp = HttpContext.Current.Request.UserHostAddress;

                ExaPro.Ins_Query_Examen("INSERT INTO Periodico..AccesIP(cIP, cType, cUserCode, sHostName) VALUES('" + sIp + "', 'AsiRegistro_P' , '" + cPerUsuCodigo + "', '" + sHostName + "')");

                //if (sIp != "192.168.13.25")
                //{
                //    cPerUsuCodigo = String.Empty;
                //    cPerUsuClave = string.Empty;
                //}

                PerUsuario PU = ExaPro.PerUsuExt(cPerUsuCodigo, cPerUsuClave, true, IP );
                return PU;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod(MessageName = "Asistencias")]
    public List<Asistencia> ObtenerAsiRegistro(String cPerCodigo)
    {
        using (clsAsiRegistro objAsi = new clsAsiRegistro())
        {
            return objAsi.Asistencia(cPerCodigo);
        }
    }

    [WebMethod(MessageName = "Set_Asistencias")]
    public List<Asistencia> Set_AsiRegistro(Asistencia Asi, String cPerCodigo)
    {
        using (clsAsiRegistro objAsi = new clsAsiRegistro())
        {
            //String sIp = HttpContext.Current.Request.UserHostAddress;
            //Asi.sIP = sIp;

            return objAsi.Set_Marcacion(Asi,cPerCodigo);
        }
    }

    [WebMethod(MessageName = "Set_AsiRegistro_Ext")]
    public List<Asistencia> Set_AsiRegistro_Ext(Asistencia Asi, String cPerCodigo)
    {
        using (clsAsiRegistro objAsi = new clsAsiRegistro())
        {
            //String sIp = HttpContext.Current.Request.UserHostAddress;
            //Asi.sIP = sIp;

            return objAsi.Set_Marcacion_Ext(Asi, cPerCodigo);
        }
    }
    [WebMethod(MessageName = "Horario")]
    public List<Horario> ObtenerAsiHorario(String cPerCodigo)
    {
        using (clsAsiRegistro objAsi = new clsAsiRegistro())
        {
            return objAsi.Horario(cPerCodigo);
        }
    }

    [WebMethod(MessageName = "Version")]
    public String Get_Exa_Version()
    {
        String sVersion = "ASISTENCIA_SEUSS_1.0.0.0.1";
        String sDesRuta = "https://campus.uss.edu.pe/NewCampus/RegAsistencia.Rar";

        return sVersion + "*" + sDesRuta;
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

        sHora = Microsoft.VisualBasic.Strings.Right("0" + Convert.ToString(dFechaHora.Hour), 2);
        sMinuto = Microsoft.VisualBasic.Strings.Right("0" + Convert.ToString(dFechaHora.Minute), 2);
        sSegundo = Microsoft.VisualBasic.Strings.Right("0" + Convert.ToString(dFechaHora.Second), 2);

        sHoraFinal = sHora + ":" + sMinuto + ":" + sSegundo;

        return sHoraFinal;
    }


    [WebMethod(MessageName = "Set_AsiTest")]
    public String Set_AsiRegTest()
    {
        using (clsAsiRegistro objAsi = new clsAsiRegistro())
        {
            //String sIp = HttpContext.Current.Request.UserHostAddress;
            //Asi.sIP = sIp;
            Asistencia objA = new Asistencia();

            objA.dFecRegistro = DateTime.Now.ToString()  ;
            objA.nDateTime = 0;
            objA.nEventIdn = 0;
            //objA.nEventLogIdn = 0;
            objA.nIsLog = 0;
            objA.nIsUseTA = 0;
            objA.nReaderIdn = 0;
            objA.nSedCodigo = 0;
            objA.nTNAEvent = 0;
            objA.nType = 0;
            objA.nUserID = 0;
            objA.sEmail = "1000000035";
            objA.sUserID = "1000000035"; 
            objA.sIP = "fe80::d172:5ad4:9ef:780b%20-.-fe80::5d0d:48ff:48a9:991a%16-.-fe80::55c8:629d:ec1:d76b%29-.-192.168.56.1-.-192.168.1.2-.-172.23.0.1-.-";
            objA.sMAC = "01-ADMINIST";
            objA.sUserName = "BARAHONA SANCHEZ JUAN"; 

            objAsi.Set_Marcacion(objA, objA.sEmail);

            return "Hello";
        }
    }
}
