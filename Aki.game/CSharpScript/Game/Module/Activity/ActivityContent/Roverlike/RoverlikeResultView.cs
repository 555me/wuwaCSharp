using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeResultView : UiViewBase
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int PanelMale = 1;

		public const int PanelFemale = 2;

		public const int ItemLoot = 3;

		public const int TexIconElement = 4;

		public const int RewardItem1 = 5;

		public const int RewardItem2 = 6;

		public const int TexRankIcon = 7;

		public const int TxtResultTitle = 8;

		public const int ItemSuccessBg = 9;

		public const int ItemFailBg = 10;

		public const int TxtTitleDifficulty = 11;

		public const int TxtTime = 12;

		public const int InfoLayout = 13;

		public const int InfoItem = 14;

		public const int PanelBlessing = 15;

		public const int PanelReinforcement = 16;

		public const int PanelItem = 17;

		public const int PanelDetailInfo = 18;

		public const int CardBlessing = 19;

		public const int CardReinforcement = 20;

		public const int CardItem = 21;

		public const int BtnDetailClose = 22;

		public const int DetailCardPanel = 23;
	}

	private class EViewSeqName
	{
		public const string TipStart = "TipStart";

		public const string TipClose = "TipClose";
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeResultView roverlikeResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeResultView.RewardItemUp = new RoverlikeRewardItem();
					roverlikeResultView.RewardItemDown = new RoverlikeRewardItem();
					roverlikeResultView.LootItem = new RoverlikeLootItem();
					roverlikeResultView.BlessingPanel = new RoverlikeSettleBlessingPanel();
					roverlikeResultView.ReinforcementPanel = new RoverlikeSettleReinforcementPanel();
					roverlikeResultView.ItemPanel = new RoverlikeSettleItemPanel();
					roverlikeResultView.BlessingCard = new RoverlikeBlessingCardItem();
					roverlikeResultView.ReinforcementCard = new RoverlikeReinforcementCardItem();
					roverlikeResultView.ItemCard = new RoverlikePropCardItem();
					UniTask val = UniTask.WhenAll(new UniTask[9]
					{
						roverlikeResultView.RewardItemUp.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(5)).GetOwner()),
						roverlikeResultView.RewardItemDown.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(6)).GetOwner()),
						roverlikeResultView.LootItem.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(3)).GetOwner()),
						roverlikeResultView.BlessingPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(15)).GetOwner()),
						roverlikeResultView.ReinforcementPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(16)).GetOwner()),
						roverlikeResultView.ItemPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(17)).GetOwner()),
						roverlikeResultView.BlessingCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(19)).GetOwner()),
						roverlikeResultView.ReinforcementCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(20)).GetOwner()),
						roverlikeResultView.ItemCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeResultView.GetItem(21)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				UUIGridLayout? gridLayout = roverlikeResultView.GetGridLayout(13);
				Func<RoverlikeDataItem> gridProxyCreateFunction = roverlikeResultView.CreateDataItem;
				AActor owner = ((UActorComponent)roverlikeResultView.GetItem(14)).GetOwner();
				roverlikeResultView.DataLayout = new GenericLayout<RoverlikeDataItem, IRoverlikeSettleDataItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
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

	private RoverlikeRewardItem? RewardItemUp;

	private RoverlikeRewardItem? RewardItemDown;

	private RoverlikeLootItem? LootItem;

	private RoverlikeSettleBlessingPanel? BlessingPanel;

	private RoverlikeSettleReinforcementPanel? ReinforcementPanel;

	private RoverlikeSettleItemPanel? ItemPanel;

	private GenericLayout<RoverlikeDataItem, IRoverlikeSettleDataItemData>? DataLayout;

	private RoverlikeBlessingCardItem? BlessingCard;

	private RoverlikeReinforcementCardItem? ReinforcementCard;

	private RoverlikePropCardItem? ItemCard;

	private bool IsDetailShow;

	public RoverlikeResultView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 24;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIGridLayout));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIInturnAnimController));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickExit));
		num++;
		span2[num] = (22, new Action(OnClickDetailClose));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		object? openParam = OpenParam;
		RoverRogueResultInfo val = (RoverRogueResultInfo)((openParam is RoverRogueResultInfo) ? openParam : null);
		if (val != null)
		{
			BlessingPanel?.BindOnItemClick(OpenBlessingDetail);
			ReinforcementPanel?.BindOnItemClick(OpenReinforcementDetail);
			ItemPanel?.BindOnItemClick(OpenItemDetail);
			RefreshTitle(val);
			RefreshRole(val);
			RefreshSummary(val);
			RefreshDataGrid(val);
			RefreshGainPanels(val);
			UUIItem? item = GetItem(18);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIButtonComponent? button = GetButton(22);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UiViewSequence?.AddSequenceFinishEvent("TipClose", OnTipCloseEnd);
		}
	}

	private void RefreshTitle(RoverRogueResultInfo resultInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between I4 and Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)resultInfo.SettleType != 2;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), flag ? "RoverRogue_EndGame_Defeat" : "RoverRogue_EndGame_Victory");
		UiViewSequence.StartSequenceName = (flag ? "Fail" : "Success");
		Nullable val = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.GetParamConfig();
		if (!val.HasValue)
		{
			return;
		}
		string text = null;
		RoverRogueActivity value = val.Value;
		int settleLevelIconLength = value.SettleLevelIconLength;
		for (int i = 0; i < settleLevelIconLength; i++)
		{
			value = val.Value;
			Nullable val2 = value.SettleLevelIcon(i);
			if (val2.HasValue)
			{
				DicIntString value2 = val2.Value;
				if (value2.Key == (int)resultInfo.Grade)
				{
					value2 = val2.Value;
					text = value2.Value;
					break;
				}
			}
		}
		if (!StringUtils.IsEmpty(text))
		{
			SetTextureShowUntilLoaded(text, GetTexture(7));
		}
	}

	private void RefreshRole(RoverRogueResultInfo resultInfo)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTypeConfig = RoverlikeConfig.Instance.GetRoleTypeConfig(resultInfo.RoleType);
		int? num;
		RoverRogueRoleType val;
		if (!roleTypeConfig.HasValue)
		{
			num = null;
		}
		else
		{
			val = roleTypeConfig.GetValueOrDefault();
			num = val.FemaleRoleId;
		}
		bool flag = num == resultInfo.RoverId;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (roleTypeConfig.HasValue)
		{
			val = roleTypeConfig.Value;
			SetTextureByPath(val.ResultElementIcon, GetTexture(4));
		}
	}

	private void RefreshSummary(RoverRogueResultInfo resultInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(resultInfo.InstId);
		if (insConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(11);
			RoverRogueIns value = insConfig.Value;
			instance.SetLocalTextNew(text, value.LevelName);
		}
		long num = MathUtils.Instance.LongToNumber(resultInfo.TotalCostTime) / 1000;
		GetText(12).SetText(TimeUtil.Instance.GetRemainTimeDataFormat6(num), true);
		Nullable val = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.GetParamConfig();
		RoverlikeRewardItem? rewardItemUp = RewardItemUp;
		int? itemId;
		RoverRogueActivity valueOrDefault;
		if (!val.HasValue)
		{
			itemId = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			itemId = valueOrDefault.TokenItemId;
		}
		RefreshReward(rewardItemUp, itemId, (IList<RoverRogueSettleReward>)resultInfo.Rewards);
		RoverlikeRewardItem? rewardItemDown = RewardItemDown;
		int? itemId2;
		if (!val.HasValue)
		{
			itemId2 = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			itemId2 = valueOrDefault.TalentPointItemId;
		}
		RefreshReward(rewardItemDown, itemId2, (IList<RoverRogueSettleReward>)resultInfo.Rewards);
	}

	private void RefreshReward(RoverlikeRewardItem? rewardItem, int? itemId, IList<RoverRogueSettleReward> rewardList)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if ((!itemId.HasValue || itemId.GetValueOrDefault() == 0) ? true : false)
		{
			rewardItem?.SetUiActive(visibility: false);
			return;
		}
		int num = 0;
		foreach (RoverRogueSettleReward reward in rewardList)
		{
			if (reward.ItemId == itemId.Value)
			{
				num = reward.Num;
				break;
			}
		}
		if (num == 0)
		{
			rewardItem?.SetUiActive(visibility: false);
			return;
		}
		Nullable currencyConfig = RoverlikeConfig.Instance.GetCurrencyConfig(itemId.Value);
		RoverlikeSettleRewardItemData roverlikeSettleRewardItemData = new RoverlikeSettleRewardItemData();
		object obj;
		RoverRogueCurrency valueOrDefault;
		if (!currencyConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = currencyConfig.GetValueOrDefault();
			obj = valueOrDefault.IconSmall;
		}
		if (obj == null)
		{
			obj = "";
		}
		roverlikeSettleRewardItemData.IconPath = (string)obj;
		object obj2;
		if (!currencyConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = currencyConfig.GetValueOrDefault();
			obj2 = valueOrDefault.Title;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		roverlikeSettleRewardItemData.NameTextId = (string)obj2;
		roverlikeSettleRewardItemData.Num = num;
		RoverlikeSettleRewardItemData data = roverlikeSettleRewardItemData;
		rewardItem?.Refresh(data);
		rewardItem?.SetUiActive(visibility: true);
	}

	private void RefreshDataGrid(RoverRogueResultInfo resultInfo)
	{
		List<IRoverlikeSettleDataItemData> list = new List<IRoverlikeSettleDataItemData>();
		RoverlikeSettleDataItemData item = new RoverlikeSettleDataItemData
		{
			NameTextId = "RoverRogue_EndGame_RoomClear",
			ValueText = resultInfo.RoomPassedCount.ToString()
		};
		list.Add(item);
		RoverlikeSettleDataItemData item2 = new RoverlikeSettleDataItemData
		{
			NameTextId = "RoverRogue_EndGame_RoomElite",
			ValueText = resultInfo.EliteRoom.ToString()
		};
		list.Add(item2);
		RoverlikeSettleDataItemData item3 = new RoverlikeSettleDataItemData
		{
			NameTextId = "RoverRogue_EndGame_RoomBoss",
			ValueText = resultInfo.BossRoom.ToString()
		};
		list.Add(item3);
		RoverlikeSettleDataItemData item4 = new RoverlikeSettleDataItemData
		{
			NameTextId = "RoverRogue_EndGame_GoldGain",
			ValueText = resultInfo.TotalGold.ToString()
		};
		list.Add(item4);
		DataLayout.RefreshByData(list);
	}

	private void RefreshGainPanels(RoverRogueResultInfo resultInfo)
	{
		BlessingPanel?.Refresh(RoverlikeInstanceData.SortGainConfigIds((IEnumerable<int>)resultInfo.GainBlessConfId, (RoverRogueGainDataType)1));
		ReinforcementPanel?.Refresh(RoverlikeInstanceData.SortGainConfigIds((IEnumerable<int>)resultInfo.GainRoleConfId, (RoverRogueGainDataType)2));
		ItemPanel?.Refresh(RoverlikeInstanceData.SortGainConfigIds((IEnumerable<int>)resultInfo.GainItemConfId, (RoverRogueGainDataType)4));
		bool flag = resultInfo.GainLootInfo.Count > 0;
		LootItem?.SetUiActive(flag);
		if (flag)
		{
			RoverlikeLootGainEntry data = new RoverlikeLootGainEntry(resultInfo.GainLootInfo[0]);
			LootItem?.Refresh(data);
		}
	}

	private RoverlikeDataItem CreateDataItem()
	{
		return new RoverlikeDataItem();
	}

	private void OnClickExit()
	{
		if (!RoverlikeController.Instance.CheckInRoverlike())
		{
			CloseMe();
		}
		RoverlikeController.Instance.RoverRogueExitRequest();
	}

	private void OnTipCloseEnd(string sequenceName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void OpenBlessingDetail(int blessId)
	{
		SelectPanelItem(BlessingPanel, blessId);
		RoverlikeBlessingItemData data = new RoverlikeBlessingItemData
		{
			BlessId = blessId,
			AllowToggleInteract = false
		};
		BlessingCard?.Refresh(data, isSelected: false, 0);
		ShowDetail(19);
	}

	private void OpenReinforcementDetail(int configId, int key)
	{
		SelectPanelItem(ReinforcementPanel, key);
		RoverlikeReinforcementItemData data = new RoverlikeReinforcementItemData
		{
			ConfigId = configId,
			AllowToggleInteract = false
		};
		ReinforcementCard?.Refresh(data, isSelected: false, 0);
		ShowDetail(20);
	}

	private void OpenItemDetail(int configId, int key)
	{
		SelectPanelItem(ItemPanel, key);
		RoverlikePropItemData data = new RoverlikePropItemData
		{
			ConfigId = configId,
			IsInGame = false
		};
		ItemCard?.Refresh(data, isSelected: false, 0);
		ShowDetail(21);
	}

	private void ShowDetail(int activeCard)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(activeCard == 19);
		}
		UUIItem? item3 = GetItem(20);
		if (item3 != null)
		{
			item3.SetUIActive(activeCard == 20);
		}
		UUIItem? item4 = GetItem(21);
		if (item4 != null)
		{
			item4.SetUIActive(activeCard == 21);
		}
		if (!IsDetailShow)
		{
			UiViewSequence?.PlayOrReplaySequenceByName("TipStart", blockClick: true);
		}
		IsDetailShow = true;
		UUIInturnAnimController? uiInturnAnimController = GetUiInturnAnimController(23);
		if (uiInturnAnimController != null)
		{
			uiInturnAnimController.Play("", -1, false);
		}
	}

	private void SelectPanelItem(IRoverlikeSettleSelectablePanel? targetPanel, int key)
	{
		BlessingPanel?.ClearSelect();
		ReinforcementPanel?.ClearSelect();
		ItemPanel?.ClearSelect();
		targetPanel?.SelectByKey(key);
	}

	private void OnClickDetailClose()
	{
		BlessingPanel?.ClearSelect();
		ReinforcementPanel?.ClearSelect();
		ItemPanel?.ClearSelect();
		IsDetailShow = false;
		UiViewSequence?.PlayOrReplaySequenceByName("TipClose", blockClick: true);
	}
}
