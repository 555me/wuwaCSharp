using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICharacterLookAtEntityData : ICharacterLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtEntityData Instance;

	public override ECharacterLookAt Type => (ECharacterLookAt)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ICharacterLookAtEntityData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICharacterLookAtEntityData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterLookAtEntityData
		{
			Instance = instance.Value
		};
	}
}
