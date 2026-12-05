using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITriggerRangeStartCondition : ISpawnMonsterStartCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITriggerRangeStartCondition Instance;

	public override ESpawnMonsterStartCondition Type => (ESpawnMonsterStartCondition)Instance.Type;

	public virtual int Range => Instance.Range;

	public static ITriggerRangeStartCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ITriggerRangeStartCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggerRangeStartCondition
		{
			Instance = instance.Value
		};
	}
}
