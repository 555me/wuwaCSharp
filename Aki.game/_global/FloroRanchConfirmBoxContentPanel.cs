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

public class FloroRanchConfirmBoxContentPanel : UiPanelBase
{
	private class EFloroRanchConfirmBoxContentDefine
	{
		public const int ContentText = 0;

		public const int Toggle = 1;

		public const int ToggleText = 2;

		public const int ButtonRootItem = 3;

		public const int ButtonCancel = 4;

		public const int ButtonConfirm = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public FloroRanchConfirmBoxContentPanel _003C_003E4__this;

		public int index;

		public Action clickFunction;

		private ConfirmBoxButton _003Cbutton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchConfirmBoxContentPanel floroRanchConfirmBoxContentPanel = _003C_003E4__this;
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
						goto IL_0247;
					}
					_003Cbutton_003E5__2 = new ConfirmBoxButton();
					UniTask val2 = _003Cbutton_003E5__2.CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__18>(ref val3, ref this);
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
				ConfirmBox value = floroRanchConfirmBoxContentPanel.Config.Value;
				if (value.ButtonTextLength > index)
				{
					_003Cbutton_003E5__2.SetClickFunction(clickFunction);
					int num2 = index + 1;
					value = floroRanchConfirmBoxContentPanel.Config.Value;
					if (num2 == value.DelayButtonIndex)
					{
						value = floroRanchConfirmBoxContentPanel.Config.Value;
						if (value.DelayTime > 0)
						{
							ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
							value = floroRanchConfirmBoxContentPanel.Config.Value;
							string textId = value.ButtonText(index);
							value = floroRanchConfirmBoxContentPanel.Config.Value;
							confirmBoxButton.SetTimer(textId, value.DelayTime, floroRanchConfirmBoxContentPanel.ConfirmBoxData.CanClickDuringTimer);
							goto IL_018f;
						}
					}
					string btnText = floroRanchConfirmBoxContentPanel.ConfirmBoxData.GetBtnText(index);
					if (!StringUtils.IsBlank(btnText))
					{
						_003Cbutton_003E5__2.SetText(btnText);
					}
					else
					{
						ConfirmBoxButton confirmBoxButton2 = _003Cbutton_003E5__2;
						value = floroRanchConfirmBoxContentPanel.Config.Value;
						confirmBoxButton2.SetTextById(value.ButtonText(index));
					}
				}
				goto IL_018f;
				IL_0247:
				val.GetResult();
				goto IL_024f;
				IL_018f:
				if (floroRanchConfirmBoxContentPanel.ConfirmBoxData.InteractionMap.ContainsKey(index))
				{
					bool btnCanClick = floroRanchConfirmBoxContentPanel.ConfirmBoxData.InteractionMap[index];
					_003Cbutton_003E5__2.SetBtnCanClick(btnCanClick);
				}
				value = floroRanchConfirmBoxContentPanel.Config.Value;
				if (value.ButtonTextLength >= index + 1)
				{
					val = _003Cbutton_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateButton_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0247;
				}
				goto IL_024f;
				IL_024f:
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
	private struct _003CInitButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchConfirmBoxContentPanel _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchConfirmBoxContentPanel floroRanchConfirmBoxContentPanel = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				UUIItem? item = floroRanchConfirmBoxContentPanel.GetItem(3);
				ConfirmBox value = floroRanchConfirmBoxContentPanel.Config.Value;
				int buttonTextLength = value.ButtonTextLength;
				item.SetUIActive(buttonTextLength > 0);
				if (buttonTextLength != 0)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int i = 0;
					for (int count = floroRanchConfirmBoxContentPanel.ButtonComponentList.Count; i < count; i++)
					{
						FloroRanchConfirmBoxContentPanel floroRanchConfirmBoxContentPanel2 = floroRanchConfirmBoxContentPanel;
						int localIndex = i;
						UUIButtonComponent val2 = floroRanchConfirmBoxContentPanel.ButtonComponentList[i];
						Action clickFunction = () =>
						{
							floroRanchConfirmBoxContentPanel2.SelectedIndex = localIndex + 1;
							floroRanchConfirmBoxContentPanel2.ConfirmBoxButtonClick();
						};
						list.Add(floroRanchConfirmBoxContentPanel.CreateButton(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val2).RootUIComp), i, clickFunction));
					}
					val = UniTask.WhenAll<ConfirmBoxButton>((IEnumerable<UniTask<ConfirmBoxButton>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConfirmBoxButton[]>, _003CInitButton_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				ConfirmBoxButton[] result = val.GetResult();
				floroRanchConfirmBoxContentPanel.ButtonList = new List<ConfirmBoxButton>(result);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchConfirmBoxContentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchConfirmBoxContentPanel floroRanchConfirmBoxContentPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					floroRanchConfirmBoxContentPanel.ButtonComponentList.Add(floroRanchConfirmBoxContentPanel.GetButton(4));
					floroRanchConfirmBoxContentPanel.ButtonComponentList.Add(floroRanchConfirmBoxContentPanel.GetButton(5));
					floroRanchConfirmBoxContentPanel.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)floroRanchConfirmBoxContentPanel.ConfirmBoxData.ConfigId);
					object[] array;
					if (floroRanchConfirmBoxContentPanel.ConfirmBoxData.TextArgs == null)
					{
						array = new object[0];
					}
					else
					{
						object[] textArgs = floroRanchConfirmBoxContentPanel.ConfirmBoxData.TextArgs;
						array = textArgs;
					}
					object[] args = array;
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = floroRanchConfirmBoxContentPanel.GetText(0);
					ConfirmBox value = floroRanchConfirmBoxContentPanel.Config.Value;
					instance.SetLocalTextNew(text, value.Content, args);
					val2 = floroRanchConfirmBoxContentPanel.InitButton();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0103;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0192:
					val.GetResult();
					floroRanchConfirmBoxContentPanel.OverPowerCurrencyItem.ShowWithoutText(6);
					floroRanchConfirmBoxContentPanel.OverPowerCurrencyItem.RefreshAddButtonActive();
					floroRanchConfirmBoxContentPanel.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(10066));
					floroRanchConfirmBoxContentPanel.PowerCurrencyItem = new PowerCurrencyItem();
					val2 = floroRanchConfirmBoxContentPanel.PowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0103:
					val.GetResult();
					floroRanchConfirmBoxContentPanel.InitToggle();
					if (floroRanchConfirmBoxContentPanel.ConfirmBoxData.ShowPowerItem)
					{
						floroRanchConfirmBoxContentPanel.OverPowerCurrencyItem = new PowerCurrencyItem();
						val2 = floroRanchConfirmBoxContentPanel.OverPowerCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0192;
					}
					goto end_IL_000e;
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

	protected List<ConfirmBoxButton> ButtonList = new List<ConfirmBoxButton>();

	protected Nullable Config;

	protected int SelectedIndex = -1;

	protected List<UUIButtonComponent> ButtonComponentList = new List<UUIButtonComponent>();

	private PowerCurrencyItem? PowerCurrencyItem;

	private PowerCurrencyItem? OverPowerCurrencyItem;

	private readonly ConfirmBoxDataNew ConfirmBoxData;

	private readonly Action<Action<bool>?> CloseFunc;

	protected Action<bool>? ToggleFunction;

	public FloroRanchConfirmBoxContentPanel(ConfirmBoxDataNew confirmBoxData, Action<Action<bool>?> closeFunc)
	{
		ConfirmBoxData = confirmBoxData;
		CloseFunc = closeFunc;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param = null)
	{
		if (param == null)
		{
			return null;
		}
		return (param as ConfirmBoxDataNew).CustomPopType;
	}

	public void OnClose()
	{
		SelectedIndex = -1;
		ConfirmBoxButtonClick();
	}

	protected void ConfirmBoxButtonClick()
	{
		Func<int, bool> func = ConfirmBoxData?.CanExecuteCloseFunc;
		if (func != null && !func(SelectedIndex))
		{
			Action value = null;
			ConfirmBoxData?.FunctionMap?.TryGetValue(SelectedIndex, out value);
			value?.Invoke();
		}
		else
		{
			CloseFunc((bool _) =>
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

	public void InitPowerItem(IUiPopFrameInterface childPopView)
	{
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
				originalItem.SetUIParent(childPopView?.PopItem?.GetCostParent(), false);
			}
		}
		PowerCurrencyItem? powerCurrencyItem = PowerCurrencyItem;
		if (powerCurrencyItem != null)
		{
			UUIItem? originalItem2 = powerCurrencyItem.GetOriginalItem();
			if (originalItem2 != null)
			{
				originalItem2.SetUIParent(childPopView?.PopItem?.GetCostParent(), false);
			}
		}
		PowerCurrencyItem.ShowWithoutText(5);
		PowerCurrencyItem?.SetButtonFunction((int _) =>
		{
			PowerController.Instance.OpenPowerView();
		});
	}

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__17))]
	protected UniTask InitButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButton_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButton_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__18))]
	private UniTask<ConfirmBoxButton> CreateButton(UUIItem uiItem, int index, Action clickFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ConfirmBoxButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.index = index;
		obj.clickFunction = clickFunction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetButtonList()
	{
		int i = 0;
		for (int count = ButtonList.Count; i < count; i++)
		{
			ButtonList[i].Destroy();
		}
		ButtonList = new List<ConfirmBoxButton>();
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (ToggleFunction != null)
		{
			ToggleFunction((int)state == 1);
		}
	}

	private void InitToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew confirmBoxData = ConfirmBoxData;
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		UUIText text = GetText(2);
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(confirmBoxData.HasToggle);
		ToggleFunction = null;
		if (!confirmBoxData.HasToggle || text == null)
		{
			return;
		}
		if (StringUtils.IsBlank(confirmBoxData.ToggleText))
		{
			if (!StringUtils.IsBlank(confirmBoxData.ToggleTextKey))
			{
				LguiUtil.Instance.SetLocalTextNew(text, confirmBoxData.ToggleTextKey);
			}
			else
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
			}
		}
		else
		{
			text.SetText(confirmBoxData.ToggleText, true);
		}
		ToggleFunction = confirmBoxData.GetToggleFunction();
	}

	protected override void OnBeforeDestroy()
	{
		ResetButtonList();
		HandleSelectedIndexWhenClose();
		if (ConfirmBoxData?.FunctionMap != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
		{
			value?.Invoke();
		}
		ConfirmBoxData?.DestroyFunction?.Invoke();
		PowerCurrencyItem?.Destroy();
		OverPowerCurrencyItem?.Destroy();
	}
}
