using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Utils;

public sealed class Formation3DEffectFade : IDisposable
{
	private readonly int EffectHandle;

	private readonly Func<AActor?> ResolveActor;

	private PD_CharacterControllerData_C? Data;

	private PD_CharacterControllerData_C? OwnedData;

	private CharRenderingComponent? Rendering;

	private UKuroMaterialControllerComponent? Controller;

	private int MaterialHandle = -1;

	private int LoadHandle = -1;

	private bool LoadComplete;

	private bool Started;

	private bool Disposed;

	private bool Finished;

	private float Elapsed;

	private float Duration;

	private long LastFrame;

	public bool IsFinished
	{
		get
		{
			if (!Finished)
			{
				return Disposed;
			}
			return true;
		}
	}

	public bool IsFading
	{
		get
		{
			if (Started)
			{
				return !IsFinished;
			}
			return false;
		}
	}

	public bool IsPrepared
	{
		get
		{
			if (LoadComplete)
			{
				AActor val = ResolveActor();
				if (val == null)
				{
					return false;
				}
				return ((UnrealObject)val).IsValid();
			}
			return false;
		}
	}

	public Formation3DEffectFade(int effectHandle)
		: this(() => EffectSystem.Instance.GetSureEffectActor(effectHandle), effectHandle)
	{
	}

