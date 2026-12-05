using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomPoolConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IRandomPoolConfig? FbInstance;

	protected IRandomPoolConfig_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	private IRandomPoolConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomPoolConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomPoolConfig_SetValue());
	}

	public static IRandomPoolConfig Create(Aki.TDConfigMgr.Component.Fb.IRandomPoolConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomPoolConfig
		{
			FbInstance = instance
		};
	}

	public static IRandomPoolConfig CreateFromSetValue(IRandomPoolConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomPoolConfig
		{
			PocoInterface = value
		};
	}

	public IRandomPoolConfig_SetValue ToSetValue()
	{
		return new IRandomPoolConfig_SetValue
		{
			Id = Id,
			Count = Count
		};
	}
}
