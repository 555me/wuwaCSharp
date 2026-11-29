using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAiAssistCharacterMoveToPoint : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAiAssistCharacterMoveToPoint Instance;

	private Aki.TDConfigMgr.Action.IAssistCharacterMoveType _MoveTypeCache;

	private bool _MoveTypeInited;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual int AssistCharacterId => Instance.AssistCharacterId;

	public virtual Aki.TDConfigMgr.Action.IAssistCharacterMoveType MoveType
	{
		get
		{
			if (_MoveTypeInited)
			{
				return _MoveTypeCache;
			}
			_MoveTypeInited = true;
			_MoveTypeCache = ActionReadHelper.ReadIAiAssistCharacterMoveToPoint_MoveType(Instance);
			return _MoveTypeCache;
		}
	}

	public virtual int Timeout => Instance.Timeout;

	public static IAiAssistCharacterMoveToPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IAiAssistCharacterMoveToPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAiAssistCharacterMoveToPoint
		{
			Instance = instance.Value
		};
	}
}
