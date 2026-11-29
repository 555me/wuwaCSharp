using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterMoveToPoint : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterMoveToPoint Instance;

	private Aki.TDConfigMgr.Action.IAssistCharacterMoveType _MoveTypeCache;

	private bool _MoveTypeInited;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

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
			_MoveTypeCache = ActionReadHelper.ReadIAssistCharacterMoveToPoint_MoveType(Instance);
			return _MoveTypeCache;
		}
	}

	public static IAssistCharacterMoveToPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterMoveToPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterMoveToPoint
		{
			Instance = instance.Value
		};
	}
}
