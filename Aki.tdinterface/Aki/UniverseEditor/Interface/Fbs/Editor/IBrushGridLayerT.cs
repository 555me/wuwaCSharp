using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBrushGridLayerT
{
	public string Name { get; set; }

	public List<IVector2T> Cells { get; set; }

	public IBrushGridLayerT()
	{
		Name = null;
		Cells = null;
	}
}
