using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Cipher;

public class CipherView : UiTickViewBase
{
	private class ECipherView
	{
		public const int Close = 0;

		public const int Confirm = 1;

		public const int PasswordPanel = 2;

		public const int Effect1 = 3;

		public const int Effect2 = 4;

		public const int Effect3 = 5;

		public const int Effect4 = 6;
	}

	private const int WRONG_COLOR = -1;

	private const int RIGHT_COLOR = 1;

	private const int NORMAL_COLOR = 0;

	private const string WPO = "WPO";

	private const string COLOR = "TargetTime";

	private const string FLAG = "Flag";

	private const int LEN = 4;

	private GenericLayoutNew<CipherKey>? PasswordPanel;

	private List<CipherKey>? CipherKeyList;

	private List<int>? CipherKeyIndexList;

	public TimerHandle? CorrectTimerId;

	private TimerHandle? WrongTimerId;

	private bool CanConfirm;

	protected Action<int, int>? OnKeySelectedHandle;

	public CipherView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		if (CipherKeyIndexList == null)
		{
			CipherKeyIndexList = new List<int>();
		}
		CipherKeyIndexList.Clear();
		for (int i = 0; i < 4; i++)
		{
			CipherKeyIndexList.Add(i);
		}
		if (CipherKeyList == null)
		{
			CipherKeyList = new List<CipherKey>();
		}
		CipherKeyList.Clear();
		CanConfirm = true;
	}

	protected override void OnStart()
	{
		OnKeySelectedHandle = KeySelectedHandle;
		PasswordPanel = new GenericLayoutNew<CipherKey>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateCipherKeyItem);
	}

	protected override void OnAfterShow()
	{
		PasswordPanel.RebuildLayoutByDataNew(CipherKeyIndexList);
		for (int i = 0; i < 4; i++)
		{
			KeySelectedHandle(i, 0);
		}
	}

	protected override void OnAfterHide()
	{
		PasswordPanel.ClearChildren();
		if (!CanConfirm)
		{
			UiLayer.Instance.SetShowMaskLayer("CipherConfirmClick", show: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerSystem.Instance.Has(CorrectTimerId))
		{
			TimerSystem.Instance.Remove(CorrectTimerId);
		}
		if (TimerSystem.Instance.Has(WrongTimerId))
		{
			TimerSystem.Instance.Remove(WrongTimerId);
		}
	}

	protected override void OnAddEventListener()
	{
		GetButton(0).OnClickCallBack.Bind((Action)OnCloseClick);
		GetButton(1).OnClickCallBack.Bind((Action)OnConfirmClick);
	}

	protected override void OnRemoveEventListener()
	{
		((FScriptDelegate)GetButton(0).OnClickCallBack).Unbind();
		((FScriptDelegate)GetButton(1).OnClickCallBack).Unbind();
	}

	private ILayoutItem<CipherKey> CreateCipherKeyItem(object data, UUIItem uiItem, int index)
	{
		CipherKey cipherKey = new CipherKey(uiItem, index);
		cipherKey.InitKey(OnKeySelectedHandle);
		CipherKeyList.Add(cipherKey);
		return new LayoutItem<CipherKey>
		{
			Key = index,
			Value = cipherKey
		};
	}

	public void OnCloseClick()
	{
		if (!CanConfirm)
		{
			UiLayer.Instance.SetShowMaskLayer("CipherConfirmClick", show: false);
		}
		UiManager.Instance.CloseView(EUiViewName.CipherView);
	}

	public void OnConfirmClick()
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		if (!CanConfirm)
		{
			return;
		}
		int num = 1500;
		int num2 = 1500;
		bool flag = CipherModel.Instance.IsPasswordCorrect();
		int index = 0;
		UiLayer.Instance.SetShowMaskLayer("CipherConfirmClick", show: true);
		foreach (CipherKey cipherKey in CipherKeyList)
		{
			bool checkResultByIndex = CipherModel.Instance.GetCheckResultByIndex(index);
			cipherKey.HandleConfirm(checkResultByIndex);
			HandleEffect(index, checkResultByIndex, inIsRest: false);
			index++;
		}
		((ULGUIBehaviour)GetButton(1)).SetEnable(false);
		CanConfirm = false;
		if (flag)
		{
			CorrectTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TriggerInteraction();
				UiManager.Instance.CloseView(EUiViewName.CipherView);
				UiLayer.Instance.SetShowMaskLayer("CipherConfirmClick", show: false);
			}), (float)num, (Stat)null, (string)null, true, 1f);
			AudioSystem.Instance.PostEvent("ui_cipher_confirm_success");
			return;
		}
		WrongTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			((ULGUIBehaviour)GetButton(1)).SetEnable(true);
			index = 0;
			foreach (CipherKey cipherKey2 in CipherKeyList)
			{
				bool checkResultByIndex2 = CipherModel.Instance.GetCheckResultByIndex(index);
				if (!checkResultByIndex2)
				{
					cipherKey2.HandleRest();
				}
				HandleEffect(index, checkResultByIndex2, inIsRest: true);
				index++;
			}
			CanConfirm = true;
			UiLayer.Instance.SetShowMaskLayer("CipherConfirmClick", show: false);
		}), (float)num2, (Stat)null, (string)null, true, 1f);
		AudioSystem.Instance.PostEvent("ui_cipher_confirm_failure");
	}

	public void TriggerInteraction()
	{
		CipherController.Instance.RequestCipherComplete();
	}

	private void HandleEffect(int inIndex, bool inResult, bool inIsRest)
	{
		int num = -1;
		int num2 = 0;
		if (inResult)
		{
			num = 1;
			num2 = 1;
		}
		if (!(inResult & inIsRest))
		{
			if (inIsRest)
			{
				num = 0;
			}
			switch (inIndex)
			{
			case 0:
				GetUiNiagara(3).SetNiagaraVarFloat("TargetTime", (float)num);
				GetUiNiagara(3).SetNiagaraVarFloat("Flag", (float)num2);
				break;
			case 1:
				GetUiNiagara(4).SetNiagaraVarFloat("TargetTime", (float)num);
				GetUiNiagara(4).SetNiagaraVarFloat("Flag", (float)num2);
				break;
			case 2:
				GetUiNiagara(5).SetNiagaraVarFloat("TargetTime", (float)num);
				GetUiNiagara(5).SetNiagaraVarFloat("Flag", (float)num2);
				break;
			case 3:
				GetUiNiagara(6).SetNiagaraVarFloat("TargetTime", (float)num);
				GetUiNiagara(6).SetNiagaraVarFloat("Flag", (float)num2);
				break;
			}
		}
	}

	private void KeySelectedHandle(int index, int value)
	{
		float num = MathUtils.Instance.RangeClamp((float)value, 0f, 9f, 0.1f, 1.5f);
		switch (index)
		{
		case 0:
			GetUiNiagara(3).SetNiagaraVarFloat("WPO", num);
			break;
		case 1:
			GetUiNiagara(4).SetNiagaraVarFloat("WPO", num);
			break;
		case 2:
			GetUiNiagara(5).SetNiagaraVarFloat("WPO", num);
			break;
		case 3:
			GetUiNiagara(6).SetNiagaraVarFloat("WPO", num);
			break;
		}
		AudioSystem.Instance.PostEvent("ui_cipher_picker_select");
	}
}
