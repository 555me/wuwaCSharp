using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFocusOnCustomMapMark : IFocusOnMapMark
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFocusOnCustomMapMark Instance;

	public override EMapMarkType Type => (EMapMarkType)Instance.Type;

	public virtual int MarkId => Instance.MarkId;

	public static IFocusOnCustomMapMark Create(Aki.UniverseEditor.Interface.Fbs.Action.IFocusOnCustomMapMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFocusOnCustomMapMark
		{
			Instance = instance.Value
		};
	}
}
