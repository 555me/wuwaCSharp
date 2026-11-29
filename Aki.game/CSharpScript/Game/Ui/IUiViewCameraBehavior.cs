using CSharpScript.Game.Module.UiCamera;

namespace CSharpScript.Game.Ui;

public interface IUiViewCameraBehavior
{
	void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend);

	void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend);
}
