using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginDebugPlayerNameView : UiViewBase
{
	private Action OnSuccessCallBack;

	public LoginDebugPlayerNameView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCancelBtn));
		num++;
		span2[num] = (3, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		OnSuccessCallBack = (Action)OpenParam;
	}

	private void OnTextChangeCallBack(string inString)
	{
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(inString.Length > 0);
		}
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		GetInputText(0).OnTextChange.Bind((Action<string>)OnTextChangeCallBack);
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
	}

	private void OnClickConfirmBtn()
	{
		string text = GetInputText(0).GetText();
		if (StringUtils.GetStringRealCount(text) > 12)
		{
			ShowNameTooLongView();
			return;
		}
		LoginModel.Instance.SetPlayerName(text);
		CloseMe();
		OnSuccessCallBack?.Invoke();
	}

	private void ShowNameTooLongView()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ChangeName);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnBeforeDestroy()
	{
		OnSuccessCallBack = null;
	}
}
