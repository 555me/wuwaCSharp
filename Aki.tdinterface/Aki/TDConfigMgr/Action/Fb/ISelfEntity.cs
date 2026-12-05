using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISelfEntity : ITargetEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISelfEntity Instance;

	public override ETargetEntityType Type => (ETargetEntityType)Instance.Type;

	public static ISelfEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.ISelfEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISelfEntity
		{
			Instance = instance.Value
		};
	}
}
