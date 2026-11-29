using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterMoveToPointOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterMoveToPointOption Instance;

	public virtual EAssistCharacterMoveToPointOption Type => (EAssistCharacterMoveToPointOption)Instance.Type;

	public virtual int AssistCharacterId => Instance.AssistCharacterId;

	public static IAssistCharacterMoveToPointOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterMoveToPointOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterMoveToPointOption
		{
			Instance = instance.Value
		};
	}
}
