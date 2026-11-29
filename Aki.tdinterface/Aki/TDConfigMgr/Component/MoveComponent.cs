using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class MoveComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.MoveComponent? FbInstance;

	protected new MoveComponent_SetValue? PocoInterface;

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

	public virtual float InitSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.InitSpeed;
		}
		set
		{
			GetOrCreatePoco().InitSpeed = value;
		}
	}

	private MoveComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MoveComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MoveComponent_SetValue());
	}

	public static MoveComponent Create(Aki.TDConfigMgr.Component.Fb.MoveComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MoveComponent
		{
			FbInstance = instance
		};
	}

	public static MoveComponent CreateFromSetValue(MoveComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MoveComponent
		{
			PocoInterface = value
		};
	}

	public new MoveComponent_SetValue ToSetValue()
	{
		return new MoveComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			InitSpeed = InitSpeed
		};
	}
}
