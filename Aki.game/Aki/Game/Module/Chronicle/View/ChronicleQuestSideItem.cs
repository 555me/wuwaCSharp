using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestSideItem : SyncGridProxyAbstract<WanderingTrailsBGroup>
{
	private enum EChildType
	{
		Active,
		Lock,
		Finish,
		Name,
		Tag,
		TagBackground,
		TagName,
		Background,
		Button
	}

	private ChronicleQuestTag? QuestTag;

	private Nullable Data;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickQuest));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		QuestTag = new ChronicleQuestTag(GetItem(4), GetSprite(5), GetText(6));
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
	}

	public override void Clear()
	{
		Data = null;
		QuestTag?.Clear();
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

	public override void Refresh(WanderingTrailsBGroup data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		EChronicleQuestState branchGroupState = ChronicleModel.Instance.GetBranchGroupState(data);
		bool flag = branchGroupState == EChronicleQuestState.Finished;
		((UUIItem)GetSprite(0)).SetUIActive(branchGroupState == EChronicleQuestState.Unlocked);
		((UUIItem)GetSprite(1)).SetUIActive(branchGroupState == EChronicleQuestState.Locked);
		((UUIItem)GetSprite(2)).SetUIActive(flag);
		UUIText text = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text, ChronicleConfig.Instance.GetBranchGroupNameTextId(data));
		bool flag2 = flag;
		Nullable val = new FColor((byte)132, (byte)144, (byte)148, byte.MaxValue);
		((UUIItem)text).SetChangeColor(flag2, ref val);
		UUIText text2 = GetText(6);
		bool flag3 = flag;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag3, ref val);
		((UUIItem)GetSprite(7)).SetAlpha(flag ? 0.3f : 1f);
		QuestTag.Refresh(data);
	}
}
