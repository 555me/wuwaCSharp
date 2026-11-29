using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDetectBattleTag : IDetectBattleStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleTag Instance;

	private IDetectBattleMonsterOnGround? _TagOptionCache;

	private bool _TagOptionInited;

	public override EDetectBattleConditionType Type => (EDetectBattleConditionType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual IDetectBattleMonsterOnGround TagOption
	{
		get
		{
			if (_TagOptionInited)
			{
				return _TagOptionCache;
			}
			_TagOptionInited = true;
			_TagOptionCache = IDetectBattleMonsterOnGround.Create(Instance.TagOption);
			return _TagOptionCache;
		}
	}

	public virtual float MaxWaitTime => Instance.MaxWaitTime;

	public static IDetectBattleTag Create(Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDetectBattleTag
		{
			Instance = instance.Value
		};
	}
}
