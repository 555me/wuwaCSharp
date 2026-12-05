namespace CSharpScript.Game.Ui;

public class UiTabViewTsInfo : IUiTabViewTsInfo
{
	public TCreateUiTabViewBase CreateUiTabView { get; set; }

	public string ResourceId { get; set; }

	public UiTabViewTsInfo(TCreateUiTabViewBase createUiTabView, string resourceId)
	{
		CreateUiTabView = createUiTabView;
		ResourceId = resourceId;
	}
}
