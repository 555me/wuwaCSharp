using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI.DynamicUiPanels;

public class HeartOfTideCrosshairUiPanel : BattleViewDynamicUiBase
{
	private enum EHeartOfTideGameplayType
	{
		Bubble,
		Fish
	}

	private class EChildType
	{
		public const int PnlColor = 0;
	}

	[StaticVariableRuleIgnore]
	private static readonly int BubbleGameplayTagId = GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.杂色消除"];

	[StaticVariableRuleIgnore]
	private static readonly int FishGameplayTagId = GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.大鱼吃小鱼"];

	[StaticVariableRuleIgnore]
	private static readonly int FishAimEntityTagId = GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.大鱼吃小鱼.瞄准实体"];

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<int, string> BubbleColorTagMap = new Dictionary<int, string>
	{
		[GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.杂色消除.金色"]] = "#FFD649FF",
		[GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.杂色消除.红色"]] = "#FF404BFF",
		[GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.杂色消除.绿色"]] = "#68FF99FF",
		[GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.杂色消除.紫色"]] = "#9D66FFFF",
		[GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.杂色消除.蓝色"]] = "#3EC3FFFF"
	};

	[StaticVariableRuleIgnore]
	private static readonly string FishAimedColorHex = "#83EFFFFF";

	[StaticVariableRuleIgnore]
	private static readonly string FishUnaimedColorHex = "#FFFFFFFF";

	private EHeartOfTideGameplayType? CurGameplayType;

	private BaseTagComponent? TagComponent;

	private readonly List<ITagTask> TagTasks = new List<ITagTask>();

	private BattleUiChildViewData? ChildViewData;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		ChildViewData?.AddCallback(EBattleUiChild.BattleHud, OnBattleHudVisibleChanged);
		TagComponent = BattleUiModel.Instance.GetCurRoleData()?.GameplayTagComponent;
		if (TagComponent == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[HeartOfTideCrosshairUiPanel] 未找到当前角色 GameplayTagComponent, 跳过玩法初始化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CurGameplayType = ResolveGameplayType();
		switch (CurGameplayType)
		{
		case EHeartOfTideGameplayType.Bubble:
			RefreshBubbleColor();
			{
				foreach (int key in BubbleColorTagMap.Keys)
				{
					AddTask(TagComponent.ListenForTagAddOrRemove(key, OnBubbleColorTagChanged));
				}
				break;
			}
		case EHeartOfTideGameplayType.Fish:
			RefreshFishColor();
			if (FishAimEntityTagId != 0)
			{
				AddTask(TagComponent.ListenForTagAddOrRemove(FishAimEntityTagId, OnFishAimTagChanged));
			}
			break;
		default:
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[HeartOfTideCrosshairUiPanel] 未匹配到任何潮汐之心玩法 tag, 保持预制体默认色", default(ReadOnlySpan<(string, object)>));
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ChildViewData?.RemoveCallback(EBattleUiChild.BattleHud, OnBattleHudVisibleChanged);
		ChildViewData = null;
		RemoveAllTagTasks();
		TagComponent = null;
		CurGameplayType = null;
		base.OnBeforeDestroy();
	}

	public override void SetUiActive(bool visibility)
	{
		bool flag = ChildViewData?.GetChildVisible(EBattleUiChild.BattleHud) ?? true;
		base.SetUiActive(visibility & flag);
	}

	private void OnBattleHudVisibleChanged()
	{
		if (IsShowOrShowing && !WaitToDestroy)
		{
			SetUiActive(visibility: true);
		}
	}

	private EHeartOfTideGameplayType? ResolveGameplayType()
	{
		if (TagComponent == null)
		{
			return null;
		}
		if (TagComponent.HasTag(BubbleGameplayTagId))
		{
			return EHeartOfTideGameplayType.Bubble;
		}
		if (TagComponent.HasTag(FishGameplayTagId))
		{
			return EHeartOfTideGameplayType.Fish;
		}
		return null;
	}

	private void OnBubbleColorTagChanged(int tagId, bool tagExist)
	{
		RefreshBubbleColor();
	}

	private void OnFishAimTagChanged(int tagId, bool tagExist)
	{
		SetPnlColor(tagExist ? FishAimedColorHex : FishUnaimedColorHex);
	}

	private void RefreshBubbleColor()
	{
		if (TagComponent == null)
		{
			return;
		}
		foreach (var (tagId, pnlColor) in BubbleColorTagMap)
		{
			if (TagComponent.HasTag(tagId))
			{
				SetPnlColor(pnlColor);
				break;
			}
		}
	}

	private void RefreshFishColor()
	{
		if (TagComponent != null)
		{
			bool flag = FishAimEntityTagId != 0 && TagComponent.HasTag(FishAimEntityTagId);
			SetPnlColor(flag ? FishAimedColorHex : FishUnaimedColorHex);
		}
	}

	private void SetPnlColor(string hex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetColor(FColor.FromHex(hex));
		}
	}

	private void AddTask(ITagTask? task)
	{
		if (task != null)
		{
			TagTasks.Add(task);
		}
	}

	private void RemoveAllTagTasks()
	{
		foreach (ITagTask tagTask in TagTasks)
		{
			tagTask.EndTask();
		}
		TagTasks.Clear();
	}
}
