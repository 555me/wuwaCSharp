using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableAlertAreaDungeonCondition : IDisableAlertAreaCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableAlertAreaDungeonCondition Instance;

	public override EDisableAlertAreaCondition Type => (EDisableAlertAreaCondition)Instance.Type;

	public virtual int RelatedDungeonId => Instance.RelatedDungeonId;

	public static IDisableAlertAreaDungeonCondition Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableAlertAreaDungeonCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableAlertAreaDungeonCondition
		{
			Instance = instance.Value
		};
	}
}
