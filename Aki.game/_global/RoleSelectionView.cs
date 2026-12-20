using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSelectionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ERoleListComponent
	{
		CaptionItem,
		ButtonBack,
		TextName,
		ScrollView,
		RoleItem,
		FilterSortItem
	}

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private LoopScrollView<RoleSelectionMediumItemGrid, RoleDataBase>? RoleScrollView;

	private RoleViewAgent? RoleViewAgent;

	private List<RoleDataBase> RoleDataList = new List<RoleDataBase>();

	private int? EnterRoleId;

	private int? CurSelectRoleId;

	private UiRoleNatureAudioRequest? NatureAudioRequest;

	private bool CanRequestNatureAudio;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUILoopScrollViewComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(BackFunction)) };
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		RoleScrollView = new LoopScrollView<RoleSelectionMediumItemGrid, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(GetItem(5), UpdateList);
		RoleViewAgent = OpenParam as RoleViewAgent;
		IReadOnlyList<int> roleIdList = RoleViewAgent.GetRoleIdList();
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (int item in roleIdList)
		{
			list.Add(RoleModel.Instance.GetRoleDataById(item));
		}
		FilterSortEntrance.UpdateData(EFilterSortGroupId.Role, list);
	}

	protected override void OnBeforeDestroy()
	{
		StopNatureAudio("RoleSelectionDestroy");
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RoleDataItem);
		EventSystem.Instance.Emit(EEventName.RoleSelectionListUpdate);
		FilterSortEntrance.Destroy();
		FilterSortEntrance = null;
		RoleScrollView.ClearGridProxies();
		RoleScrollView = null;
		RoleDataList = new List<RoleDataBase>();
	}

	protected override void OnBeforeShow()
	{
		CanRequestNatureAudio = true;
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		EnterRoleId = RoleViewAgent.GetCurSelectRoleId();
		SelectGridByRoleData(curSelectRoleData, needScroll: true);
	}

	protected override void OnBeforeHide()
	{
		StopNatureAudio("RoleSelectionHide");
	}

	private void StopNatureAudio(string reason)
	{
		CanRequestNatureAudio = false;
		NatureAudioRequest?.Cancel(reason);
		NatureAudioRequest = null;
	}

	private void BackFunction()
	{
		StopNatureAudio("RoleSelectionBack");
		if (EnterRoleId != CurSelectRoleId)
		{
			EventSystem.Instance.Emit(EEventName.RoleSystemChangeRole, CurSelectRoleId.Value);
		}
		CloseMe();
	}

	private RoleSelectionMediumItemGrid OnGridProxyCreate()
	{
		RoleSelectionMediumItemGrid roleSelectionMediumItemGrid = new RoleSelectionMediumItemGrid();
		IRoleSystemUiParams roleSystemUiParams = RoleViewAgent.GetRoleSystemUiParams();
		roleSelectionMediumItemGrid.SetNeedShowTrial(roleSystemUiParams.RoleListNeedTrial);
		roleSelectionMediumItemGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		roleSelectionMediumItemGrid.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return roleSelectionMediumItemGrid;
	}

	private void UpdateList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType operationType)
	{
		RoleDataList = list;
		RefreshRoleItem(RoleDataList, isOutSideChange, operationType);
	}

	private void RefreshRoleItem(List<RoleDataBase> roleList, bool isOutSideChange, EFilterSortType operationType)
	{
		RoleScrollView.DeselectCurrentGridProxy();
		RoleScrollView.ReloadData(roleList);
		if (!CurSelectRoleId.HasValue || roleList.Count <= 0)
		{
			return;
		}
		int num = 0;
		if (operationType == EFilterSortType.Filter)
		{
			num = roleList.FindIndex((RoleDataBase roleDataBase) => roleDataBase.GetDataId() == CurSelectRoleId);
			num = ((num > 0) ? num : 0);
		}
		RoleScrollView.ScrollToGridIndex(num);
		RoleScrollView.SelectGridProxy(num);
		SelectGridByRoleData(roleList[num], needScroll: true);
	}

	private void SetNameText(string nameText)
	{
		GetText(2).SetText(nameText, true);
	}

	private void ChangeRoleByRoleId(RoleDataBase roleInstance)
	{
		int dataId = roleInstance.GetDataId();
		int valueOrDefault = CurSelectRoleId.GetValueOrDefault();
		if (CurSelectRoleId != dataId)
		{
			CurSelectRoleId = dataId;
			SetNameText(roleInstance.GetName());
			RoleViewAgent.SetCurSelectRoleId(CurSelectRoleId.Value);
			RoleController.Instance.OnSelectedRoleChange(CurSelectRoleId.Value, roleInstance.GetRoleSkinId());
			if (CanRequestNatureAudio)
			{
				NatureAudioRequest?.Cancel("NewRequest");
				NatureAudioRequest = RoleController.Instance.PlayRoleNature("RoleSelectionView", valueOrDefault > 0);
			}
			else
			{
				RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform, reLoop: false, valueOrDefault > 0);
			}
		}
	}

	private void ToggleFunction(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		EToggleState state = callbackParameter.State;
		RoleDataBase roleInstance = callbackParameter.Data as RoleDataBase;
		if ((int)state == 1)
		{
			RoleScrollView.DeselectCurrentGridProxy();
			SelectGridByRoleData(roleInstance);
		}
	}

	private void SelectGridByRoleData(RoleDataBase roleInstance, bool needScroll = false)
	{
		int num = RoleDataList.IndexOf(roleInstance);
		if (num >= 0)
		{
			if (needScroll)
			{
				RoleScrollView.ScrollToGridIndex(num);
			}
			RoleScrollView.SelectGridProxy(num);
			ChangeRoleByRoleId(roleInstance);
		}
	}

	private bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (UiCameraModel.Instance.IsPlayingAnimation() && CurSelectRoleId.HasValue && (int)state == 0)
		{
			return false;
		}
		RoleDataBase roleDataBase = data as RoleDataBase;
		if ((int)state == 1)
		{
			return CurSelectRoleId != roleDataBase.GetRoleId();
		}
		return true;
	}
}
