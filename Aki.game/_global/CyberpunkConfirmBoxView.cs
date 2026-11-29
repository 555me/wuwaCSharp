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

public class CyberpunkConfirmBoxView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class ECyberpunkConfirmBoxDefine
	{
		public const int TxtPrompt = 0;

		public const int BtnCancel = 1;

		public const int BtnConfirm = 2;

		public const int UiItemBackBtn = 3;

		public const int TitleTxt = 4;

		public const int BtnMask = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public CyberpunkConfirmBoxView _003C_003E4__this;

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
			CyberpunkConfirmBoxView cyberpunkConfirmBoxView = _003C_003E4__this;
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
				ConfirmBox value = cyberpunkConfirmBoxView.Config.Value;
				if (value.ButtonTextLength > index)
				{
					_003Cbutton_003E5__2.SetClickFunction(clickFunction);
					int num2 = index + 1;
					value = cyberpunkConfirmBoxView.Config.Value;
					if (num2 == value.DelayButtonIndex)
					{
						value = cyberpunkConfirmBoxView.Config.Value;
						if (value.DelayTime > 0)
						{
							ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
							value = cyberpunkConfirmBoxView.Config.Value;
							string textId = value.ButtonText(index);
							value = cyberpunkConfirmBoxView.Config.Value;
							confirmBoxButton.SetTimer(textId, value.DelayTime, cyberpunkConfirmBoxView.ConfirmBoxData.CanClickDuringTimer);
							goto IL_0192;
						}
					}
					string btnText = cyberpunkConfirmBoxView.ConfirmBoxData.GetBtnText(index);
					if (!StringUtils.IsBlank(btnText))
					{
						_003Cbutton_003E5__2.SetText(btnText);
					}
					else
					{
						ConfirmBoxButton confirmBoxButton2 = _003Cbutton_003E5__2;
						value = cyberpunkConfirmBoxView.Config.Value;
						confirmBoxButton2.SetTextById(value.ButtonText(index));
					}
				}
				goto IL_0192;
				IL_0233:
				val.GetResult();
				goto IL_023b;
				IL_0192:
				if (cyberpunkConfirmBoxView.ConfirmBoxData.InteractionMap.TryGetValue(index, out var value2))
				{
					_003Cbutton_003E5__2.SetBtnCanClick(value2);
				}
				value = cyberpunkConfirmBoxView.Config.Value;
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

		public CyberpunkConfirmBoxView _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberpunkConfirmBoxView cyberpunkConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				ConfirmBox value = cyberpunkConfirmBoxView.Config.Value;
				if (value.ButtonTextLength > 0)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int i = 0;
					for (int count = cyberpunkConfirmBoxView.ButtonComponentList.Count; i < count; i++)
					{
						CyberpunkConfirmBoxView cyberpunkConfirmBoxView2 = cyberpunkConfirmBoxView;
						UUIButtonComponent val2 = cyberpunkConfirmBoxView.ButtonComponentList[i];
						int localIndex = i;
						list.Add(cyberpunkConfirmBoxView.CreateButton(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val2).RootUIComp), i, ButtonFunction));
						void ButtonFunction()
						{
							cyberpunkConfirmBoxView2.SelectedIndex = localIndex + 1;
							cyberpunkConfirmBoxView2.ConfirmBoxButtonClick();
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
					goto IL_00fb;
				}
				goto end_IL_000e;
				IL_00fb:
				ConfirmBoxButton[] result = val.GetResult();
				cyberpunkConfirmBoxView.ButtonList = result;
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberpunkConfirmBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberpunkConfirmBoxView cyberpunkConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberpunkConfirmBoxView.ButtonComponentList.Add(cyberpunkConfirmBoxView.GetButton(1));
					cyberpunkConfirmBoxView.ButtonComponentList.Add(cyberpunkConfirmBoxView.GetButton(2));
					ConfirmBoxDataNew confirmBoxDataNew = (cyberpunkConfirmBoxView.ConfirmBoxData = cyberpunkConfirmBoxView.OpenParam as ConfirmBoxDataNew);
					cyberpunkConfirmBoxView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
					string[] args = confirmBoxDataNew.TextArgs ?? Array.Empty<string>();
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = cyberpunkConfirmBoxView.GetText(0);
					ConfirmBox value = cyberpunkConfirmBoxView.Config.Value;
					instance.SetLocalTextNew(text, value.Content, args);
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text2 = cyberpunkConfirmBoxView.GetText(4);
					value = cyberpunkConfirmBoxView.Config.Value;
					instance2.SetLocalTextNew(text2, value.Title);
					UniTask val = cyberpunkConfirmBoxView.InitButton();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	protected ConfirmBoxButton[] ButtonList = Array.Empty<ConfirmBoxButton>();

	protected Nullable Config;

	protected ConfirmBoxDataNew? ConfirmBoxData;

	protected int SelectedIndex = -1;

	protected readonly List<UUIButtonComponent> ButtonComponentList = new List<UUIButtonComponent>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickCloseButton));
		num++;
		span2[num] = (5, new Action(OnClickMaskButton));
		BtnBindInfo = list2;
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
		if (SelectedIndex == -1)
		{
			SelectedIndex = 0;
		}
	}

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__16))]
	protected UniTask InitButton()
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

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	private void OnClickMaskButton()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBox value = Config.Value;
		if (value.NeedMaskClose)
		{
			CloseMe();
		}
	}
}
