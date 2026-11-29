using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICharacterGroupNew
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICharacterGroupNew Instance;

	public virtual int CharacterId => Instance.CharacterId;

	public virtual bool IsAiCharacter => Instance.IsAiCharacter;

	public static ICharacterGroupNew Create(Aki.UniverseEditor.Interface.Fbs.Action.ICharacterGroupNew? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICharacterGroupNew
		{
			Instance = instance.Value
		};
	}
}
