using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de PreDetalle
/// </summary>
public class PreDetalle
{
	public PreDetalle()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}
    public String sPreCodigo { get; set; }
    public int nPreDetCodigo { get; set; }
    public String sPreDetDescripcon { get; set; }
    public int nEvaPerRpta { get; set; }
    public String cEvaPerRpta { get; set; }
    public int nPreDetValor { get; set; }
}