using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowMotion
{
	protected Aki.TDConfigMgr.Component.Fb.IThrowMotion? FbInstance;

	protected IThrowMotion_SetValue? PocoInterface;

	public virtual EThrowMotion Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EThrowMotion.Projectile;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IThrowMotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IThrowMotion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IThrowMotion_SetValue());
	}

	public static IThrowMotion Create(Aki.TDConfigMgr.Component.Fb.IThrowMotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowMotion
		{
			FbInstance = instance
		};
	}

	public static IThrowMotion CreateFromSetValue(IThrowMotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowMotion
		{
			PocoInterface = value
		};
	}

	public IThrowMotion_SetValue ToSetValue()
	{
		return new IThrowMotion_SetValue
		{
			Type = Type
		};
	}
}
