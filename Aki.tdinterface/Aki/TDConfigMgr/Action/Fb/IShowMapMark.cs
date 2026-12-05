using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowMapMark : ToggleMapMarkState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowMapMark Instance;

	public override EMapMarkState Type => (EMapMarkState)Instance.Type;

	public virtual int MarkId => Instance.MarkId;

	public virtual bool? IsFocusOnFirstShow
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsFocusOnFirstShow;
		}
	}

	public static IShowMapMark Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowMapMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowMapMark
		{
			Instance = instance.Value
		};
	}
}
