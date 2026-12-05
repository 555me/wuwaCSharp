using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class UiRoleLoadComponent : UiModelLoadComponent
{
	private UiRoleDataComponent? UiRoleDataComponent;

	private UiRoleMorphComponent? UiRoleMorphComponent;

	protected override void OnInit()
	{
		base.OnInit();
		UiRoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		UiRoleMorphComponent = Owner.GetComponent<UiRoleMorphComponent>();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
	}

	public void LoadModelByRoleDataId(int roleDataId, int roleSkinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null)
	{
		if (roleDataId == UiRoleDataComponent.RoleDataId && roleSkinId == UiRoleDataComponent?.RoleSkinId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RoleDataId", roleDataId);
			buffer[1] = ("RoleSkinId", roleSkinId);
			instance.Error((ELogModule)29, (ELogAuthor)44, "重复加载角色", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			UiRoleDataComponent.SetRoleDataId(roleDataId, roleSkinId);
			LoadFinishCallBack = loadFinishCallBack;
			LoadModel(waitMeshStreaming);
		}
	}

	public void LoadModelByRoleConfigId(int roleConfigId, int skinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null)
	{
		if (roleConfigId == UiRoleDataComponent.RoleConfigId)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "重复加载角色", new ReadOnlySpan<(string, object)>(("RoleConfigId", (object)roleConfigId)));
			return;
		}
		UiRoleDataComponent.SetRoleConfigId(roleConfigId, skinId);
		LoadFinishCallBack = loadFinishCallBack;
		LoadModel(waitMeshStreaming);
	}

	protected override string GetAnimClassPath()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (UiRoleDataComponent.RoleSkinId <= 0)
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(UiRoleDataComponent.RoleConfigId).Value;
			return value.UiScenePerformanceABP;
		}
		RoleSkin roleSkinConfig = RoleSkinModel.Instance.GetRoleSkinData(UiRoleDataComponent.RoleSkinId).GetRoleSkinConfig();
		return roleSkinConfig.UiScenePerformanceABP;
	}

	protected override List<string>? GetAllMorphPathList()
	{
		return UiRoleMorphComponent?.GetAllMorphPathList();
	}

	protected override void FinishLoad()
	{
		base.FinishLoad();
		UiRoleMorphComponent?.PreloadMorphData();
	}
}
