using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PersonalQuickRoleSelectView : QuickRoleSelectView
{
	public PersonalQuickRoleSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		Data = OpenParam as QuickRoleSelectViewData;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		RoleScrollView = new LoopScrollView<TeamRoleGrid, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnPersonalGridProxyCreate);
		LoadingSequencePlayer = new UiSequencePlayer(GetItem(13));
	}

	protected override void OnBeforeShow()
	{
		RefreshRoleList();
	}

	private PersonalQuickRoleSelectGrid OnPersonalGridProxyCreate()
	{
		PersonalQuickRoleSelectGrid personalQuickRoleSelectGrid = new PersonalQuickRoleSelectGrid();
		personalQuickRoleSelectGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		personalQuickRoleSelectGrid.BindOnCanExecuteChange(CanExecuteChange);
		return personalQuickRoleSelectGrid;
	}

	protected override bool CanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			return true;
		}
		RoleDataBase roleDataBase = data as RoleDataBase;
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PersonalDataItem, roleDataBase.GetDataId()))
		{
			NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.PersonalDataItem, roleDataBase.GetDataId());
			int gridIndex = RoleList.IndexOf(roleDataBase);
			RoleScrollView.RefreshGridProxy(gridIndex);
		}
		bool flag = RoleSelectModel.Instance.RoleIndexMap.Count >= 3;
		if (flag)
		{
			if (Data?.OnRoleSelectFull != null)
			{
				Data?.OnRoleSelectFull();
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			}
		}
		return !flag;
	}
}
