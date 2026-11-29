using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterExitMoveToPoint : IAssistCharacterMoveToPointOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterExitMoveToPoint Instance;

	public override EAssistCharacterMoveToPointOption Type => (EAssistCharacterMoveToPointOption)Instance.Type;

	public override int AssistCharacterId => Instance.AssistCharacterId;

	public static IAssistCharacterExitMoveToPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterExitMoveToPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterExitMoveToPoint
		{
			Instance = instance.Value
		};
	}
}
