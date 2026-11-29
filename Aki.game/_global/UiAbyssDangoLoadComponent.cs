using System;

public class UiAbyssDangoLoadComponent : UiModelLoadComponent
{
	private UiDangoDataComponent? UiDangoDataComponent;

	protected override void OnInit()
	{
		base.OnInit();
		UiDangoDataComponent = Owner.CheckGetComponent<UiDangoDataComponent>();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		UiDangoDataComponent = null;
	}

	public void LoadModelByDangoId(int dangoId, int meshId, bool waitMeshStreaming, Action? loadFinishCallBack = null)
	{
		UiDangoDataComponent.DangoId = dangoId;
		UiModelDataComponent.ModelConfigId = meshId;
		LoadFinishCallBack = loadFinishCallBack;
		LoadModel(waitMeshStreaming, null, 1);
	}
}
