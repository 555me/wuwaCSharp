using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFocusOnQuestMapMark : IFocusOnMapMark
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFocusOnQuestMapMark Instance;

	public override EMapMarkType Type => (EMapMarkType)Instance.Type;

	public virtual int QuestId => Instance.QuestId;

	public static IFocusOnQuestMapMark Create(Aki.UniverseEditor.Interface.Fbs.Action.IFocusOnQuestMapMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFocusOnQuestMapMark
		{
			Instance = instance.Value
		};
	}
}
