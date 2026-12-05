using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomBatchPoolRefresh : IEntityBatchRefreshMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IRandomBatchPoolRefresh? FbInstance;

	protected new IRandomBatchPoolRefresh_SetValue? PocoInterface;

	private List<IEntityListBatch> _EntityBatchesCache;

	private bool _EntityBatchesInited;

	public override EEntityBatchRefreshMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityBatchRefreshMode.SequenceBatch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override List<IEntityListBatch> EntityBatches
	{
		get
		{
			if (_EntityBatchesInited)
			{
				return _EntityBatchesCache;
			}
			_EntityBatchesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityListBatch> entityBatches = FbInstance.EntityBatches;
				if (entityBatches != null)
				{
					_EntityBatchesCache = new List<IEntityListBatch>(entityBatches.Count);
					for (int i = 0; i < entityBatches.Count; i++)
					{
						_EntityBatchesCache.Add(IEntityListBatch.Create(entityBatches[i]));
					}
				}
			}
			else
			{
				_EntityBatchesCache = PocoInterface?.EntityBatches;
			}
			return _EntityBatchesCache;
		}
		set
		{
			GetOrCreatePoco().EntityBatches = value;
			_EntityBatchesInited = false;
		}
	}

	public virtual bool? IsRestartAfterAllBatchesFinished
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRestartAfterAllBatchesFinished;
			}
			return PocoInterface?.IsRestartAfterAllBatchesFinished;
		}
		set
		{
			GetOrCreatePoco().IsRestartAfterAllBatchesFinished = value;
		}
	}

	private IRandomBatchPoolRefresh_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomBatchPoolRefresh 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomBatchPoolRefresh_SetValue());
	}

	public static IRandomBatchPoolRefresh Create(Aki.TDConfigMgr.Component.Fb.IRandomBatchPoolRefresh? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomBatchPoolRefresh
		{
			FbInstance = instance
		};
	}

	public static IRandomBatchPoolRefresh CreateFromSetValue(IRandomBatchPoolRefresh_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomBatchPoolRefresh
		{
			PocoInterface = value
		};
	}

	public new IRandomBatchPoolRefresh_SetValue ToSetValue()
	{
		return new IRandomBatchPoolRefresh_SetValue
		{
			Type = Type,
			EntityBatches = EntityBatches,
			IsRestartAfterAllBatchesFinished = IsRestartAfterAllBatchesFinished
		};
	}
}