	public Formation3DEffectFade(Func<AActor?> resolveActor, int effectHandle = 0)
	{
		EffectHandle = effectHandle;
		ResolveActor = resolveActor;
		string effectPath = EffectUtil.GetEffectPath("ChangeRoleMaterialController");
		if (string.IsNullOrEmpty(effectPath))
		{
			LoadComplete = true;
			return;
		}
		Data = ResourceSystem.Instance.GetLoadedAsset<PD_CharacterControllerData_C>(effectPath);
		PD_CharacterControllerData_C? data = Data;
		if (data != null && ((UnrealObject)data).IsValid())
		{
			LoadComplete = true;
			return;
		}
		LoadHandle = ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(effectPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? data2, string _) =>
		{
			if (!Disposed)
			{
				Data = data2;
				LoadComplete = true;
			}
		}), 100, "Ui.UiSceneModel");
	}

	public bool TryStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (Disposed)
		{
			return false;
		}
		if (Started || Finished)
		{
			return true;
		}
		if (!LoadComplete)
		{
			return false;
		}
		AActor val = ResolveActor();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		Rendering = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerComponent.StaticClass()));
		Controller = (UKuroMaterialControllerComponent?)(object)((componentByClass is UKuroMaterialControllerComponent) ? componentByClass : null);
		PD_CharacterControllerData_C? data = Data;
		if (data != null && ((UnrealObject)data).IsValid())
		{
			CharRenderingComponent? rendering = Rendering;
			if (rendering != null && ((UnrealObject)rendering).IsValid())
			{
				UKuroMaterialControllerComponent? controller = Controller;
				if (controller != null && controller.CheckInit())
				{
					PD_CharacterControllerData_C pD_CharacterControllerData_C = new PD_CharacterControllerData_C
					{
						DataType = TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Manual),
						MaterialModifyType = TEnumAsByte<ECharacterControllerApplyType>.op_Implicit(ECharacterControllerApplyType.ModifyProperty),
						SpecifiedBodyType = TEnumAsByte<ECharacterBodySpecifiedType>.op_Implicit(ECharacterBodySpecifiedType.All),
						SpecifiedSlotType = TEnumAsByte<ECharacterSlotSpecifiedType>.op_Implicit(ECharacterSlotSpecifiedType.All),
						LoopTime = Data.LoopTime
					};
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).bUseAbsoluteSpaceCurve = ((UKuroMaterialControllerDataAsset)Data).bUseAbsoluteSpaceCurve;
					pD_CharacterControllerData_C.UseDitherEffect = true;
					pD_CharacterControllerData_C.DitherValue = Data.DitherValue;
					pD_CharacterControllerData_C.UseRim = false;
					pD_CharacterControllerData_C.UseOutline = false;
					pD_CharacterControllerData_C.UseDissolve = false;
					pD_CharacterControllerData_C.UseColor = false;
					pD_CharacterControllerData_C.UseTextureSample = false;
					pD_CharacterControllerData_C.UseMotionOffset = false;
					pD_CharacterControllerData_C.UseCustomMaterialEffect = false;
					pD_CharacterControllerData_C.UseParameterModify = false;
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).ForceBattle = false;
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).ForceBattleMask = false;
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).ForceAlphaTest = false;
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).CleanOriginEffect = false;
					pD_CharacterControllerData_C.MaskOriginEffect = false;
					pD_CharacterControllerData_C.ForceUpdateOnAdd = false;
					pD_CharacterControllerData_C.OnlyApplyOnLocalPlayer = false;
					pD_CharacterControllerData_C.NeverApplyOnLocalPlayer = false;
					pD_CharacterControllerData_C.HiddenAfterEffect = false;
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).bUseXRay = false;
					((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).bUseBodyOpacity = false;
					OwnedData = pD_CharacterControllerData_C;
					((UKuroMaterialControllerDataAsset)OwnedData).ResetDataCache(true);
					MaterialHandle = Rendering.AddMaterialControllerData((UObject?)(object)OwnedData);
					if (MaterialHandle < 0)
					{
						UnrealLogger.Warn($"[FormationMipEffect] FadeUnavailable Effect={EffectHandle} Reason=AddFailed");
						Finished = true;
						return true;
					}
					Controller.SetHandlePause(MaterialHandle, true);
					Duration = Math.Max(Data.LoopTime.Start, 0.001f);
					LastFrame = UKismetSystemLibrary.GetFrameCount();
					Apply(0f);
					Flush(forceAll: true);
					Started = true;
					return true;
				}
			}
		}
		UnrealLogger.Warn($"[FormationMipEffect] FadeUnavailable Effect={EffectHandle}");
		Finished = true;
		return true;
	}

	public void Tick(float deltaTime)
	{
		if (!Started || Finished || Disposed || deltaTime <= 0f)
		{
			return;
		}
		AActor val = ResolveActor();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		long frameCount = UKismetSystemLibrary.GetFrameCount();
		if (frameCount != LastFrame)
		{
			LastFrame = frameCount;
			Elapsed = Math.Min(Duration, Elapsed + deltaTime);
			if (Elapsed < Duration)
			{
				Apply(Elapsed);
				Flush();
				return;
			}
			Finished = true;
			RemoveOwnedHandle();
			Rendering?.SetDitherEffect(1f, ECharacterDitherType.UnDefined);
			Flush(forceAll: true);
		}
	}

	private void Apply(float elapsed)
	{
		Controller.SeekHandleFactor(MaterialHandle, elapsed);
		float num = (((UKuroMaterialControllerDataAsset)Data).bUseAbsoluteSpaceCurve ? elapsed : (elapsed / Duration));
		FKuroCurveFloat start = Data.DitherValue.Start;
		float ditherRate = Math.Clamp(UKuroCurveLibrary.GetValue_Float(ref start, num), 0f, 1f);
		Rendering.SetDitherEffect(ditherRate, ECharacterDitherType.UnDefined);
	}

	private void Flush(bool forceAll = false)
	{
		UKuroMaterialControllerComponent? controller = Controller;
		if (controller == null || !((UnrealObject)controller).IsValid())
		{
			return;
		}
		if (!forceAll)
		{
			Controller.UpdateEffects();
			return;
		}
		Controller.MarkForceUpdateAllOnce();
		Controller.SetUpdateForce(true);
		try
		{
			Controller.UpdateEffects();
		}
		finally
		{
			Controller.SetUpdateForce(false);
		}
	}

	private void RemoveOwnedHandle()
	{
		if (MaterialHandle >= 0)
		{
			CharRenderingComponent? rendering = Rendering;
			if (rendering != null && ((UnrealObject)rendering).IsValid())
			{
				Rendering.RemoveMaterialControllerData(MaterialHandle);
			}
		}
		MaterialHandle = -1;
	}

	public void Dispose()
	{
		if (Disposed)
		{
			return;
		}
		Disposed = true;
		if (LoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandle);
		}
		RemoveOwnedHandle();
		if (Started && !Finished)
		{
			CharRenderingComponent? rendering = Rendering;
			if (rendering != null && ((UnrealObject)rendering).IsValid())
			{
				Rendering.SetDitherEffect(1f, ECharacterDitherType.UnDefined);
				Flush(forceAll: true);
			}
		}
		LoadHandle = -1;
		OwnedData = null;
		Data = null;
		Rendering = null;
		Controller = null;
	}
}
