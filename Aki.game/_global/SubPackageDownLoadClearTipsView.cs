using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SubPackageDownLoadClearTipsView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int DesText = 1;

		public const int SubDesText = 2;

		public const int BtnItem = 3;

		public const int CancelBtn = 4;

		public const int ConfirmBtn = 5;

		public const int Toggle = 6;

		public const int ToggleText = 7;

		public const int TipsText = 8;
	}

	public SubPackageDownLoadClearTipsView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickCancelBtn)),
			(5, new Action(OnClickConfirmBtn)),
			(6, new Action<EToggleState>(OnClickToggle))
		};
	}

	protected override void OnStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, defaultValue: false);
		GetExtendToggle(6).SetToggleState((EToggleState)(player ? 1 : 0), false, false, false);
		long subPackageCanClearSpace = SubPackageDownLoadModel.Instance.GetSubPackageCanClearSpace();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageDownLoad_Clear_Des", new _003C_003Ez__ReadOnlySingleElementList<object>(SubPackageDownLoadModel.Instance.ByteConverter(subPackageCanClearSpace).ToString()));
		if (subPackageCanClearSpace > 0)
		{
			GetItem(3).SetUIActive(true);
			((UUIItem)GetText(8)).SetUIActive(false);
		}
		else
		{
			GetItem(3).SetUIActive(false);
			((UUIItem)GetText(8)).SetUIActive(true);
		}
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
	}

	private void OnClickConfirmBtn()
	{
		SubPackageController.Instance.DeleteUnneededResource(isAutoClear: false);
		CloseMe();
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AutoClearUnusedResourcesConfirm);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				ConfirmBoxController.Instance.CloseConfirmBoxView();
				GetExtendToggle(6).SetToggleState((EToggleState)0, false, false, false);
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, value: true);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, value: false);
		}
	}
}
