using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class UnUseComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.UnUseComponent? FbInstance;

	protected new UnUseComponent_SetValue? PocoInterface;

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

	private UnUseComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UnUseComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UnUseComponent_SetValue());
	}

	public static UnUseComponent Create(Aki.TDConfigMgr.Component.Fb.UnUseComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UnUseComponent
		{
			FbInstance = instance
		};
	}

	public static UnUseComponent CreateFromSetValue(UnUseComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UnUseComponent
		{
			PocoInterface = value
		};
	}

	public new UnUseComponent_SetValue ToSetValue()
	{
		return new UnUseComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
