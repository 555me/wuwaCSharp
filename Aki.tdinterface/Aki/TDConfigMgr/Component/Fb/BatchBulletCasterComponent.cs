using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class BatchBulletCasterComponent : IComponentBase
{
	private IBatchBulletCasterComponent Instance;

	private List<IPosRot> _BulletListCache;

	private bool _BulletListInited;

	private List<IBatchBulletItem> _BatchListCache;

	private bool _BatchListInited;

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

	public virtual string WarningEffect => Instance.WarningEffect;

	public virtual EBatchBulletMovementType? MovementType
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EBatchBulletMovementType)Instance.MovementType;
		}
	}

	public virtual List<IPosRot> BulletList
	{
		get
		{
			if (_BulletListInited)
			{
				return _BulletListCache;
			}
			_BulletListInited = true;
			int bulletListLength = Instance.BulletListLength;
			_BulletListCache = new List<IPosRot>(bulletListLength);
			for (int i = 0; i < bulletListLength; i++)
			{
				_BulletListCache.Add(IPosRot.Create(Instance.BulletList(i)));
			}
			return _BulletListCache;
		}
	}

	public virtual List<IBatchBulletItem> BatchList
	{
		get
		{
			if (_BatchListInited)
			{
				return _BatchListCache;
			}
			_BatchListInited = true;
			int batchListLength = Instance.BatchListLength;
			_BatchListCache = new List<IBatchBulletItem>(batchListLength);
			for (int i = 0; i < batchListLength; i++)
			{
				_BatchListCache.Add(IBatchBulletItem.Create(Instance.BatchList(i)));
			}
			return _BatchListCache;
		}
	}

	public static BatchBulletCasterComponent Create(IBatchBulletCasterComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BatchBulletCasterComponent
		{
			Instance = instance.Value
		};
	}
}
