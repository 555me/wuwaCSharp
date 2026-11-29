using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class WeeklyRogueShopView : UiViewBase
{
	private enum EWeeklyRogueShopDefine
	{
		CaptionItem,
		PanelInfo,
		ElementPanel,
		BtnRefresh,
		TxtRefresh,
		LoopView,
		LoopViewItem,
		RefreshItemIcon,
		RefreshText,
		BtnInfo
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBuyItem_003Eb__13_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueShopView weeklyRogueShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = weeklyRogueShopView.RefreshItemList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnBuyItem_003Eb__13_0_003Ed>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected Obj, but got Unknown
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueShopView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0187;
					}
					CS_0024_003C_003E8__locals17.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals17.GetRootItem());
					CS_0024_003C_003E8__locals17.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals17.GetItem(0));
					CS_0024_003C_003E8__locals17.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals17.CloseMe();
					});
					CS_0024_003C_003E8__locals17.DetailPanel = new WeeklyRogueShopDetail();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals17.DetailPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals17.CaptionItem.SetCurrencyItemList(new int[1] { 80100000 })
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals17.GoodsLayout = new LoopScrollView<WeeklyRogueTokenGrid, RogueWeeklyEntry>(CS_0024_003C_003E8__locals17.GetLoopScrollViewComponent(5), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(6)).GetOwner(), CS_0024_003C_003E8__locals17.CreateGoodsItem);
				val2 = CS_0024_003C_003E8__locals17.RefreshItemList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0187;
				IL_0187:
				val.GetResult();
				((ULGUIBehaviour)CS_0024_003C_003E8__locals17.GetButton(3)).GetRootComponent().SetUIActive(false);
				UUIItem? item = CS_0024_003C_003E8__locals17.GetItem(2);
				if (item != null)
				{
					item.SetUIActive(false);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshItemList_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueShopView _003C_003E4__this;

		private List<RogueWeeklyEntry> _003CtempList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueShopView weeklyRogueShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				RogueWeeklyOption? currentOption = WeeklyRogueModel.Instance.GetCurrentOption();
				RepeatedField<RogueWeeklyEntry> val2 = ((currentOption != null) ? currentOption.RogueWeeklyEntrys : null);
				if (val2 != null)
				{
					_003CtempList_003E5__2 = new List<RogueWeeklyEntry>((IEnumerable<RogueWeeklyEntry>)val2);
					_003CtempList_003E5__2.Sort((RogueWeeklyEntry a, RogueWeeklyEntry b) =>
					{
						RogueWeeklyGoods rogueWeeklyGoods = a.RogueWeeklyGoods;
						bool flag = rogueWeeklyGoods != null && rogueWeeklyGoods.IsSell;
						RogueWeeklyGoods rogueWeeklyGoods2 = b.RogueWeeklyGoods;
						bool flag2 = rogueWeeklyGoods2 != null && rogueWeeklyGoods2.IsSell;
						if (flag != flag2)
						{
							if (!flag)
							{
								return -1;
							}
							return 1;
						}
						RogueWeeklyGoods rogueWeeklyGoods3 = a.RogueWeeklyGoods;
						int? num2 = ((rogueWeeklyGoods3 != null) ? new int?(rogueWeeklyGoods3.CurPrice) : ((int?)null));
						RogueWeeklyGoods rogueWeeklyGoods4 = a.RogueWeeklyGoods;
						bool flag3 = num2 != ((rogueWeeklyGoods4 != null) ? new int?(rogueWeeklyGoods4.SourcePrice) : ((int?)null));
						RogueWeeklyGoods rogueWeeklyGoods5 = b.RogueWeeklyGoods;
						int? num3 = ((rogueWeeklyGoods5 != null) ? new int?(rogueWeeklyGoods5.CurPrice) : ((int?)null));
						RogueWeeklyGoods rogueWeeklyGoods6 = b.RogueWeeklyGoods;
						bool flag4 = num3 != ((rogueWeeklyGoods6 != null) ? new int?(rogueWeeklyGoods6.SourcePrice) : ((int?)null));
						if (flag3 != flag4)
						{
							if (!flag3)
							{
								return 1;
							}
							return -1;
						}
						if (flag3 & flag4)
						{
							return a.RogueWeeklyGoods.CurPrice - b.RogueWeeklyGoods.CurPrice;
						}
						return (!flag3 && !flag4) ? (a.RogueWeeklyGoods.SourcePrice - b.RogueWeeklyGoods.SourcePrice) : (a.Index - b.Index);
					});
					UniTask val3 = weeklyRogueShopView.GoodsLayout.RefreshByDataAsync(_003CtempList_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemList_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00cc;
				}
				goto end_IL_000e;
				IL_00cc:
				val.GetResult();
				if (_003CtempList_003E5__2.Count > 0)
				{
					weeklyRogueShopView.GoodsLayout.DeselectCurrentGridProxy();
					weeklyRogueShopView.GoodsLayout.SelectGridProxy(0, fireEvent: true);
					weeklyRogueShopView.DetailPanel.Refresh(_003CtempList_003E5__2[0]);
				}
				_003CtempList_003E5__2 = null;
				end_IL_000e:;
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

	public LevelSequencePlayer? LevelSequencePlayer;

	public PopupCaptionItem? CaptionItem;

	public WeeklyRogueShopDetail? DetailPanel;

	public LoopScrollView<WeeklyRogueTokenGrid, RogueWeeklyEntry>? GoodsLayout;

	public WeeklyRogueShopView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(5, typeof(UUILoopScrollViewComponent)),
			(6, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(0, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBtnInfo)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WeeklyRogueShopSelect, (Delegate)new Action<int, RogueWeeklyEntry>(OnSelectItem));
		EventSystem.Instance.Add(EEventName.WeeklyRogueSelectOption, (Action)OnBuyItem);
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)OnCurrencyUpdate);
		EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnRemoveCommonItem);
		EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, OnCommonItemCountRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WeeklyRogueShopSelect, (Delegate)new Action<int, RogueWeeklyEntry>(OnSelectItem));
		EventSystem.Instance.Remove(EEventName.WeeklyRogueSelectOption, (Action)OnBuyItem);
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)OnCurrencyUpdate);
		EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnRemoveCommonItem);
		EventSystem.Instance.Remove<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, OnCommonItemCountRefresh);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Show");
	}

	private void RefreshCanBuyText()
	{
		GoodsLayout?.RefreshAllGridProxies();
	}

	private void OnSelectItem(int gridIndex, RogueWeeklyEntry data)
	{
		DetailPanel.Refresh(data);
		GoodsLayout?.SelectGridProxy(gridIndex);
	}

	private void OnBuyItem()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("RefreshWeeklyRogueShop", [AsyncStateMachine(typeof(_003C_003COnBuyItem_003Eb__13_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBuyItem_003Eb__13_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBuyItem_003Eb__13_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void OnPlayerCurrencyChange(int _)
	{
		OnCurrencyUpdate();
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> protoNormalItems)
	{
		OnCurrencyUpdate();
	}

	private void OnRemoveCommonItem(IReadOnlyList<int> readOnlyList)
	{
		OnCurrencyUpdate();
	}

	private void OnCommonItemCountRefresh(IProto_NormalItem protoNormalItem, int i, int arg3)
	{
		OnCurrencyUpdate();
	}

	private void OnCurrencyUpdate()
	{
		RefreshCanBuyText();
	}

	private void OnBtnInfo()
	{
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueInfo);
	}

	private WeeklyRogueTokenGrid CreateGoodsItem()
	{
		return new WeeklyRogueTokenGrid();
	}

	[AsyncStateMachine(typeof(_003CRefreshItemList_003Ed__21))]
	public UniTask RefreshItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemList_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemList_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
