using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITriggeredEntity : ITargetEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITriggeredEntity Instance;

	public override ETargetEntityType Type => (ETargetEntityType)Instance.Type;

	public static ITriggeredEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.ITriggeredEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggeredEntity
		{
			Instance = instance.Value
		};
	}
}
