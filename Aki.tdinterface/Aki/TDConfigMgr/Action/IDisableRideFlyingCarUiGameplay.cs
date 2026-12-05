using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableRideFlyingCarUiGameplay : IToggleRideFlyingCarUiGameplayConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableRideFlyingCarUiGameplay? FbInstance;

	protected new IDisableRideFlyingCarUiGameplay_SetValue? PocoInterface;

	public override EToggleRideFlyingCarUiGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EToggleRideFlyingCarUiGameplayType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisableRideFlyingCarUiGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableRideFlyingCarUiGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableRideFlyingCarUiGameplay_SetValue());
	}

	public static IDisableRideFlyingCarUiGameplay Create(Aki.TDConfigMgr.Action.Fb.IDisableRideFlyingCarUiGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableRideFlyingCarUiGameplay
		{
			FbInstance = instance
		};
	}

	public static IDisableRideFlyingCarUiGameplay CreateFromSetValue(IDisableRideFlyingCarUiGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableRideFlyingCarUiGameplay
		{
			PocoInterface = value
		};
	}

	public new IDisableRideFlyingCarUiGameplay_SetValue ToSetValue()
	{
		return new IDisableRideFlyingCarUiGameplay_SetValue
		{
			Type = Type
		};
	}
}
