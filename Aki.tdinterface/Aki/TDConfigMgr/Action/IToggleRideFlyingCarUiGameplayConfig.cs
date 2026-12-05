using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToggleRideFlyingCarUiGameplayConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IToggleRideFlyingCarUiGameplayConfig? FbInstance;

	protected IToggleRideFlyingCarUiGameplayConfig_SetValue? PocoInterface;

	public virtual EToggleRideFlyingCarUiGameplayType Type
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

	private IToggleRideFlyingCarUiGameplayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToggleRideFlyingCarUiGameplayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToggleRideFlyingCarUiGameplayConfig_SetValue());
	}

	public static IToggleRideFlyingCarUiGameplayConfig Create(Aki.TDConfigMgr.Action.Fb.IToggleRideFlyingCarUiGameplayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToggleRideFlyingCarUiGameplayConfig
		{
			FbInstance = instance
		};
	}

	public static IToggleRideFlyingCarUiGameplayConfig CreateFromSetValue(IToggleRideFlyingCarUiGameplayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToggleRideFlyingCarUiGameplayConfig
		{
			PocoInterface = value
		};
	}

	public IToggleRideFlyingCarUiGameplayConfig_SetValue ToSetValue()
	{
		return new IToggleRideFlyingCarUiGameplayConfig_SetValue
		{
			Type = Type
		};
	}
}
