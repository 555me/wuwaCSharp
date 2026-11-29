using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITowardEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITowardEntityConfig Instance;

	public virtual string ReferenceActorKey => Instance.ReferenceActorKey;

	public virtual int TargetEntityId => Instance.TargetEntityId;

	public static ITowardEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITowardEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITowardEntityConfig
		{
			Instance = instance.Value
		};
	}
}
