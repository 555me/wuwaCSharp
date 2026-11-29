using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IImmediateStartCondition : ISpawnMonsterStartCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IImmediateStartCondition Instance;

	public override ESpawnMonsterStartCondition Type => (ESpawnMonsterStartCondition)Instance.Type;

	public static IImmediateStartCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IImmediateStartCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IImmediateStartCondition
		{
			Instance = instance.Value
		};
	}
}
