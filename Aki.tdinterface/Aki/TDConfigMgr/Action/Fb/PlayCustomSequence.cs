using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayCustomSequence : ActionParams
{
	private IPlayCustomSequence Instance;

	private List<int> _WhoIdsCache;

	private bool _WhoIdsInited;

	public virtual int CustomSeqId => Instance.CustomSeqId;

	public virtual List<int> WhoIds
	{
		get
		{
			if (_WhoIdsInited)
			{
				return _WhoIdsCache;
			}
			_WhoIdsInited = true;
			int whoIdsLength = Instance.WhoIdsLength;
			_WhoIdsCache = new List<int>(whoIdsLength);
			for (int i = 0; i < whoIdsLength; i++)
			{
				_WhoIdsCache.Add(Instance.WhoIds(i));
			}
			return _WhoIdsCache;
		}
	}

	public virtual bool? ResetCamera
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ResetCamera;
		}
	}

	public static PlayCustomSequence Create(IPlayCustomSequence? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayCustomSequence
		{
			Instance = instance.Value
		};
	}
}
