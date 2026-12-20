using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.HandBook;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookRoleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EHandBookRoleViewDefine
	{
		public const int TitleItem = 0;

		public const int RoleName = 1;

		public const int ScrollView = 2;

		public const int ScrollViewItem = 3;

		public const int FilterSortItem = 4;

		public const int DetailBtn = 5;

		public const int DateText = 6;

		public const int CollectCountText = 7;
	}

	protected LoopScrollView<HandBookRoleMediumItemGird, RoleDataBase>? RoleScrollView;

	private PopupCaptionItem? CaptionItem;

	private TsUiSceneRoleActor? UiSceneRoleActor;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private int? CurSelectRoleId;

	private UiRoleNatureAudioRequest? NatureAudioRequest;

	private bool CanRequestNatureAudio;

	private List<RoleDataBase> RoleDataList = new List<RoleDataBase>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnDetailClick)) };
	}

	protected override void OnBeforeCreateImplementImplement()
	{
		UiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
	}

	protected override void OnStart()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		CanRequestNatureAudio = true;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(2);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		RoleScrollView = new LoopScrollView<HandBookRoleMediumItemGird, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			StopNatureAudio("HandBookRoleClose");
			CloseMe();
		});
		CaptionItem.SetTitleLocalText("HandBookRoleTitle");
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(GetItem(4), UpdateList);
		List<RoleDataBase> list = new List<RoleDataBase>();
		IReadOnlyList<RoleInfo> roleList = RoleConfig.Instance.GetRoleList();
		if (roleList == null)
		{
			return;
		}
		List<RoleInfo> list2 = new List<RoleInfo>();
		foreach (RoleInfo item in roleList)
		{
			RoleInfo current = item;
			if (current.RoleType == 1 && !RoleModel.Instance.IsMainRole(current.Id) && HandBookModel.Instance.GetRoleCanShowInHandBook(current.Id))
			{
				list2.Add(current);
			}
		}
		foreach (RoleInfo item2 in list2)
		{
			RoleInfo current2 = item2;
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(current2.Id);
			if (roleDataById != null)
			{
				list.Add(roleDataById);
			}
			else
			{
				list.Add(new RoleRobotData(current2.TrialRole));
			}
		}
		list.Add(RoleModel.Instance.GetCurSelectMainRoleInstance());
		FilterSortEntrance.UpdateData(EFilterSortGroupId.RoleHandBook, list);
		InitRole();
		RefreshCollectText();
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Role);
		LguiUtil.Instance.SetLocalText(GetText(7), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			collectProgress[0],
			collectProgress[1]
		}));
	}

	protected override void OnHandleLoadScene()
	{
		InitRole();
	}

	protected override void OnBeforeShowImplementImplement()
	{
		CanRequestNatureAudio = true;
		UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: false);
	}

	protected override void OnBeforeHide()
	{
		StopNatureAudio("HandBookRoleHide");
	}

	private void StopNatureAudio(string reason)
	{
		CanRequestNatureAudio = false;
		NatureAudioRequest?.Cancel(reason);
		NatureAudioRequest = null;
	}

	protected void InitRole()
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor().Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	private void UpdateList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType OperationType)
	{
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		foreach (RoleDataBase item2 in list)
		{
			if (item2 != null)
			{
				RoleDataBase item = item2;
				list2.Add(item);
			}
		}
		RoleDataList = list2;
		RefreshRoleItem(list2);
	}

	private void RefreshRoleItem(List<RoleDataBase> roleList)
	{
		RoleScrollView.DeselectCurrentGridProxy();
		RoleScrollView.RefreshByData(roleList, keepContentPosition: false, () =>
		{
			int num = 0;
			foreach (RoleDataBase role in roleList)
			{
				if (role.GetDataId() == CurSelectRoleId)
				{
					RoleScrollView.ScrollToGridIndex(num);
					RoleScrollView.SelectGridProxy(num);
					return;
				}
				num++;
			}
			if (RoleDataList.Count > 0)
			{
				SelectGridByRoleData(RoleDataList[0], needScroll: true);
			}
		});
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

	private void ChangeRoleByRoleId(RoleDataBase roleInstance)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		int dataId = roleInstance.GetDataId();
		int valueOrDefault = CurSelectRoleId.GetValueOrDefault();
		if (CurSelectRoleId != dataId)
		{
			CurSelectRoleId = dataId;
			SetNameText(roleInstance.GetName());
			UUIText text = GetText(6);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("HandBookRoleGetDate", (string)null);
			if (dataId < 100000)
			{
				((UUIItem)text).SetUIActive(true);
				text.SetText(localTextNew + TimeUtil.Instance.DateFormat4String(roleInstance.GetRoleCreateTime()), true);
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
			RoleController instance = RoleController.Instance;
			int value = CurSelectRoleId.Value;
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			instance.OnSelectedRoleChange(value, roleConfig.SkinId);
			if (CanRequestNatureAudio)
			{
				NatureAudioRequest?.Cancel("NewRequest");
				NatureAudioRequest = RoleController.Instance.PlayRoleNature("HandBookRoleView", valueOrDefault > 0);
			}
			else
			{
				RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform, reLoop: false, valueOrDefault > 0);
			}
		}
	}

	private void SetNameText(string nameText)
	{
		GetText(1).SetText(nameText, true);
	}

	private HandBookRoleMediumItemGird OnGridProxyCreate()
	{
		HandBookRoleMediumItemGird handBookRoleMediumItemGird = new HandBookRoleMediumItemGird();
		handBookRoleMediumItemGird.BindOnExtendToggleStateChanged(ToggleFunction);
		handBookRoleMediumItemGird.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return handBookRoleMediumItemGird;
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

	private bool CanExecuteChangeFunction(object? data, bool isForceSelected, EToggleState state)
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
			return CurSelectRoleId != roleDataBase.GetDataId();
		}
		return true;
	}

	protected override void OnBeforeDestroy()
	{
		StopNatureAudio("HandBookRoleDestroy");
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(UiSceneRoleActor);
		RoleScrollView = null;
	}

	private void OnDetailClick()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		StopNatureAudio("HandBookRoleDetail");
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurSelectRoleId.Value);
		int? num;
		if (!roleConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			num = valueOrDefault.TrialRole;
		}
		int? num2 = num;
		List<int> roleIdList = new List<int> { num2.Value };
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, roleIdList, null, (bool _, int _) =>
		{
		});
	}
}
