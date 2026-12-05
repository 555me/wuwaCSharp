using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityGroupComponent : IComponentBase
{
	private IEntityGroupComponent Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	private List<IEntityStateTrigger> _StateTriggersCache;

	private bool _StateTriggersInited;

	private IFinishStateTrigger? _FinishStateCache;

	private bool _FinishStateInited;

	private IFailureStateTrigger? _FailureStateCache;

	private bool _FailureStateInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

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

	public virtual List<IEntityStateTrigger> StateTriggers
	{
		get
		{
			if (_StateTriggersInited)
			{
				return _StateTriggersCache;
			}
			_StateTriggersInited = true;
			int stateTriggersLength = Instance.StateTriggersLength;
			_StateTriggersCache = new List<IEntityStateTrigger>(stateTriggersLength);
			for (int i = 0; i < stateTriggersLength; i++)
			{
				_StateTriggersCache.Add(IEntityStateTrigger.Create(Instance.StateTriggers(i)));
			}
			return _StateTriggersCache;
		}
	}

	public virtual IFinishStateTrigger FinishState
	{
		get
		{
			if (_FinishStateInited)
			{
				return _FinishStateCache;
			}
			_FinishStateInited = true;
			_FinishStateCache = IFinishStateTrigger.Create(Instance.FinishState);
			return _FinishStateCache;
		}
	}

	public virtual IFailureStateTrigger? FailureState
	{
		get
		{
			if (_FailureStateInited)
			{
				return _FailureStateCache;
			}
			_FailureStateInited = true;
			_FailureStateCache = IFailureStateTrigger.Create(Instance.FailureState);
			return _FailureStateCache;
		}
	}

	public static EntityGroupComponent Create(IEntityGroupComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityGroupComponent
		{
			Instance = instance.Value
		};
	}
}
