using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.GamePlay.TriggerItems;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetDataLayerTransition : LevelEventBase
{
	public LevelEventSetDataLayerTransition(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		SetDataLayerTransitions val = (SetDataLayerTransitions)(object)((inParams is SetDataLayerTransitions) ? inParams : null);
		string pathName = val.VolumeActor.PathName;
		string[] array = pathName.Split('.');
		if (array.Length < 3)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[SetDataLayerTransition]actor路径错误", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return;
		}
		string text = array[1] + "." + array[2];
		EntityHandle entityHandle = LevelGamePlayUtils.GetEntityHandle(null, context);
		if (entityHandle != null && entityHandle.Valid)
		{
			WorldEntity? entity = entityHandle.Entity;
			SceneItemReferenceComponent sceneItemReferenceComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemReferenceComponent>() : null);
			if (sceneItemReferenceComponent != null && !sceneItemReferenceComponent.IsValidPlatFormPath(text))
			{
				return;
			}
		}
		FName value = FNameUtil.GetDynamicFName(text).Value;
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroActorSubsystem.StaticClass()));
		AActor actor = ((UKuroActorSubsystem)((subsystem is UKuroActorSubsystem) ? subsystem : null)).GetActor(value);
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Warn((ELogModule)119, (ELogAuthor)40, "[SetDataLayerTransition]目标actor尚不存在", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return;
		}
		if (!(actor is BP_TsTransitionWorldPartitionTriggerVolumeWrapper_C bP_TsTransitionWorldPartitionTriggerVolumeWrapper_C))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[SetDataLayerTransition]目标actor不是BP_TsTransitionWorldPartitionTriggerVolumeWrapper_C", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
			return;
		}
		TsTransitionWorldPartitionTriggerVolume targetVolume = bP_TsTransitionWorldPartitionTriggerVolumeWrapper_C.TargetVolume;
		if (targetVolume == null || !((UnrealObject)targetVolume).IsValid())
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[SetDataLayerTransition]目标volume尚不存在", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
		}
		else if (targetVolume != null)
		{
			TsTransitionWorldPartitionTriggerVolume tsTransitionWorldPartitionTriggerVolume = targetVolume;
			tsTransitionWorldPartitionTriggerVolume.SetMatForActivatingDataLayersByPath(val.MaterialDataForEnable);
			tsTransitionWorldPartitionTriggerVolume.SetMatForDeactivatingDataLayersByPath(val.MaterialDataForDisable);
			tsTransitionWorldPartitionTriggerVolume.SetSeqForSourceInByPath(val.VolumeEnterSeq);
			tsTransitionWorldPartitionTriggerVolume.SetSeqForSourceOutByPath(val.VolumeOutSeq);
		}
		else
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[SetDataLayerTransition]目标volume不是TsTransitionWorldPartitionTriggerVolume", new ReadOnlySpan<(string, object)>(("RefPath", (object)pathName)));
		}
	}
}
