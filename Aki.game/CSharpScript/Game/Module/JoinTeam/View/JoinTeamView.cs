using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.JoinTeam.View;

public class JoinTeamView : UiViewBase
{
	private class EChildType
	{
		public const int RoleName = 0;

		public const int RoleTexture = 1;

		public const int RoleEffect = 2;

		public const int RoleDescriptionText = 3;

		public const int DetailButton = 4;

		public const int MiniElementItem = 5;

		public const int CloseButton = 6;

		public const int TrialPanel = 7;
	}

	private MiniElementItem? MiniElement;

	private bool IsTrial;

	public JoinTeamView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUINiagara)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickedDetailButton)),
			(6, new Action(OnClickedCloseButton))
		};
	}

	private void OnClickedDetailButton()
	{
		RoleModel instance = RoleModel.Instance;
		int value = JoinTeamModel.Instance.GetRoleDescriptionId().Value;
		int value2 = JoinTeamConfig.Instance.GetRoleConfigId(value).Value;
		RoleDataBase roleDataById = instance.GetRoleDataById(value2);
		JoinTeamController.Instance.CloseJoinTeamView();
		if (roleDataById != null)
		{
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, roleDataById.GetRoleId());
		}
	}

	private void OnClickedCloseButton()
	{
		JoinTeamController.Instance.CloseJoinTeamView();
	}

	protected override void OnStart()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		object openParam = OpenParam;
		bool flag = default;
		int num;
		if (openParam is bool)
		{
			flag = (bool)openParam;
			num = 1;
		}
		else
		{
			num = 0;
		}
		IsTrial = (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!IsTrial);
			}
		}
		RefreshJoinTeamView();
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		if (MiniElement != null)
		{
			MiniElement.Destroy();
			MiniElement = null;
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshJoinTeamRole, (Action)OnRefreshJoinTeamRole);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshJoinTeamRole, (Action)OnRefreshJoinTeamRole);
	}

	private void OnRefreshJoinTeamRole()
	{
		RefreshJoinTeamView();
	}

	private void RefreshJoinTeamView()
	{
		int? roleDescriptionId = JoinTeamModel.Instance.GetRoleDescriptionId();
		if (roleDescriptionId.HasValue)
		{
			JoinTeamConfig instance = JoinTeamConfig.Instance;
			string roleNameId = instance.GetRoleNameId(roleDescriptionId.Value);
			string roleTexturePath = instance.GetRoleTexturePath(roleDescriptionId.Value);
			int value = instance.GetRoleElementId(roleDescriptionId.Value).Value;
			string roleDescriptionId2 = instance.GetRoleDescriptionId(roleDescriptionId.Value);
			InitializeMiniElement(value);
			SetRoleTexture(roleTexturePath);
			SetRoleName(roleNameId);
			SetRoleDescription(roleDescriptionId2);
			GetUiNiagara(2).ActivateSystem(true);
			SetTrial();
		}
	}

	private void InitializeMiniElement(int elementId)
	{
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		MiniElement = new MiniElementItem(elementId, null, owner);
	}

	private void SetRoleName(string roleNameId)
	{
		GetText(0).ShowTextNew(roleNameId);
	}

	private void SetRoleTexture(string roleTexturePath)
	{
		SetTextureByPath(roleTexturePath, GetTexture(1), null, (bool success) =>
		{
			if (success)
			{
				UUITexture? texture = GetTexture(1);
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(true);
				}
			}
		});
	}

	private void SetRoleDescription(string descriptionId)
	{
		GetText(3).ShowTextNew(descriptionId);
	}

	private void SetTrial()
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(IsTrial);
		}
	}
}
