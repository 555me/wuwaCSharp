using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INotifyMonsterPerception : ISendBattleStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INotifyMonsterPerception Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	private Aki.TDConfigMgr.Action.IBattleStatePerceptionBehaviorType _PerceptionBehaviorOptionCache;

	private bool _PerceptionBehaviorOptionInited;

	public override ESetBattleStateType Type => (ESetBattleStateType)Instance.Type;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IBattleStatePerceptionBehaviorType PerceptionBehaviorOption
	{
		get
		{
			if (_PerceptionBehaviorOptionInited)
			{
				return _PerceptionBehaviorOptionCache;
			}
			_PerceptionBehaviorOptionInited = true;
			_PerceptionBehaviorOptionCache = ActionReadHelper.ReadINotifyMonsterPerception_PerceptionBehaviorOption(Instance);
			return _PerceptionBehaviorOptionCache;
		}
	}

	public static INotifyMonsterPerception Create(Aki.UniverseEditor.Interface.Fbs.Action.INotifyMonsterPerception? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INotifyMonsterPerception
		{
			Instance = instance.Value
		};
	}
}
