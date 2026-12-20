using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class RoleTeachingViewBase : UiViewBase
{
	private const int DETAILS_BUTTON = 13;

	private const int DETAILS_TEXT = 14;

	protected bool TeachingFinished { get; private set; }

	protected RoleTeachingViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected void RegisterDetailsButton()
	{
		ComponentRegisterInfos.Add((13, typeof(UUIButtonComponent)));
		ComponentRegisterInfos.Add((14, typeof(UUIText)));
		BtnBindInfo.Add((13, new Action(OpenRoleDetails)));
	}

	protected override void OnBeforeShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		RefreshDetailsText();
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(TeachingFinished);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)CloseForLoading);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnStartLoadingState, (Action)CloseForLoading);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	public virtual void FinishTeaching()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TeachingFinished = true;
		RefreshDetailsText();
		UUIItem val = ((ULGUIBehaviour)GetButton(13)).RootUIComp.Get();
		val.SetAlpha(1f);
		val.SetUIActive(true);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		RefreshDetailsText();
	}

	private void RefreshDetailsText()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(SceneTeamModel.Instance.GetCurrentTeamItem.GetConfigId);
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(baseRoleId).Value;
		string roleName = RoleConfig.Instance.GetRoleName(value.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "TeachAutoShow_SkillTips", new _003C_003Ez__ReadOnlySingleElementList<object>(roleName));
	}

	private void OpenRoleDetails()
	{
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(SceneTeamModel.Instance.GetCurrentTeamItem.GetConfigId);
		UiManager.Instance.OpenView(EUiViewName.RoleIntroductionView, new RoleIntroductionViewData
		{
			RoleId = baseRoleId,
			FromTeaching = true
		});
	}

	private void CloseForLoading()
	{
		CloseMe();
	}
}
