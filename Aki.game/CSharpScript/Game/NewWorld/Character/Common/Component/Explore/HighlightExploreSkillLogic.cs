using System;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class HighlightExploreSkillLogic
{
	private const string DEFAULT_HIGHLIGHT_TAG = "角色.Common.技能通用标识.探索技能高亮";

	private int HighlightTagId = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.探索技能高亮"];

	private ERouletteExploreId ExploreToolId = ERouletteExploreId.钩索;

	private int ItemId = -1;

	private bool NeedRevertSkill;

	private bool Highlighting;

	private float Duration;

	private TimerHandle? TimerHandle;

	private BaseTagComponent? TagComponent;

	private BaseExploreComponent? ExploreComponent;

	public void Init(BaseExploreComponent exploreComponent)
	{
		Log.Instance.Info((ELogModule)29, (ELogAuthor)80, exploreComponent.LogKey + "高亮模块初始化", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)exploreComponent).Entity).Id)));
		ExploreComponent = exploreComponent;
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(HighlightTagId))
		{
			TagComponent.RemoveTag(HighlightTagId);
			exploreComponent.TagComponent?.AddTag(HighlightTagId);
		}
		TagComponent = exploreComponent.TagComponent;
	}

	public void Dispose()
	{
		Log instance = Log.Instance;
		string text = ExploreComponent?.LogKey + "高亮模块清理";
		BaseExploreComponent? exploreComponent = ExploreComponent;
		(string, object) reference = ("EntityId", (exploreComponent != null) ? new int?(((ObjectBase)((EntityComponent)exploreComponent).Entity).Id) : ((int?)null));
		instance.Info((ELogModule)29, (ELogAuthor)80, text, new ReadOnlySpan<(string, object)>(in reference));
		if (Highlighting)
		{
			OnHideHighlightExploreSkill(needRevertSkill: true);
		}
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		ExploreComponent = null;
		TagComponent = null;
	}

	public int GetHighlightSkillId()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!Highlighting)
		{
			return 0;
		}
		SVisionData visionData = PhantomUtil.GetVisionData((int)ExploreToolId);
		if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null && visionData.类型 == TEnumAsByte<EVisionType>.op_Implicit(EVisionType.探索))
		{
			return visionData.技能ID;
		}
		return 0;
	}

	public int GetHighlightExploreToolId()
	{
		if (!Highlighting)
		{
			return 0;
		}
		return (int)ExploreToolId;
	}

	public void ShowHighlightExploreSkill(int exploreToolId, float duration, bool? needRevertSkill, string? tagName = null, int? itemId = null, bool? needTips = null, bool? autoHideAfterUseExploreSkill = null)
	{
		if (Highlighting)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("当前ExploreToolId", ExploreToolId);
			buffer[1] = ("高亮ExploreToolId", exploreToolId);
			instance.Info((ELogModule)119, (ELogAuthor)80, "上一次高亮探索技能未结束", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if ((exploreToolId != 1013 || !GameModeModel.Instance.IsMulti) && (exploreToolId != 3001 || itemId.HasValue) && (exploreToolId == 3001 || !itemId.HasValue))
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName ?? "角色.Common.技能通用标识.探索技能高亮");
			if (tagIdByName == 0)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)80, "高亮探索技能对应Tag未注册,请检查", new ReadOnlySpan<(string, object)>(("tagName", (object)tagName)));
				return;
			}
			if (!RouletteModel.Instance.GetCurrentExploreRouletteListData().IsExploreSkillIdAllowEquip(exploreToolId))
			{
				Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "尝试高亮的探索技能禁止在当前轮盘类型装配", new ReadOnlySpan<(string, object)>(("Id", (object)exploreToolId)));
				return;
			}
			if (!ExploreComponent.CheckAllowLevelEventHighlightSkill())
			{
				Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "尝试高亮技能失败, CheckAllowLevelEventHighlightSkill判定不通过", new ReadOnlySpan<(string, object)>(("Id", (object)exploreToolId)));
				return;
			}
			HighlightTagId = tagIdByName;
			ExploreToolId = (ERouletteExploreId)exploreToolId;
			ItemId = itemId ?? (-1);
			NeedRevertSkill = needRevertSkill == true;
			Duration = ((duration > 0f) ? (duration * (float)TimeUtil.Instance.InverseMillisecond) : (-1f));
			Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "主动触发玩家探索技能高亮", new ReadOnlySpan<(string, object)>(("Id", (object)exploreToolId)));
			OnShowHighlightExploreSkill(needTips == true, autoHideAfterUseExploreSkill ?? true);
		}
	}

	public void HideHighlightExploreSkill()
	{
		if (Highlighting)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "主动触发玩家探索技能取消高亮", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
			OnHideHighlightExploreSkill(NeedRevertSkill);
		}
	}

	private void TryAddTag()
	{
		if (TagComponent != null && !TagComponent.HasTag(HighlightTagId))
		{
			TagComponent.AddTag(HighlightTagId);
		}
	}

	private void TryRemoveTag()
	{
		if (TagComponent != null && TagComponent.HasTag(HighlightTagId))
		{
			TagComponent.RemoveTag(HighlightTagId);
		}
	}

	private void OnShowHighlightExploreSkill(bool needTips, bool autoHideAfterUseExploreSkill)
	{
		Highlighting = true;
		ExploreComponent.OnLevelEventHighlightSkillUpdate(enabled: true);
		EExploreSkillLayer layer = (NeedRevertSkill ? EExploreSkillLayer.LevelEvent : EExploreSkillLayer.Roulette);
		if (ExploreToolId == ERouletteExploreId.道具装配)
		{
			SpecialItemController.Instance.EquipSpecialItem(ItemId, needSwitch: true, needTips, layer);
			CharacterExploreModel.Instance.SetExploreSkillId((int)ExploreToolId, layer, "触发技能高亮");
		}
		else if (CharacterExploreModel.Instance.CheckNeedChangeSkill((int)ExploreToolId, EExploreSkillLayer.LevelEvent))
		{
			RouletteController.Instance.ExploreSkillSetRequest((int)ExploreToolId);
			CharacterExploreModel.Instance.SetExploreSkillId((int)ExploreToolId, layer, "触发技能高亮");
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "开始监听高亮事件", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
		if (autoHideAfterUseExploreSkill)
		{
			EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill);
		}
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnChangeExploreSkill);
		TryAddTag();
		StartTimer();
	}

	private void StartTimer()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (Duration < 0f)
		{
			return;
		}
		if (Duration > 180000f)
		{
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				StartTimer();
			}), 180000f, (Stat)null, (string)null, true, 1f);
		}
		else if (Duration < 20f)
		{
			OnHighlightTimeUp();
		}
		else
		{
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OnHighlightTimeUp();
			}), Duration, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnHideHighlightExploreSkill(bool needRevertSkill)
	{
		Highlighting = false;
		ExploreComponent.OnLevelEventHighlightSkillUpdate(enabled: false);
		TryRemoveTag();
		if (needRevertSkill)
		{
			bool flag = true;
			if (ExploreToolId == ERouletteExploreId.辅助机)
			{
				int playerId = CreatureModel.Instance.GetPlayerId();
				WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
				PlayerFollowableComponent playerFollowableComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerFollowableComponent>() : null);
				if (playerFollowableComponent != null && playerFollowableComponent.IsFollowerEnable())
				{
					flag = false;
				}
			}
			CharacterExploreModel.Instance.ResetExplodeSkillId(EExploreSkillLayer.LevelEvent, "OnHideHighlightExploreSkill");
			if (flag)
			{
				int topLayerExplodeSkillId = CharacterExploreModel.Instance.GetTopLayerExplodeSkillId();
				RouletteController.Instance.ExploreSkillSetRequest(topLayerExplodeSkillId);
			}
			else
			{
				CharacterExploreModel.Instance.SetExploreSkillId((int)ExploreToolId, EExploreSkillLayer.Roulette, "取消技能高亮");
			}
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "停止监听高亮事件", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
		if (EventSystem.Instance.Has<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill))
		{
			EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill);
		}
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnChangeExploreSkill);
		if (TimerHandle != null && TimerSystem.Instance.Has(TimerHandle))
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		Duration = 0f;
	}

	private void OnHighlightTimeUp()
	{
		Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "高亮时间结束，玩家探索技能取消高亮", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
		OnHideHighlightExploreSkill(NeedRevertSkill);
	}

	private void OnChangeExploreSkill()
	{
		if (RouletteModel.Instance.CurrentExploreSkillId == (int)ExploreToolId)
		{
			if (ExploreToolId == ERouletteExploreId.道具装配)
			{
				if (RouletteModel.Instance.CurrentEquipItemId == ItemId)
				{
					TryAddTag();
				}
				else
				{
					TryRemoveTag();
				}
			}
			else
			{
				Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "切换探索技能，玩家探索技能高亮", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
				TryAddTag();
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "切换探索技能，玩家探索技能取消高亮", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
			TryRemoveTag();
		}
	}

	private void OnUseExploreSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		int num = (int)(ExploreToolId - 1001 + 210001);
		if (skillId != num)
		{
			SVisionData visionData = PhantomUtil.GetVisionData((int)ExploreToolId);
			if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null)
			{
				num = visionData.技能ID;
			}
		}
		if (skillId == num)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)80, "使用高亮技能，玩家探索技能取消高亮", new ReadOnlySpan<(string, object)>(("Id", (object)ExploreToolId)));
			OnHideHighlightExploreSkill(NeedRevertSkill);
		}
	}
}
