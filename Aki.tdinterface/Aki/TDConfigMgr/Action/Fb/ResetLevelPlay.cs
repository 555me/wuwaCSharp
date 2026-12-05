using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ResetLevelPlay : ActionParams
{
	private IResetLevelPlay Instance;

	private List<int> _ResetLevelPlayListCache;

	private bool _ResetLevelPlayListInited;

	public virtual List<int> ResetLevelPlayList
	{
		get
		{
			if (_ResetLevelPlayListInited)
			{
				return _ResetLevelPlayListCache;
			}
			_ResetLevelPlayListInited = true;
			int resetLevelPlayListLength = Instance.ResetLevelPlayListLength;
			_ResetLevelPlayListCache = new List<int>(resetLevelPlayListLength);
			for (int i = 0; i < resetLevelPlayListLength; i++)
			{
				_ResetLevelPlayListCache.Add(Instance.ResetLevelPlayList(i));
			}
			return _ResetLevelPlayListCache;
		}
	}

	public static ResetLevelPlay Create(IResetLevelPlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResetLevelPlay
		{
			Instance = instance.Value
		};
	}
}
