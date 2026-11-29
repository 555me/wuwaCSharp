using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFollowShooterMontage
{
	protected Aki.TDConfigMgr.Component.Fb.IFollowShooterMontage? FbInstance;

	protected IFollowShooterMontage_SetValue? PocoInterface;

	public virtual EFollowShooterMontageType Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return EFollowShooterMontageType.Born;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	private IFollowShooterMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowShooterMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowShooterMontage_SetValue());
	}

	public static IFollowShooterMontage Create(Aki.TDConfigMgr.Component.Fb.IFollowShooterMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowShooterMontage
		{
			FbInstance = instance
		};
	}

	public static IFollowShooterMontage CreateFromSetValue(IFollowShooterMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowShooterMontage
		{
			PocoInterface = value
		};
	}

	public IFollowShooterMontage_SetValue ToSetValue()
	{
		return new IFollowShooterMontage_SetValue
		{
			Name = Name,
			Path = Path
		};
	}
}
