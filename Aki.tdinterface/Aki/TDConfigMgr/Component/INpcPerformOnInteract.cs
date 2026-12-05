using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcPerformOnInteract
{
	protected Aki.TDConfigMgr.Component.Fb.INpcPerformOnInteract? FbInstance;

	protected INpcPerformOnInteract_SetValue? PocoInterface;

	public virtual string Montage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Montage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Montage;
		}
		set
		{
			GetOrCreatePoco().Montage = value;
		}
	}

	public virtual bool? NotInterruptMontageWhenFinishedInteract
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NotInterruptMontageWhenFinishedInteract;
			}
			return PocoInterface?.NotInterruptMontageWhenFinishedInteract;
		}
		set
		{
			GetOrCreatePoco().NotInterruptMontageWhenFinishedInteract = value;
		}
	}

	private INpcPerformOnInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcPerformOnInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcPerformOnInteract_SetValue());
	}

	public static INpcPerformOnInteract Create(Aki.TDConfigMgr.Component.Fb.INpcPerformOnInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcPerformOnInteract
		{
			FbInstance = instance
		};
	}

	public static INpcPerformOnInteract CreateFromSetValue(INpcPerformOnInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcPerformOnInteract
		{
			PocoInterface = value
		};
	}

	public INpcPerformOnInteract_SetValue ToSetValue()
	{
		return new INpcPerformOnInteract_SetValue
		{
			Montage = Montage,
			NotInterruptMontageWhenFinishedInteract = NotInterruptMontageWhenFinishedInteract
		};
	}
}
