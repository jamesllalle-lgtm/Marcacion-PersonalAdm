using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Examen
/// </summary>

[Serializable]
public class Examen
{
	public Examen()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//
        Pre = new List<Pregunta>();
	}

    public String cEvaCodigo { get; set; }
    public String cEvaDescripcion { get; set; }
    public String cPerCodigo { get; set; }
    public String cPerNombre { get; set; }
    public int nTiempo { get; set; }
    public DateTime dFecha { get; set; }
    public DateTime dFecServer { get; set; }
    public int nResTiempo { get; set; }
    public List<Pregunta> Pre { get; set; }
}