using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadPhantomCharacterForSkill : IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadPhantomCharacterForSkill Instance;

	public override EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IPreloadPhantomCharacterForSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadPhantomCharacterForSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadPhantomCharacterForSkill
		{
			Instance = instance.Value
		};
	}
}
