using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableMapMark : ToggleMapMarkState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableMapMark Instance;

	public override EMapMarkState Type => (EMapMarkState)Instance.Type;

	public virtual int MarkId => Instance.MarkId;

	public static IDisableMapMark Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableMapMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableMapMark
		{
			Instance = instance.Value
		};
	}
}
