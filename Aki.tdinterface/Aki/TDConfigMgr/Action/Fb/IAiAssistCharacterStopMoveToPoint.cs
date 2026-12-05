using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAiAssistCharacterStopMoveToPoint : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAiAssistCharacterStopMoveToPoint Instance;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual int AssistCharacterId => Instance.AssistCharacterId;

	public static IAiAssistCharacterStopMoveToPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IAiAssistCharacterStopMoveToPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAiAssistCharacterStopMoveToPoint
		{
			Instance = instance.Value
		};
	}
}
