using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IScaleMapData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IScaleMapData Instance;

	public virtual string Key => Instance.Key;

	public virtual float Scale => Instance.Scale;

	public static IScaleMapData Create(Aki.UniverseEditor.Interface.Fbs.Action.IScaleMapData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IScaleMapData
		{
			Instance = instance.Value
		};
	}
}
