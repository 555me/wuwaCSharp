using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockPathT
{
	public float Height { get; set; }

	public List<IRollBlockPathNodeT> Nodes { get; set; }

	public IRollBlockPathT()
	{
		Height = 0f;
		Nodes = null;
	}
}
