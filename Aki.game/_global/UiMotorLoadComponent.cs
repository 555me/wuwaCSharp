using System;

public class UiMotorLoadComponent : UiModelLoadComponent
{
	private UiMotorDataComponent? UiMotorDataComponent;

	protected override void OnInit()
	{
		base.OnInit();
		UiMotorDataComponent = Owner.CheckGetComponent<UiMotorDataComponent>();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		UiMotorDataComponent = null;
	}

	public void LoadModelBySkinId(int skinId, bool waitMeshStreaming, Action? loadFinishCallBack = null, int? roleId = null, int? roleSkinId = null)
	{
		UiMotorDataComponent.SetSkinId(skinId);
		UiModelDataComponent.ModelConfigId = skinId;
		LoadFinishCallBack = loadFinishCallBack;
		if (roleId.HasValue && roleSkinId.HasValue)
		{
			UiMotorDataComponent.SetRoleData(roleId.Value, roleSkinId.Value);
		}
		LoadModel(waitMeshStreaming, null, 1);
	}
}
