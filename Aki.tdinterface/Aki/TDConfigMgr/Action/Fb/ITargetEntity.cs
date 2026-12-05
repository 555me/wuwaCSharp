using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITargetEntity : ITargetEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITargetEntity Instance;

	public override ETargetEntityType Type => (ETargetEntityType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ITargetEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.ITargetEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetEntity
		{
			Instance = instance.Value
		};
	}
}
