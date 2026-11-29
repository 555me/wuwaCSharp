using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IColorMapDataT
{
	public string Key { get; set; }

	public IColorT Color { get; set; }

	public IColorMapDataT()
	{
		Key = null;
		Color = null;
	}
}
