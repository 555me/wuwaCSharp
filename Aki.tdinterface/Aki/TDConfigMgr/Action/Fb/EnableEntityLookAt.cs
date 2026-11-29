using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableEntityLookAt : ActionParams
{
	private IEnableEntityLookAt Instance;

	private Aki.TDConfigMgr.Action.IDefaultLookAtType _DefaultLookAtTypeCache;

	private bool _DefaultLookAtTypeInited;

	private ICheckFlowLookAt? _OverrideLookAtTypeCache;

	private bool _OverrideLookAtTypeInited;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public virtual string Key => Instance.Key;

	public virtual Aki.TDConfigMgr.Action.IDefaultLookAtType DefaultLookAtType
	{
		get
		{
			if (_DefaultLookAtTypeInited)
			{
				return _DefaultLookAtTypeCache;
			}
			_DefaultLookAtTypeInited = true;
			_DefaultLookAtTypeCache = ActionReadHelper.ReadEnableEntityLookAt_DefaultLookAtType(Instance);
			return _DefaultLookAtTypeCache;
		}
	}

	public virtual ICheckFlowLookAt? OverrideLookAtType
	{
		get
		{
			if (_OverrideLookAtTypeInited)
			{
				return _OverrideLookAtTypeCache;
			}
			_OverrideLookAtTypeInited = true;
			_OverrideLookAtTypeCache = ICheckFlowLookAt.Create(Instance.OverrideLookAtType);
			return _OverrideLookAtTypeCache;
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

	public static EnableEntityLookAt Create(IEnableEntityLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableEntityLookAt
		{
			Instance = instance.Value
		};
	}
}
