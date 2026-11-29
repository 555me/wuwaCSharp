using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterStopMoveToPoint : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterStopMoveToPoint Instance;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int AssistCharacterId => Instance.AssistCharacterId;

	public static IAssistCharacterStopMoveToPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterStopMoveToPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterStopMoveToPoint
		{
			Instance = instance.Value
		};
	}
}
