using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDragActor : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDragActor Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int TargetEntityId => Instance.TargetEntityId;

	public static IDragActor Create(Aki.UniverseEditor.Interface.Fbs.Action.IDragActor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDragActor
		{
			Instance = instance.Value
		};
	}
}
