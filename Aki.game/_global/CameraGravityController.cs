using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraGravityController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue, IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	public static CameraGravityConfig TempCameraGravityConfig;

	public float EnableGravityLerp;

	public float GravityLerpAngleVelocity;

	private readonly CameraGravityLerpConfig DefaultCameraGravityLerpConfig = new CameraGravityLerpConfig();

	private CameraGravityLerpConfig? OverrideCameraGravityLerpConfig;

	private BaseCameraGravityLerpExecutor? BaseCameraGravityLerpExecutor;

	private readonly CameraGravityDirectionConfig CameraGravityDirConfig = new CameraGravityDirectionConfig();

	private BaseCameraGravity? BaseCameraGravity;

	private readonly Vector DebugLineDirection = Vector.Create();

	private readonly Vector DebugLineEnd = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECameraGravityLerpMode, Type> ECameraGravityLerpExecutorMap;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECameraGravityMode, Type> ECameraGravityMap;

	private const float CAMERA_GRAVITY_DEBUG_LINE_LENGTH = 1800f;

	private const float CAMERA_GRAVITY_DEBUG_LINE_SIZE = 6f;

	private const float CAMERA_GRAVITY_DEBUG_GRAVITY_FORWARD_ARROW_SIZE = 300f;

	static CameraGravityController()
	{
		TempCameraGravityConfig = new CameraGravityConfig();
		ECameraGravityLerpExecutorMap = new Dictionary<ECameraGravityLerpMode, Type>
		{
			{
				ECameraGravityLerpMode.None,
				typeof(CameraGravityLerpByImmediatelySetExecutor)
			},
			{
				ECameraGravityLerpMode.Time,
				typeof(CameraGravityLerpByTimeExecutor)
			},
			{
				ECameraGravityLerpMode.AngleVelocity,
				typeof(CameraGravityLerpByAngleExecutor)
			}
		};
		ECameraGravityMap = new Dictionary<ECameraGravityMode, Type>
		{
			{
				ECameraGravityMode.None,
				typeof(DefaultCameraGravity)
			},
			{
				ECameraGravityMode.FixedGravityDirect,
				typeof(FixedCameraGravity)
			},
			{
				ECameraGravityMode.CameraTargetGravityDirect,
				typeof(TargetCameraGravity)
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public override string Name()
	{
		return "GravityController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraGravity.开启过渡到指定重力方向, "EnableGravityLerp");
		SetConfigMap(EFightCameraGravity.过渡角速度, "GravityLerpAngleVelocity");
	}

	public override void PostProcessConfig(Dictionary<int, float> config, Dictionary<int, CurveBase> curveConfig)
	{
		base.PostProcessConfig(config, curveConfig);
		RefreshDefaultCameraGravityLerpConfig();
	}

	protected override bool UpdateCustomEnableCondition()
	{
		return BaseCameraGravityLerpExecutor?.EnableUpdate() ?? false;
	}

	protected override void UpdateInternal(float deltaTime)
	{
		BaseCameraGravityLerpExecutor?.Update(deltaTime);
		BaseCameraGravityLerpExecutor? baseCameraGravityLerpExecutor = BaseCameraGravityLerpExecutor;
		if (baseCameraGravityLerpExecutor != null && baseCameraGravityLerpExecutor.IsFinished && OverrideCameraGravityLerpConfig != null)
		{
			OverrideCameraGravityLerpConfig = null;
		}
	}

	public void DrawCameraGravityDebugArrow(Vector direction, FLinearColor color)
	{
	}

	public void DrawCameraGravityDebugLine(Vector direction, FLinearColor color)
	{
	}

	private void RefreshDefaultCameraGravityLerpConfig()
	{
		DefaultCameraGravityLerpConfig.LerpTime = 0f;
		DefaultCameraGravityLerpConfig.LerpTimeCurve = null;
		DefaultCameraGravityLerpConfig.LerpAngleWhenFinish = false;
		float lerpAngleVelocity = Math.Max(GravityLerpAngleVelocity, 0f);
		if (!MathUtils.Instance.IsNearlyZero((double)EnableGravityLerp, (double?)null))
		{
			DefaultCameraGravityLerpConfig.LerpMode = ECameraGravityLerpMode.AngleVelocity;
			DefaultCameraGravityLerpConfig.LerpAngleVelocity = lerpAngleVelocity;
		}
		else
		{
			DefaultCameraGravityLerpConfig.LerpMode = ECameraGravityLerpMode.None;
			DefaultCameraGravityLerpConfig.LerpAngleVelocity = 0f;
		}
	}

	private void SetOverrideCameraGravityLerpConfig(CameraGravityConfig config)
	{
		if (OverrideCameraGravityLerpConfig == null)
		{
			OverrideCameraGravityLerpConfig = new CameraGravityLerpConfig();
		}
		OverrideCameraGravityLerpConfig.LerpMode = config.LerpMode;
		OverrideCameraGravityLerpConfig.LerpTime = config.LerpTime;
		OverrideCameraGravityLerpConfig.LerpTimeCurve = config.LerpTimeCurve;
		OverrideCameraGravityLerpConfig.LerpAngleVelocity = config.LerpAngleVelocity;
		OverrideCameraGravityLerpConfig.LerpAngleWhenFinish = config.LerpAngleWhenFinish;
	}

	private void SetCameraGravityDirConfig(CameraGravityConfig config)
	{
		CameraGravityDirConfig.GravityMode = config.GravityMode;
		CameraGravityDirConfig.TargetGravity.DeepCopy(config.TargetGravity);
		RebuildBaseCameraGravity();
		RebuildBaseCameraGravityLerpExecutor();
	}

	private void RebuildBaseCameraGravity()
	{
		if (!ECameraGravityMap.TryGetValue(GetCurrentCameraGravityMode(), out Type value))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraGravity]未找到对应的GravityMode", new ReadOnlySpan<(string, object)>(("config.GravityMode", (object)GetCurrentCameraGravityMode())));
			return;
		}
		BaseCameraGravity = (BaseCameraGravity)Activator.CreateInstance(value);
		BaseCameraGravity.Init(this, CameraGravityDirConfig);
	}

	private void RebuildBaseCameraGravityLerpExecutor()
	{
		CameraGravityLerpConfig cameraGravityLerpConfig = OverrideCameraGravityLerpConfig ?? DefaultCameraGravityLerpConfig;
		if (!ECameraGravityLerpExecutorMap.TryGetValue(cameraGravityLerpConfig.LerpMode, out Type value))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraGravity]未找到对应的LerpMode", new ReadOnlySpan<(string, object)>(("activeLerpConfig.LerpMode", (object)cameraGravityLerpConfig.LerpMode)));
			return;
		}
		BaseCameraGravityLerpExecutor = (BaseCameraGravityLerpExecutor)Activator.CreateInstance(value);
		BaseCameraGravityLerpExecutor.Init(this, cameraGravityLerpConfig);
	}

	public ECameraGravityMode GetCurrentCameraGravityMode()
	{
		return CameraGravityDirConfig.GravityMode;
	}

	public Vector GetGravityStartLerpVector()
	{
		return BaseCameraGravity?.GravityStartLerpVector() ?? Vector.DownVectorProxy;
	}

	public Vector GetGravityEndLerpVector()
	{
		return BaseCameraGravity?.GravityEndLerpVector() ?? Vector.DownVectorProxy;
	}

	public Vector GetGravityDirectForActor()
	{
		return GravityUtils.Instance.GetGravityDirectForActor(Camera.Character?.CharacterActorComponent);
	}

	public Vector GetCurrentCameraGravityDirect()
	{
		return Camera.GravityDirect;
	}

	public void SetCurrentCameraGravityMode(ECameraGravityMode cameraGravityMode)
	{
		Camera.GravityMode = cameraGravityMode;
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]InternalSetCameraGravityMode", new ReadOnlySpan<(string, object)>(("this.CameraGravityMode", (object)cameraGravityMode)));
	}

	public void SetCameraGravityMode(ECameraGravityMode cameraGravityMode, Vector? gravityDirect = null)
	{
		if (gravityDirect == null)
		{
			gravityDirect = Vector.DownVectorProxy;
		}
		if (!gravityDirect.IsNormalized())
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraGravity]设置相机重力方向失败，因为不是归一化的向量", new ReadOnlySpan<(string, object)>(("gravityDirect", (object)gravityDirect)));
			return;
		}
		TempCameraGravityConfig.Reset();
		switch (cameraGravityMode)
		{
		case ECameraGravityMode.None:
			TempCameraGravityConfig.GravityMode = ECameraGravityMode.None;
			TempCameraGravityConfig.LerpMode = ECameraGravityLerpMode.Time;
			TempCameraGravityConfig.LerpTime = 0f;
			break;
		case ECameraGravityMode.FixedGravityDirect:
			TempCameraGravityConfig.GravityMode = ECameraGravityMode.FixedGravityDirect;
			TempCameraGravityConfig.LerpMode = ECameraGravityLerpMode.Time;
			TempCameraGravityConfig.TargetGravity.DeepCopy(gravityDirect);
			TempCameraGravityConfig.LerpTime = 0f;
			break;
		case ECameraGravityMode.CameraTargetGravityDirect:
			TempCameraGravityConfig.GravityMode = ECameraGravityMode.CameraTargetGravityDirect;
			TempCameraGravityConfig.LerpMode = ECameraGravityLerpMode.Time;
			TempCameraGravityConfig.LerpTime = 0f;
			break;
		default:
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)58, "[CameraGravity]设置相机重力模式失败，因为传入了未知的重力模式, 回退到默认的CameraTargetGravityDirect模式", new ReadOnlySpan<(string, object)>(("cameraGravityMode", (object)cameraGravityMode)));
			break;
		}
		SetCameraGravityModeByConfig(TempCameraGravityConfig);
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]SetCameraGravityMode", default(ReadOnlySpan<(string, object)>));
	}

	public void SetCameraGravityModeByUeConfig(SCamera_ChangeGravity config)
	{
		TempCameraGravityConfig.SetConfig(config);
		SetOverrideCameraGravityLerpConfig(TempCameraGravityConfig);
		SetCameraGravityDirConfig(TempCameraGravityConfig);
	}

	public void SetCameraGravityModeByConfig(CameraGravityConfig config)
	{
		SetOverrideCameraGravityLerpConfig(config);
		SetCameraGravityDirConfig(config);
	}

	public void UpdateCharacterGravity()
	{
		if (Camera.GravityMode == ECameraGravityMode.CameraTargetGravityDirect && (BaseCameraGravityLerpExecutor == null || !BaseCameraGravityLerpExecutor.EnableUpdate()))
		{
			RebuildBaseCameraGravityLerpExecutor();
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]CharGravityDirectChanged", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool IsInNormalGravityMode()
	{
		if (Camera.GravityMode != ECameraGravityMode.None)
		{
			return MathUtils.Instance.IsNearlyEqual(Camera.GravityDirect.Z, -1.0, (double?)9.99999993922529E-09);
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "EnableGravityLerp":
			value = EnableGravityLerp;
			return true;
		case "GravityLerpAngleVelocity":
			value = GravityLerpAngleVelocity;
			return true;
		case "DefaultCameraGravityLerpConfig":
			value = DefaultCameraGravityLerpConfig;
			return true;
		case "OverrideCameraGravityLerpConfig":
			value = OverrideCameraGravityLerpConfig;
			return true;
		case "BaseCameraGravityLerpExecutor":
			value = BaseCameraGravityLerpExecutor;
			return true;
		case "CameraGravityDirConfig":
			value = CameraGravityDirConfig;
			return true;
		case "BaseCameraGravity":
			value = BaseCameraGravity;
			return true;
		case "DebugLineDirection":
			value = DebugLineDirection;
			return true;
		case "DebugLineEnd":
			value = DebugLineEnd;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		switch (key)
		{
		case "EnableGravityLerp":
		{
			float gravityLerpAngleVelocity;
			if (value is double num5)
			{
				gravityLerpAngleVelocity = (float)num5;
			}
			else if (value is float num6)
			{
				gravityLerpAngleVelocity = num6;
			}
			else if (value is int num7)
			{
				gravityLerpAngleVelocity = num7;
			}
			else
			{
				gravityLerpAngleVelocity = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			EnableGravityLerp = gravityLerpAngleVelocity;
			break;
		}
		case "GravityLerpAngleVelocity":
		{
			float gravityLerpAngleVelocity;
			if (value is double num)
			{
				gravityLerpAngleVelocity = (float)num;
			}
			else if (value is float num2)
			{
				gravityLerpAngleVelocity = num2;
			}
			else if (value is int num3)
			{
				gravityLerpAngleVelocity = num3;
			}
			else
			{
				gravityLerpAngleVelocity = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			GravityLerpAngleVelocity = gravityLerpAngleVelocity;
			break;
		}
		case "OverrideCameraGravityLerpConfig":
			OverrideCameraGravityLerpConfig = (CameraGravityLerpConfig)value;
			break;
		case "BaseCameraGravityLerpExecutor":
			BaseCameraGravityLerpExecutor = (BaseCameraGravityLerpExecutor)value;
			break;
		case "BaseCameraGravity":
			BaseCameraGravity = (BaseCameraGravity)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("EnableGravityLerp", EnableGravityLerp);
		yield return ("GravityLerpAngleVelocity", GravityLerpAngleVelocity);
		yield return ("DefaultCameraGravityLerpConfig", DefaultCameraGravityLerpConfig);
		yield return ("OverrideCameraGravityLerpConfig", OverrideCameraGravityLerpConfig);
		yield return ("BaseCameraGravityLerpExecutor", BaseCameraGravityLerpExecutor);
		yield return ("CameraGravityDirConfig", CameraGravityDirConfig);
		yield return ("BaseCameraGravity", BaseCameraGravity);
		yield return ("DebugLineDirection", DebugLineDirection);
		yield return ("DebugLineEnd", DebugLineEnd);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
