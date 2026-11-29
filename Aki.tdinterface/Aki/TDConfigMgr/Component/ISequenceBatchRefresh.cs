using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISequenceBatchRefresh : IEntityBatchRefreshMode
{
	protected new Aki.TDConfigMgr.Component.Fb.ISequenceBatchRefresh? FbInstance;

	protected new ISequenceBatchRefresh_SetValue? PocoInterface;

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

	private ISequenceBatchRefresh_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISequenceBatchRefresh 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISequenceBatchRefresh_SetValue());
	}

	public static ISequenceBatchRefresh Create(Aki.TDConfigMgr.Component.Fb.ISequenceBatchRefresh? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISequenceBatchRefresh
		{
			FbInstance = instance
		};
	}

	public static ISequenceBatchRefresh CreateFromSetValue(ISequenceBatchRefresh_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISequenceBatchRefresh
		{
			PocoInterface = value
		};
	}

	public new ISequenceBatchRefresh_SetValue ToSetValue()
	{
		return new ISequenceBatchRefresh_SetValue
		{
			Type = Type,
			EntityBatches = EntityBatches,
			IsRestartAfterAllBatchesFinished = IsRestartAfterAllBatchesFinished
		};
	}
}
