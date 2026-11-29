using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleHandBookRootView(UiViewInfo viewInfo) : RoleRootView(viewInfo)
{
	private EUiViewName FromViewName;

	private bool IsNeedLoadSceneFlag = true;

	protected override bool OnCheckIfNeedScene()
	{
		return IsNeedLoadSceneFlag;
	}

	protected override void OnHandleLoadScene()
	{
		string uiCameraHandleName = DynamicTabCamera.GetUiCameraHandleName(EUiTabViewName.RoleHandBookPreviewView);
		RoleRootUiCameraHandleData = UiCameraModel.Instance.PushCameraHandleByHandleName(uiCameraHandleName, blend: false, playSequence: false);
	}

	protected override void OnHandleReleaseScene()
	{
		UiCameraModel.Instance.PopCameraHandle(RoleRootUiCameraHandleData);
	}

	protected override void OnBeforeCreate()
	{
		FromViewName = ((OpenParam is EUiViewName eUiViewName) ? eUiViewName : default(EUiViewName));
		IsNeedLoadSceneFlag = FromViewName.ToString() != EUiViewName.RoleHandBookSelectionView.ToString();
	}

	protected void InitRoleIdList()
	{
		ConfigCommon.ToList<RoleInfo>(RoleConfig.Instance.GetRoleListByType(ERoleType.Common)).Sort((RoleInfo aRoleConfig, RoleInfo bRoleConfig) => aRoleConfig.Id - bRoleConfig.Id);
	}

	protected void UpdateSelectRoleInstance()
	{
	}

	protected override void OnAfterShow()
	{
		TabViewComponent.SetCurrentTabViewState(bShow: true);
	}

	protected void RebuildTabItem()
	{
		TabDataList = ConfigCommon.ToList<UiDynamicTab>((IReadOnlyList<UiDynamicTab>)DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RoleHandBookRootView));
		int count = TabDataList.Count;
		TabComponent.RefreshTabItemByLength(count);
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		InitTabComponent();
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
		GetItem(3).SetUIActive(false);
		if (IsNeedLoadSceneFlag)
		{
			UpdateSelectRoleInstance();
		}
		TabComponent.SelectToggleByIndex(0, bIgnored: true);
		LoadFloorEffect();
	}

	protected override void LoadFloorEffect()
	{
		if (IsNeedLoadSceneFlag)
		{
			base.LoadFloorEffect();
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearData();
	}

	protected override void OnAfterHide()
	{
		TabViewComponent.SetCurrentTabViewState(bShow: false);
	}
}
