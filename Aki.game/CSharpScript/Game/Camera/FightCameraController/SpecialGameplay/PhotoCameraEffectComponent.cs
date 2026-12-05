using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.GI;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Module.Weather;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Effect)]
public class PhotoCameraEffectComponent : PhotoCameraComponentBase
{
	private BP_CameraEffect_C? EffectActor;

	private readonly Dictionary<int, float> WindStrengthMap = new Dictionary<int, float>();

	private readonly Dictionary<int, float> AtmosphereStrengthMap = new Dictionary<int, float>();

	private readonly Dictionary<int, float> LightDirectionMap = new Dictionary<int, float>();

	private int CurrentWindId;

	private int CurrentAtmosphereId;

	private int CurrentLightId;

	private int UserSelectedLightId;

	private Nullable CurrentLight;

	private EPhotoClusterEffectType CurrentClusterEffectType;

	private const float PPV_WEATHER_PRIORITY = 9999999f;

	private int CurrentWeatherId;

	private bool IsPPVPriorityApplied;

	private int WeatherLoadTask;

	private float PhotoTimeHour = -1f;

	private bool IsTimeControlEntered;

	protected override void OnInit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EnterTimeControl();
		EffectActor = ActorSystem.Instance.Spawn<BP_CameraEffect_C>(BP_CameraEffect_C.StaticClass(), new FTransformDouble(), (AActor)null);
		if (EffectActor == null)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:BP_CameraEffect 创建失败", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:BP_CameraEffect 创建完成", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void OnDestroy()
	{
		ExitTimeControl();
		CloseClusterEffect();
		ResetFrame();
		ResetWeather();
		if (EffectActor != null)
		{
			UKuroActorManager.DestroyActor((AActor)(object)EffectActor);
			EffectActor = null;
		}
		WindStrengthMap.Clear();
		AtmosphereStrengthMap.Clear();
		LightDirectionMap.Clear();
		CurrentWindId = 0;
		CurrentAtmosphereId = 0;
		CurrentLightId = 0;
		UserSelectedLightId = 0;
		CurrentLight = null;
		Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:已销毁 BP_CameraEffect", default(ReadOnlySpan<(string, object)>));
	}

