using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRoguePhantomRewardView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		TxtTitle,
		LoopScroll,
		RewardItem,
		TxtSelected,
		BtnLeft,
		BtnRight,
		BtnHelpInfo
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public WeeklyRoguePhantomRewardView _003C_003E4__this;

		public int doubleCost;

		internal void _003COnBeforeStartAsync_003Eb__0()
		{
			_003C_003E4__this.RewardByCount(1);
		}

		internal void _003COnBeforeStartAsync_003Eb__1()
		{
			int count = ((doubleCost == 0) ? 1 : 2);
			_003C_003E4__this.RewardByCount(count);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurrency_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRoguePhantomRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRoguePhantomRewardView weeklyRoguePhantomRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weeklyRoguePhantomRewardView.OverPowerCurrencyItem = new PowerCurrencyItem();
					weeklyRoguePhantomRewardView.PowerCurrencyItem = new PowerCurrencyItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						weeklyRoguePhantomRewardView.OverPowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem"),
						weeklyRoguePhantomRewardView.PowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem")
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCurrency_003Ed__18>(ref val2, ref this);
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
				weeklyRoguePhantomRewardView.OverPowerCurrencyItem.ShowWithoutText(6);
				weeklyRoguePhantomRewardView.OverPowerCurrencyItem.RefreshAddButtonActive();
				weeklyRoguePhantomRewardView.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerStore));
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRoguePhantomRewardView _003C_003E4__this;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRoguePhantomRewardView weeklyRoguePhantomRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					weeklyRoguePhantomRewardView.SingleButtonItem = new PowerRewardButtonItem();
					weeklyRoguePhantomRewardView.DoubleButtonItem = new PowerRewardButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						weeklyRoguePhantomRewardView.InitCurrency(),
						weeklyRoguePhantomRewardView.SingleButtonItem.CreateThenShowByActorAsync(((UActorComponent)weeklyRoguePhantomRewardView.GetItem(4)).GetOwner()),
						weeklyRoguePhantomRewardView.DoubleButtonItem.CreateThenShowByActorAsync(((UActorComponent)weeklyRoguePhantomRewardView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				weeklyRoguePhantomRewardView.InfoData = (WeeklyRogueRewardPopViewData)weeklyRoguePhantomRewardView.OpenParam;
				weeklyRoguePhantomRewardView.SingleButtonItem.SetUiActive(weeklyRoguePhantomRewardView.InfoData.SinglePowerCost != 0);
				if (weeklyRoguePhantomRewardView.InfoData.SinglePowerCost != 0)
				{
					IPowerRewardButtonItemData data = new PowerRewardButtonItemData
					{
						PowerNum = weeklyRoguePhantomRewardView.InfoData.SinglePowerCost,
						RewardTextId = "Magnification_normol",
						RewardCallBack = () =>
						{
							_003C_003E8__1._003C_003E4__this.RewardByCount(1);
						}
					};
					weeklyRoguePhantomRewardView.SingleButtonItem.Update(data);
				}
				_003C_003E8__1.doubleCost = weeklyRoguePhantomRewardView.InfoData.SinglePowerCost * 2;
				string rewardTextId = ((weeklyRoguePhantomRewardView.InfoData.SinglePowerCost == 0) ? "Text_WeeklyRogue_FreeLoot" : "Magnification_double");
				string[] rewardTextArgs = ((weeklyRoguePhantomRewardView.InfoData.SinglePowerCost != 0) ? Array.Empty<string>() : new string[2]
				{
					weeklyRoguePhantomRewardView.InfoData.FreeCount.ToString(),
					weeklyRoguePhantomRewardView.InfoData.FreeMax.ToString()
				});
				IPowerRewardButtonItemData data2 = new PowerRewardButtonItemData
				{
					PowerNum = _003C_003E8__1.doubleCost,
					RewardTextId = rewardTextId,
					RewardCallBack = () =>
					{
						int count = ((_003C_003E8__1.doubleCost == 0) ? 1 : 2);
						_003C_003E8__1._003C_003E4__this.RewardByCount(count);
					},
					RewardTextArgs = rewardTextArgs
				};
				weeklyRoguePhantomRewardView.DoubleButtonItem.Update(data2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private PowerCurrencyItem? PowerCurrencyItem;

	private PowerCurrencyItem? OverPowerCurrencyItem;

	protected LoopScrollView<WeeklyRoguePhantomRewardItem, WeeklyRoguePhantomRewardInfo> PhantomLoopScrollView;

	protected WeeklyRogueRewardPopViewData InfoData;

	private PowerRewardButtonItem? SingleButtonItem;

	private PowerRewardButtonItem? DoubleButtonItem;

	private int CurSelectedAreaId = -1;

	private const int HELP_ID = 463;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnHelpButtonClick)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPowerChanged, (Action)OnPowerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPowerChanged, (Action)OnPowerChange);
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		PhantomLoopScrollView = new LoopScrollView<WeeklyRoguePhantomRewardItem, WeeklyRoguePhantomRewardInfo>(GetLoopScrollViewComponent(1), (AUIBaseActor)((UActorComponent)GetItem(2)).GetOwner(), InitRewardItem);
		RefreshLayout();
		RefreshState();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WeeklyRouge_BonusWindow_Title");
	}

	protected override void OnBeforeShow()
	{
		PowerCurrencyItem? overPowerCurrencyItem = OverPowerCurrencyItem;
		if (overPowerCurrencyItem != null)
		{
			UUIItem? originalItem = overPowerCurrencyItem.GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIParent(ChildPopView?.PopItem?.GetCostParent(), false);
			}
		}
		PowerCurrencyItem? powerCurrencyItem = PowerCurrencyItem;
		if (powerCurrencyItem != null)
		{
			UUIItem? originalItem2 = powerCurrencyItem.GetOriginalItem();
			if (originalItem2 != null)
			{
				originalItem2.SetUIParent(ChildPopView?.PopItem?.GetCostParent(), false);
			}
		}
		PowerCurrencyItem.ShowWithoutText(5);
		PowerCurrencyItem?.SetButtonFunction((int _) =>
		{
			PowerController.Instance.OpenPowerView();
		});
		RefreshState();
	}

	protected override void OnBeforeDestroy()
	{
		InfoData.CloseCallBack?.Invoke();
	}

	private bool RewardByCount(int count)
	{
		if (CurSelectedAreaId == -1)
		{
			return false;
		}
		int value = count * InfoData.SinglePowerCost;
		if (!PowerModel.Instance.IsPowerEnough(value))
		{
			string textById = TextConfig.Instance.GetTextById("ReceiveLevelPlayPowerNotEnough");
			ScrollingTipsController.Instance.ShowTipsByText(textById);
			PowerController.Instance.OpenPowerView(EPowerMenuType.Supply, PowerModel.Instance.GetCurrentNeedPower(value));
			return false;
		}
		InfoData.RewardCallBack(count, CurSelectedAreaId);
		CloseMe();
		return true;
	}

	[AsyncStateMachine(typeof(_003CInitCurrency_003Ed__18))]
	private UniTask InitCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurrency_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurrency_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void RefreshLayout()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<int> availableSilentArea = InfoData.AvailableSilentArea;
		IReadOnlyList<RogueWeeklyBF> blackFlowerConfigAll = WeeklyRogueConfig.Instance.GetBlackFlowerConfigAll();
		List<WeeklyRoguePhantomRewardInfo> list = new List<WeeklyRoguePhantomRewardInfo>();
		foreach (RogueWeeklyBF item2 in blackFlowerConfigAll)
		{
			RogueWeeklyBF current = item2;
			WeeklyRoguePhantomRewardInfo item = new WeeklyRoguePhantomRewardInfo
			{
				IsActive = availableSilentArea.Contains(current.Id),
				AreaAwardId = current.Id,
				SortId = current.SortId
			};
			list.Add(item);
		}
		list.Sort((WeeklyRoguePhantomRewardInfo a, WeeklyRoguePhantomRewardInfo b) =>
		{
			if (a.IsActive == b.IsActive)
			{
				return b.SortId - a.SortId;
			}
			return (!a.IsActive) ? 1 : (-1);
		});
		PhantomLoopScrollView.RefreshByData(list);
	}

	protected void RefreshState()
	{
		RefreshStateTxt();
		bool isEnable = CurSelectedAreaId != -1;
		SingleButtonItem?.SetIsEnable(isEnable);
		DoubleButtonItem?.SetIsEnable(isEnable);
		PhantomLoopScrollView.RefreshAllGridProxies();
	}

	protected void RefreshStateTxt()
	{
		string textStringId = "Text_SelectRewardFromPool_Text";
		object[] args = new object[3]
		{
			1,
			(CurSelectedAreaId != -1) ? 1 : 0,
			1
		};
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId, args);
	}

	private WeeklyRoguePhantomRewardItem InitRewardItem()
	{
		return new WeeklyRoguePhantomRewardItem
		{
			IsSelectOnCb = GetToggleStateSelected,
			OnToggleStateChangeFunction = OnToggleStateChange
		};
	}

	private void OnPowerChange()
	{
		SingleButtonItem?.RefreshPowerState();
		DoubleButtonItem?.RefreshPowerState();
	}

	private void OnHelpButtonClick()
	{
		HelpController.Instance.OpenHelpById(463);
	}

	private bool GetToggleStateSelected(int awardId)
	{
		return CurSelectedAreaId == awardId;
	}

	private void OnToggleStateChange(UUIExtendToggle toggle, UUIButtonComponent reduceButton, int id, bool isSelected)
	{
		CurSelectedAreaId = (isSelected ? id : (-1));
		RefreshState();
	}
}
