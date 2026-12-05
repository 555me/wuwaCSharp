using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView.View;

public abstract class CommonInputViewBase(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class ECompDefine
	{
		public const int Title = 0;

		public const int TipsRootItem = 1;

		public const int Tips = 2;

		public const int CancelBtn = 3;

		public const int ConfirmBtn = 4;

		public const int InputText = 5;

		public const int DefaultText = 6;

		public const int ButtonFunction = 7;

		public const int BottomTipsText = 8;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public CommonInputViewBase _003C_003E4__this;

		public string inputText;
	}

	protected ICommonInputViewData? InputData;

	private ETipsType? TipsType;

	private float Timer = -1f;

	private Dictionary<ETipsType, Action>? TipsTypeFunc;

	protected UUIButtonComponent? ConfirmButton;

	protected UUITextInputComponent? InputText;

	private ButtonAndSpriteItem? FunctionButton;

	protected string CdKeyErrorText = ConfigMultiTextLang.GetLocalTextNew("CDKey_Error", (string)null);

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<bool>(ActiveInputText));
		num++;
		span2[num] = (3, new Action(CancelClick));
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

	private void CancelClick()
	{
		CloseMe();
	}

	protected virtual bool ExtraConfirmCheck(int count, string text)
	{
		return true;
	}

	private void ConfirmClick()
	{
		string text = InputText.GetText();
		int stringRealCount = StringUtils.GetStringRealCount(text);
		if (InputData.NeedCheckBlank.HasValue && InputData.NeedCheckBlank.Value && text.Length > 0 && StringUtils.CheckIsOnlyBlank(text))
		{
			RefreshTips(ETipsType.Blank);
		}
		else if (stringRealCount > GetMaxLimit())
		{
			RefreshTips(ETipsType.MsgTooLong);
			Timer = 0f;
		}
		else if (stringRealCount == 0 && InputData.IsCheckNone)
		{
			RefreshTips(ETipsType.NoneText);
			Timer = 0f;
		}
		else if (stringRealCount < GetMinLimit())
		{
			RefreshTips(ETipsType.MsgTooShort);
			Timer = 0f;
		}
		else if (ExtraConfirmCheck(stringRealCount, text))
		{
			ExecuteInputConfirm(text);
		}
	}

	protected virtual void ExecuteInputConfirm(string inputText)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass14_0 obj = new _003C_003Ec__DisplayClass14_0();
		obj._003C_003E4__this = this;
		obj.inputText = inputText;
		UniTaskExtensions.Forget(Temp(), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)10, "通用输入框执行出现未知错误", default(ReadOnlySpan<(string, object)>));
		}), true);
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CExecuteInputConfirm_003Eg__Temp_007C0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass14_0._003C_003CExecuteInputConfirm_003Eg__Temp_007C0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CExecuteInputConfirm_003Eg__Temp_007C0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		}
	}

	protected override void OnBeforeCreate()
	{
		InputData = OpenParam as ICommonInputViewData;
		TipsTypeFunc = new Dictionary<ETipsType, Action>
		{
			[ETipsType.Normal] = NormalHandle,
			[ETipsType.NoneText] = NoneTextHandle,
			[ETipsType.MsgTooLong] = MsgTooLongHandle,
			[ETipsType.MsgTooShort] = MsgTooShortHandle,
			[ETipsType.IllegalCharacters] = IllegalCharactersHandle,
			[ETipsType.Blank] = BlankTextHandle,
			[ETipsType.InValidCdKey] = InValidCdKeyHandle,
			[ETipsType.CdKeyInCd] = CdKeyInCdHandle
		};
	}

	private void NormalHandle()
	{
		SetTipsVisible(bVisible: false);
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

	private void InValidCdKeyHandle()
	{
		SetTipsTextAndTimer(CdKeyErrorText, 0);
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
	}

	private void CdKeyInCdHandle()
	{
		string text = CdKeyInputController.GetCdKeyUseCd().ToString();
		SetTipsAndTimer("CDKey_CDtime", 0, text);
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
	}

	private void SetTipsAndTimer(string textId, int timer, params string[] textParam)
	{
		SetTipsVisible(bVisible: true);
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, textId, textParam);
		Timer = timer;
	}

	private void SetTipsTextAndTimer(string text, int timer)
	{
		SetTipsVisible(bVisible: true);
		GetText(2).SetText(text, true);
		Timer = timer;
	}

	protected void SetBottomTipsTextAndColor(string text, FColor color)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text2 = GetText(8);
		LguiUtil.Instance.SetLocalTextNew(text2, text);
		((UUIItem)text2).SetColor(color);
	}

	protected void SetBottomTipsShowState(bool state)
	{
		((UUIItem)GetText(8)).SetUIActive(state);
	}

	protected override void OnBeforeShow()
	{
		InitSelfParam();
		RefreshTitle();
		RefreshTips(ETipsType.Normal);
		InitExtraParam();
	}

	protected void SetClearOrPaste()
	{
		if (FunctionButton != null)
		{
			if (InputText.GetText() == "")
			{
				FunctionButton.RefreshSprite("SP_Paste");
				FunctionButton.BindCallback(OnClickPasteBtn);
			}
			else
			{
				FunctionButton.RefreshSprite("SP_Clear");
				FunctionButton.BindCallback(OnClickClearBtn);
			}
		}
	}

	private void OnClickClearBtn()
	{
		InputText.SetText("", true);
	}

	private void OnClickPasteBtn()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		if (Platform.Instance.IsCloudGame())
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				string empty2 = string.Empty;
				ULGUIBPLibrary.ClipBoardPaste(ref empty2);
				if (!string.IsNullOrEmpty(empty2))
				{
					InputText.SetText(empty2, true);
				}
			}), 200f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			string empty = string.Empty;
			ULGUIBPLibrary.ClipBoardPaste(ref empty);
			if (!string.IsNullOrEmpty(empty))
			{
				InputText.SetText(empty, true);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Add(EEventName.OnSignChange, (Action)OnSignChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnNameChange, (Action)OnNameChange);
		EventSystem.Instance.Remove(EEventName.OnSignChange, (Action)OnSignChange);
	}

	private void OnNameChange()
	{
		string textById = TextConfig.Instance.GetTextById("SetNameSuccess");
		ScrollingTipsController.Instance.ShowTipsByText(textById);
	}

	private void OnSignChange()
	{
		string textById = TextConfig.Instance.GetTextById("SetSignSuccess");
		ScrollingTipsController.Instance.ShowTipsByText(textById);
	}

	protected override void OnTick(float delta)
	{
		if (Timer != -1f)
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
		FunctionButton = null;
		InputText = null;
		ConfirmButton = null;
	}

	private void InitSelfParam()
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !Info.Instance.IsHomeConsolePlatform();
		if (flag)
		{
			FunctionButton = new ButtonAndSpriteItem(GetItem(7));
		}
		GetItem(7).SetUIActive(flag && InputData.NeedFunctionButton);
		ConfirmButton = GetButton(4);
		InputText = GetInputText(5);
		InputText.bAllowMultiLine = IsAllowMultiLine();
		InputText.OnTextChange.Bind((Action<string>)OnTextChange);
		InputText.SetText(InputData.InputText, true);
		GetText(6).SetText(InputData.DefaultText, true);
		SetClearOrPaste();
		SetTipsVisible(bVisible: false);
		string bottomTipsText = InputData.BottomTipsText;
		if (!string.IsNullOrEmpty(bottomTipsText))
		{
			SetBottomTipsShowState(state: true);
			GetText(8).SetText(bottomTipsText, true);
		}
		else
		{
			SetBottomTipsShowState(state: false);
		}
		string bottomTipsColor = InputData.BottomTipsColor;
		if (!string.IsNullOrEmpty(bottomTipsColor))
		{
			((UUIItem)GetText(8)).SetColor(FColor.FromHex(bottomTipsColor));
		}
	}

	protected void SetTipsVisible(bool bVisible)
	{
		GetItem(1).SetUIActive(bVisible);
	}

	protected virtual void InitExtraParam()
	{
	}

	private void UnBindTextChange()
	{
		((FScriptDelegate)InputText.OnTextChange).Unbind();
	}

	protected void OnTextChange(string inputText)
	{
		SetClearOrPaste();
		if (StringUtils.GetStringRealCount(inputText) <= GetMaxLimit())
		{
			RefreshTips(ETipsType.Normal);
			RefreshDuplicateName(inputText);
		}
		else
		{
			RefreshTips(ETipsType.MsgTooLong);
			RefreshDuplicateName(inputText);
		}
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), InputData.TitleTextArgs.TextKey, InputData.TitleTextArgs.Params);
	}

	protected virtual void RefreshTips(ETipsType type)
	{
		if (type != TipsType)
		{
			TipsType = type;
			TipsTypeFunc[type]();
		}
	}

	protected virtual void RefreshDuplicateName(string inputText)
	{
	}

	protected abstract int GetMaxLimit();

	protected abstract bool IsAllowMultiLine();

	protected virtual int GetMinLimit()
	{
		return 0;
	}
}
