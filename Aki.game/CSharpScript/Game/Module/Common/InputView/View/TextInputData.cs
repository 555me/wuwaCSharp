namespace CSharpScript.Game.Module.Common.InputView.View;

public class TextInputData : ITextInputData
{
	public TConfirm ConfirmFunc { get; set; }

	public TResult ResultFunc { get; set; }

	public string InputText { get; set; }

	public string? DefaultText { get; set; }

	public bool IsCheckNone { get; set; }
}
