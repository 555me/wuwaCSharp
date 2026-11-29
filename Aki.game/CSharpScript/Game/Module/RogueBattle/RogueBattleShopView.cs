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
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleShopView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBuyItem_003Eb__11_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleShopView _003C_003E4__this;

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
			RogueBattleShopView rogueBattleShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rogueBattleShopView.RefreshItemList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnBuyItem_003Eb__11_0_003Ed>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleShopView _003C_003E4__this;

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
			RogueBattleShopView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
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
					CS_0024_003C_003E8__locals17.DetailPanel = new RogueBattleShopDetail();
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				CS_0024_003C_003E8__locals17.GoodsLayout = new LoopScrollView<RogueBattleShopGrid, RogueResGainData>(CS_0024_003C_003E8__locals17.GetLoopScrollViewComponent(5), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(6)).GetOwner(), CS_0024_003C_003E8__locals17.CreateGoodsItem);
				val2 = CS_0024_003C_003E8__locals17.RefreshItemList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
	private struct _003CRefreshItemList_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleShopView _003C_003E4__this;

		private List<RogueResGainData> _003CitemList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleShopView rogueBattleShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int index = (int)rogueBattleShopView.OpenParam;
					RogueResOption optionDataById = RogueBattleModel.Instance.GetOptionDataById(index);
					_003CitemList_003E5__2 = new List<RogueResGainData>((IEnumerable<RogueResGainData>)optionDataById.RogueResGainDatas);
					_003CitemList_003E5__2.Sort((RogueResGainData a, RogueResGainData b) =>
					{
						RogueResShopToken rogueResShopToken = a.RogueResShopToken;
						RogueResShopToken rogueResShopToken2 = b.RogueResShopToken;
						bool flag = rogueResShopToken != null && rogueResShopToken.IsSell;
						bool flag2 = rogueResShopToken2 != null && rogueResShopToken2.IsSell;
						if (flag != flag2)
						{
							if (!flag)
							{
								return -1;
							}
							return 1;
						}
						bool flag3 = rogueResShopToken != null && rogueResShopToken.CurPrice != rogueResShopToken.SourcePrice;
						bool flag4 = rogueResShopToken2 != null && rogueResShopToken2.CurPrice != rogueResShopToken2.SourcePrice;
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
							return rogueResShopToken.CurPrice - rogueResShopToken2.CurPrice;
						}
						return (!flag3 && !flag4) ? (rogueResShopToken.SourcePrice - rogueResShopToken2.SourcePrice) : (rogueResShopToken.ConfigId - rogueResShopToken2.ConfigId);
					});
					UniTask val = rogueBattleShopView.GoodsLayout.RefreshByDataAsync(_003CitemList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemList_003Ed__14>(ref val2, ref this);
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
				if (_003CitemList_003E5__2.Count > 0)
				{
					rogueBattleShopView.GoodsLayout.DeselectCurrentGridProxy();
					rogueBattleShopView.GoodsLayout.SelectGridProxy(0, fireEvent: true);
					rogueBattleShopView.DetailPanel.Refresh(_003CitemList_003E5__2[0]);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemList_003E5__2 = null;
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

	public RogueBattleShopDetail? DetailPanel;

	public LoopScrollView<RogueBattleShopGrid, RogueResGainData>? GoodsLayout;

	public RogueBattleShopView(UiViewInfo viewInfo)
		: base(viewInfo)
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
		EventSystem.Instance.Add(EEventName.RogueBattleSelectOption, (Action)OnBuyItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RogueBattleSelectOption, (Action)OnBuyItem);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Show");
	}

	private void OnSelectItem(int gridIndex, RogueResGainData data)
	{
		DetailPanel.Refresh(data);
		GoodsLayout?.SelectGridProxy(gridIndex);
	}

	private void OnBuyItem()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("RefreshWeeklyRogueShop", [AsyncStateMachine(typeof(_003C_003COnBuyItem_003Eb__11_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBuyItem_003Eb__11_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBuyItem_003Eb__11_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void OnBtnInfo()
	{
	}

	private RogueBattleShopGrid CreateGoodsItem()
	{
		return new RogueBattleShopGrid
		{
			SelectCallback = OnSelectItem
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshItemList_003Ed__14))]
	public UniTask RefreshItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemList_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemList_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
