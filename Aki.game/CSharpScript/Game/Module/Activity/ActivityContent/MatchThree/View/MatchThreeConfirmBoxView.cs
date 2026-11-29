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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeConfirmBoxView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButton_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfirmBoxButton> _003C_003Et__builder;

		public UUIItem uiItem;

		public MatchThreeConfirmBoxView _003C_003E4__this;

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
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeConfirmBoxView matchThreeConfirmBoxView = _003C_003E4__this;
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
				ConfirmBox value = matchThreeConfirmBoxView.Config.Value;
				if (value.ButtonTextLength > index)
				{
					_003Cbutton_003E5__2.SetClickFunction(clickFunction);
					int num2 = index + 1;
					value = matchThreeConfirmBoxView.Config.Value;
					if (num2 == value.DelayButtonIndex)
					{
						value = matchThreeConfirmBoxView.Config.Value;
						if (value.DelayTime > 0)
						{
							ConfirmBoxButton confirmBoxButton = _003Cbutton_003E5__2;
							value = matchThreeConfirmBoxView.Config.Value;
							string textId = value.ButtonText(index);
							value = matchThreeConfirmBoxView.Config.Value;
							confirmBoxButton.SetTimer(textId, value.DelayTime, matchThreeConfirmBoxView.ConfirmBoxData.CanClickDuringTimer);
							goto IL_0192;
						}
					}
					string btnText = matchThreeConfirmBoxView.ConfirmBoxData.GetBtnText(index);
					if (StringUtils.IsBlank(btnText))
					{
						ConfirmBoxButton confirmBoxButton2 = _003Cbutton_003E5__2;
						value = matchThreeConfirmBoxView.Config.Value;
						confirmBoxButton2.SetTextById(value.ButtonText(index));
					}
					else
					{
						_003Cbutton_003E5__2.SetText(btnText);
					}
				}
				goto IL_0192;
				IL_0233:
				val.GetResult();
				goto IL_023b;
				IL_0192:
				if (matchThreeConfirmBoxView.ConfirmBoxData.InteractionMap.TryGetValue(index, out var value2))
				{
					_003Cbutton_003E5__2.SetBtnCanClick(value2);
				}
				value = matchThreeConfirmBoxView.Config.Value;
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
	private struct _003CInitButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeConfirmBoxView _003C_003E4__this;

		private Awaiter<ConfirmBoxButton[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeConfirmBoxView matchThreeConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter<ConfirmBoxButton[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				ConfirmBox value = matchThreeConfirmBoxView.Config.Value;
				if (value.ButtonTextLength > 0)
				{
					List<UniTask<ConfirmBoxButton>> list = new List<UniTask<ConfirmBoxButton>>();
					int i = 0;
					for (int count = matchThreeConfirmBoxView.ButtonComponentList.Count; i < count; i++)
					{
						MatchThreeConfirmBoxView matchThreeConfirmBoxView2 = matchThreeConfirmBoxView;
						UUIButtonComponent val2 = matchThreeConfirmBoxView.ButtonComponentList[i];
						int localIndex = i;
						list.Add(matchThreeConfirmBoxView.CreateButton(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val2).RootUIComp), i, ButtonFunction));
						void ButtonFunction()
						{
							matchThreeConfirmBoxView2.SelectedIndex = localIndex + 1;
							matchThreeConfirmBoxView2.ConfirmBoxButtonClick();
						}
					}
					val = UniTask.WhenAll<ConfirmBoxButton>((IEnumerable<UniTask<ConfirmBoxButton>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConfirmBoxButton[]>, _003CInitButton_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00f9;
				}
				goto end_IL_000e;
				IL_00f9:
				ConfirmBoxButton[] result = val.GetResult();
				matchThreeConfirmBoxView.ButtonList = result;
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

		public MatchThreeConfirmBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeConfirmBoxView matchThreeConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					matchThreeConfirmBoxView.ButtonComponentList.Add(matchThreeConfirmBoxView.GetButton(4));
					matchThreeConfirmBoxView.ButtonComponentList.Add(matchThreeConfirmBoxView.GetButton(5));
					ConfirmBoxDataNew confirmBoxDataNew = (matchThreeConfirmBoxView.ConfirmBoxData = matchThreeConfirmBoxView.OpenParam as ConfirmBoxDataNew);
					matchThreeConfirmBoxView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
					string title;
					ConfirmBox value;
					if (!StringUtils.IsBlank(confirmBoxDataNew.GetTitle()))
					{
						title = confirmBoxDataNew.GetTitle();
					}
					else
					{
						ConfirmBoxConfig instance = ConfirmBoxConfig.Instance;
						value = matchThreeConfirmBoxView.Config.Value;
						title = instance.GetTitle(value.Title);
					}
					string text = title;
					matchThreeConfirmBoxView.GetText(0).SetText(text, true);
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text2 = matchThreeConfirmBoxView.GetText(2);
					value = matchThreeConfirmBoxView.Config.Value;
					instance2.SetLocalTextNew(text2, value.Content, confirmBoxDataNew.TextArgs ?? Array.Empty<string>());
					UniTask val = matchThreeConfirmBoxView.InitButton();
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
				matchThreeConfirmBoxView.InitToggle();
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

	private ConfirmBoxButton[] ButtonList = Array.Empty<ConfirmBoxButton>();

	private readonly List<UUIButtonComponent> ButtonComponentList = new List<UUIButtonComponent>();

	private Nullable Config;

	private ConfirmBoxDataNew? ConfirmBoxData;

	private Action<bool>? ToggleFunction;

	private int SelectedIndex;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClose));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnToggleClick));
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ShouldShowCloseButton();
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		ChildPopView?.SetBackBtnShowState(flag);
		IUiPopFrameInterface? childPopView = ChildPopView;
		if (childPopView != null)
		{
			CommonPopViewBase? popItem = childPopView.PopItem;
			ConfirmBox value = Config.Value;
			popItem.SetMaskResponsibleState(value.NeedMaskClose);
		}
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
	}

	private bool ShouldShowCloseButton()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBox value = Config.Value;
		if (!value.NeedClose || ConfirmBoxData == null)
		{
			return false;
		}
		if (ConfirmBoxData.ConfigId != EConfirmBoxConfigId.MatchThreeRestartConfirm)
		{
			return ConfirmBoxData.ConfigId != EConfirmBoxConfigId.MatchThreeLowerDifficultyConfirm;
		}
		return false;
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

	private void OnClose()
	{
		SelectedIndex = -1;
		ConfirmBoxButtonClick();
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

	private void HandleSelectedIndexWhenClose()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedIndex != -1)
		{
			return;
		}
		ref Nullable config = ref Config;
		if (config.HasValue)
		{
			ConfirmBox valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.ButtonTextLength == 1)
			{
				goto IL_003f;
			}
		}
		if (ConfirmBoxData.IsEscViewTriggerCallBack)
		{
			goto IL_003f;
		}
		int selectedIndex = 0;
		goto IL_0040;
		IL_003f:
		selectedIndex = 1;
		goto IL_0040;
		IL_0040:
		SelectedIndex = selectedIndex;
	}

	[AsyncStateMachine(typeof(_003CInitButton_003Ed__17))]
	private UniTask InitButton()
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
		for (int num = ButtonList.Length; i < num; i++)
		{
			ButtonList[i].Destroy();
		}
		ButtonList = Array.Empty<ConfirmBoxButton>();
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		ToggleFunction?.Invoke((int)toggleState == 1);
	}

	private void InitToggle()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		ToggleFunction = null;
		ConfirmBoxDataNew data = ConfirmBoxData;
		if (data == null)
		{
			if (extendToggle != null)
			{
				UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(false);
				}
			}
			return;
		}
		if (!data.HasToggle)
		{
			ref Nullable config = ref Config;
			if (config.HasValue)
			{
				ConfirmBox valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.ToggleType == 1)
				{
					data.HasToggle = true;
					data.ToggleTextKey = "Text_Confirmation_Box_Prompt";
					data.SetToggleFunction((bool isSelectOn) =>
					{
						ConfirmBoxModel instance = ConfirmBoxModel.Instance;
						if (isSelectOn)
						{
							instance.NotShowAgainSet.Add(data.ConfigId);
						}
						else
						{
							instance.NotShowAgainSet.Remove(data.ConfigId);
						}
					});
				}
			}
		}
		bool flag = data.HasToggle && (!StringUtils.IsBlank(data.ToggleText) || !StringUtils.IsBlank(data.ToggleTextKey));
		if (extendToggle != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
		if (flag)
		{
			UUIText text = GetText(6);
			if (StringUtils.IsBlank(data.ToggleText))
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.ToggleTextKey);
			}
			else
			{
				text.SetText(data.ToggleText, true);
			}
			ToggleFunction = data.GetToggleFunction();
		}
	}
}
