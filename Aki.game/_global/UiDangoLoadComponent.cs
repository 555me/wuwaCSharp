using System;

public class UiDangoLoadComponent : UiModelLoadComponent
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

	public void LoadModelByDangoId(int id, bool waitMeshStreaming, Action? loadFinishCallBack = null)
	{
		UiDangoDataComponent.DangoId = id;
		DangoData dangoData = DangoManager.Instance.GetDangoData(id);
		UiModelDataComponent.ModelConfigId = dangoData.ModelId;
		LoadFinishCallBack = loadFinishCallBack;
		LoadModel(waitMeshStreaming, null, 1);
	}
}
