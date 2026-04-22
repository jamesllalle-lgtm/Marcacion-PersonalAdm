using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.VisualBasic;

/// <summary>
/// Descripción breve de clsGenerarCodigos
/// </summary>
/// 

public class clsGenerarCodigos

{
    public static string MiServidor = "SeussWeb";
    public static string cConexion = ConfigurationManager.ConnectionStrings[MiServidor].ConnectionString;

	public clsGenerarCodigos()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    public static string Get_DocCodigoNew()
    {
        // Genera el Código de Documento

        try
        {
            int Time;
            DateTime FechaActual = default(System.DateTime);
            string pcDocCodigo = string.Empty;
            String sDateFormat = string.Empty; 

            FechaActual = System.DateTime.Now;
            sDateFormat = Strings.Format(FechaActual, "MMddyyyyHHmmss");


            VBMath.Randomize();

            Time = Convert.ToInt32(Strings.Format(FechaActual, "HHmmss"));

            int nNum1 = (int)(VBMath.Rnd(Time) * 50 + 60);
            int nNum2 = (int)(VBMath.Rnd(Time) * 50 + 60);
            int nNum3 = (int)(VBMath.Rnd(Time) * 50 + 60);
            int nNum4 = (int)(VBMath.Rnd(Time) * 50 + 60);

            if (pcDocCodigo == String.Empty)
            {
                pcDocCodigo = Strings.Left(sDateFormat.Trim() + Strings.Chr(nNum1) + Strings.Chr(nNum2) + Strings.Chr(nNum3) + Strings.Chr(nNum4), 18);
            }

            pcDocCodigo.Replace("=", "i");
            pcDocCodigo.Replace(";", "i");
            pcDocCodigo.Replace("\\", "i");
            pcDocCodigo.Replace("/", "i");
            pcDocCodigo.Replace(":", "i");

            return pcDocCodigo;
        }
        catch (Exception)
        {
            throw;
        }
    }
}