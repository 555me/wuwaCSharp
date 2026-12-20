using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConfirmPopupView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int BtnMask = 0;

		public const int BtnBack = 1;

		public const int TxtTips = 2;

		public const int TogConsent = 3;

		public const int BtnLeft = 4;

		public const int BtnRight = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public SolarSchoolConfirmPopupView _003C_003E4__this;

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
			SolarSchoolConfirmPopupView solarSchoolConfirmPopupView = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButton_003Ed__17>(ref val3, ref this);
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
				ConfirmBox value = solarSchoolConfirmPopupView.Config.Value;
				if (value.ButtonTextLength > index)
				{
					_003Cbutton_003E5__2.SetClickFunction(clickFunction);
					int num2 = index + 1;
					value = solarSchoolConfirmPopupView.Config.Value;
					if (num2 == value.DelayButtonIndex)
					{
						value = solarSchoolConfirmPopupView.Config.Value;
						if (value.DelayTime > 0)
						{
							ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
							value = solarSchoolConfirmPopupView.Config.Value;
							string textId = value.ButtonText(index);
							value = solarSchoolConfirmPopupView.Config.Value;
							confirmBoxButton.SetTimer(textId, value.DelayTime, solarSchoolConfirmPopupView.ConfirmBoxData.CanClickDuringTimer);
							goto IL_0192;
						}
					}
					string btnText = solarSchoolConfirmPopupView.ConfirmBoxData.GetBtnText(index);
					if (!StringUtils.IsBlank(btnText))
					{
						_003Cbutton_003E5__2.SetText(btnText);
					}
					else
					{
						ConfirmBoxButton confirmBoxButton2 = _003Cbutton_003E5__2;
						value = solarSchoolConfirmPopupView.Config.Value;
						confirmBoxButton2.SetTextById(value.ButtonText(index));
					}
				}
				goto IL_0192;
				IL_0233:
				val.GetResult();
				goto IL_023b;
				IL_0192:
				if (solarSchoolConfirmPopupView.ConfirmBoxData.InteractionMap.TryGetValue(index, out var value2))
				{
					_003Cbutton_003E5__2.SetBtnCanClick(value2);
				}
				value = solarSchoolConfirmPopupView.Config.Value;
				if (value.ButtonTextLength >= index + 1)
				{
					val = _003Cbutton_003E5__2.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateButton_003Ed__17>(ref val, ref this);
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
	private struct _003CInitButton_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolConfirmPopupView _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolConfirmPopupView solarSchoolConfirmPopupView = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				}
				SolarSchoolConfirmPopupView solarSchoolConfirmPopupView2 = _003C_003E4__this;
				ConfirmBox value = solarSchoolConfirmPopupView.Config.Value;
				if (value.ButtonTextLength > 0)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int functionIndexOffset = Math.Max(0, 2 - solarSchoolConfirmPopupView.ButtonRootList.Count);
					int i = 0;
					for (int count = solarSchoolConfirmPopupView.ButtonRootList.Count; i < count; i++)
					{
						int localIndex = i;
						list.Add(solarSchoolConfirmPopupView.CreateButton(solarSchoolConfirmPopupView.ButtonRootList[i], i, ButtonFunction));
						void ButtonFunction()
						{
							solarSchoolConfirmPopupView2.SelectedIndex = localIndex + 1 + functionIndexOffset;
							solarSchoolConfirmPopupView2.ConfirmBoxButtonClick();
						}
					}
					val = UniTask.WhenAll<ConfirmBoxButton>((IEnumerable<UniTask<ConfirmBoxButton>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConfirmBoxButton[]>, _003CInitButton_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0117;
				}
				goto end_IL_000e;
				IL_0117:
				ConfirmBoxButton[] result = val.GetResult();
				solarSchoolConfirmPopupView.ButtonList = result;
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

		public SolarSchoolConfirmPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolConfirmPopupView solarSchoolConfirmPopupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019e;
				}
				solarSchoolConfirmPopupView.ConfirmBoxData = solarSchoolConfirmPopupView.OpenParam as ConfirmBoxDataNew;
				if (solarSchoolConfirmPopupView.ConfirmBoxData == null)
				{
					Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 二次确认弹窗打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					solarSchoolConfirmPopupView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)solarSchoolConfirmPopupView.ConfirmBoxData.ConfigId);
					if (solarSchoolConfirmPopupView.Config.HasValue)
					{
						UUIItem item = solarSchoolConfirmPopupView.GetItem(4);
						UUIItem item2 = solarSchoolConfirmPopupView.GetItem(5);
						ConfirmBox value = solarSchoolConfirmPopupView.Config.Value;
						if (value.ButtonTextLength == 1)
						{
							if (item != null)
							{
								item.SetUIActive(false);
							}
						}
						else if (item != null)
						{
							solarSchoolConfirmPopupView.ButtonRootList.Add(item);
						}
						if (item2 != null)
						{
							solarSchoolConfirmPopupView.ButtonRootList.Add(item2);
						}
						string[] args = solarSchoolConfirmPopupView.ConfirmBoxData.TextArgs ?? Array.Empty<string>();
						LguiUtil instance = LguiUtil.Instance;
						UUIText? text = solarSchoolConfirmPopupView.GetText(2);
						value = solarSchoolConfirmPopupView.Config.Value;
						instance.SetLocalTextNew(text, value.Content, args);
						UniTask val2 = solarSchoolConfirmPopupView.InitButton();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_019e;
					}
					Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 二次确认弹窗缺少确认框配置", new ReadOnlySpan<(string, object)>(("configId", (object)solarSchoolConfirmPopupView.ConfirmBoxData.ConfigId)));
				}
				goto end_IL_000e;
				IL_019e:
				val.GetResult();
				solarSchoolConfirmPopupView.InitToggle();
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

	protected int SelectedIndex = -1;

	private bool IsQueuedConfirmPopup;

	protected readonly List<UUIItem> ButtonRootList = new List<UUIItem>();

	protected Action<bool>? ToggleFunction;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickMaskButton));
		num++;
		span2[num] = (1, new Action(OnClickCloseButton));
		num++;
		span2[num] = (3, new Action<EToggleState>(ToggleClick));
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

	protected override void OnBeforeShow()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button == null)
		{
			return;
		}
		UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
		if (val != null)
		{
			ref Nullable config = ref Config;
			int uIActive;
			if (!config.HasValue)
			{
				uIActive = 1;
			}
			else
			{
				ConfirmBox valueOrDefault = config.GetValueOrDefault();
				uIActive = (valueOrDefault.NeedClose ? 1 : 0);
			}
			val.SetUIActive((byte)uIActive != 0);
		}
	}

	protected override void OnAfterShow()
	{
		ConfirmBoxData?.GetAfterShowFunction()?.Invoke();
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
		IsQueuedConfirmPopup = SolarSchoolGamePlayModel.Instance.TryNotifyConfirmPopupClosed();
		ResetButtonList();
		if (SelectedIndex == -1)
		{
			SelectedIndex = 0;
		}
		if (ConfirmBoxData != null && ConfirmBoxData.FunctionMap.TryGetValue(SelectedIndex, out Action value))
		{
			value?.Invoke();
		}
		ConfirmBoxData?.DestroyFunction?.Invoke();
	}

	protected override void OnAfterDestroy()
	{
		if (!IsQueuedConfirmPopup)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "SolarSchoolConfirmPopupSequenceFinished");
		}
	}

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__16))]
	private UniTask InitButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButton_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButton_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButton_003Ed__17))]
	private UniTask<ConfirmBoxButton> CreateButton(UUIItem uiItem, int index, Action clickFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButton_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ConfirmBoxButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.index = index;
		obj.clickFunction = clickFunction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButton_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetButtonList()
	{
		int i = 0;
		for (int num = ButtonList.Length; i < num; i++)
		{
			ButtonList[i].Destroy();
		}
		ButtonList = Array.Empty<ConfirmBoxButton>();
	}

	private void ConfirmBoxButtonClick()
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

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	private void OnClickMaskButton()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (config.HasValue)
		{
			ConfirmBox valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.NeedMaskClose)
			{
				CloseMe();
			}
		}
	}

	private void InitToggle()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew data = ConfirmBoxData;
		if (!data.HasToggle)
		{
			ConfirmBox value = Config.Value;
			if (value.ToggleType == 1)
			{
				data.HasToggle = true;
				data.SetToggleFunction((bool isSelectOn) =>
				{
					ConfirmBoxModel instance = ConfirmBoxModel.Instance;
					if (instance != null)
					{
						if (isSelectOn)
						{
							instance.NotShowAgainSet.Add(data.ConfigId);
						}
						else
						{
							instance.NotShowAgainSet.Remove(data.ConfigId);
						}
					}
				});
			}
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(data.HasToggle);
			}
		}
		ToggleFunction = (data.HasToggle ? data.GetToggleFunction() : null);
	}

	private void ToggleClick(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		ToggleFunction?.Invoke((int)toggleState == 1);
	}
}
