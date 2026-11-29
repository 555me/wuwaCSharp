namespace CSharpScript.Game.Ui;

public interface IUiViewBase
{
	UiViewBase ViewBase { get; set; }

	int Priority { get; set; }

	bool OnlyShowInMain { get; set; }
}
