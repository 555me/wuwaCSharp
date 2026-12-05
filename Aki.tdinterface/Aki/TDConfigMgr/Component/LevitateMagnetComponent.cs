using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class LevitateMagnetComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.LevitateMagnetComponent? FbInstance;

	protected new LevitateMagnetComponent_SetValue? PocoInterface;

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

	public virtual int MoveSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MoveSpeed;
		}
		set
		{
			GetOrCreatePoco().MoveSpeed = value;
		}
	}

	public virtual int? Test
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Test;
			}
			return PocoInterface?.Test;
		}
		set
		{
			GetOrCreatePoco().Test = value;
		}
	}

	private LevitateMagnetComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LevitateMagnetComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LevitateMagnetComponent_SetValue());
	}

	public static LevitateMagnetComponent Create(Aki.TDConfigMgr.Component.Fb.LevitateMagnetComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LevitateMagnetComponent
		{
			FbInstance = instance
		};
	}

	public static LevitateMagnetComponent CreateFromSetValue(LevitateMagnetComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LevitateMagnetComponent
		{
			PocoInterface = value
		};
	}

	public new LevitateMagnetComponent_SetValue ToSetValue()
	{
		return new LevitateMagnetComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			MoveSpeed = MoveSpeed,
			Test = Test
		};
	}
}
