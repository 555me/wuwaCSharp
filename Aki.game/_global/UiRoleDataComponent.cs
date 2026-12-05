using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

public class UiRoleDataComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private int RoleDataIdInternal;

	private int RoleConfigIdInternal;

	private int RoleSkinIdInternal;

	public int RoleDataId => RoleDataIdInternal;

	public int RoleConfigId => RoleConfigIdInternal;

	public int RoleSkinId => RoleSkinIdInternal;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	public void SetRoleConfigId(int roleConfigId, int skinId = -1)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		RoleConfigIdInternal = roleConfigId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId);
		int roleSkinIdInternal;
		RoleInfo value;
		if (skinId != -1)
		{
			roleSkinIdInternal = skinId;
		}
		else
		{
			value = roleConfig.Value;
			roleSkinIdInternal = value.SkinId;
		}
		RoleSkinIdInternal = roleSkinIdInternal;
		if (RoleSkinIdInternal <= 0)
		{
			UiModelDataComponent? modelDataComponent = ModelDataComponent;
			value = roleConfig.Value;
			modelDataComponent.ModelConfigId = value.UiMeshId;
		}
		else
		{
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(RoleSkinIdInternal);
			ModelDataComponent.ModelConfigId = roleSkinData.GetUiMeshId();
		}
		EventSystem.Instance.EmitWithTarget(Owner, EEventName.OnUiModelRoleConfigIdChange);
	}

	public void SetRoleDataId(int roleDataId, int skinId = -1)
	{
		RoleDataIdInternal = roleDataId;
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(roleDataId);
		if (roleDataBase != null)
		{
			SetRoleConfigId(roleDataBase.GetRoleId(), skinId);
			EventSystem.Instance.EmitWithTarget(Owner, EEventName.OnUiModelRoleDataIdChange);
		}
	}
}
