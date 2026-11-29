using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeActorMPC : IModifyMaterialConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeActorMPC Instance;

	public override EModifyActorMaterialType Type => (EModifyActorMaterialType)Instance.Type;

	public virtual string MpcData => Instance.MpcData;

	public static IChangeActorMPC Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeActorMPC? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeActorMPC
		{
			Instance = instance.Value
		};
	}
}
