using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Core;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.Season;

[Model(0)]
public class SeasonModel : ModelBase
{
	private UMaterialParameterCollection? MaterialAssetInternal;

	private ILoopSeasonChange? LoopConfigInternal;

	private readonly Dictionary<int, TsTriggerVolume> RegisteredVolumesByAreaIdInternal = new Dictionary<int, TsTriggerVolume>();

	private readonly HashSet<int> PlayerInsideAreaIdsInternal = new HashSet<int>();

	private static SeasonModel? _Instance;

	public bool IsMaterialReady
	{
		get
		{
			UMaterialParameterCollection? materialAssetInternal = MaterialAssetInternal;
			if (materialAssetInternal == null)
			{
				return false;
			}
			return ((UnrealObject)materialAssetInternal).IsValid();
		}
	}

	public UMaterialParameterCollection? MaterialAsset => MaterialAssetInternal;

	public Nullable TimelineParamName { get; private set; }

	public double CurrentValue { get; set; }

	public double? LastWrittenValue { get; set; }

	public Nullable LastReportedSeason { get; set; }

	public ESeasonDriverPhase DriverPhase { get; set; }

	public ILoopSeasonChange? LoopConfig
	{
		get
		{
			return LoopConfigInternal;
		}
		set
		{
			LoopConfigInternal = value;
			if (value != null)
			{
				LoopConfigByIndex = new ISeasonLoopConfig[4] { value.SpringConfig, value.SummerConfig, value.AutumnConfig, value.WinterConfig };
			}
			else
			{
				LoopConfigByIndex = null;
			}
		}
	}

	public IReadOnlyList<ISeasonLoopConfig>? LoopConfigByIndex { get; private set; }

	public ISeasonLoopState? LoopState { get; set; }

	public List<ISeasonSwitchJob> SwitchQueue { get; } = new List<ISeasonSwitchJob>();

	public HashSet<int> ActiveAreaIds { get; } = new HashSet<int>();

	public static SeasonModel Instance => _Instance;

	public void RegisterVolume(TsTriggerVolume volume)
	{
		int seasonAreaId = volume.SeasonAreaId;
		if (seasonAreaId != 0)
		{
			if (RegisteredVolumesByAreaIdInternal.TryGetValue(seasonAreaId, out TsTriggerVolume value) && value != volume)
			{
				Log.Instance.Warn((ELogModule)349, (ELogAuthor)19, "同一 SeasonAreaId 配到多个 volume", new ReadOnlySpan<(string, object)>(("areaId", (object)seasonAreaId)));
			}
			RegisteredVolumesByAreaIdInternal[seasonAreaId] = volume;
		}
	}

	public void UnregisterVolume(TsTriggerVolume volume)
	{
		int seasonAreaId = volume.SeasonAreaId;
		if (seasonAreaId != 0 && RegisteredVolumesByAreaIdInternal.TryGetValue(seasonAreaId, out TsTriggerVolume value) && value == volume)
		{
			RegisteredVolumesByAreaIdInternal.Remove(seasonAreaId);
		}
	}

	public bool IsAreaActive(int areaId)
	{
		return ActiveAreaIds.Contains(areaId);
	}

	public void ActivateArea(int areaId)
	{
		if (areaId != 0)
		{
			ActiveAreaIds.Add(areaId);
		}
	}

	public void DeactivateArea(int areaId)
	{
		if (areaId != 0)
		{
			ActiveAreaIds.Remove(areaId);
		}
	}

	public void MarkPlayerInside(int areaId)
	{
		if (areaId != 0)
		{
			PlayerInsideAreaIdsInternal.Add(areaId);
		}
	}

	public void MarkPlayerOutside(int areaId)
	{
		if (areaId != 0)
		{
			PlayerInsideAreaIdsInternal.Remove(areaId);
		}
	}

	public bool IsPlayerInside(int areaId)
	{
		return PlayerInsideAreaIdsInternal.Contains(areaId);
	}

	public void PushSwitchJob(ISwitchSeason job, double targetValue, double forwardDistance, TSeasonSwitchCallback? onComplete = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SwitchQueue.Add(new SeasonSwitchJob
		{
			TargetSeason = job.Season,
			TargetValue = targetValue,
			Speed = job.TransitionSpeed,
			RemainDistance = forwardDistance,
			OnComplete = onComplete
		});
	}

	public ISeasonSwitchJob? PeekSwitchHead()
	{
		if (SwitchQueue.Count <= 0)
		{
			return null;
		}
		return SwitchQueue[0];
	}

	public ISeasonSwitchJob? PopSwitchHead()
	{
		if (SwitchQueue.Count > 0)
		{
			ISeasonSwitchJob result = SwitchQueue[0];
			SwitchQueue.RemoveAt(0);
			return result;
		}
		return null;
	}

	public void ClearSwitchQueue()
	{
		FlushPendingCallbacks(success: false);
		SwitchQueue.Clear();
	}

	public void ResetRuntime()
	{
		FlushPendingCallbacks(success: false);
		DriverPhase = ESeasonDriverPhase.Idle;
		LoopConfigInternal = null;
		LoopConfigByIndex = null;
		LoopState = null;
		SwitchQueue.Clear();
		RegisteredVolumesByAreaIdInternal.Clear();
		ActiveAreaIds.Clear();
		PlayerInsideAreaIdsInternal.Clear();
	}

	private void FlushPendingCallbacks(bool success)
	{
		foreach (ISeasonSwitchJob item in SwitchQueue)
		{
			TSeasonSwitchCallback onComplete = item.OnComplete;
			if (onComplete != null)
			{
				item.OnComplete = null;
				try
				{
					onComplete(success);
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)349, (ELogAuthor)19, "切换回调抛异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
			}
		}
	}

	protected override bool OnInit()
	{
		ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>("/Game/Aki/Render/Shaders/Scene/Interaction/MPC_SceneInteraction.MPC_SceneInteraction", (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? result, string _) =>
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			if (result == null || !((UnrealObject)result).IsValid())
			{
				Log.Instance.Error((ELogModule)349, (ELogAuthor)19, "MPC加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Render/Shaders/Scene/Interaction/MPC_SceneInteraction.MPC_SceneInteraction")));
			}
			else
			{
				MaterialAssetInternal = result;
				TimelineParamName = FNameUtil.GetDynamicFName("SeasonTransitionTimeLine");
				BP_MainGameInstance_C? gameInstance = GlobalData.GameInstance;
				UWorld val = ((gameInstance != null) ? UObjectExtensions.GetWorld((UObject)(object)gameInstance) : null);
				if (val != null)
				{
					if (TimelineParamName.HasValue)
					{
						CurrentValue = UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)val, MaterialAssetInternal, TimelineParamName.Value);
					}
					LastWrittenValue = CurrentValue;
				}
			}
		}), 100, "js_undefined");
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ResetRuntime();
		return true;
	}

	protected override bool OnClear()
	{
		ResetRuntime();
		MaterialAssetInternal = null;
		TimelineParamName = null;
		return true;
	}

	public static SeasonModel GetOrCreateInstance()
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
		_Instance = new SeasonModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SeasonModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
