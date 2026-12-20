using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestExploreItem : GridProxyAbstract<WanderingTrailsBGroup>
{
	private enum EChildType
	{
		Lock,
		Recent,
		Cover,
		Time,
		Reward,
		RewardIcon,
		Name,
		Tag,
		TagBackground,
		TagName,
		Finished,
		RootBtn
	}

	private string? QuestImagePath;

	private Nullable Data;

	private int RewardItemId;

	private UUIButtonComponent? Button;

	private ChronicleQuestTag? QuestTag;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(3)).SetUIActive(false);
		GetButton(11).OnClickCallBack.Bind((Action)OnClickQuest);
		QuestTag = new ChronicleQuestTag(GetItem(7), GetSprite(8), GetText(9));
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = Button;
		if (button != null)
		{
			((FScriptDelegate)button.OnClickCallBack).Unbind();
		}
		Button = null;
		Clear();
	}

	private void OnClickQuest()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable data = Data;
		if (data.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = data.GetValueOrDefault();
			ChronicleController.Instance.ReportBranchQuestClick(valueOrDefault);
			ChronicleController.Instance.OpenBranchQuestPopView(valueOrDefault.Id);
		}
	}

	public override void Clear()
	{
		Data = null;
		QuestImagePath = null;
		RewardItemId = 0;
		QuestTag?.Clear();
	}

	public override void Refresh(WanderingTrailsBGroup data, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), ChronicleConfig.Instance.GetBranchGroupNameTextId(data));
		RefreshState(ChronicleModel.Instance.GetRecentBranchGroupId(data.ZoneId));
		RefreshReward(data);
		QuestTag.Refresh(data);
		QuestImagePath = data.QuestImage;
		UUITexture cover = GetTexture(2);
		((UUIItem)cover).SetUIActive(false);
		if (string.IsNullOrEmpty(QuestImagePath))
		{
			return;
		}
		string imagePath = QuestImagePath;
		SetTextureByPath(imagePath, cover, null, (bool success) =>
		{
			if (QuestImagePath == imagePath)
			{
				((UUIItem)cover).SetUIActive(success);
			}
		});
	}

	public void RefreshState(int recentGroupId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable data = Data;
		if (data.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = data.GetValueOrDefault();
			EChronicleQuestState branchGroupState = ChronicleModel.Instance.GetBranchGroupState(valueOrDefault);
			GetItem(0).SetUIActive(branchGroupState == EChronicleQuestState.Locked);
			GetItem(10).SetUIActive(branchGroupState == EChronicleQuestState.Finished);
			GetItem(1).SetUIActive(recentGroupId == valueOrDefault.Id && branchGroupState != EChronicleQuestState.Finished);
		}
	}

	private void RefreshReward(WanderingTrailsBGroup data)
	{
		RewardItemId = ((data.ShowItemsLength > 0) ? data.ShowItems(0) : 0);
		UUIItem? item = GetItem(4);
		UUITexture icon = GetTexture(5);
		item.SetUIActive(RewardItemId > 0);
		((UUIItem)icon).SetUIActive(false);
		if (RewardItemId <= 0)
		{
			return;
		}
		int itemId = RewardItemId;
		SetItemIcon(icon, itemId, null, (bool success) =>
		{
			if (RewardItemId == itemId)
			{
				((UUIItem)icon).SetUIActive(success);
			}
		});
	}

	public override object GetKey(WanderingTrailsBGroup data, int displayIndex)
	{
		return data.Id;
	}
}
