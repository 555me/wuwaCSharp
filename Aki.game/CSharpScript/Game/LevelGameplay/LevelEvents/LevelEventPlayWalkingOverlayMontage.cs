using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Npc.Logics;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayWalkingOverlayMontage : LevelEventBase
{
	private PlayWalkingOverlayMontage? EventParam;

	private EntityHandle? EntityHandle;

	private int PlayMontageHandle;

	public LevelEventPlayWalkingOverlayMontage(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		CreateWaitEntityTask((EventParam = (PlayWalkingOverlayMontage?)(object)((inParams is PlayWalkingOverlayMontage) ? inParams : null)).EntityId);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		if (EventParam == null)
		{
			FinishExecute(value: true);
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(EventParam.EntityId);
		object obj;
		if (entityByPbDataId == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
		if (entityByPbDataId == null || characterAnimationComponent == null)
		{
			FinishExecute(value: true);
			return;
		}
		EntityHandle = entityByPbDataId;
		PlayMontageConfig config = new PlayMontageConfig(EventParam.RepeatTimes.GetValueOrDefault(), EventParam.LoopDuration.GetValueOrDefault());
		PlayMontageHandle = PlayMontageUtils.Instance.LoadAndPlayMontageByOverlapId(characterAnimationComponent, EventParam.OverlapMontageId, config);
		FinishExecute(value: true);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (EntityHandle == handle)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)27, "实体被移除，PlayRegisteredMontaged保底结束", new ReadOnlySpan<(string, object)>(("PbDataId", (object)handle.PbDataId)));
			if (EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity))
			{
				EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
			}
			if (PlayMontageHandle != 0)
			{
				PlayMontageUtils.Instance.ClearAndStopMontage(PlayMontageHandle);
			}
			FinishExecute(value: true);
		}
	}

	protected override void OnReset()
	{
		if (PlayMontageHandle != 0)
		{
			PlayMontageUtils.Instance.ClearAndEndMontage(PlayMontageHandle);
		}
		EventParam = null;
		EntityHandle = null;
		PlayMontageHandle = 0;
	}
}
