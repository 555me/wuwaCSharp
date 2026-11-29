using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableSubLevelTransitionWithSceneCapture : IEnableSubLevelTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableSubLevelTransitionWithSceneCapture? FbInstance;

	protected new IEnableSubLevelTransitionWithSceneCapture_SetValue? PocoInterface;

	public override EEnableSubLevelTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSubLevelTransitionType.SceneCapture;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? SceneCaptureEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SceneCaptureEffect;
			}
			return PocoInterface?.SceneCaptureEffect;
		}
		set
		{
			GetOrCreatePoco().SceneCaptureEffect = value;
		}
	}

	public virtual string? ScreenEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenEffect;
			}
			return PocoInterface?.ScreenEffect;
		}
		set
		{
			GetOrCreatePoco().ScreenEffect = value;
		}
	}

	public virtual string? ScreenEffectLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenEffectLoop;
			}
			return PocoInterface?.ScreenEffectLoop;
		}
		set
		{
			GetOrCreatePoco().ScreenEffectLoop = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual bool? IsAllowInput
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAllowInput;
			}
			return PocoInterface?.IsAllowInput;
		}
		set
		{
			GetOrCreatePoco().IsAllowInput = value;
		}
	}

	private IEnableSubLevelTransitionWithSceneCapture_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableSubLevelTransitionWithSceneCapture 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSubLevelTransitionWithSceneCapture_SetValue());
	}

	public static IEnableSubLevelTransitionWithSceneCapture Create(Aki.TDConfigMgr.Action.Fb.IEnableSubLevelTransitionWithSceneCapture? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSubLevelTransitionWithSceneCapture
		{
			FbInstance = instance
		};
	}

	public static IEnableSubLevelTransitionWithSceneCapture CreateFromSetValue(IEnableSubLevelTransitionWithSceneCapture_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSubLevelTransitionWithSceneCapture
		{
			PocoInterface = value
		};
	}

	public new IEnableSubLevelTransitionWithSceneCapture_SetValue ToSetValue()
	{
		return new IEnableSubLevelTransitionWithSceneCapture_SetValue
		{
			Type = Type,
			SceneCaptureEffect = SceneCaptureEffect,
			ScreenEffect = ScreenEffect,
			ScreenEffectLoop = ScreenEffectLoop,
			DelayTime = DelayTime,
			IsAllowInput = IsAllowInput
		};
	}
}
