using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameConfirmPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TitleTxt = 0;

		public const int PnlTxt = 1;

		public const int TxtContent = 2;

		public const int PnlTip = 3;

		public const int TogDefault = 4;

		public const int TxtTip = 5;

		public const int InputRename = 6;

		public const int BtnCancel = 7;

		public const int BtnConfirm = 8;

		public const int PnlNameTips = 9;

		public const int TxtTips = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameConfirmPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameConfirmPanel CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				}
				UUIItem? item = CS_0024_003C_003E8__locals20.GetItem(7);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				UUIItem? item2 = CS_0024_003C_003E8__locals20.GetItem(8);
				AActor val3 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				if (val2 != null && val3 != null)
				{
					CS_0024_003C_003E8__locals20.CancelButton = new ButtonItem();
					CS_0024_003C_003E8__locals20.ConfirmButton = new ButtonItem();
					UniTask val4 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals20.CancelButton.CreateThenShowByActorAsync(val2),
						CS_0024_003C_003E8__locals20.ConfirmButton.CreateThenShowByActorAsync(val3)
					});
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_014f;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("HasCancel", val2 != null);
				buffer[1] = ("HasConfirm", val3 != null);
				instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGameConfirmPanel] 按钮节点缺失", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_000e;
				IL_014f:
				val.GetResult();
				CS_0024_003C_003E8__locals20.CancelButton.SetLocalTextNew("PrefabTextItem_3878631441_Text");
				CS_0024_003C_003E8__locals20.ConfirmButton.SetLocalTextNew("PrefabTextItem_2591502327_Text");
				CS_0024_003C_003E8__locals20.CancelButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals20.OnCancel?.Invoke();
				});
				CS_0024_003C_003E8__locals20.ConfirmButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals20.OnConfirmClicked();
				});
				LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals20.GetText(5), "Text_Confirmation_Box_Prompt");
				CS_0024_003C_003E8__locals20.NameInput = CS_0024_003C_003E8__locals20.GetInputText(6);
				if (CS_0024_003C_003E8__locals20.NameInput != null)
				{
					CS_0024_003C_003E8__locals20.NameInput.bAllowMultiLine = false;
					CS_0024_003C_003E8__locals20.NameInput.OnTextChange.Bind((Action<string>)CS_0024_003C_003E8__locals20.OnNameChanged);
				}
				CS_0024_003C_003E8__locals20.ApplyContentVisibility();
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

	private const string CancelTextId = "PrefabTextItem_3878631441_Text";

	private const string ConfirmTextId = "PrefabTextItem_2591502327_Text";

	private const string NameOverLengthTextId = "PrefabTextItem_Textoverlength_Text";

	private const string NameIllegalTextId = "PrefabTextItem_Textillegality_Text";

	internal Action? OnConfirm;

	internal Action? OnCancel;

	private ButtonItem? ConfirmButton;

	private ButtonItem? CancelButton;

	private UUITextInputComponent? NameInput;

	private bool RenameMode;

	private bool NotShowAgainEnabled;

	private bool Submitting;

	private int MaxNameLength;

	private float ConfirmButtonCdMs;

	private float ConfirmCdTimer = -1f;

	internal string InputName
	{
		get
		{
			UUITextInputComponent? nameInput = NameInput;
			return ((nameInput != null) ? nameInput.GetText().Trim() : null) ?? string.Empty;
		}
	}

	internal bool CanSubmitRename
	{
		get
		{
			if (RenameMode && !Submitting && InputName.Length > 0)
			{
				if (MaxNameLength > 0)
				{
					return StringUtils.GetStringRealCount(InputName) <= MaxNameLength;
				}
				return true;
			}
			return false;
		}
	}

	internal bool IsNotShowAgainChecked
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			if (NotShowAgainEnabled)
			{
				UUIExtendToggle? extendToggle = GetExtendToggle(4);
				if (extendToggle == null)
				{
					return false;
				}
				return (int)extendToggle.GetToggleState() == 1;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void OnHostShown()
	{
		ApplyContentVisibility();
		if (RenameMode)
		{
			UUITextInputComponent? nameInput = NameInput;
			if (nameInput != null)
			{
				nameInput.ActivateInputText();
			}
		}
	}

	internal void OnHostTick(float delta)
	{
		if (ConfirmCdTimer != -1f)
		{
			ConfirmCdTimer += delta;
			if (ConfirmCdTimer >= ConfirmButtonCdMs)
			{
				ConfirmCdTimer = -1f;
			}
		}
	}

	internal void OnHostHidden()
	{
		ConfirmCdTimer = -1f;
		UUITextInputComponent? nameInput = NameInput;
		if (nameInput != null)
		{
			nameInput.DeactivateInputText();
		}
	}

	internal void OnHostDestroy()
	{
		ConfirmCdTimer = -1f;
		UUITextInputComponent? nameInput = NameInput;
		if (nameInput != null)
		{
			((FScriptDelegate)nameInput.OnTextChange).Unbind();
		}
	}

	private void OnConfirmClicked()
	{
		if (ConfirmButtonCdMs > 0f)
		{
			if (ConfirmCdTimer != -1f)
			{
				return;
			}
			ConfirmCdTimer = 0f;
		}
		OnConfirm?.Invoke();
	}

	private void ApplyContentVisibility()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!RenameMode);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!RenameMode && NotShowAgainEnabled);
		}
		UUITextInputComponent? nameInput = NameInput;
		if (nameInput != null)
		{
			UUIItem val = ((ULGUIBehaviour)nameInput).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(RenameMode);
			}
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	internal void Refresh(DiceGameConfirmData data)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		RenameMode = false;
		NotShowAgainEnabled = data.NotShowAgainId != EDiceGameConfirmId.None;
		ConfirmButtonCdMs = 0f;
		ConfirmCdTimer = -1f;
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		SetSubmitting(pending: false);
		ApplyContentVisibility();
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Title, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(data.Body, true);
		}
	}

	internal void RefreshRename(DiceGameRenameData data)
	{
		RenameMode = true;
		NotShowAgainEnabled = false;
		Submitting = false;
		MaxNameLength = data.MaxLength;
		ConfirmButtonCdMs = MathF.Max(0f, data.ConfirmCdMs);
		ConfirmCdTimer = -1f;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Title, true);
		}
		UUITextInputComponent? nameInput = NameInput;
		if (nameInput != null)
		{
			nameInput.SetText(data.Name, true);
		}
		ApplyContentVisibility();
		OnNameChanged(data.Name);
	}

	private void OnNameChanged(string value)
	{
		if (!RenameMode)
		{
			return;
		}
		if (MaxNameLength > 0 && StringUtils.GetStringRealCount(value.Trim()) > MaxNameLength)
		{
			ShowNameTips("PrefabTextItem_Textoverlength_Text");
		}
		else
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		ConfirmButton?.SetEnableClick(NameInput != null && CanSubmitRename);
	}

	internal void SetSubmitting(bool pending)
	{
		Submitting = pending;
		CancelButton?.SetEnableClick(!pending);
		ConfirmButton?.SetEnableClick(!pending && (!RenameMode || CanSubmitRename));
	}

	internal void ShowRenameError(ErrorCode error)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if ((int)error != 0)
		{
			string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(error);
			if (!string.IsNullOrEmpty(textByErrorId))
			{
				ShowNameTipsText(textByErrorId);
			}
			else if ((int)error == 14)
			{
				ShowNameTips("PrefabTextItem_Textillegality_Text");
			}
			else if ((int)error == 2700364)
			{
				ShowNameTips("PrefabTextItem_Textoverlength_Text");
			}
		}
	}

	private void ShowNameTips(string textId)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(10), textId);
	}

	private void ShowNameTipsText(string text)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text2 = GetText(10);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}
}
