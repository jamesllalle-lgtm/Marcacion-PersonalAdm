using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de AsiRegistro
/// </summary>
public class Asistencia
{
	public Asistencia()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    public String sVariable { get; set; }
    public long nEventLogIdn { get; set; }
    public long nDateTime { get; set; }
    public long nReaderIdn { get; set; }
    public long nEventIdn { get; set; }
    public long nUserID { get; set; }
    public long nIsLog { get; set; }
    public long nTNAEvent { get; set; }
    public long nIsUseTA { get; set; }
    public long nType { get; set; }
    public Int16 nSedCodigo { get; set; }
    public String sUserName { get; set; }
    public String sUserID { get; set; }
    public String sEmail { get; set; }
    public String sIP { get; set; }
    public String sMAC { get; set; }
    public String dFecRegistro { get; set; }
}