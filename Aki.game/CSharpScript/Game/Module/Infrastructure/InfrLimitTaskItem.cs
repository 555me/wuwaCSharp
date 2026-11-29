using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrLimitTaskItem : GridProxyAbstract<InfrastructureLimitTaskData>
{
	private class EComponent
	{
		public const int ArtTextNum = 0;

		public const int TextName = 1;

		public const int TextProcessNum = 2;

		public const int HorizontalScrollReward = 3;

		public const int RewardItem = 4;

		public const int TextDoing = 5;

		public const int SpriteDone = 6;

		public const int SpriteDoneBg = 7;

		public const int PanelRedPoint = 8;

		public const int BtnGoto = 9;

		public const int BtnRewardGetConfirm = 10;
	}

	private InfrastructureLimitTaskData Data;

	public Action<int> OnClickToGet = (int taskId) =>
	{
	};

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> RewardScroll;

	private Action OnClickRewardCb;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickGoto));
		num++;
		span2[num] = (10, new Action(OnClickRewardGetConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(3), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(InfrastructureLimitTaskData data, bool isSelected, int gridIndex)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Invalid comparison between Unknown and I4
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable infrActivityTaskConfig = InfrastructureConfig.Instance.GetInfrActivityTaskConfig(Data.ConfigId);
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(Data.TaskReward);
		RewardScroll.RefreshByData(dropPackagePreviewItemList, () =>
		{
			RewardScroll.ScrollToLeft(0);
		});
		ActivityTaskState status = data.Status;
		GetArtText(0).SetText(data.Index.ToString());
		((UUIItem)GetText(5)).SetUIActive((int)status == 0);
		((UUIItem)GetSprite(6)).SetUIActive((int)status == 2);
		((UUIItem)GetSprite(7)).SetUIActive((int)status == 2);
		GetItem(8).SetUIActive((int)status == 1);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(Data.JumpId != 0 && (int)status == 0);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive((int)status == 1);
		UUIText? text = GetText(1);
		InfrActivityTask value = infrActivityTaskConfig.Value;
		text.ShowTextNew(value.TaskDes);
		GetText(2).SetText($"{Data.Current}/{Data.Target}", true);
	}

	public void SetOnClickRewardCb(Action cb)
	{
		OnClickRewardCb = cb;
	}

	private void OnClickGoto()
	{
		if (Data.JumpId != 0)
		{
			SkipTaskManager.RunByConfigId(Data.JumpId);
		}
	}

	private void OnClickRewardGetConfirm()
	{
		OnClickRewardCb?.Invoke();
	}
}
