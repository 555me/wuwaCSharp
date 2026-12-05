using System;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotSkillHighLightLogic
{
	private readonly ERouletteExploreId ExploreToolId = ERouletteExploreId.摩托自动巡航;

	private ERouletteExploreId LastExploreToolId = ERouletteExploreId.摩托自动巡航;

	private readonly int HighlightTagId = GameplayTagDefine.EGameplayTagId["系统.自动巡航.探索技能高亮"];

	private bool Highlighting;

	private TimerHandle? TimerHandle;

	private void StartTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnHighlightTimeUp, (float)(AutoPilotModel.Instance.GetSkillHighLightTime() * TimeUtil.Instance.InverseMillisecond), (Stat)null, (string)null, true, 1f);
	}

	private void ClearTimer()
	{
		if (TimerHandle != null && TimerSystem.Instance.Has(TimerHandle))
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public void Dispose()
	{
		if (Highlighting)
		{
			OnHideHighlightExploreSkill();
		}
		ClearTimer();
	}

	public void ShowHighlightExploreSkill()
	{
		if (Highlighting)
		{
			Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "上一次高亮探索技能未结束", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LastExploreToolId = (ERouletteExploreId)RouletteModel.Instance.CurrentExploreSkillId;
		Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "主动触发玩家探索技能高亮", default(ReadOnlySpan<(string, object)>));
		OnShowHighlightExploreSkill();
	}

	public void HideHighlightExploreSkill()
	{
		if (Highlighting)
		{
			Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "主动触发玩家探索技能取消高亮", default(ReadOnlySpan<(string, object)>));
			OnHideHighlightExploreSkill();
		}
	}

	private void TryAddTag()
	{
		Entity? vehicleEntity = AutoPilotModel.Instance.VehicleEntity;
		BaseTagComponent baseTagComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null && !baseTagComponent.HasTag(HighlightTagId))
		{
			baseTagComponent.AddTag(HighlightTagId);
		}
	}

	private void TryRemoveTag()
	{
		Entity? vehicleEntity = AutoPilotModel.Instance.VehicleEntity;
		BaseTagComponent baseTagComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null && baseTagComponent.HasTag(HighlightTagId))
		{
			baseTagComponent.RemoveTag(HighlightTagId);
		}
	}

	private void OnShowHighlightExploreSkill()
	{
		Highlighting = true;
		RouletteController.Instance.ExploreSkillSetRequest((int)ExploreToolId);
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill);
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnChangeExploreSkill);
		TryAddTag();
		StartTimer();
	}

	private void OnHideHighlightExploreSkill()
	{
		Highlighting = false;
		TryRemoveTag();
		RouletteController.Instance.ExploreSkillSetRequest((int)LastExploreToolId);
		EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill);
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnChangeExploreSkill);
		ClearTimer();
	}

	private void OnHighlightTimeUp(float delta)
	{
		Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "高亮时间结束，玩家探索技能取消高亮", default(ReadOnlySpan<(string, object)>));
		OnHideHighlightExploreSkill();
	}

	private void OnChangeExploreSkill()
	{
		if (RouletteModel.Instance.CurrentExploreSkillId == (int)ExploreToolId)
		{
			Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "切换探索技能，玩家探索技能高亮", default(ReadOnlySpan<(string, object)>));
			TryAddTag();
		}
		else
		{
			Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "切换探索技能，玩家探索技能取消高亮", default(ReadOnlySpan<(string, object)>));
			TryRemoveTag();
		}
	}

	private void OnUseExploreSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		SVisionData visionData = PhantomUtil.GetVisionData((int)ExploreToolId);
		if (!((UnrealScriptStructProxy)(object)visionData == (UnrealScriptStructProxy)null))
		{
			int 技能ID = visionData.技能ID;
			if (skillId == 技能ID)
			{
				Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "使用高亮技能，玩家探索技能取消高亮", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
				OnHideHighlightExploreSkill();
			}
		}
	}
}
