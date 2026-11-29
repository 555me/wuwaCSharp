using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class WeekCardItem : UiPanelBase
{
	private class EChildType
	{
		public const int ButtonWeekCardReward = 0;

		public const int PanelRewardLayout = 1;

		public const int PanelRewardItem = 2;

		public const int PanelLock = 3;

		public const int TextLock = 4;

		public const int PanelReceive = 5;

		public const int PanelFinish = 6;

		public const int PanelRedDot = 7;

		public const int PanelFinishAlpha = 8;

		public const int RewardTexture = 9;
	}

	private int ContentId;

	private EContentStatus Status;

	private int UnlockDay;

	private long UnlockTimeStamp;

	private List<Tuple<int, int>> RewardContent = new List<Tuple<int, int>>();

	private bool IsBuy;

	private readonly ButtonItem ConfirmButton = new ButtonItem();

	private GenericLayout<WeekCardRewardGrid, IWeekRewardData>? RewardLayout;

	private WeekCardViewModel? Vm;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<WeekCardRewardGrid, IWeekRewardData>((UUILayoutBase)(object)GetHorizontalLayout(1), () => new WeekCardRewardGrid());
	}

	public void Refresh(WeekCardViewModel vm, WeekCardContentInfo info)
	{
		Vm = vm;
		ContentId = info.WeekCardContentId;
		Status = (EContentStatus)info.Status;
		UnlockDay = info.UnlockDay;
		UnlockTimeStamp = info.UnlockTimeStamp;
		RewardContent = new List<Tuple<int, int>>();
		foreach (KeyValuePair<int, int> item in info.RewardContent)
		{
			RewardContent.Add(new Tuple<int, int>(item.Key, item.Value));
		}
		IsBuy = vm.IsBuy();
		RefreshView();
	}

	public void RefreshView()
	{
		RefreshRewardTexture();
		List<IWeekRewardData> list = new List<IWeekRewardData>();
		foreach (Tuple<int, int> item in RewardContent)
		{
			list.Add(new WeekRewardData
			{
				ItemId = item.Item1,
				Count = item.Item2
			});
		}
		RewardLayout.RefreshByData(list);
		GetItem(5).SetUIActive(IsBuy && Status == EContentStatus.CanReceive);
		GetItem(6).SetUIActive(IsBuy && Status == EContentStatus.Received);
		GetItem(8).SetAlpha((Status == EContentStatus.Received) ? 0.5f : 1f);
		ConfirmButton.SetUiActive(IsBuy && Status == EContentStatus.CanReceive);
		GetItem(7).SetUIActive(Status == EContentStatus.CanReceive);
		RefreshTime();
	}

	private void RefreshRewardTexture()
	{
		string text = Vm?.GetContentRewardTexturePath(ContentId);
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureByPath(text, GetTexture(9));
		}
	}

	public void RefreshTime()
	{
		((UUIItem)GetText(4)).SetUIActive(Status == EContentStatus.CannotReceive);
		if (!IsBuy)
		{
			if (UnlockDay == 1)
			{
				GetText(4).ShowTextNew("WeekCard_1001");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(4), "WeekCard_1006", new _003C_003Ez__ReadOnlySingleElementList<object>(UnlockDay));
			}
		}
		else
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(TimeUtil.Instance.SetTimeSecond((double)UnlockTimeStamp - TimeUtil.Instance.GetServerTimeStamp()));
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "WeekCard_1002", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText ?? ""));
		}
	}

	private void OnClickConfirm()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (Status == EContentStatus.CanReceive)
		{
			WeekCardViewModel? vm = Vm;
			if (vm != null)
			{
				UniTaskExtensions.Forget<bool>(vm.OnReceiveReward(ContentId));
			}
		}
	}
}
