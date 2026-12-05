using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExhibitEffectT
{
	public string Path { get; set; }

	public float Scale { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IExhibitEffectT()
	{
		Path = null;
		Scale = 0f;
		Offset = null;
	}
}
