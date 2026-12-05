using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddBuffToFollowShooter : ActionParams
{
	private IAddBuffToFollowShooter Instance;

	private List<long> _BuffIdsCache;

	private bool _BuffIdsInited;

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

	public virtual int? FollowShooterId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FollowShooterId;
		}
	}

	public static AddBuffToFollowShooter Create(IAddBuffToFollowShooter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddBuffToFollowShooter
		{
			Instance = instance.Value
		};
	}
}
