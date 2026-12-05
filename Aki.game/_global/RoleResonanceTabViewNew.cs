using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleResonanceTabViewNew : UiTabViewBase
{
	private enum ERoleResonanceTabViewDefine
	{
		UnlockText,
		UnLockRootItem
	}

	private RoleViewAgent? RoleViewAgent;

	private RoleDataBase? RoleInstance;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected void UnBindRedDot()
	{
		if (!RoleInstance.IsTrialRole())
		{
			RedDotController.Instance.UnBindRedDot(ERedDotName.RoleResonanceTabHole);
		}
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, ChangeRoleEvent);
	}

	protected override void OnStart()
	{
		RoleViewAgent = OpenParam as RoleViewAgent;
		if (RoleViewAgent == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleResonanceTabViewNew")));
			return;
		}
		RoleInstance = RoleViewAgent.GetCurSelectRoleData();
		PlayMontageStart();
	}

	protected void PlayMontageStart()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Resonance);
	}

	protected override void OnBeforeShow()
	{
		UpdateView();
	}

	private void UpdateView()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleInstance.GetRoleConfig();
		UUIText text = GetText(0);
		List<ResonantChain> roleResonanceList = RoleResonanceConfig.Instance.GetRoleResonanceList(roleConfig.ResonantChainGroupId);
		text.SetText($"{RoleInstance.GetResonanceData().GetResonantChainGroupIndex()}/{roleResonanceList.Count}", true);
		GetItem(1).SetUIActive(!RoleInstance.IsTrialRole());
		if (UiManager.Instance.IsViewShow(EUiViewName.RoleHandBookRootView))
		{
			UActorComponent componentByClass = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(false);
		}
	}

	private void ChangeRoleEvent(int roleId)
	{
		RoleInstance = RoleModel.Instance.GetRoleDataById(roleId);
		PlayMontageStart();
		UpdateView();
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(ChangeRoleEvent));
	}
}
