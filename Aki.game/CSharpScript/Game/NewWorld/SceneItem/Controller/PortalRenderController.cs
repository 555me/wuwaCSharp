using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[TickController(0)]
public class PortalRenderController : ControllerBase
{
	public int MaxCaptureUpdatesPerTick = 1;

	public bool EnableRenderTargetPoolAdjustment;

	public bool UseOffAxisProjection = true;

	public bool CaptureDebugEnabled;

	private const int DEFAULT_RENDER_TARGET_SIZE = 64;

	private const float DEFAULT_MAX_VIEW_DISTANCE = 1f;

	private const int CAPTURE_RENDER_TARGET_POOL_MIN = 600;

	private const string RENDER_TARGET_POOL_MIN_CVAR = "r.RenderTargetPoolMin";

	private readonly List<PortalRenderCaptureEntry> CaptureEntries = new List<PortalRenderCaptureEntry>();

	private readonly List<(UTextureRenderTarget2D Rt, int EffectHandle)> RetiringRenderTargets = new List<(UTextureRenderTarget2D, int)>();

	private int NextCaptureHandle = 1;

	private int RoundRobinIndex;

	private int? RenderTargetPoolMinBeforeCapture;

	private readonly Transform TmpCameraTrans = Transform.Create();

	private readonly Vector TmpLoc = Vector.Create();

	private readonly Rotator TmpRot = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private static PortalRenderController? _Instance;

	public static PortalRenderController Instance => _Instance;

