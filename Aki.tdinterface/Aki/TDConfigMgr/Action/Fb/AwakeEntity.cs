using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AwakeEntity : ActionParams
{
	private IAwakeEntity Instance;

	private Aki.TDConfigMgr.Action.IAwakePosType _PositionCache;

	private bool _PositionInited;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public virtual Aki.TDConfigMgr.Action.IAwakePosType Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			_PositionCache = ActionReadHelper.ReadAwakeEntity_Position(Instance);
			return _PositionCache;
		}
	}

	public virtual bool? IsSnap
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsSnap;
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

	public static AwakeEntity Create(IAwakeEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AwakeEntity
		{
			Instance = instance.Value
		};
	}
}
