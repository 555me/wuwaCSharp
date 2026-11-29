namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixPopupRepairView : HotFixPopupUiView
{
	protected override void OnStart()
	{
		base.OnStart();
		SetConfirmationTitle("PatchClearTitle");
		SetConfirmationContent("PatchClear");
		SetConfirmationLeftButtonText(EHotFixTextId.HotFixCancel.ToString());
		SetConfirmationRightButtonText("ConfirmText");
		SetConfirmationCloseButtonActive(value: true);
		SetConfirmationLeftButtonActive(value: true);
		SetConfirmationRightButtonActive(value: true);
		SetConfirmationMiddleButtonActive(value: false);
		SetConfirmationCloseButtonCallBack(() =>
		{
			SetActive(visibility: false);
		});
		SetConfirmationLeftButtonCallBack(() =>
		{
			SetActive(visibility: false);
		});
		SetConfirmationRightButtonCallBack(() =>
		{
			HotPatch.Instance.ClearPatch();
			SetActive(visibility: false);
		});
	}
}
