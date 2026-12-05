using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IComponentBase
{
	protected Aki.TDConfigMgr.Component.Fb.IComponentBase? FbInstance;

	protected IComponentBase_SetValue? PocoInterface;

	public virtual bool? Disabled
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

	public virtual bool? EdIsLocked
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

	private IComponentBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IComponentBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IComponentBase_SetValue());
	}

	public static IComponentBase Create(Aki.TDConfigMgr.Component.Fb.IComponentBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IComponentBase
		{
			FbInstance = instance
		};
	}

	public static IComponentBase CreateFromSetValue(IComponentBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IComponentBase
		{
			PocoInterface = value
		};
	}

	public IComponentBase_SetValue ToSetValue()
	{
		return new IComponentBase_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
