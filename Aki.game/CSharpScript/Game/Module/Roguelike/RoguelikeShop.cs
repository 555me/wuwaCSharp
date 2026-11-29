using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeShop : UiViewBase
{
	public class ERoguelikeShopDefine
	{
		public const int CaptionItem = 0;

		public const int PanelInfo = 1;

		public const int ElementPanel = 2;

		public const int BtnRefresh = 3;

		public const int TxtRefresh = 4;

		public const int LoopView = 5;

		public const int LoopViewItem = 6;

		public const int RefreshItemIcon = 7;

		public const int RefreshText = 8;

		public const int BtnInfo = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeShop _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeShop CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals11.ElementPanel = new ElementPanel();
					val2 = CS_0024_003C_003E8__locals11.ElementPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0111:
					val.GetResult();
					CS_0024_003C_003E8__locals11.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals11.GetItem(0));
					CS_0024_003C_003E8__locals11.CaptionItem.SetCloseCallBack(() =>
					{
						UiManager.Instance.CloseView(CS_0024_003C_003E8__locals11.ViewInfo.Name);
					});
					val2 = CS_0024_003C_003E8__locals11.CaptionItem.SetCurrencyItemList(new int[1] { 80100000 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					CS_0024_003C_003E8__locals11.ShopDetailPanel = new RoguelikeShopDetail();
					val2 = CS_0024_003C_003E8__locals11.ShopDetailPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
				val.GetResult();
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

	public LoopScrollView<RogueInfoViewTokenDetailGrid, RogueGainEntry>? LoopScrollView;

	public ElementPanel? ElementPanel;

	public RoguelikeShopDetail? ShopDetailPanel;

	public RoguelikeChooseData? Data;

	public int ShopIndex;

	public LevelSequencePlayer? LevelSequencePlayer;

	public PopupCaptionItem? CaptionItem;

	public RoguelikeShop(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBtnRefresh));
		num++;
		span2[num] = (9, new Action(OnBtnInfo));
		BtnBindInfo = list2;
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Show");
		UpdateData(ShopIndex);
	}

	private void OnBtnRefresh()
	{
		IReadOnlyList<NumItem> costCurrency = Data.CostCurrency;
		if (costCurrency.Count > 0)
		{
			NumItem val = costCurrency[0];
			if (InventoryModel.Instance.GetItemCountByConfigId(val.Id) < val.Count)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RogueSpecialRefreshCost_NotEnough");
				return;
			}
		}
		RoguelikeController.Instance.RoguelikeRefreshGainRequest(-1);
	}

	private void OnBtnInfo()
	{
		RoguelikeController.Instance.OpenRogueInfoView();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		ElementPanel.Refresh();
		LoopScrollView = new LoopScrollView<RogueInfoViewTokenDetailGrid, RogueGainEntry>(GetLoopScrollViewComponent(5), (AUIBaseActor)((UActorComponent)GetItem(6)).GetOwner(), OnCreateGrid);
		Data = (RoguelikeChooseData)OpenParam;
		ShopIndex = Data.Index;
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		UpdateItemList();
		UpdateRefreshButton();
	}

	public void UpdateItemList()
	{
		List<RogueGainEntry> rogueGainEntryList = Data.RogueGainEntryList;
		rogueGainEntryList.Sort((RogueGainEntry a, RogueGainEntry b) =>
		{
			if (a.IsSell != b.IsSell)
			{
				if (a.IsSell != true)
				{
					return -1;
				}
				return 1;
			}
			if (a.IsDiscounted() != b.IsDiscounted())
			{
				if (!a.IsDiscounted())
				{
					return 1;
				}
				return -1;
			}
			if (a.IsDiscounted() && b.IsDiscounted())
			{
				return a.CurrentPrice.Value - b.CurrentPrice.Value;
			}
			return (!a.IsDiscounted() && !b.IsDiscounted()) ? (a.OriginalPrice - b.OriginalPrice) : (a.Index.Value - b.Index.Value);
		});
		LoopScrollView.RefreshByData(rogueGainEntryList);
		if (Data.RogueGainEntryList.Count > 0)
		{
			RogueGainEntry rogueGainEntry = Data.RogueGainEntryList[0];
			RoguelikeModel.Instance.CurrentRogueGainEntry = rogueGainEntry;
			LoopScrollView.SelectGridProxy(0);
			ShopDetailPanel.Refresh(rogueGainEntry);
			bool flag = InventoryModel.Instance.GetItemCountByConfigId(rogueGainEntry.ShopItemCoinId) >= rogueGainEntry.CurrentPrice.Value;
			if ((rogueGainEntry.IsSell != true) & flag)
			{
				ElementPanel.Refresh(rogueGainEntry);
			}
			else
			{
				ElementPanel.Refresh();
			}
		}
	}

	private void UpdateRefreshButton()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		int value = Data.UseTime.Value;
		int value2 = Data.MaxTime.Value;
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(value2 > 0);
		int num = value2 - value;
		UUIText text = GetText(4);
		if (num <= 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoguelikeView_29_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, value2 }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoguelikeView_28_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, value2 }));
		}
		IReadOnlyList<NumItem> costCurrency = Data.CostCurrency;
		if (costCurrency.Count > 0)
		{
			NumItem val = costCurrency[0];
			string textStringId = ((InventoryModel.Instance.GetItemCountByConfigId(val.Id) >= val.Count) ? "RogueSpecialRefreshCost" : "RogueSpecialRefreshCost_Not");
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(val.Count));
			Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(val.Id);
			RogueCurrency value3 = rogueCurrencyConfig.Value;
			SetTextureByPath(value3.IconSmall, GetTexture(7));
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RogueGainEntry, int>(EEventName.RoguelikeInfoSelectedToken, OnSelectedToken);
		EventSystem.Instance.Add<int>(EEventName.RoguelikeRefreshGain, UpdateData);
		EventSystem.Instance.Add<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(EEventName.RoguelikeChooseDataResult, OnChooseData);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeInfoSelectedToken, (Delegate)new Action<RogueGainEntry, int>(OnSelectedToken));
		EventSystem.Instance.Remove(EEventName.RoguelikeRefreshGain, (Delegate)new Action<int>(UpdateData));
		EventSystem.Instance.Remove(EEventName.RoguelikeChooseDataResult, (Delegate)new Action<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(OnChooseData));
	}

	private void OnChooseData(RogueGainEntry buyToken, RogueGainEntry oldData, bool isSuccess, int index, RoguelikeChooseDataResultResponse response)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UpdateData(ShopIndex);
		CaptionItem?.SetCurrencyItemList(new int[1] { 80100000 });
		UiManager.Instance.OpenView(EUiViewName.CommonSelectResultView, new RogueSelectResult(RoguelikeModel.Instance.RogueInfo.PhantomEntry, oldData, buyToken, isShowCommon: true));
	}

	private void OnSelectedToken(RogueGainEntry token, int index)
	{
		RoguelikeModel.Instance.CurrentRogueGainEntry = token;
		LoopScrollView.SelectGridProxy(index);
		ShopDetailPanel.Refresh(token);
		bool flag = InventoryModel.Instance.GetItemCountByConfigId(token.ShopItemCoinId) >= token.CurrentPrice.Value;
		if ((token.IsSell != true) & flag)
		{
			ElementPanel.Refresh(token);
		}
		else
		{
			ElementPanel.Refresh();
		}
	}

	protected override void OnBeforeHide()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Hide");
	}

	private void UpdateData(int index)
	{
		ShopIndex = index;
		Data = RoguelikeModel.Instance.GetRoguelikeChooseDataById(index);
		UpdateItemList();
		UpdateRefreshButton();
	}

	private RogueInfoViewTokenDetailGrid OnCreateGrid()
	{
		return new RogueInfoViewTokenDetailGrid();
	}
}
