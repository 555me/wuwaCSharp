using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbChangeBoardCard : IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbChangeBoardCard Instance;

	private List<int>? _BoardPosIndexListCache;

	private bool _BoardPosIndexListInited;

	public override EBvbPlayerOperationType Type => (EBvbPlayerOperationType)Instance.Type;

	public virtual int? BoardPosIndex
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.BoardPosIndex;
		}
	}

	public virtual List<int>? BoardPosIndexList
	{
		get
		{
			if (_BoardPosIndexListInited)
			{
				return _BoardPosIndexListCache;
			}
			_BoardPosIndexListInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int boardPosIndexListLength = Instance.BoardPosIndexListLength;
			_BoardPosIndexListCache = new List<int>(boardPosIndexListLength);
			for (int i = 0; i < boardPosIndexListLength; i++)
			{
				_BoardPosIndexListCache.Add(Instance.BoardPosIndexList(i));
			}
			return _BoardPosIndexListCache;
		}
	}

	public static IBvbChangeBoardCard Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbChangeBoardCard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbChangeBoardCard
		{
			Instance = instance.Value
		};
	}
}
