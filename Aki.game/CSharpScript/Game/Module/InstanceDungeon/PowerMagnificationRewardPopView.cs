using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class PowerMagnificationRewardPopView : UiViewBase
{
	private static class EComponent
	{
		public const int TitleText = 0;

		public const int ContentText = 1;

		public const int LeftButtonItem = 2;

		public const int RightButtonItem = 3;

		public const int HelpButton = 4;

		public const int DoubleCountItem = 5;

		public const int DoubleCountText = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurrency_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PowerMagnificationRewardPopView _003C_003E4__this;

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
			PowerMagnificationRewardPopView powerMagnificationRewardPopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					powerMagnificationRewardPopView.OverPowerCurrencyItem = new PowerCurrencyItem();
					powerMagnificationRewardPopView.PowerCurrencyItem = new PowerCurrencyItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						powerMagnificationRewardPopView.OverPowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem"),
						powerMagnificationRewardPopView.PowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem")
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCurrency_003Ed__15>(ref val2, ref this);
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
				powerMagnificationRewardPopView.OverPowerCurrencyItem.ShowWithoutText(6);
				powerMagnificationRewardPopView.OverPowerCurrencyItem.RefreshAddButtonActive();
				powerMagnificationRewardPopView.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerStore));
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

		public PowerMagnificationRewardPopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PowerMagnificationRewardPopView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0148;
				}
				CS_0024_003C_003E8__locals22.Data = CS_0024_003C_003E8__locals22.OpenParam as PowerMagnificationRewardPopViewData;
				if (CS_0024_003C_003E8__locals22.Data != null)
				{
					LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals22.GetText(0), "Magnification_Title");
					LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals22.GetText(1), "Magnification_Desc");
					CS_0024_003C_003E8__locals22.SingleButtonItem = new PowerRewardButtonItem();
					CS_0024_003C_003E8__locals22.DoubleButtonItem = new PowerRewardButtonItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals22.InitCurrency(),
						CS_0024_003C_003E8__locals22.SingleButtonItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals22.DoubleButtonItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(3)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0148;
				}
				Log.Instance.Error((ELogModule)103, (ELogAuthor)44, "PowerMagnificationRewardPopView传入参数为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0148:
				val.GetResult();
				int singlePowerCost = CS_0024_003C_003E8__locals22.Data.SinglePowerCost;
				PowerRewardButtonItemData data = new PowerRewardButtonItemData
				{
					PowerNum = singlePowerCost,
					RewardTextId = "Magnification_normol",
					RewardCallBack = () =>
					{
						CS_0024_003C_003E8__locals22.RewardByCount(1);
					}
				};
				CS_0024_003C_003E8__locals22.SingleButtonItem.Update(data);
				int powerNum = singlePowerCost * 2;
				PowerRewardButtonItemData data2 = new PowerRewardButtonItemData
				{
					PowerNum = powerNum,
					RewardTextId = "Magnification_double",
					RewardCallBack = () =>
					{
						CS_0024_003C_003E8__locals22.RewardByCount(2);
					}
				};
				CS_0024_003C_003E8__locals22.DoubleButtonItem.Update(data2);
				if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals22.Data.Tip))
				{
					CS_0024_003C_003E8__locals22.GetItem(5).SetUIActive(true);
					CS_0024_003C_003E8__locals22.GetText(6).SetText(CS_0024_003C_003E8__locals22.Data.Tip, true);
				}
				else
				{
					CS_0024_003C_003E8__locals22.GetItem(5).SetUIActive(false);
				}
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

	private PowerMagnificationRewardPopViewData? Data;

	private PowerCurrencyItem? PowerCurrencyItem;

	private PowerCurrencyItem? OverPowerCurrencyItem;

	private PowerRewardButtonItem? SingleButtonItem;

	private PowerRewardButtonItem? DoubleButtonItem;

	private const int POWER_MAGIFICATION_REWARD_HELPID = 128;

	public PowerMagnificationRewardPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnHelpButtonClick));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPowerChanged, (Action)OnPowerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPowerChanged, (Action)OnPowerChange);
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
	}

	private void OnPowerChange()
	{
		SingleButtonItem?.RefreshPowerState();
		DoubleButtonItem?.RefreshPowerState();
	}

	private void OnHelpButtonClick()
	{
		HelpController.Instance.OpenHelpById(128);
	}

	[AsyncStateMachine(typeof(_003CInitCurrency_003Ed__15))]
	private UniTask InitCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurrency_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurrency_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool RewardByCount(int count)
	{
		if (Data == null)
		{
			return false;
		}
		int value = count * Data.SinglePowerCost;
		if (!PowerModel.Instance.IsPowerEnough(value))
		{
			string textById = TextConfig.Instance.GetTextById("ReceiveLevelPlayPowerNotEnough");
			ScrollingTipsController.Instance.ShowTipsByText(textById);
			PowerController.Instance.OpenPowerView(EPowerMenuType.Supply, PowerModel.Instance.GetCurrentNeedPower(value));
			return false;
		}
		Data.RewardCallBack(count);
		CloseMe();
		return true;
	}

	protected override void OnBeforeDestroy()
	{
		PowerMagnificationRewardPopViewData? data = Data;
		if (data != null && data.NeedResetLevelPlayModelRewardFlag == true)
		{
			LevelPlayModel.Instance.IsInReceiveReward = false;
		}
		Data?.CloseCallBack?.Invoke();
	}
}
