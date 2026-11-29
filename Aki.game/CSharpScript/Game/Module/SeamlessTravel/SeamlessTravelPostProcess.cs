using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelPostProcess
{
	public enum EPostProcessBlendStatus
	{
		FullHide,
		FullShow,
		BlendIn,
		BlendOut
	}

	private const int DEFAULT_TRANSITION_POSTPROCESS_PRIORITY = 9999;

	private CharacterActorComponent? ActorComp;

	private SeamlessTravelContext? Context;

	private AKuroPostProcessVolume? PostProcessVolume;

	private string? TransitionWeatherDaPath;

	private bool IsInitInternal;

	public EPostProcessBlendStatus CurrentBlendStatus;

	private float BlendInTimeMs;

	private float BlendOutTimeMs;

	private Action<bool>? BlendInCallback;

	private Action<bool>? BlendOutCallback;

	public bool IsInit => IsInitInternal;

	public bool IsActive => CurrentBlendStatus != EPostProcessBlendStatus.FullHide;

	public void Init(SeamlessTravelContext config, Action<bool> callback)
	{
		ActorComp = Global.BaseCharacter?.CharacterActorComponent;
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)40, "[无缝传送PPV]初始化失败，无效的ActorComp", new ReadOnlySpan<(string, object)>(("ActorName", (object)Global.BaseCharacter)));
			return;
		}
		CurrentBlendStatus = EPostProcessBlendStatus.FullHide;
		Context = config;
		if (IsInit)
		{
			callback(obj: true);
			return;
		}
		BlendInTimeMs = Context.EffectExpandTime * 1000f;
		BlendOutTimeMs = Context.EffectCollapseTime * 1000f;
		TransitionWeatherDaPath = Context.TransitionWeatherDaPath;
		CreatePPV((bool result) =>
		{
			IsInitInternal = true;
			callback(result);
		});
	}

	private void CreatePPV(Action<bool> callback)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(AKuroPostProcessVolume.StaticClass(), ActorComp?.ActorTransform ?? MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		PostProcessVolume = (AKuroPostProcessVolume?)(object)((val is AKuroPostProcessVolume) ? val : null);
		if (!((UnrealObject)PostProcessVolume).IsValid())
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)40, "[无缝传送PPV] 创建PPV失败", new ReadOnlySpan<(string, object)>(("ActorName", (object)Global.BaseCharacter)));
			callback(obj: false);
			return;
		}
		((APostProcessVolume)PostProcessVolume).BlendWeight = 0f;
		((APostProcessVolume)PostProcessVolume).bUnbound = true;
		((APostProcessVolume)PostProcessVolume).bEnabled = false;
		((APostProcessVolume)PostProcessVolume).Priority = 9999f;
		UKuroRenderingRuntimeBPPluginBPLibrary.MarkWorldPostProcessPriorityDirty((UObject)(object)PostProcessVolume);
		if (string.IsNullOrEmpty(TransitionWeatherDaPath))
		{
			callback(obj: true);
			return;
		}
		ResourceSystem.Instance.LoadAsync<UKuroWeatherDataAsset>(TransitionWeatherDaPath, (Action<UKuroWeatherDataAsset, string>)((UKuroWeatherDataAsset? res, string path) =>
		{
			if (res == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("path", path);
				buffer[1] = ("ActorName", Global.BaseCharacter);
				instance.Error((ELogModule)203, (ELogAuthor)40, "[无缝传送PPV] 加载DA失败", (ReadOnlySpan<(string, object)>)buffer);
				callback(obj: false);
			}
			else
			{
				AKuroPostProcessVolume? postProcessVolume = PostProcessVolume;
				if (postProcessVolume != null)
				{
					postProcessVolume.SetWeatherDataAsset(res);
				}
				callback(obj: true);
			}
		}), (EResourceLoadPriority)100, "SeamlessTravel.PostProcess");
	}

	public void Tick(float delta)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInit)
		{
			return;
		}
		AKuroPostProcessVolume? postProcessVolume = PostProcessVolume;
		if (postProcessVolume == null || !((UnrealObject)postProcessVolume).IsValid() || !IsActive || ActorComp == null)
		{
			return;
		}
		float blendWeight = ((APostProcessVolume)PostProcessVolume).BlendWeight;
		switch (CurrentBlendStatus)
		{
		case EPostProcessBlendStatus.BlendIn:
			((APostProcessVolume)PostProcessVolume).BlendWeight = MathUtils.Instance.Clamp(blendWeight + delta / BlendInTimeMs, 0f, 1f);
			((AActor)PostProcessVolume).D_K2_SetActorLocation(ActorComp.ActorLocation, false, ref WorldGlobal.SweepHitResult, true);
			((APostProcessVolume)PostProcessVolume).bEnabled = ((APostProcessVolume)PostProcessVolume).BlendWeight > 0f;
			PostProcessVolume.PostModify();
			if (blendWeight != 1f && ((APostProcessVolume)PostProcessVolume).BlendWeight == 1f)
			{
				Action<bool>? blendInCallback = BlendInCallback;
				BlendInCallback = null;
				CurrentBlendStatus = EPostProcessBlendStatus.FullShow;
				blendInCallback?.Invoke(obj: true);
			}
			break;
		case EPostProcessBlendStatus.BlendOut:
			((APostProcessVolume)PostProcessVolume).BlendWeight = MathUtils.Instance.Clamp(blendWeight - delta / BlendOutTimeMs, 0f, 1f);
			((AActor)PostProcessVolume).D_K2_SetActorLocation(ActorComp.ActorLocation, false, ref WorldGlobal.SweepHitResult, true);
			((APostProcessVolume)PostProcessVolume).bEnabled = ((APostProcessVolume)PostProcessVolume).BlendWeight > 0f;
			PostProcessVolume.PostModify();
			if (blendWeight != 0f && ((APostProcessVolume)PostProcessVolume).BlendWeight == 0f)
			{
				Action<bool>? blendOutCallback = BlendOutCallback;
				BlendOutCallback = null;
				CurrentBlendStatus = EPostProcessBlendStatus.FullHide;
				blendOutCallback?.Invoke(obj: true);
			}
			break;
		}
	}

	public void Destroy()
	{
		AKuroPostProcessVolume? postProcessVolume = PostProcessVolume;
		if (postProcessVolume != null && ((UnrealObject)postProcessVolume).IsValid())
		{
			((APostProcessVolume)PostProcessVolume).BlendWeight = 0f;
			((APostProcessVolume)PostProcessVolume).bUnbound = false;
			((APostProcessVolume)PostProcessVolume).bEnabled = false;
			((APostProcessVolume)PostProcessVolume).Priority = 0f;
			ActorSystem.Instance.Put("SeamlessTravelPostProcess.Destroy", (AActor)(object)PostProcessVolume, (TClearFunction)null);
		}
		PostProcessVolume = null;
		ActorComp = null;
		Context = null;
		CurrentBlendStatus = EPostProcessBlendStatus.FullHide;
		BlendInCallback = null;
		BlendOutCallback = null;
	}

	public void AppearEffect(Action<bool> callback)
	{
		if (IsInit)
		{
			AKuroPostProcessVolume? postProcessVolume = PostProcessVolume;
			if (postProcessVolume != null && ((UnrealObject)postProcessVolume).IsValid())
			{
				BlendInCallback = callback;
				CurrentBlendStatus = EPostProcessBlendStatus.BlendIn;
				return;
			}
		}
		callback(obj: false);
	}

	public void DisappearEffect(Action<bool> callback)
	{
		if (IsInit)
		{
			AKuroPostProcessVolume? postProcessVolume = PostProcessVolume;
			if (postProcessVolume != null && ((UnrealObject)postProcessVolume).IsValid())
			{
				BlendOutCallback = callback;
				CurrentBlendStatus = EPostProcessBlendStatus.BlendOut;
				return;
			}
		}
		callback(obj: false);
	}

	public TArray<AActor> GetSeamlessTravelActors(TArray<AActor> arr)
	{
		if (PostProcessVolume != null)
		{
			arr.Add((AActor)(object)PostProcessVolume);
		}
		return arr;
	}
}
