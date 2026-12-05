using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityListBatch : IEntityBatchType
{
	protected new Aki.TDConfigMgr.Component.Fb.IEntityListBatch? FbInstance;

	protected new IEntityListBatch_SetValue? PocoInterface;

	public override EEntityBatchType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityBatchType.EntityList;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IEntityListBatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityListBatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityListBatch_SetValue());
	}

	public static IEntityListBatch Create(Aki.TDConfigMgr.Component.Fb.IEntityListBatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityListBatch
		{
			FbInstance = instance
		};
	}

	public static IEntityListBatch CreateFromSetValue(IEntityListBatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityListBatch
		{
			PocoInterface = value
		};
	}

	public new IEntityListBatch_SetValue ToSetValue()
	{
		return new IEntityListBatch_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}
