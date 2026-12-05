using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddBuffToPlayer : ActionParams
{
	private IAddBuffToPlayer Instance;

	private List<long> _BuffIdsCache;

	private bool _BuffIdsInited;

	private List<long>? _PersistOnDestroyBuffIdsCache;

	private bool _PersistOnDestroyBuffIdsInited;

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

	public virtual List<long>? PersistOnDestroyBuffIds
	{
		get
		{
			if (_PersistOnDestroyBuffIdsInited)
			{
				return _PersistOnDestroyBuffIdsCache;
			}
			_PersistOnDestroyBuffIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int persistOnDestroyBuffIdsLength = Instance.PersistOnDestroyBuffIdsLength;
			_PersistOnDestroyBuffIdsCache = new List<long>(persistOnDestroyBuffIdsLength);
			for (int i = 0; i < persistOnDestroyBuffIdsLength; i++)
			{
				_PersistOnDestroyBuffIdsCache.Add(Instance.PersistOnDestroyBuffIds(i));
			}
			return _PersistOnDestroyBuffIdsCache;
		}
	}

	public static AddBuffToPlayer Create(IAddBuffToPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddBuffToPlayer
		{
			Instance = instance.Value
		};
	}
}
