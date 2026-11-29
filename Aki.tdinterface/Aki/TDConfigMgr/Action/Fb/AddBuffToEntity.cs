using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddBuffToEntity : ActionParams
{
	private IAddBuffToEntity Instance;

	private List<int>? _EntityIdsCache;

	private bool _EntityIdsInited;

	private List<long> _BuffIdsCache;

	private bool _BuffIdsInited;

	private List<long>? _PersistOnOfflineBuffIdsCache;

	private bool _PersistOnOfflineBuffIdsInited;

	public virtual int? EntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EntityId;
		}
	}

	public virtual List<int>? EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual List<long> BuffIds
	{
		get
		{
			if (_BuffIdsInited)
			{
				return _BuffIdsCache;
			}
			_BuffIdsInited = true;
			int buffIdsLength = Instance.BuffIdsLength;
			_BuffIdsCache = new List<long>(buffIdsLength);
			for (int i = 0; i < buffIdsLength; i++)
			{
				_BuffIdsCache.Add(Instance.BuffIds(i));
			}
			return _BuffIdsCache;
		}
	}

	public virtual List<long>? PersistOnOfflineBuffIds
	{
		get
		{
			if (_PersistOnOfflineBuffIdsInited)
			{
				return _PersistOnOfflineBuffIdsCache;
			}
			_PersistOnOfflineBuffIdsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int persistOnOfflineBuffIdsLength = Instance.PersistOnOfflineBuffIdsLength;
			_PersistOnOfflineBuffIdsCache = new List<long>(persistOnOfflineBuffIdsLength);
			for (int i = 0; i < persistOnOfflineBuffIdsLength; i++)
			{
				_PersistOnOfflineBuffIdsCache.Add(Instance.PersistOnOfflineBuffIds(i));
			}
			return _PersistOnOfflineBuffIdsCache;
		}
	}

	public static AddBuffToEntity Create(IAddBuffToEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddBuffToEntity
		{
			Instance = instance.Value
		};
	}
}
