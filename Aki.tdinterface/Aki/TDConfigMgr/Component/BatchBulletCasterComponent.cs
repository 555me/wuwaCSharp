using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class BatchBulletCasterComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.BatchBulletCasterComponent? FbInstance;

	protected new BatchBulletCasterComponent_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.IPosRot> _BulletListCache;

	private bool _BulletListInited;

	private List<IBatchBulletItem> _BatchListCache;

	private bool _BatchListInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual string WarningEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WarningEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.WarningEffect;
		}
		set
		{
			GetOrCreatePoco().WarningEffect = value;
		}
	}

	public virtual EBatchBulletMovementType? MovementType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MovementType;
			}
			return PocoInterface?.MovementType;
		}
		set
		{
			GetOrCreatePoco().MovementType = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.IPosRot> BulletList
	{
		get
		{
			if (_BulletListInited)
			{
				return _BulletListCache;
			}
			_BulletListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IPosRot> bulletList = FbInstance.BulletList;
				if (bulletList != null)
				{
					_BulletListCache = new List<Aki.TDConfigMgr.Action.IPosRot>(bulletList.Count);
					for (int i = 0; i < bulletList.Count; i++)
					{
						_BulletListCache.Add(Aki.TDConfigMgr.Action.IPosRot.Create(bulletList[i]));
					}
				}
			}
			else
			{
				_BulletListCache = PocoInterface?.BulletList;
			}
			return _BulletListCache;
		}
		set
		{
			GetOrCreatePoco().BulletList = value;
			_BulletListInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IBatchBulletItem> batchList = FbInstance.BatchList;
				if (batchList != null)
				{
					_BatchListCache = new List<IBatchBulletItem>(batchList.Count);
					for (int i = 0; i < batchList.Count; i++)
					{
						_BatchListCache.Add(IBatchBulletItem.Create(batchList[i]));
					}
				}
			}
			else
			{
				_BatchListCache = PocoInterface?.BatchList;
			}
			return _BatchListCache;
		}
		set
		{
			GetOrCreatePoco().BatchList = value;
			_BatchListInited = false;
		}
	}

	private BatchBulletCasterComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BatchBulletCasterComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BatchBulletCasterComponent_SetValue());
	}

	public static BatchBulletCasterComponent Create(Aki.TDConfigMgr.Component.Fb.BatchBulletCasterComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BatchBulletCasterComponent
		{
			FbInstance = instance
		};
	}

	public static BatchBulletCasterComponent CreateFromSetValue(BatchBulletCasterComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BatchBulletCasterComponent
		{
			PocoInterface = value
		};
	}

	public new BatchBulletCasterComponent_SetValue ToSetValue()
	{
		return new BatchBulletCasterComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			WarningEffect = WarningEffect,
			MovementType = MovementType,
			BulletList = BulletList,
			BatchList = BatchList
		};
	}
}
