using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class RoleHandBookSelectionView : UiViewBase
{
	public const string ROLE_HAND_BOOK_BLENDNAME = "10061";

	protected RoleHandBookSelectionComponent? RoleSelectionComponent;

	private int FloorEffect;

	protected RoleDataBase[]? RoleList;

	private TsUiSceneRoleActor? UiSceneRoleActor;

	public RoleHandBookSelectionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnHandleLoadScene()
	{
	}

	protected override void OnHandleReleaseScene()
	{
	}

	protected override void OnStart()
	{
		RoleSelectionComponent = new RoleHandBookSelectionComponent();
		LoadFloorEffect();
	}

	protected override void OnAfterShow()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute);
		if (RoleSelectionComponent != null)
		{
			int curSelectRoleId = RoleSelectionComponent.GetCurSelectRoleId();
			RoleSelectionComponent.UpdateComponent(RoleList);
			RoleSelectionComponent.UpdateRoleHandBookItem(curSelectRoleId);
		}
		RoleController.Instance.ShowUiSceneActorAndShadow(isShow: true);
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<int>(EEventName.RoleHandBookActive, OnRoleHandBookActive);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.RoleHandBookActive, (Delegate)new Action<int>(OnRoleHandBookActive));
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemList, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddCommonItemList));
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> _)
	{
		if (RoleSelectionComponent != null)
		{
			int curSelectRoleId = RoleSelectionComponent.GetCurSelectRoleId();
			if (curSelectRoleId != 0)
			{
				RoleSelectionComponent.UpdateItemByRoleId(curSelectRoleId);
			}
		}
	}

	private void OnRoleHandBookActive(int roleId)
	{
		if (RoleSelectionComponent != null)
		{
			RoleController.Instance.ShowUiSceneActorAndShadow(isShow: false);
			SetActive(visibility: false);
			RoleSelectionComponent.PlaySequence();
		}
	}

	protected void InitRoleList()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		List<RoleInfo> list = ConfigCommon.ToList<RoleInfo>(RoleConfig.Instance.GetRoleListByType(ERoleType.Common));
		list.Sort((RoleInfo aRoleConfig, RoleInfo bRoleConfig) => aRoleConfig.Id - bRoleConfig.Id);
		int count = list.Count;
		RoleList = new RoleDataBase[count];
		int num = 0;
		for (int num2 = 0; num2 < count; num2++)
		{
			RoleInfo val = list[num2];
			if (val.PartyId != 9)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(val.Id);
				RoleList[num] = roleDataById;
				num++;
			}
		}
	}

	protected void LoadFloorEffect()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AActor actorByTag = UiSceneManager.Instance.GetActorByTag("RoleFloorCase");
		if (actorByTag != null)
		{
			FloorEffect = EffectUtil.SpawnUiEffect("RoleSystemFloorEffect", "[RoleHandBookSelectionView.LoadFloorEffect]", actorByTag.D_GetTransform(), new EffectContext(null, (UObject?)(object)actorByTag)).Value;
		}
	}

	protected override void OnAfterHide()
	{
		if (EffectSystem.Instance.IsValid(FloorEffect))
		{
			EffectSystem.Instance.StopEffectById(FloorEffect, "[RoleHandBookSelectionView.OnHide]", immediately: false);
		}
	}

	protected void RoleSelectionSelectedEvent(int roleId)
	{
		if (RoleModel.Instance.GetCurSelectMainRoleId() != roleId)
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute);
			if (RoleSelectionComponent != null)
			{
				RoleSelectionComponent.UpdateRoleHandBookItem(roleId);
			}
		}
	}

	protected override void OnBeforeCreate()
	{
		UiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
	}

	protected override void OnBeforeDestroy()
	{
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(UiSceneRoleActor);
		if (EffectSystem.Instance.IsValid(FloorEffect))
		{
			EffectSystem.Instance.StopEffectById(FloorEffect, "[RoleHandBookSelectionView.OnDestroy]", immediately: true);
			FloorEffect = 0;
		}
		RoleList = null;
	}
}
