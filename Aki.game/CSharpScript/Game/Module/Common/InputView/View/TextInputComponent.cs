using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class TextInputComponent : UiPanelBase
{
	private class ECompDefine
	{
		public const int TipsRootItem = 0;

		public const int Tips = 1;

		public const int InputText = 2;

		public const int DefaultText = 3;

		public const int ConfirmBtn = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CConfirmClick_003Eg__Temp_007C14_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TextInputComponent _003C_003E4__this;

		public string argInputText;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Invalid comparison between Unknown and I4
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Invalid comparison between Unknown and I4
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			TextInputComponent textInputComponent = _003C_003E4__this;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					val = textInputComponent.InputData.ConfirmFunc(argInputText).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003CConfirmClick_003Eg__Temp_007C14_0_003Ed>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ErrorCode result = val.GetResult();
				if ((int)result <= 0)
				{
					goto IL_009b;
				}
				if (!textInputComponent.IsDestroyOrDestroying)
				{
					if ((int)result == 14)
					{
						textInputComponent.RefreshTips(ETipsType.IllegalCharacters);
					}
					goto IL_009b;
				}
				goto end_IL_000e;
				IL_009b:
				textInputComponent.InputData.ResultFunc((int)result == 0);
				textInputComponent.IsLockConfirm = false;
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

	private ETipsType TipsType;

	private float Timer = -1f;

	private int TickId;

	private Dictionary<ETipsType, Action?>? TipsTypeFunc;

	private UUITextInputComponent? InputText;

	private UUIButtonComponent? ConfirmButton;

	private readonly int MaxLimit = 12;

	private readonly int MinLimit;

	private bool IsLockConfirm;

	private readonly ITextInputData InputData;

	public TextInputComponent(UUIItem uiItem, ITextInputData inputData)
	{
		InputData = inputData;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<bool>(ActiveInputText));
		num++;
		span2[num] = (4, new Action(ConfirmClick));
		BtnBindInfo = list2;
	}

	private void ActiveInputText(bool active)
	{
		if (active && TipsType == ETipsType.NoneText)
		{
			RefreshTips(ETipsType.Normal);
		}
	}

	private void ConfirmClick()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (IsLockConfirm)
		{
			Log.Instance.Info((ELogModule)40, (ELogAuthor)10, "通用输入框锁住确认点击", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string text = InputText.GetText();
		int stringRealCount = StringUtils.GetStringRealCount(text);
		if (stringRealCount > MaxLimit)
		{
			RefreshTips(ETipsType.MsgTooLong);
			Timer = 0f;
			return;
		}
		if (stringRealCount == 0 && InputData.IsCheckNone)
		{
			RefreshTips(ETipsType.NoneText);
			Timer = 0f;
			return;
		}
		if (stringRealCount < MinLimit)
		{
			RefreshTips(ETipsType.MsgTooShort);
			Timer = 0f;
			return;
		}
		IsLockConfirm = true;
		UniTaskExtensions.Forget(Temp(text), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)10, "通用输入框执行出现未知错误", default(ReadOnlySpan<(string, object)>));
			IsLockConfirm = false;
		}), true);
		[AsyncStateMachine(typeof(_003C_003CConfirmClick_003Eg__Temp_007C14_0_003Ed))]
		UniTask Temp(string argInputText)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CConfirmClick_003Eg__Temp_007C14_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.argInputText = argInputText;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CConfirmClick_003Eg__Temp_007C14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void RefreshTips(ETipsType type)
	{
		if (type != TipsType)
		{
			TipsType = type;
			TipsTypeFunc[type]?.Invoke();
		}
	}

	protected override void OnStart()
	{
		TipsTypeFunc = new Dictionary<ETipsType, Action>
		{
			[ETipsType.Normal] = NormalHandle,
			[ETipsType.NoneText] = NoneTextHandle,
			[ETipsType.MsgTooLong] = MsgTooLongHandle,
			[ETipsType.MsgTooShort] = MsgTooShortHandle,
			[ETipsType.IllegalCharacters] = IllegalCharactersHandle,
			[ETipsType.Blank] = BlankTextHandle,
			[ETipsType.InValidCdKey] = null,
			[ETipsType.CdKeyInCd] = null
		};
		ConfirmButton = GetButton(4);
		InputText = GetInputText(2);
		InputText.OnTextChange.Bind((Action<string>)OnTextChange);
		InputText.SetText(InputData.InputText, true);
		if (!string.IsNullOrEmpty(InputData.DefaultText))
		{
			GetText(3).SetText(InputData.DefaultText, true);
		}
		TickId = TickSystem.Instance.Add((Action<float>)Tick, "TextInputComponent", (ETickingGroup)0, true, 0, true).Id;
	}

	private void UnBindTextChange()
	{
		((FScriptDelegate)InputText.OnTextChange).Unbind();
	}

	private void OnTextChange(string inputText)
	{
		if (StringUtils.GetStringRealCount(inputText) <= MaxLimit)
		{
			RefreshTips(ETipsType.Normal);
		}
		else
		{
			RefreshTips(ETipsType.MsgTooLong);
		}
	}

	private void NormalHandle()
	{
		GetItem(0).SetUIActive(false);
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive(true);
		Timer = -1f;
	}

	private void NoneTextHandle()
	{
		SetTipsAndTimer("PrefabTextItem_Entertext_Text", 0);
	}

	private void MsgTooLongHandle()
	{
		SetTipsAndTimer("PrefabTextItem_Textoverlength_Text", -1);
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
	}

	private void MsgTooShortHandle()
	{
		SetTipsAndTimer("CDKey_TooShort", 0);
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
	}

	private void IllegalCharactersHandle()
	{
		SetTipsAndTimer("PrefabTextItem_Textillegality_Text", 0);
	}

	private void BlankTextHandle()
	{
		SetTipsAndTimer("PrefabTextItem_TextNull_Text", 0);
	}

	private void SetTipsAndTimer(string textId, int timer)
	{
		GetItem(0).SetUIActive(true);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, textId);
		Timer = timer;
	}

	private void Tick(float delta)
	{
		if (!(Math.Abs(Timer - -1f) < 0.001f))
		{
			Timer += delta;
			if (Timer >= 2000f)
			{
				RefreshTips(ETipsType.Normal);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindTextChange();
		TickSystem.Instance.Remove(TickId);
	}

	public void ClearText()
	{
		InputText.SetText("", false);
	}
}
