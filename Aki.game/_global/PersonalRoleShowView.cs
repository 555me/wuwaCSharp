using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PersonalRoleShowView : UiViewBase
{
	private GenericScrollView<PersonalRoleMediumItemGrid>? ScrollView;

	private List<int>? RoleIdList;

	private int CurSelectRoleId;

	private int CurInShowRoleId;

	private ERoleShowOpera CurRoleShowOpera;

	private PersonalRoleMediumItemGrid? CurrentSelectedItem;

	public PersonalRoleShowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickConfirmButton)) };
	}

	private void OnClickConfirmButton()
	{
		List<RoleShowEntry> roleShowList = PersonalModel.Instance.GetRoleShowList();
		int count = roleShowList.Count;
		List<int> list = new List<int>();
		if (CurRoleShowOpera == ERoleShowOpera.Add)
		{
			for (int i = 0; i < count; i++)
			{
				RoleShowEntry roleShowEntry = roleShowList[i];
				list.Add(roleShowEntry.Proto_RoleId);
			}
			list.Add(CurSelectRoleId);
		}
		else if (CurRoleShowOpera == ERoleShowOpera.Remove)
		{
			for (int j = 0; j < count; j++)
			{
				RoleShowEntry roleShowEntry2 = roleShowList[j];
				if (roleShowEntry2.Proto_RoleId != CurSelectRoleId)
				{
					list.Add(roleShowEntry2.Proto_RoleId);
				}
			}
		}
		else if (CurRoleShowOpera == ERoleShowOpera.Replace)
		{
			for (int k = 0; k < count; k++)
			{
				RoleShowEntry roleShowEntry3 = roleShowList[k];
				if (roleShowEntry3.Proto_RoleId == CurSelectRoleId)
				{
					list.Add(CurInShowRoleId);
				}
				else if (roleShowEntry3.Proto_RoleId == CurInShowRoleId)
				{
					list.Add(CurSelectRoleId);
				}
				else
				{
					list.Add(roleShowEntry3.Proto_RoleId);
				}
			}
		}
		PersonalController.Instance.SendRoleShowListUpdateRequest(list);
		CloseMe();
	}

	protected override void OnStart()
	{
		CurInShowRoleId = (OpenParam as int?).GetValueOrDefault();
		ScrollView = new GenericScrollView<PersonalRoleMediumItemGrid>(GetScrollViewWithScrollbar(0), InitRoleItem);
	}

	private ILayoutItem<PersonalRoleMediumItemGrid> InitRoleItem(object roleId, UUIItem uiItem, int index)
	{
		PersonalRoleMediumItemGrid personalRoleMediumItemGrid = new PersonalRoleMediumItemGrid();
		personalRoleMediumItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		personalRoleMediumItemGrid.Refresh((int)roleId, isSelected: false, index);
		personalRoleMediumItemGrid.BindOnExtendToggleStateChanged(RoleItemToggleClick);
		return new LayoutItem<PersonalRoleMediumItemGrid>
		{
			Key = index,
			Value = personalRoleMediumItemGrid
		};
	}

	private void RoleItemToggleClick(MediumItemGridExtendCallback callbackParameter)
	{
		CurrentSelectedItem?.SetSelected(bSelected: false);
		CurrentSelectedItem = callbackParameter.MediumItemGrid as PersonalRoleMediumItemGrid;
		CurrentSelectedItem?.SetSelected(bSelected: true);
		int roleId = (int)callbackParameter.Data;
		Refresh(roleId);
	}

	protected void Refresh(int roleId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		CurSelectRoleId = roleId;
		bool flag = CurInShowRoleId == CurSelectRoleId;
		List<RoleShowEntry> roleShowList = PersonalModel.Instance.GetRoleShowList();
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(true);
		bool flag2 = IsRoleInShow(CurSelectRoleId);
		if ((roleShowList.Count == 1) & flag2)
		{
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
		}
		else if (CurInShowRoleId == 0)
		{
			if (!flag2)
			{
				SetConfirmButtonState(ERoleShowOpera.Add);
			}
			else
			{
				SetConfirmButtonState(ERoleShowOpera.Remove);
			}
		}
		else if (flag)
		{
			SetConfirmButtonState(ERoleShowOpera.Remove);
		}
		else
		{
			SetConfirmButtonState(ERoleShowOpera.Replace);
		}
	}

	private void SetConfirmButtonState(ERoleShowOpera state)
	{
		CurRoleShowOpera = state;
		UUIText text = GetText(2);
		switch (state)
		{
		case ERoleShowOpera.Add:
			LguiUtil.Instance.SetLocalText(text, "JoinText");
			break;
		case ERoleShowOpera.Remove:
			LguiUtil.Instance.SetLocalText(text, "GoDownText");
			break;
		case ERoleShowOpera.Replace:
			LguiUtil.Instance.SetLocalText(text, "ChangeText");
			break;
		}
	}

	protected bool IsRoleInShow(int roleId)
	{
		List<RoleShowEntry> roleShowList = PersonalModel.Instance.GetRoleShowList();
		int count = roleShowList.Count;
		bool result = false;
		for (int i = 0; i < count; i++)
		{
			if (roleShowList[i].Proto_RoleId == CurSelectRoleId)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected override void OnAfterShow()
	{
		RoleIdList = RoleModel.Instance.GetRoleIdList();
		if (RoleIdList.Count > 0)
		{
			ScrollView.RefreshByData(RoleIdList);
			CurSelectRoleId = RoleIdList[0];
			CurrentSelectedItem = ScrollView.GetScrollItemList()[0];
			CurrentSelectedItem.SetSelected(bSelected: true);
			Refresh(CurSelectRoleId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (ScrollView != null)
		{
			ScrollView.ClearChildren();
			ScrollView = null;
		}
	}
}
