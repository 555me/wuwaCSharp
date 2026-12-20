using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAssistCharacterEnterMoveToPoint : IAssistCharacterMoveToPointOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterEnterMoveToPoint Instance;

	private Aki.TDConfigMgr.Action.IAssistCharacterMoveType _MoveTypeCache;

	private bool _MoveTypeInited;

	public override EAssistCharacterMoveToPointOption Type => (EAssistCharacterMoveToPointOption)Instance.Type;

	public override int AssistCharacterId => Instance.AssistCharacterId;

	public virtual Aki.TDConfigMgr.Action.IAssistCharacterMoveType MoveType
	{
		get
		{
			if (_MoveTypeInited)
			{
				return _MoveTypeCache;
			}
			_MoveTypeInited = true;
			_MoveTypeCache = ActionReadHelper.ReadIAssistCharacterEnterMoveToPoint_MoveType(Instance);
			return _MoveTypeCache;
		}
	}

	public virtual int Timeout => Instance.Timeout;

	public static IAssistCharacterEnterMoveToPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IAssistCharacterEnterMoveToPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAssistCharacterEnterMoveToPoint
		{
			Instance = instance.Value
		};
	}
}