	public int SelectWind(int windId, int direction, int defaultStrength, bool isDefault)
	{
		CurrentWindId = windId;
		if (isDefault)
		{
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:选中默认风向,风力归零", new ReadOnlySpan<(string, object)>(("windId", (object)windId)));
			ApplyWind(direction, 0f);
			return 0;
		}
		if (!WindStrengthMap.TryGetValue(windId, out var value))
		{
			value = defaultStrength;
			WindStrengthMap[windId] = value;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("windId", windId);
		buffer[1] = ("direction", direction);
		buffer[2] = ("strength", value);
		instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:选中风向", (ReadOnlySpan<(string, object)>)buffer);
		ApplyWind(direction, value);
		return (int)value;
	}

	public void SetWindStrength(float strength)
	{
		WindStrengthMap[CurrentWindId] = strength;
		float? strength2 = strength / 100f;
		SetWind(null, strength2);
	}

	private void ApplyWind(int direction, float strength)
	{
		SetWind(direction, strength / 100f);
	}

	private void SetWind(float? direction = null, float? strength01 = null)
	{
		if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:风向写入失败,BP_CameraEffect 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (direction.HasValue)
		{
			EffectActor.全局风方向 = direction.Value;
		}
		if (strength01.HasValue)
		{
			EffectActor.全局风强度 = strength01.Value;
		}
		EffectActor.UpdateWindFieldDirectoin();
	}

	public int SelectAtmosphere(int atmosphereId, EPhotoClusterEffectType effectType, int defaultStrength, bool isDefault)
	{
		CurrentAtmosphereId = atmosphereId;
		if (isDefault || effectType == EPhotoClusterEffectType.None)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("atmosphereId", atmosphereId);
			buffer[1] = ("effectType", effectType.ToString());
			instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:选中无氛围,关闭集群特效", (ReadOnlySpan<(string, object)>)buffer);
			CloseClusterEffect();
			return 0;
		}
		if (!AtmosphereStrengthMap.TryGetValue(atmosphereId, out var value))
		{
			value = defaultStrength;
			AtmosphereStrengthMap[atmosphereId] = value;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("atmosphereId", atmosphereId);
		buffer2[1] = ("effectType", effectType.ToString());
		buffer2[2] = ("strength", value);
		instance2.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:选中氛围", (ReadOnlySpan<(string, object)>)buffer2);
		SetClusterEffectDensity(value / 100f);
		OpenClusterEffect(effectType);
		return (int)value;
	}

	public void SetAtmosphereStrength(float strength)
	{
		AtmosphereStrengthMap[CurrentAtmosphereId] = strength;
		SetClusterEffectDensity(strength / 100f);
	}

	private void OpenClusterEffect(EPhotoClusterEffectType effectType)
	{
		if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:集群特效开启失败,BP_CameraEffect 无效", new ReadOnlySpan<(string, object)>(("effectType", (object)effectType.ToString())));
			return;
		}
		if (!Enum.IsDefined(typeof(EPhotoClusterEffectType), effectType))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("atmosphereId", CurrentAtmosphereId);
			buffer[1] = ("effectType", (int)effectType);
			instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:氛围配表集群特效类型非法", (ReadOnlySpan<(string, object)>)buffer);
			CurrentClusterEffectType = EPhotoClusterEffectType.None;
			return;
		}
		if (CurrentClusterEffectType != EPhotoClusterEffectType.None)
		{
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:切换前关闭旧集群特效", new ReadOnlySpan<(string, object)>(("oldEffectType", (object)CurrentClusterEffectType.ToString())));
			EffectActor.SetNiagaraEffect(0);
		}
		EffectActor.SetNiagaraEffect((int)effectType);
		CurrentClusterEffectType = effectType;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("effectType", effectType.ToString());
		buffer2[1] = ("index", (int)effectType);
		instance2.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:集群特效已开启", (ReadOnlySpan<(string, object)>)buffer2);
	}

	private void CloseClusterEffect()
	{
		if (CurrentClusterEffectType != EPhotoClusterEffectType.None)
		{
			EPhotoClusterEffectType currentClusterEffectType = CurrentClusterEffectType;
			CurrentClusterEffectType = EPhotoClusterEffectType.None;
			if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
			{
				Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:集群特效关闭失败,BP_CameraEffect 无效", new ReadOnlySpan<(string, object)>(("effectType", (object)currentClusterEffectType.ToString())));
				return;
			}
			EffectActor.SetNiagaraEffect(0);
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:集群特效已关闭", new ReadOnlySpan<(string, object)>(("effectType", (object)currentClusterEffectType.ToString())));
		}
	}

	private void SetClusterEffectDensity(float density)
	{
		if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:集群特效密度写入失败,BP_CameraEffect 无效", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			EffectActor.集群特效密度 = density;
		}
	}

	public void SelectWeather(int weatherId, bool isDefault)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		CurrentWeatherId = ((!isDefault) ? weatherId : 0);
		if (isDefault)
		{
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:选中默认天气,清空PPV天气DA", default(ReadOnlySpan<(string, object)>));
			CancelWeatherLoadTask();
			ApplyWeatherDA(null);
			return;
		}
		Nullable config = ConfigWeatherById.GetConfig(weatherId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:天气配表缺失", new ReadOnlySpan<(string, object)>(("weatherId", (object)weatherId)));
			return;
		}
		Weather value = config.Value;
		string daPath = value.DAPath;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("weatherId", weatherId);
		buffer[1] = ("daPath", daPath);
		instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:选中天气", (ReadOnlySpan<(string, object)>)buffer);
		CancelWeatherLoadTask();
		WeatherLoadTask = ResourceSystem.Instance.LoadAsync<UKuroWeatherDataAsset>(daPath, (Action<UKuroWeatherDataAsset, string>)((UKuroWeatherDataAsset? dataAsset, string _) =>
		{
			WeatherLoadTask = 0;
			if (dataAsset == null || !((UnrealObject)dataAsset).IsValid())
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("weatherId", weatherId);
				buffer2[1] = ("daPath", daPath);
				instance2.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:天气DA加载失败", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else if (CurrentWeatherId != weatherId)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("loadedWeatherId", weatherId);
				buffer3[1] = ("currentWeatherId", CurrentWeatherId);
				instance3.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:天气DA加载完成但已切走,丢弃", (ReadOnlySpan<(string, object)>)buffer3);
			}
			else
			{
				ApplyWeatherDA(dataAsset);
			}
		}), (EResourceLoadPriority)100, "Ui.WeatherUi");
	}

	public int GetCurrentWeatherId()
	{
		return CurrentWeatherId;
	}

	private void ApplyWeatherDA(UKuroWeatherDataAsset? dataAsset)
	{
		if (dataAsset == null)
		{
			WeatherModel.Instance.GetWorldWeatherActor().RestorePostProcessWeight();
		}
		if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:天气写入失败,BP_CameraEffect 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EffectActor.SetPPVWeatherDA(dataAsset);
		if (dataAsset != null)
		{
			WeatherModel.Instance.GetWorldWeatherActor().SuppressPostProcessWeight();
		}
		if (!IsPPVPriorityApplied)
		{
			EffectActor.SetPPVPriority(9999999f);
			IsPPVPriorityApplied = true;
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:PPV优先级已设置", new ReadOnlySpan<(string, object)>(("priority", (object)9999999f)));
		}
	}

	private void CancelWeatherLoadTask()
	{
		if (WeatherLoadTask != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(WeatherLoadTask);
			WeatherLoadTask = 0;
		}
	}

	private void ResetWeather()
	{
		CancelWeatherLoadTask();
		CurrentWeatherId = 0;
		ApplyWeatherDA(null);
		IsPPVPriorityApplied = false;
		Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:天气已复位,PPV天气DA已清空", default(ReadOnlySpan<(string, object)>));
	}

	private void EnterTimeControl()
	{
		if (!IsTimeControlEntered)
		{
			BP_GlobalGI_C globalGIActor = GetGlobalGIActor();
			if (globalGIActor == null)
			{
				Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:时间接管失败,BP_GlobalGI 取不到", default(ReadOnlySpan<(string, object)>));
				return;
			}
			PhotoTimeHour = (float)TodDayTime.ConvertToHour(TimeOfDayModel.Instance.GameTime.Second);
			globalGIActor.bEnableUpdateTimeTick = false;
			globalGIActor.UpdateTimeOnce(PhotoTimeHour);
			IsTimeControlEntered = true;
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:已接管时间,关闭GI时间Tick", new ReadOnlySpan<(string, object)>(("hour", (object)PhotoTimeHour)));
		}
	}

	public void SetPhotoTime(float hour)
	{
		BP_GlobalGI_C globalGIActor = GetGlobalGIActor();
		if (globalGIActor == null)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:时间写入失败,BP_GlobalGI 取不到", new ReadOnlySpan<(string, object)>(("hour", (object)hour)));
			return;
		}
		PhotoTimeHour = hour;
		globalGIActor.UpdateTimeOnce(hour);
	}

	public float GetPhotoTime()
	{
		if (!(PhotoTimeHour >= 0f))
		{
			return (float)TodDayTime.ConvertToHour(TimeOfDayModel.Instance.GameTime.Second);
		}
		return PhotoTimeHour;
	}

	private void ExitTimeControl()
	{
		if (IsTimeControlEntered)
		{
			IsTimeControlEntered = false;
			PhotoTimeHour = -1f;
			BP_GlobalGI_C globalGIActor = GetGlobalGIActor();
			if (globalGIActor == null)
			{
				Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:时间还原失败,BP_GlobalGI 取不到", default(ReadOnlySpan<(string, object)>));
				return;
			}
			globalGIActor.bEnableUpdateTimeTick = true;
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:已交回时间控制权,恢复GI时间Tick", default(ReadOnlySpan<(string, object)>));
		}
	}

	private BP_GlobalGI_C? GetGlobalGIActor()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		return ((kuroGISystem != null) ? kuroGISystem.GetKuroGlobalGIActor() : null) as BP_GlobalGI_C;
	}

	public int SelectLight(PhotoLight data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UserSelectedLightId = data.Id;
		return ApplyLight(data);
	}

	public int ApplyLight(PhotoLight data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		CurrentLightId = data.Id;
		CurrentLight = data;
		if (!LightDirectionMap.TryGetValue(data.Id, out var value))
		{
			value = data.Direction;
			LightDirectionMap[data.Id] = value;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("lightId", data.Id);
		buffer[1] = ("isDefault", data.IsDefault);
		buffer[2] = ("direction", value);
		buffer[3] = ("userSelectedLightId", UserSelectedLightId);
		instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:应用灯光", (ReadOnlySpan<(string, object)>)buffer);
		ApplyCharacterLight(data, value);
		return (int)value;
	}

	public int GetUserSelectedLightId()
	{
		return UserSelectedLightId;
	}

	public int GetCurrentLightId()
	{
		return CurrentLightId;
	}

	public float GetCurrentLightDirection()
	{
		if (!LightDirectionMap.TryGetValue(CurrentLightId, out var value))
		{
			return 0f;
		}
		return value;
	}

	public void SetLightDirection(float direction)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		LightDirectionMap[CurrentLightId] = direction;
		if (!CurrentLight.HasValue)
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:灯光方向变更失败,尚未选中灯光", new ReadOnlySpan<(string, object)>(("direction", (object)direction)));
		}
		else
		{
			ApplyCharacterLight(CurrentLight.Value, direction);
		}
	}

	private void ApplyCharacterLight(PhotoLight data, float direction)
	{
		if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:角色光照写入失败,BP_CameraEffect 无效", new ReadOnlySpan<(string, object)>(("lightId", (object)data.Id)));
			return;
		}
		EffectActor.角色光照方向_水平_ = direction;
		EffectActor.角色光照亮部Hue = data.HighlightHue;
		EffectActor.角色光照亮部Saturation = data.HighlightSaturation;
		EffectActor.角色光照亮部Value = data.HighlightValue;
		EffectActor.角色光照暗部Hue = data.ShadowHue;
		EffectActor.角色光照暗部Saturation = data.ShadowSaturation;
		EffectActor.角色光照暗部Value = data.ShadowValue;
		EffectActor.角色光照边缘光Hue = data.RimLightHue;
		EffectActor.角色光照边缘光Saturation = data.RimLightSaturation;
		EffectActor.角色光照边缘光Value = data.RimLightValue;
		EffectActor.UpdateCharacterLight();
	}

	public void ApplyFrame(PhotoFrame config, float frameXRatio, float frameYRatio, bool usePreviewBlur)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		if (EffectActor == null || !((UnrealObject)EffectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:画幅写入失败,BP_CameraEffect 无效", new ReadOnlySpan<(string, object)>(("frameId", (object)config.Id)));
			return;
		}
		switch ((EPhotoFrameMode)config.Mode)
		{
		case EPhotoFrameMode.None:
			EffectActor.默认();
			break;
		case EPhotoFrameMode.SquareMask:
			EffectActor.纯色遮罩();
			break;
		case EPhotoFrameMode.Frame:
			EffectActor.艺术画框();
			break;
		case EPhotoFrameMode.CircleMask:
			EffectActor.圆形遮罩();
			break;
		case EPhotoFrameMode.RhombusMask:
			EffectActor.菱形遮罩();
			break;
		case EPhotoFrameMode.TextureFrame:
			EffectActor.贴图画框();
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("frameId", config.Id);
			buffer[1] = ("mode", config.Mode);
			instance.Error((ELogModule)228, (ELogAuthor)72, "拍照效果组件:画幅配表 Mode 非法", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		}
		EffectActor.MaskWidth = config.MaskWidth;
		EffectActor.MaskHeight = config.MaskHeight;
		EffectActor.MaskColor = FColor.FromHex(config.MaskColor);
		EffectActor.RhombusRadius = config.RhombusRadius;
		EffectActor.CircleMaskRadius = config.CircleMaskRadius;
		EffectActor.CircleMaskSoftness = config.CircleMaskSoftness;
		EffectActor.BackgroundStrength = config.BackgroundStrength;
		EffectActor.CircleRadius = config.CircleRadius;
		EffectActor.FrameThickness = config.FrameThickness;
		EffectActor.LineThickness = config.LineThickness;
		EffectActor.RotationAngle = config.RotationAngle;
		EffectActor.FrameX = frameXRatio;
		EffectActor.FrameY = frameYRatio;
		EffectActor.PositionHorizon = frameXRatio * config.PositionHorizon * 0.5f;
		EffectActor.PositionVertical = frameYRatio * config.PositionVertical * 0.5f;
		EffectActor.ShadowPower = config.ShadowPower;
		EffectActor.ShadowRange = config.ShadowRange;
		EffectActor.ShadowStrength = config.ShadowStrength;
		EffectActor.ShadowColor = FColor.FromHex(config.ShadowColor);
		EffectActor.EmissionPower = config.EmissionPower;
		EffectActor.EmissionRange = config.EmissionRange;
		EffectActor.EmissionStrength = config.EmissionStrength;
		EffectActor.EmissionColor = FColor.FromHex(config.EmissionColor);
		EffectActor.BlurIntensity = (usePreviewBlur ? config.PreviewBlurIntensity : config.CaptureBlurIntensity);
		EffectActor.SetParameter();
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("frameId", config.Id);
		buffer2[1] = ("mode", config.Mode);
		buffer2[2] = ("usePreviewBlur", usePreviewBlur);
		instance2.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:画幅已应用", (ReadOnlySpan<(string, object)>)buffer2);
	}

	public void ResetFrame()
	{
		if (EffectActor != null && ((UnrealObject)EffectActor).IsValid())
		{
			EffectActor.默认();
			EffectActor.SetParameter();
			Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照效果组件:画幅已复位", default(ReadOnlySpan<(string, object)>));
		}
	}

	public int GetCurrentWindId()
	{
		return CurrentWindId;
	}

	public int GetCurrentAtmosphereId()
	{
		return CurrentAtmosphereId;
	}
}
