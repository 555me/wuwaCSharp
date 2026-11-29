using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckMonsterBattleAttribute : ITargetBattleAttribute
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckMonsterBattleAttribute Instance;

	private IHealthAttributeToTarget? _OptionCache;

	private bool _OptionInited;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override ETargetBattleAttribute Type => (ETargetBattleAttribute)Instance.Type;

	public virtual IHealthAttributeToTarget Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IHealthAttributeToTarget.Create(Instance.Option);
			return _OptionCache;
		}
	}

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

	public static ICheckMonsterBattleAttribute Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckMonsterBattleAttribute? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckMonsterBattleAttribute
		{
			Instance = instance.Value
		};
	}
}
