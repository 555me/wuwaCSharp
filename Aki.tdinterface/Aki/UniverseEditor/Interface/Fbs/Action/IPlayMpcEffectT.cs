using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayMpcEffectT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public TPos2Union Pos2 { get; set; }

	public List<IPostProcessVolumeCenterPositionT> Params { get; set; }

	public IPlayMpcEffectT()
	{
		Type = EEffectType.Effect;
		Path = null;
		Pos2 = null;
		Params = null;
	}
}
