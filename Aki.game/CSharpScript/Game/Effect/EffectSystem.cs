using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Common.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class EffectSystem : Singleton, ITickable
{
	public const int EFFECT_REASON_LENGTH_LIMIT = 4;

	public const int EFFECT_LIFETIME_FLOAT_TO_INT = 10000;

	[StaticVariableRuleIgnore]
	private static readonly HashSet<string> EFFECT_BLACK_LIST;

	private readonly KuroEffectSystem KuroEffectSystemInstance = new KuroEffectSystem();

	private static EffectSystem? _instance;

	public static EffectSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EffectSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsEffectSpawnBlocked(int entityId, string? path)
	{
		EffectEnvironment instance = EffectEnvironment.Instance;
		if (instance.IsEffectSourceBlocked(entityId))
		{
			return !instance.IsEffectAllowedForBlockedSource(path);
		}
		return false;
	}

	public bool Initialize()
	{
		UKuroEffectSystemFunctionLibrary.SetUseDebugDrawNew(true);
		return KuroEffectSystemInstance.Initialize();
	}

	public bool Clear()
	{
		return KuroEffectSystemInstance.Clear();
	}

	public void InitializeWithPreview(bool refresh)
	{
		if (!Info.Instance.IsGameRunning() && !KuroEffectSystemInstance.PreviewInitState)
		{
			KuroEffectSystemInstance.InitializeWithPreview(refresh);
		}
	}

	public void Tick(float delta)
	{
		KuroEffectSystemInstance.Tick(delta);
	}

	public void AfterTick(float delta)
	{
	}

	public void ClearPool()
	{
		KuroEffectSystemInstance.ClearPool();
	}

	public int SpawnEffectWithActor(UObject worldContext, AActor? actor, string path, string reason, bool autoPlay = true, EffectContext? context = null, bool isExternalActor = true, EEffectType effectType = EEffectType.Scene)
	{
		if (IsEffectSpawnBlocked((context?.EntityId).GetValueOrDefault(), path))
		{
			return 0;
		}
		return KuroEffectSystemInstance.SpawnEffectWithActor(worldContext, actor, path, reason, autoPlay, context, isExternalActor, effectType);
	}

	public void RemoveKuroEffectHandle(int effectId)
	{
		KuroEffectSystemInstance.RemoveKuroEffectHandle(effectId);
	}

	public int GetEffectLruCount(string path)
	{
		return KuroEffectSystemInstance.GetEffectLruCount(path);
	}

	public int GetEffectLruCapacity()
	{
		return KuroEffectSystemInstance.GetEffectLruCapacity();
	}

	public void SetEffectLruCapacity(int capacity)
	{
		KuroEffectSystemInstance.SetEffectLruCapacity(capacity);
	}

	public int GetEffectLruSize()
	{
		return KuroEffectSystemInstance.GetEffectLruSize();
	}

	public int SpawnUnloopedEffect(UObject? worldContext, in Nullable transform, string? path, string reason, EffectContext? context = null, EEffectType effectType = EEffectType.Scene, Action<int>? beforeInitCallback = null, Action<ELoadEffectResult, int>? callback = null, Action<int>? beforePlayCallback = null, bool prepare = false, bool forceCreateActor = false)
	{
		if (IsEffectSpawnBlocked((context?.EntityId).GetValueOrDefault(), path))
		{
			callback?.Invoke(ELoadEffectResult.CanNotPlay, 0);
			return 0;
		}
		if (path != null && EFFECT_BLACK_LIST.Contains(path))
		{
			return 0;
		}
		return KuroEffectSystemInstance.SpawnUnloopedEffect(worldContext, in transform, path, reason, context, effectType, beforeInitCallback, callback, beforePlayCallback, prepare, forceCreateActor);
	}

	public int SpawnEffect(UObject? worldContext, in Nullable transform, string? path, string reason, EffectContext? context = null, EEffectType effectType = EEffectType.Scene, Action<int>? beforeInitCallback = null, Action<ELoadEffectResult, int>? callback = null, Action<int>? beforePlayCallback = null, bool prepare = false, bool forceCreateActor = false)
	{
		if (IsEffectSpawnBlocked((context?.EntityId).GetValueOrDefault(), path))
		{
			callback?.Invoke(ELoadEffectResult.CanNotPlay, 0);
			return 0;
		}
		if (path != null && EFFECT_BLACK_LIST.Contains(path))
		{
			return 0;
		}
		return KuroEffectSystemInstance.SpawnEffect(worldContext, in transform, path, reason, context, effectType, beforeInitCallback, callback, beforePlayCallback, prepare, forceCreateActor);
	}

	public void DynamicRegisterSpawnCallback(int effectId, Action<ELoadEffectResult, int> callback)
	{
		KuroEffectSystemInstance.DynamicRegisterSpawnCallback(effectId, callback);
	}

	public void ForceCheckPendingInit(int handle)
	{
		KuroEffectSystemInstance.ForceCheckPendingInit(handle);
	}

	public void SetEffectHidden(int handle, bool bHidden, string? reason = null, bool isLogic = false)
	{
		KuroEffectSystemInstance.SetEffectHidden(handle, bHidden, reason, isLogic);
	}

	public bool StopEffectById(int handle, string reason, bool immediately, bool? destroyActor = null)
	{
		return KuroEffectSystemInstance.StopEffectById(handle, reason, immediately, destroyActor);
	}

	public bool IsValid(int id)
	{
		return KuroEffectSystemInstance.IsValid(id);
	}

	public void AddFinishCallback(int id, Action<int> callback)
	{
		KuroEffectSystemInstance.AddFinishCallback(id, callback);
	}

	public void RemoveFinishCallback(int id, Action<int> callback)
	{
		KuroEffectSystemInstance.RemoveFinishCallback(id, callback);
	}

	public OneOf<KuroEffectActorHandle, AActor> GetEffectActor(int id)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return KuroEffectSystemInstance.GetEffectActor(id);
	}

	public AActor? GetSureEffectActor(int id)
	{
		return KuroEffectSystemInstance.GetSureEffectActor(id);
	}

	public OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> GetNiagaraComponent(int id)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return KuroEffectSystemInstance.GetNiagaraComponent(id);
	}

	public UNiagaraComponent? GetSureNiagaraComponent(int id)
	{
		return KuroEffectSystemInstance.GetSureNiagaraComponent(id);
	}

	public void ReplayEffect(int id, string reason, in Nullable transform = null)
	{
		KuroEffectSystemInstance.ReplayEffect(id, reason, in transform);
	}

	public bool IsPlaying(int id)
	{
		return KuroEffectSystemInstance.IsPlaying(id);
	}

	public void SetHandleLifeCycle(int id, float time)
	{
		KuroEffectSystemInstance.SetHandleLifeCycle(id, time);
	}

	public void SetTimeScale(int id, float timeScale, bool ignoreGlobalTimeScale = false)
	{
		KuroEffectSystemInstance.SetTimeScale(id, timeScale, ignoreGlobalTimeScale);
	}

	public void SetAdditionTimeScale(ETimeScaleSourceType sourceType, int id, float timeScale)
	{
		KuroEffectSystemInstance.SetAdditionTimeScale((int)sourceType, id, timeScale);
	}

	public void SetAdditionTimeScaleEnable(ETimeScaleSourceType sourceType, bool enable)
	{
		KuroEffectSystemInstance.SetAdditionTimeScaleEnable((int)sourceType, enable);
	}

	public bool GetAdditionTimeScaleEnable(ETimeScaleSourceType sourceType)
	{
		return KuroEffectSystemInstance.GetAdditionTimeScaleEnable((int)sourceType);
	}

	public void FreezeHandle(int id, bool freeze, bool force = false)
	{
		KuroEffectSystemInstance.FreezeHandle(id, freeze, force);
	}

	public bool IsHandleFreeze(int id)
	{
		return KuroEffectSystemInstance.IsHandleFreeze(id);
	}

	public bool HandleSeekToTime(int id, float time, bool autoLoop, bool force = false)
	{
		return KuroEffectSystemInstance.HandleSeekToTime(id, time, autoLoop, force);
	}

	public void HandleSeekToTimeWithProcess(int id, float time, bool seekContinue = false, float delta = -1f)
	{
		KuroEffectSystemInstance.HandleSeekToTimeWithProcess(id, time, seekContinue, delta);
	}

	public float GetSeekToTargetTime(int id)
	{
		return KuroEffectSystemInstance.GetSeekToTargetTime(id);
	}

	public void SetEffectNotRecord(int id, bool notRecord = true)
	{
		KuroEffectSystemInstance.SetEffectNotRecord(id, notRecord);
	}

	public string GetPath(int id)
	{
		return KuroEffectSystemInstance.GetPath(id);
	}

	public void SetEffectDataByNiagaraParam(int id, SNiagaraParam niagaraParam, bool resetPassTime)
	{
		KuroEffectSystemInstance.SetEffectDataByNiagaraParam(id, niagaraParam, resetPassTime);
	}

	public void SetEffectParameterNiagara(int id, EffectParameterNiagara? parameter)
	{
		KuroEffectSystemInstance.SetEffectParameterNiagara(id, parameter);
	}

	public void SetEffectDataFloatConstParam(int id, in FName paramName, float value)
	{
		KuroEffectSystemInstance.SetEffectDataFloatConstParam(id, in paramName, value);
	}

	public void SetEffectExtraState(int effectId, int extraState)
	{
		KuroEffectSystemInstance.SetEffectExtraState(effectId, extraState);
	}

	public void SetEffectIgnoreVisibilityOptimize(int effectId, bool ignore)
	{
		KuroEffectSystemInstance.SetEffectIgnoreVisibilityOptimize(effectId, ignore);
	}

	public void SetEffectStoppingTime(int effectId, bool stoppingTime, EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		KuroEffectSystemInstance.SetEffectStoppingTime(effectId, stoppingTime, source);
	}

	public void SetEffectStoppingTimeFromEntity(int entityId, bool stoppingTime, EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		KuroEffectSystemInstance.SetEffectStoppingTimeFromEntity(entityId, stoppingTime, source);
	}

	public void SetEntityUltraSkillState(int entityId, bool inUltraSkill)
	{
		KuroEffectSystemInstance.SetEntityUltraSkillState(entityId, inUltraSkill);
	}

	public bool IsEntityInUltraSkill(int entityId)
	{
		return KuroEffectSystemInstance.IsEntityInUltraSkill(entityId);
	}

	public void ClearUltraSkillState()
	{
		KuroEffectSystemInstance.ClearUltraSkillState();
	}

	public float GlobalStoppingPlayTime(EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		return KuroEffectSystemInstance.GlobalStoppingPlayTime(source);
	}

	public bool GlobalStoppingTime(EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		return KuroEffectSystemInstance.GlobalStoppingTime(source);
	}

	public void SetGlobalStoppingTime(bool stoppingTime, float playTime, EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		KuroEffectSystemInstance.SetGlobalStoppingTime(stoppingTime, playTime, source);
	}

	public void AttachToEffectSkeletalMesh(int id, AActor attachActor, in Nullable socketName, EAttachmentRule transformRule)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		KuroEffectSystemInstance.AttachToEffectSkeletalMesh(id, attachActor, in socketName, transformRule);
	}

	public void AttachSkeletalMesh(int id, SkeletalMeshEffectContext context)
	{
		KuroEffectSystemInstance.AttachSkeletalMesh(id, context);
	}

	public void CollectMaterialFloatCurve(int id, in FName key, FKuroCurveFloat value)
	{
		KuroEffectSystemInstance.CollectMaterialFloatCurve(id, in key, value);
	}

	public void CollectMaterialVectorCurve(int id, in FName key, FKuroCurveVector value)
	{
		KuroEffectSystemInstance.CollectMaterialVectorCurve(id, in key, value);
	}

	public void CollectMaterialLinearColorCurve(int id, in FName key, FKuroCurveLinearColor value)
	{
		KuroEffectSystemInstance.CollectMaterialLinearColorCurve(id, in key, value);
	}

	public UEffectModelBase? GetEffectModel(int id)
	{
		return KuroEffectSystemInstance.GetEffectModel(id);
	}

	public float GetTotalPassTime(int id)
	{
		return KuroEffectSystemInstance.GetTotalPassTime(id);
	}

	public float GetPassTime(int id)
	{
		return KuroEffectSystemInstance.GetPassTime(id);
	}

	public bool GetHideOnBurstSkill(int id)
	{
		return KuroEffectSystemInstance.GetHideOnBurstSkill(id);
	}

	public IReadOnlyCollection<int>? GetEffectHandlesFromEntity(int entityId)
	{
		return KuroEffectSystemInstance.GetEffectHandlesFromEntity(entityId);
	}

	public void RegisterCustomCheckOwnerFunc(int id, Func<int, bool> func)
	{
		KuroEffectSystemInstance.RegisterCustomCheckOwnerFunc(id, func);
	}

	public void EnableNiagaraDownSampling()
	{
		Log.Instance.Info((ELogModule)79, (ELogAuthor)37, "Enable Niagara Down Sampling", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Niagara.SystemSimulation.TickOptimizeEnable 1", (APlayerController)null);
	}

	public void DisableNiagaraDownSampling()
	{
		Log.Instance.Info((ELogModule)79, (ELogAuthor)37, "Disable Niagara Down Sampling", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Niagara.SystemSimulation.TickOptimizeEnable 0", (APlayerController)null);
	}

	public void SetEffectQualityLevel(int id, int qualityLevel)
	{
		KuroEffectSystemInstance.SetEffectQualityLevel(id, qualityLevel);
	}

	public void TickHandleInEditor(int id, float delta)
	{
		KuroEffectSystemInstance.TickHandleInEditor(id, delta);
	}

	public float GetLastPlayTime(int id)
	{
		return KuroEffectSystemInstance.GetLastPlayTime(id);
	}

	public float GetLastStopTime(int id)
	{
		return KuroEffectSystemInstance.GetLastStopTime(id);
	}

	public void UpdateBodyEffect(int id, float opacity, bool visible, bool castShadow)
	{
		KuroEffectSystemInstance.UpdateBodyEffect(id, opacity, visible, castShadow);
	}

	public void DebugUpdate(int id, bool dDebugUpdate)
	{
		KuroEffectSystemInstance.DebugUpdate(id, dDebugUpdate);
	}

	public int GetEffectCount()
	{
		return KuroEffectSystemInstance.GetEffectCount();
	}

	public int GetActiveEffectCount()
	{
		return KuroEffectSystemInstance.GetActiveEffectCount();
	}

	public void DebugPrintAllErrorEffects()
	{
		KuroEffectSystemInstance.DebugPrintAllErrorEffects();
	}

	public void DebugPrintCurrentImportanceEffects()
	{
		KuroEffectSystemInstance.DebugPrintCurrentImportanceEffects();
	}

	public void DebugPrintEffect()
	{
		KuroEffectSystemInstance.DebugPrintEffect();
	}

	public int GetPlayerEffectLruSize(int pos)
	{
		return KuroEffectSystemInstance.GetPlayerEffectLruSize(pos);
	}

	public void SetEffectStartRecording(Vector tempVector, Vector centerLocation, float recordDistSquared, Action<int, AActor> onEffectRecorded)
	{
		KuroEffectSystemInstance.SetEffectStartRecording(tempVector, centerLocation, recordDistSquared, onEffectRecorded);
	}

	public static void RefreshEffectSpecData(Dictionary<string, SpecData> specDataMap)
	{
		Instance.KuroEffectSystemInstance.RefreshEffectSpecData(specDataMap);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EffectSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EffectSystem()
	{
		EFFECT_BLACK_LIST = new HashSet<string> { "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_ClusterStuff/Dust/DA_Fx_Sc3_Cluster_Dust_PMMD.DA_Fx_Sc3_Cluster_Dust_PMMD" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
