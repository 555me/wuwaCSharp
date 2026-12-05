using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterMoveType Instance;

	public virtual EAssistCharacterMoveType Type => (EAssistCharacterMoveType)Instance.Type;

	public static IAssistCharacterMoveType Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterMoveType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterMoveType
		{
			Instance = instance.Value
		};
	}
}
