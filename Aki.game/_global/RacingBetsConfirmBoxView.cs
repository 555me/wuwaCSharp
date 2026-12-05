using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsConfirmBoxView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EConfirmBoxViewDefine
	{
		public const int ButtonClose = 0;

		public const int ButtonCancel = 1;

		public const int ButtonConfirm = 2;

		public const int ContentText = 3;

		public const int ContentText2 = 4;

		public const int TitleText = 5;

		public const int BtnMask = 6;

		public const int ItemBtnRoot = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public RacingBetsConfirmBoxView _003C_003E4__this;

		public int index;

		public Action clickFunction;

		private ConfirmBoxButton _003Cbutton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsConfirmBoxView racingBetsConfirmBoxView = _003C_003E4__this;
			ConfirmBoxButton result;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0233;
					}
					_003Cbutton_003E5__2 = new ConfirmBoxButton();
					UniTask val2 = _003Cbutton_003E5__2.CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__20>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				ConfirmBox value = racingBetsConfirmBoxView.Config.Value;
				if (value.ButtonTextLength > index)
				{
					_003Cbutton_003E5__2.SetClickFunction(clickFunction);
					int num2 = index + 1;
					value = racingBetsConfirmBoxView.Config.Value;
					if (num2 == value.DelayButtonIndex)
					{
						value = racingBetsConfirmBoxView.Config.Value;
						if (value.DelayTime > 0)
						{
							ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
							value = racingBetsConfirmBoxView.Config.Value;
							string textId = value.ButtonText(index);
							value = racingBetsConfirmBoxView.Config.Value;
							confirmBoxButton.SetTimer(textId, value.DelayTime, racingBetsConfirmBoxView.ConfirmBoxData.CanClickDuringTimer);
							goto IL_0192;
						}
					}
					string btnText = racingBetsConfirmBoxView.ConfirmBoxData.GetBtnText(index);
					if (!StringUtils.IsBlank(btnText))
					{
						_003Cbutton_003E5__2.SetText(btnText);
					}
					else
					{
						ConfirmBoxButton confirmBoxButton2 = _003Cbutton_003E5__2;
						value = racingBetsConfirmBoxView.Config.Value;
						confirmBoxButton2.SetTextById(value.ButtonText(index));
					}
				}
				goto IL_0192;
				IL_0233:
				val.GetResult();
				goto IL_023b;
				IL_0192:
				if (racingBetsConfirmBoxView.ConfirmBoxData.InteractionMap.TryGetValue(index, out var value2))
				{
					_003Cbutton_003E5__2.SetBtnCanClick(value2);
				}
				value = racingBetsConfirmBoxView.Config.Value;
				if (value.ButtonTextLength >= index + 1)
				{
					val = _003Cbutton_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateButton_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0233;
				}
				goto IL_023b;
				IL_023b:
				result = _003Cbutton_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbutton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbutton_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CInitButton_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsConfirmBoxView _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsConfirmBoxView racingBetsConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				ConfirmBox value = racingBetsConfirmBoxView.Config.Value;
				bool flag = value.ButtonTextLength > 0;
				racingBetsConfirmBoxView.GetItem(7).SetUIActive(flag);
				if (flag)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int i = 0;
					for (int count = racingBetsConfirmBoxView.ButtonComponentList.Count; i < count; i++)
					{
						RacingBetsConfirmBoxView racingBetsConfirmBoxView2 = racingBetsConfirmBoxView;
						UUIButtonComponent val2 = racingBetsConfirmBoxView.ButtonComponentList[i];
						int localIndex = i;
						list.Add(racingBetsConfirmBoxView.CreateButton(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val2).RootUIComp), i, ButtonFunction));
						void ButtonFunction()
						{
							racingBetsConfirmBoxView2.SelectedIndex = localIndex + 1;
							racingBetsConfirmBoxView2.ConfirmBoxButtonClick();
						}
					}
					val = UniTask.WhenAll<ConfirmBoxButton>((IEnumerable<UniTask<ConfirmBoxButton>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConfirmBoxButton[]>, _003CInitButton_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_010b;
				}
				goto end_IL_000e;
				IL_010b:
				ConfirmBoxButton[] result = val.GetResult();
				racingBetsConfirmBoxView.ButtonList = result;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsConfirmBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsConfirmBoxView racingBetsConfirmBoxView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					racingBetsConfirmBoxView.GetText(4).SetText("", true);
					racingBetsConfirmBoxView.ButtonComponentList.Add(racingBetsConfirmBoxView.GetButton(1));
					racingBetsConfirmBoxView.ButtonComponentList.Add(racingBetsConfirmBoxView.GetButton(2));
					ConfirmBoxDataNew confirmBoxDataNew = (racingBetsConfirmBoxView.ConfirmBoxData = racingBetsConfirmBoxView.OpenParam as ConfirmBoxDataNew);
					racingBetsConfirmBoxView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
					string title;
					ConfirmBox value;
					if (!StringUtils.IsBlank(confirmBoxDataNew.GetTitle()))
					{
						title = confirmBoxDataNew.GetTitle();
					}
					else
					{
						ConfirmBoxConfig instance = ConfirmBoxConfig.Instance;
						value = racingBetsConfirmBoxView.Config.Value;
						title = instance.GetTitle(value.Title);
					}
					string text = title;
					racingBetsConfirmBoxView.GetText(5).SetText(text, true);
					string[] args = confirmBoxDataNew.TextArgs ?? Array.Empty<string>();
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text2 = racingBetsConfirmBoxView.GetText(3);
					value = racingBetsConfirmBoxView.Config.Value;
					instance2.SetLocalTextNew(text2, value.Content, args);
					val2 = racingBetsConfirmBoxView.InitButton();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0154;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0154;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01dd;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0154:
					val.GetResult();
					if (racingBetsConfirmBoxView.ConfirmBoxData.ShowPowerItem)
					{
						racingBetsConfirmBoxView.OverPowerCurrencyItem = new PowerCurrencyItem();
						val2 = racingBetsConfirmBoxView.OverPowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_01dd;
					}
					goto end_IL_000e;
					IL_01dd:
					val.GetResult();
					racingBetsConfirmBoxView.OverPowerCurrencyItem.ShowWithoutText(6);
					racingBetsConfirmBoxView.OverPowerCurrencyItem.RefreshAddButtonActive();
					racingBetsConfirmBoxView.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerStore));
					racingBetsConfirmBoxView.PowerCurrencyItem = new PowerCurrencyItem();
					val2 = racingBetsConfirmBoxView.PowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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

	protected ConfirmBoxButton[] ButtonList = Array.Empty<ConfirmBoxButton>();

	protected Nullable Config;

	protected ConfirmBoxDataNew? ConfirmBoxData;

	protected int SelectedIndex;

	protected readonly List<UUIButtonComponent> ButtonComponentList = new List<UUIButtonComponent>();

	private PowerCurrencyItem? PowerCurrencyItem;

	private PowerCurrencyItem? OverPowerCurrencyItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseButton));
		num++;
		span2[num] = (6, new Action(OnClickCloseButton));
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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (OpenParam as ConfirmBoxDataNew).AttachView?.GetRootItem();
		if (val != null)
		{
			UActorComponent componentByClass = ChildPopView.GetPopViewOriginalActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			UActorComponent obj = ((componentByClass is UUIItem) ? componentByClass : null);
			if (obj != null)
			{
				((UUIItem)obj).SetUIParent(val, false);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		IUiPopFrameInterface? childPopView = ChildPopView;
		ConfirmBox value;
		if (childPopView != null)
		{
			value = Config.Value;
			childPopView.SetBackBtnShowState(value.NeedClose);
		}
		IUiPopFrameInterface? childPopView2 = ChildPopView;
		if (childPopView2 != null)
		{
			CommonPopViewBase? popItem = childPopView2.PopItem;
			value = Config.Value;
			popItem.SetMaskResponsibleState(value.NeedMaskClose);
		}
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
		if (!ConfirmBoxData.ShowPowerItem)
		{
			return;
		}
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

	protected override void OnAfterShow()
	{
		ConfirmBoxData.GetAfterShowFunction()?.Invoke();
	}

	protected override void OnBeforeHide()
	{
		if (LastHide)
		{
			ConfirmBoxData?.BeforePlayCloseFunction?.Invoke();
		}
	}

	protected override void OnBeforeDestroy()
	{
		ResetButtonList();
		HandleSelectedIndexWhenClose();
		if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
		{
			value?.Invoke();
		}
		ConfirmBoxData?.DestroyFunction?.Invoke();
		PowerCurrencyItem?.Destroy();
		OverPowerCurrencyItem?.Destroy();
	}

	protected void OnClose()
	{
		SelectedIndex = -1;
		ConfirmBoxButtonClick();
	}

	protected void ConfirmBoxButtonClick()
	{
		Func<int, bool> func = ConfirmBoxData?.CanExecuteCloseFunc;
		if (func != null && !func(SelectedIndex))
		{
			if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
			{
				value?.Invoke();
			}
		}
		else
		{
			CloseMe((bool _) =>
			{
				ConfirmBoxData.GetCloseFunction()?.Invoke();
			});
		}
	}

	private void HandleSelectedIndexWhenClose()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedIndex == -1)
		{
			ConfirmBox value = Config.Value;
			if (value.ButtonTextLength == 1 || ConfirmBoxData.IsEscViewTriggerCallBack)
			{
				SelectedIndex = 1;
			}
			else
			{
				SelectedIndex = 0;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__19))]
	protected UniTask InitButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButton_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButton_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__20))]
	private UniTask<ConfirmBoxButton> CreateButton(UUIItem uiItem, int index, Action clickFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ConfirmBoxButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.index = index;
		obj.clickFunction = clickFunction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetButtonList()
	{
		int i = 0;
		for (int num = ButtonList.Length; i < num; i++)
		{
			ButtonList[i].Destroy();
		}
		ButtonList = new ConfirmBoxButton[0];
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}
}
