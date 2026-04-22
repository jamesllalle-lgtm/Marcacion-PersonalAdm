using System;
using System.Collections; //
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Pregunta
/// </summary>
public class Pregunta
{
	public Pregunta()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
        PreDet = new List<PreDetalle>();
	}

    public String cEvaCodigo { get; set; }
    public String sPreCodigo { get; set; }
    public int nPreTipo { get; set; }
    public String sPreDescripcion { get; set; }
    public List<PreDetalle> PreDet { get; set; }
}