	public int RegisterCapture(PortalRenderCaptureParams @params, int ownerEntityId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		PortalRenderCaptureEntry portalRenderCaptureEntry = null;
		try
		{
			TryAcquireRenderTargetPool();
			UTextureRenderTarget2D val = UKismetRenderingLibrary.CreateRenderTarget2D((UObject)(object)GlobalData.World, 64, 64, (ETextureRenderTargetFormat)2, (Nullable)new FLinearColor(0f, 0f, 0f, 0f), false);
			if (val == null)
			{
				TryReleaseRenderTargetPool();
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 创建RT失败,注册捕获取消", default(ReadOnlySpan<(string, object)>));
				return -1;
			}
			portalRenderCaptureEntry = new PortalRenderCaptureEntry(@params, NextCaptureHandle, ownerEntityId, val, isDynamicRt: true, null, 1f, enabled: false);
			@params.Capture.TextureTarget = val;
			CaptureEntries.Add(portalRenderCaptureEntry);
			Log.Instance.Info((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 注册捕获实例", new ReadOnlySpan<(string, object)>(("Handle", (object)portalRenderCaptureEntry.Handle)));
			return NextCaptureHandle++;
		}
		catch
		{
			if (portalRenderCaptureEntry != null)
			{
				CaptureEntries.Remove(portalRenderCaptureEntry);
				ReleaseDynamicRenderTarget(portalRenderCaptureEntry);
			}
			TryReleaseRenderTargetPool();
			throw;
		}
	}

	public void UnregisterCapture(int handle, int retiringEffectHandle = 0)
	{
		int num = CaptureEntries.FindIndex((PortalRenderCaptureEntry e) => e.Handle == handle);
		if (num < 0)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 注销捕获实例失败,句柄不存在", new ReadOnlySpan<(string, object)>(("Handle", (object)handle)));
			return;
		}
		PortalRenderCaptureEntry portalRenderCaptureEntry = CaptureEntries[num];
		if (portalRenderCaptureEntry.IsDynamicRt && portalRenderCaptureEntry.Rt != null && retiringEffectHandle != 0 && EffectSystem.Instance.IsValid(retiringEffectHandle))
		{
			USceneCaptureComponent2D capture = portalRenderCaptureEntry.Params.Capture;
			if (((UnrealObject)capture).IsValid())
			{
				((USceneCaptureComponent)capture).bCaptureEveryFrame = false;
				((USceneCaptureComponent)capture).bCaptureOnMovement = false;
				if (capture.TextureTarget == portalRenderCaptureEntry.Rt)
				{
					capture.TextureTarget = null;
				}
			}
			RetiringRenderTargets.Add((portalRenderCaptureEntry.Rt, retiringEffectHandle));
			portalRenderCaptureEntry.Rt = null;
			portalRenderCaptureEntry.IsDynamicRt = false;
		}
		else
		{
			ReleaseDynamicRenderTarget(portalRenderCaptureEntry);
		}
		CaptureEntries.RemoveAt(num);
		TryReleaseRenderTargetPool();
		if (RoundRobinIndex >= CaptureEntries.Count)
		{
			RoundRobinIndex = 0;
		}
		Log.Instance.Info((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 注销捕获实例", new ReadOnlySpan<(string, object)>(("Handle", (object)handle)));
	}

	public void SetCaptureRenderTexture(int handle, UTextureRenderTarget2D rt)
	{
		PortalRenderCaptureEntry portalRenderCaptureEntry = FindCaptureEntry(handle);
		if (portalRenderCaptureEntry != null)
		{
			ReleaseDynamicRenderTarget(portalRenderCaptureEntry);
			portalRenderCaptureEntry.Rt = rt;
			portalRenderCaptureEntry.IsDynamicRt = false;
			portalRenderCaptureEntry.Params.Capture.TextureTarget = rt;
		}
	}

	public void SetCaptureEnabled(int handle, bool enabled)
	{
		PortalRenderCaptureEntry portalRenderCaptureEntry = FindCaptureEntry(handle);
		if (portalRenderCaptureEntry != null)
		{
			portalRenderCaptureEntry.Enabled = enabled;
		}
	}

	public void SetCaptureMaxViewDistance(int handle, float maxViewDistance)
	{
		PortalRenderCaptureEntry portalRenderCaptureEntry = FindCaptureEntry(handle);
		if (portalRenderCaptureEntry != null)
		{
			portalRenderCaptureEntry.MaxViewDistance = maxViewDistance;
		}
	}

	public void SwitchMeshMaterialTexture(SceneInteractionActor interactionActor, string meshActorKey, string paramName, UTexture texture)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		AActor? actorByKey = interactionActor.GetActorByKey(meshActorKey);
		AActor? obj = ((actorByKey is AStaticMeshActor) ? actorByKey : null);
		UStaticMeshComponent val = ((obj != null) ? ((AStaticMeshActor)obj).StaticMeshComponent : null);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 切换Mesh材质纹理失败,取不到StaticMeshComponent", new ReadOnlySpan<(string, object)>(("MeshActorKey", (object)meshActorKey)));
			return;
		}
		UMaterialInterface material = ((UPrimitiveComponent)val).GetMaterial(0);
		if (material == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 切换Mesh材质纹理失败,取不到源材质", new ReadOnlySpan<(string, object)>(("MeshActorKey", (object)meshActorKey)));
			return;
		}
		UMaterialInstanceDynamic val2 = ((UPrimitiveComponent)val).CreateDynamicMaterialInstance(0, material, default(FName));
		if (val2 == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 切换Mesh材质纹理失败,创建动态材质失败", new ReadOnlySpan<(string, object)>(("MeshActorKey", (object)meshActorKey)));
		}
		else
		{
			val2.SetTextureParameterValue(FNameUtil.GetDynamicFName(paramName).Value, texture);
		}
	}

	public bool SwitchEffectNiagaraTexture(SceneInteractionActor interactionActor, string effectActorKey, string userParameterName, UTexture texture)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!(interactionActor.GetActorByKey(effectActorKey) is BP_EffectActor_C bP_EffectActor_C) || !((UnrealObject)bP_EffectActor_C).IsValid() || bP_EffectActor_C.EffectComponent == 0)
		{
			return false;
		}
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(bP_EffectActor_C.EffectComponent);
		if (!niagaraComponent.IsValid())
		{
			return false;
		}
		niagaraComponent.SetVariableTypedObject(FNameUtil.GetDynamicFName(userParameterName).Value, UTexture.StaticClass(), (UObject?)(object)texture);
		return true;
	}

	protected override void OnTick(float delta)
	{
		for (int num = RetiringRenderTargets.Count - 1; num >= 0; num--)
		{
			(UTextureRenderTarget2D, int) tuple = RetiringRenderTargets[num];
			if (!EffectSystem.Instance.IsValid(tuple.Item2))
			{
				if (((UnrealObject)tuple.Item1).IsValid())
				{
					UKismetRenderingLibrary.ReleaseRenderTarget2D(tuple.Item1);
				}
				RetiringRenderTargets.RemoveAt(num);
			}
		}
		for (int num2 = CaptureEntries.Count - 1; num2 >= 0; num2--)
		{
			PortalRenderCaptureEntry portalRenderCaptureEntry = CaptureEntries[num2];
			if (EntitySystem.Instance.Get(portalRenderCaptureEntry.OwnerEntityId) == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Handle", portalRenderCaptureEntry.Handle);
				buffer[1] = ("OwnerEntityId", portalRenderCaptureEntry.OwnerEntityId);
				instance.Warn((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 捕获实例所属实体已销毁,自动注销捕获", (ReadOnlySpan<(string, object)>)buffer);
				UnregisterCapture(portalRenderCaptureEntry.Handle);
			}
		}
		if (CaptureEntries.Count == 0)
		{
			TryReleaseRenderTargetPool();
			return;
		}
		int num3 = Math.Min(MaxCaptureUpdatesPerTick, CaptureEntries.Count);
		for (int i = 0; i < num3; i++)
		{
			if (RoundRobinIndex >= CaptureEntries.Count)
			{
				RoundRobinIndex = 0;
			}
			PortalRenderCaptureEntry entry = CaptureEntries[RoundRobinIndex++];
			UpdateCaptureEntry(entry);
		}
	}

	protected override bool OnClear()
	{
		foreach (PortalRenderCaptureEntry captureEntry in CaptureEntries)
		{
			ReleaseDynamicRenderTarget(captureEntry);
		}
		CaptureEntries.Clear();
		foreach (var retiringRenderTarget in RetiringRenderTargets)
		{
			if (((UnrealObject)retiringRenderTarget.Rt).IsValid())
			{
				UKismetRenderingLibrary.ReleaseRenderTarget2D(retiringRenderTarget.Rt);
			}
		}
		RetiringRenderTargets.Clear();
		TryReleaseRenderTargetPool();
		RoundRobinIndex = 0;
		NextCaptureHandle = 1;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		foreach (PortalRenderCaptureEntry captureEntry in CaptureEntries)
		{
			ReleaseDynamicRenderTarget(captureEntry);
		}
		CaptureEntries.Clear();
		foreach (var retiringRenderTarget in RetiringRenderTargets)
		{
			if (((UnrealObject)retiringRenderTarget.Rt).IsValid())
			{
				UKismetRenderingLibrary.ReleaseRenderTarget2D(retiringRenderTarget.Rt);
			}
		}
		RetiringRenderTargets.Clear();
		TryReleaseRenderTargetPool();
		RoundRobinIndex = 0;
		return true;
	}

	private void ReleaseDynamicRenderTarget(PortalRenderCaptureEntry entry)
	{
		UTextureRenderTarget2D rt = entry.Rt;
		if (entry.IsDynamicRt && rt != null)
		{
			if (((UnrealObject)entry.Params.Capture).IsValid() && entry.Params.Capture.TextureTarget == rt)
			{
				entry.Params.Capture.TextureTarget = null;
			}
			if (((UnrealObject)rt).IsValid())
			{
				UKismetRenderingLibrary.ReleaseRenderTarget2D(rt);
			}
			entry.Rt = null;
			entry.IsDynamicRt = false;
		}
	}

	private void TryAcquireRenderTargetPool()
	{
		if (EnableRenderTargetPoolAdjustment && CaptureEntries.Count == 0 && RetiringRenderTargets.Count == 0)
		{
			int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.RenderTargetPoolMin");
			RenderTargetPoolMinBeforeCapture = consoleVariableIntValue;
			int num = Math.Max(consoleVariableIntValue, 600);
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.RenderTargetPoolMin", num);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Before", consoleVariableIntValue);
			buffer[1] = ("After", num);
			instance.Info((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 扩大RenderTargetPool", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void TryReleaseRenderTargetPool()
	{
		if (CaptureEntries.Count == 0 && RetiringRenderTargets.Count == 0 && RenderTargetPoolMinBeforeCapture.HasValue)
		{
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.RenderTargetPoolMin", RenderTargetPoolMinBeforeCapture.Value);
			Log.Instance.Info((ELogModule)74, (ELogAuthor)40, "[PortalRenderController] 恢复RenderTargetPool", new ReadOnlySpan<(string, object)>(("Value", (object)RenderTargetPoolMinBeforeCapture.Value)));
			RenderTargetPoolMinBeforeCapture = null;
		}
	}

	private void UpdateCaptureEntry(PortalRenderCaptureEntry entry)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Transform playerCameraTransform = GetPlayerCameraTransform();
		EPortalCaptureLevel ePortalCaptureLevel = PortalUtils.Instance.ComputeCapturePerformanceLevel(entry.Enabled, playerCameraTransform, entry.Params.SourcePortalWorld);
		if (entry.CurrentLevel != ePortalCaptureLevel)
		{
			entry.CurrentLevel = ePortalCaptureLevel;
			PortalUtils.Instance.ApplyCapturePerformance(entry.Params.Capture, ePortalCaptureLevel, entry.MaxViewDistance);
		}
		if (UseOffAxisProjection)
		{
			PortalUtils.Instance.UpdateCaptureCameraOffAxis(playerCameraTransform, entry.Params.SourcePortalWorld, entry.Params.TargetPortalWorld, entry.Params.SourcePortalBounds, entry.Params.Capture, CaptureDebugEnabled);
		}
		else
		{
			PortalUtils.Instance.UpdateCaptureCamera(playerCameraTransform, entry.Params.SourcePortalWorld, entry.Params.TargetPortalWorld, entry.Params.SourcePortalBounds, entry.Params.Capture, CaptureDebugEnabled);
		}
	}

	private PortalRenderCaptureEntry? FindCaptureEntry(int handle)
	{
		return CaptureEntries.Find((PortalRenderCaptureEntry e) => e.Handle == handle);
	}

	private Transform GetPlayerCameraTransform()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Transform tmpCameraTrans = TmpCameraTrans;
		APlayerCameraManager playerCameraManager = UGameplayStatics.GetPlayerCameraManager((UObject)(object)GlobalData.World, 0);
		if (playerCameraManager == null)
		{
			tmpCameraTrans.Reset();
			return tmpCameraTrans;
		}
		Vector tmpLoc = TmpLoc;
		FVectorDouble val = playerCameraManager.D_GetCameraLocation();
		tmpLoc.FromUeVector(ref val);
		Rotator tmpRot = TmpRot;
		FRotator cameraRotation = playerCameraManager.GetCameraRotation();
		tmpRot.FromUeRotator(ref cameraRotation);
		tmpCameraTrans.Set((IVector)(object)TmpLoc, (IQuat)(object)TmpRot.Quaternion(TmpQuat), (IVector)(object)Vector.OneVectorProxy);
		return tmpCameraTrans;
	}

	public static PortalRenderController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PortalRenderController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PortalRenderController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
