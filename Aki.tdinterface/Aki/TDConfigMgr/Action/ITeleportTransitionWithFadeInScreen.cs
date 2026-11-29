using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithFadeInScreen : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithFadeInScreen? FbInstance;

	protected new ITeleportTransitionWithFadeInScreen_SetValue? PocoInterface;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EFadeInScreenShowType? ScreenType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenType;
			}
			return PocoInterface?.ScreenType;
		}
		set
		{
			GetOrCreatePoco().ScreenType = value;
		}
	}

	private ITeleportTransitionWithFadeInScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithFadeInScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithFadeInScreen_SetValue());
	}

	public static ITeleportTransitionWithFadeInScreen Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithFadeInScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithFadeInScreen
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithFadeInScreen CreateFromSetValue(ITeleportTransitionWithFadeInScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithFadeInScreen
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithFadeInScreen_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithFadeInScreen_SetValue
		{
			Type = Type,
			ScreenType = ScreenType
		};
	}
}
