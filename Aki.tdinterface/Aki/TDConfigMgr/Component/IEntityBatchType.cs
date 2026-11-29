using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityBatchType
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityBatchType? FbInstance;

	protected IEntityBatchType_SetValue? PocoInterface;

	public virtual EEntityBatchType Type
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

	private IEntityBatchType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityBatchType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityBatchType_SetValue());
	}

	public static IEntityBatchType Create(Aki.TDConfigMgr.Component.Fb.IEntityBatchType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityBatchType
		{
			FbInstance = instance
		};
	}

	public static IEntityBatchType CreateFromSetValue(IEntityBatchType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityBatchType
		{
			PocoInterface = value
		};
	}

	public IEntityBatchType_SetValue ToSetValue()
	{
		return new IEntityBatchType_SetValue
		{
			Type = Type
		};
	}
}
