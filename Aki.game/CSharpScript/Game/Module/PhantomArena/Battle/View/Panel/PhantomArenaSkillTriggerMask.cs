using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaSkillTriggerMask : UiPanelBase, IAreaCanvas
{
	private class EComponentDefine
	{
		public const int ConfirmBtn = 0;

		public const int SkillItem = 1;

		public const int SkillName = 2;

		public const int SkillDesc = 3;

		public const int TipsItem = 4;

		public const int Tips = 5;

		public const int CancelBtn = 6;
	}

	private ISkillInteractMainUiInteract? UiInteract;

	private PhantomArenaBattleProxy ViewProxy;

	private bool IsInSkillInteractInternal;

	public bool IsInSkillInteract
	{
		get
		{
			return IsInSkillInteractInternal;
		}
		set
		{
			IsInSkillInteractInternal = value;
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnConfirmClick)),
			(6, new Action(OnCancelClick))
		};
	}

	private void OnConfirmClick()
	{
		UiInteract?.ReceiveClickData(ESkillInteractMainUiInteractType.ConfirmBtn);
	}

	private void OnCancelClick()
	{
		UiInteract?.ReceiveClickData(ESkillInteractMainUiInteractType.CancelBtn);
	}

	protected override void OnStart()
	{
		ViewProxy.CanvasManager.AddAreaCanvas(this);
	}

	public void ShowTriggerMask(int? skillId)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(skillId.HasValue);
		}
		SetActive(visibility: true);
		IsInSkillInteract = true;
	}

	public void RefreshTips(int selectNum, int allNum)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "PhantomBattle_1068", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { allNum, selectNum, allNum }));
	}

	public void RefreshSkill(string skillName, string skillDesc, string[] paramsList)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), skillName);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), skillDesc, paramsList);
	}

	public void RefreshCancelBtnActive(bool isPassive)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isPassive);
		}
	}

	public void HideTriggerMask()
	{
		SetActive(visibility: false);
		IsInSkillInteract = false;
	}

	public void RegisterViewProxy(PhantomArenaBattleProxy proxy)
	{
		ViewProxy = proxy;
	}

	public bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo)
	{
		return true;
	}

	public void HandleSortOrder()
	{
	}

	public void CancelSortOrder()
	{
	}

	public void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract)
	{
		UiInteract = uiInteract;
	}
}
