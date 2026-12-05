using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICustomAoizRadius
{
	protected Aki.TDConfigMgr.Component.Fb.ICustomAoizRadius? FbInstance;

	protected ICustomAoizRadius_SetValue? PocoInterface;

	public virtual int? Up
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Up;
			}
			return PocoInterface?.Up;
		}
		set
		{
			GetOrCreatePoco().Up = value;
		}
	}

	public virtual int? Down
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Down;
			}
			return PocoInterface?.Down;
		}
		set
		{
			GetOrCreatePoco().Down = value;
		}
	}

	private ICustomAoizRadius_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomAoizRadius 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomAoizRadius_SetValue());
	}

	public static ICustomAoizRadius Create(Aki.TDConfigMgr.Component.Fb.ICustomAoizRadius? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomAoizRadius
		{
			FbInstance = instance
		};
	}

	public static ICustomAoizRadius CreateFromSetValue(ICustomAoizRadius_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomAoizRadius
		{
			PocoInterface = value
		};
	}

	public ICustomAoizRadius_SetValue ToSetValue()
	{
		return new ICustomAoizRadius_SetValue
		{
			Up = Up,
			Down = Down
		};
	}
}
