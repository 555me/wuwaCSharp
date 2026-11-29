using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityModelT
{
	public string BluePrintId { get; set; }

	public string BluePrintClass { get; set; }

	public string MeshPath { get; set; }

	public string AnimPath { get; set; }

	public List<string> Materials { get; set; }

	public IEntityModelT()
	{
		BluePrintId = null;
		BluePrintClass = null;
		MeshPath = null;
		AnimPath = null;
		Materials = null;
	}
}
