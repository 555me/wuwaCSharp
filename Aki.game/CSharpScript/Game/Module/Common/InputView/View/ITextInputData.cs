namespace CSharpScript.Game.Module.Common.InputView.View;

public interface ITextInputData
{
	TConfirm ConfirmFunc { get; set; }

	TResult ResultFunc { get; set; }

	string InputText { get; set; }

	string? DefaultText { get; set; }

	bool IsCheckNone { get; set; }
}
