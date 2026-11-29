using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using UnrealEngine;

public class SubPackageDownLoadFreeSpaceTipsView : UiViewBase
{
	private class EComponentDefine
	{
		public const int NeedSpaceText = 0;

		public const int LeftSpaceText = 1;

		public const int CancelBtn = 2;

		public const int ConfirmBtn = 3;

		public const int TitleText = 4;

		public const int DesText = 5;

		public const int CloseBtnText = 6;
	}

	private int TargetSubPackageId;

	public SubPackageDownLoadFreeSpaceTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickCancelBtn)),
			(3, new Action(OnClickConfirmBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackClearData, (Action)OnRefreshSubPackClearData);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackClearData, (Action)OnRefreshSubPackClearData);
	}

	protected override void OnStart()
	{
		TargetSubPackageId = (int)OpenParam;
		SubPackageDownLoadModel.Instance.HaveTipsOutOfSpaceList.Add(TargetSubPackageId);
		long subPackageSpace = SubPackageDownLoadModel.Instance.GetSubPackageSpace(TargetSubPackageId);
		long subPackageHaveDownLoadSpace = SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(TargetSubPackageId);
		long requiredSpace = subPackageSpace - subPackageHaveDownLoadSpace;
		SubPackageController.Instance.ReportSubPackageOutOfSpaceLogEvent(TargetSubPackageId, requiredSpace, VideoResUpdate.Instance.GetFreeSpace());
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		RefreshButton();
	}

	private void OnClickCancelBtn()
	{
		if (SubPackageDownLoadModel.Instance.GetAllCanClearSpace() > 0 && ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			if (RecallQuestModel.Instance.IsInRecallInstance())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Download_BanCleanSystem");
				CloseMe();
			}
			else if (GameModeModel.Instance.IsMulti)
			{
				SubPackageDownLoadModel.Instance.OpenMultiBanCleanConfirm();
				CloseMe();
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.SubPackageDownLoadMobileClearPopView, TargetSubPackageId);
			}
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickConfirmBtn()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		long subPackageSpace = SubPackageDownLoadModel.Instance.GetSubPackageSpace(TargetSubPackageId);
		long subPackageHaveDownLoadSpace = SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(TargetSubPackageId);
		long num = subPackageSpace - subPackageHaveDownLoadSpace;
		if (freeSpace > num)
		{
			SubPackageController.Instance.PrioritySubPackageDownLoading(new List<int> { TargetSubPackageId });
			CloseMe();
		}
		else
		{
			RefreshView();
			RefreshButton();
		}
	}

	private void RefreshView()
	{
		long subPackageSpace = SubPackageDownLoadModel.Instance.GetSubPackageSpace(TargetSubPackageId);
		long subPackageHaveDownLoadSpace = SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(TargetSubPackageId);
		long byteValue = subPackageSpace - subPackageHaveDownLoadSpace;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "DownLoadText_NeedSpace", new _003C_003Ez__ReadOnlySingleElementList<object>(SubPackageDownLoadModel.Instance.ByteConverter(byteValue)));
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "DownLoadText_LeftSpace", new _003C_003Ez__ReadOnlySingleElementList<object>("<color=#c25757>" + SubPackageDownLoadModel.Instance.ByteConverter(freeSpace) + "</color>"));
	}

	private void RefreshButton()
	{
		long allCanClearSpace = SubPackageDownLoadModel.Instance.GetAllCanClearSpace();
		if (allCanClearSpace > 0 && ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "SubPackageCanClearButton", new _003C_003Ez__ReadOnlySingleElementList<object>(SubPackageDownLoadModel.Instance.ByteConverter(allCanClearSpace)));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "SubPackageHaveNoSpaceClear");
		}
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(allCanClearSpace > 0);
	}

	private void OnRefreshSubPackClearData()
	{
		RefreshView();
		RefreshButton();
	}
}
