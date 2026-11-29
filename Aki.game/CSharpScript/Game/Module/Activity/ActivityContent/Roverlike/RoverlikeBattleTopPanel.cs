using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBattleTopPanel : UiPanelBase
{
	private class EComponents
	{
		public const int BtnCommon = 0;

		public const int ButtonLayout = 1;

		public const int BlessSlotLayout = 2;

		public const int BlessingItem = 3;

		public const int TxtPassiveBlessCount = 4;

		public const int ItemCurrency = 5;

		public const int BtnBack = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeBattleTopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeBattleTopPanel roverlikeBattleTopPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeBattleTopPanel.CurrencyItem = new RoverlikeTopCurrencyItem();
					UniTask val = roverlikeBattleTopPanel.CurrencyItem.CreateThenShowByActorAsync(((UActorComponent)roverlikeBattleTopPanel.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				roverlikeBattleTopPanel.InitBlessingSlot();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GenericLayout<RoverlikeBlessingSlotItem, IRoverlikeBlessingSlotItemData>? BlessingLayout;

	protected RoverlikeTopCurrencyItem? CurrencyItem;

	private List<int> BlessSlotIds = new List<int>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool RefreshEnabled;

	private bool AnimInitialized;

	private int CachedPassiveCount;

	private readonly Dictionary<int, int> CachedSlotBlessMap = new Dictionary<int, int>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnDetailClick));
		num++;
		span2[num] = (1, new Action(OnBlessClick));
		num++;
		span2[num] = (6, new Action(OnBtnBackClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		LevelSequencePlayer.BindSequenceCloseEvent(OnPanelSequenceClose);
		BlessingLayout = new GenericLayout<RoverlikeBlessingSlotItem, IRoverlikeBlessingSlotItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), () => new RoverlikeBlessingSlotItem());
		RefreshBlessingLayout();
	}

	public void SetCurrencyEnableClick(bool bEnable)
	{
		CurrencyItem?.SetBtnEnable(bEnable);
	}

	public void SetRefreshEnabled(bool bEnable)
	{
		RefreshEnabled = bEnable;
	}

	public void StartShow()
	{
		RefreshBlessingLayout();
		CurrencyItem?.BeginShow();
		if (RefreshEnabled)
		{
			EventSystem.Instance.Add(EEventName.RoverlikeGainDataUpdate, (Action)OnGainDataUpdate);
		}
		EventSystem.Instance.Add(EEventName.ActivityDataInitComplete, (Action)OnActivityDataInitComplete);
	}

	public void EndShow()
	{
		CurrencyItem?.BeginHide();
		if (RefreshEnabled)
		{
			EventSystem.Instance.Remove(EEventName.RoverlikeGainDataUpdate, (Action)OnGainDataUpdate);
		}
		EventSystem.Instance.Remove(EEventName.ActivityDataInitComplete, (Action)OnActivityDataInitComplete);
	}

	private void InitBlessingSlot()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.GetParamConfig();
		List<int> blessSlotIds;
		if (!val.HasValue)
		{
			blessSlotIds = new List<int>();
		}
		else
		{
			RoverRogueActivity value = val.Value;
			blessSlotIds = new List<int>(value.SlotList());
		}
		BlessSlotIds = blessSlotIds;
	}

	private void RefreshBlessingLayout()
	{
		IBlessingDisplayDiff blessingDisplayDiff = ComputeDisplayDiff();
		bool flag = blessingDisplayDiff.ChangedSlots.Count > 0 || blessingDisplayDiff.Count > CachedPassiveCount;
		if ((RefreshEnabled && AnimInitialized) & flag)
		{
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer == null || !levelSequencePlayer.IsPlayingSequence("Trail"))
			{
				LevelSequencePlayer?.PlayOrReplaySequenceByName("Trail");
			}
		}
		else
		{
			ApplyDisplay(playAnim: false);
			AnimInitialized = true;
		}
	}

	private void ApplyDisplay(bool playAnim)
	{
		IBlessingDisplayDiff blessingDisplayDiff = ComputeDisplayDiff();
		BlessingLayout.RefreshByData(blessingDisplayDiff.DataList);
		UUIText text = GetText(4);
		if (blessingDisplayDiff.Count > 0)
		{
			text.SetText($"+{blessingDisplayDiff.Count}", true);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (playAnim)
		{
			foreach (int changedSlot in blessingDisplayDiff.ChangedSlots)
			{
				BlessingLayout?.GetLayoutItemByKey(changedSlot)?.PlaySelectAnim();
			}
			if (blessingDisplayDiff.Count > CachedPassiveCount)
			{
				LevelSequencePlayer?.PlayOrReplaySequenceByName("Num");
			}
		}
		foreach (IRoverlikeBlessingSlotItemData data in blessingDisplayDiff.DataList)
		{
			CachedSlotBlessMap[data.SlotId] = data.Id;
		}
		CachedPassiveCount = blessingDisplayDiff.Count;
	}

	private IBlessingDisplayDiff ComputeDisplayDiff()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<RoverlikeGainEntry> obj = RoverlikeModel.Instance.InstanceData?.GetBlessList() ?? new List<RoverlikeGainEntry>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (RoverlikeGainEntry item2 in obj)
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(item2.ConfigId);
			if (blessConfig.HasValue)
			{
				List<int> blessSlotIds = BlessSlotIds;
				RoverRogueBless value = blessConfig.Value;
				if (blessSlotIds.Contains(value.SlotId))
				{
					value = blessConfig.Value;
					dictionary[value.SlotId] = item2.ConfigId;
				}
			}
		}
		List<IRoverlikeBlessingSlotItemData> list = new List<IRoverlikeBlessingSlotItemData>();
		List<int> list2 = new List<int>();
		foreach (int blessSlotId in BlessSlotIds)
		{
			int num = (dictionary.TryGetValue(blessSlotId, out var value2) ? value2 : 0);
			int num2 = (CachedSlotBlessMap.TryGetValue(blessSlotId, out var value3) ? value3 : 0);
			if (num != num2)
			{
				list2.Add(blessSlotId);
			}
			RoverlikeBlessingSlotItemData item = new RoverlikeBlessingSlotItemData
			{
				Id = num,
				SlotId = blessSlotId
			};
			list.Add(item);
		}
		return new BlessingDisplayDiff
		{
			DataList = list,
			ChangedSlots = list2,
			Count = ComputePassiveCount()
		};
	}

	private int ComputePassiveCount()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeInstanceData instanceData = RoverlikeModel.Instance.InstanceData;
		int num = 0;
		foreach (RoverlikeGainEntry item in instanceData?.GetBlessList() ?? new List<RoverlikeGainEntry>())
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(item.ConfigId);
			if (blessConfig.HasValue)
			{
				List<int> blessSlotIds = BlessSlotIds;
				RoverRogueBless value = blessConfig.Value;
				if (!blessSlotIds.Contains(value.SlotId))
				{
					num++;
				}
			}
		}
		foreach (RoverlikeGainEntry item2 in instanceData?.GetItemList() ?? new List<RoverlikeGainEntry>())
		{
			if (item2.ItemRemainingRooms > 0)
			{
				num++;
			}
		}
		return num + (instanceData?.GetRoleEnhanceList().Count ?? 0);
	}

	private void OnPanelSequenceClose(string sequenceName)
	{
		if (!(sequenceName != "Trail"))
		{
			ApplyDisplay(playAnim: true);
			AnimInitialized = true;
		}
	}

	private void OnActivityDataInitComplete()
	{
		CurrencyItem?.InitCurrency();
		InitBlessingSlot();
		RefreshBlessingLayout();
	}

	private void OnGainDataUpdate()
	{
		RefreshBlessingLayout();
	}

	private void OnDetailClick()
	{
		RoverlikeController.Instance.OpenGameInfoView();
	}

	private void OnBlessClick()
	{
		RoverlikeController.Instance.OpenGameInfoView(EUiTabViewName.RoverlikeDetailBlessTabView);
	}

	private void OnBtnBackClick()
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikePauseView);
	}

	public void SetHighlightByBlessId(int blessId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ClearHighlight();
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(blessId);
		if (blessConfig.HasValue)
		{
			GenericLayout<RoverlikeBlessingSlotItem, IRoverlikeBlessingSlotItemData>? blessingLayout = BlessingLayout;
			if (blessingLayout != null)
			{
				RoverRogueBless value = blessConfig.Value;
				blessingLayout.GetLayoutItemByKey(value.SlotId)?.SetSelectOn(bSelectOn: true);
			}
		}
	}

	public void ClearHighlight()
	{
		foreach (RoverlikeBlessingSlotItem item in BlessingLayout?.GetLayoutItemList() ?? new List<RoverlikeBlessingSlotItem>())
		{
			item.SetSelectOn(bSelectOn: false);
		}
	}
}
