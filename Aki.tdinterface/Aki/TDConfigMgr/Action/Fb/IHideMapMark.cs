using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideMapMark : ToggleMapMarkState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideMapMark Instance;

	public override EMapMarkState Type => (EMapMarkState)Instance.Type;

	public virtual int MarkId => Instance.MarkId;

	public static IHideMapMark Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideMapMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideMapMark
		{
			Instance = instance.Value
		};
	}
}
