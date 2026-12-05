using CSharpScript.Game.Input;
using CSharpScript.Game.Input.BattleInputData;

namespace CSharpScript.Game.Ui;

public class InputIdentification
{
	private readonly string NameInternal;

	private EInputAction InputActionInternal = EInputAction.None;

	private EInputAxis InputAxisInternal = EInputAxis.None;

	public string Name => NameInternal;

	public InputIdentification(string name)
	{
		NameInternal = name;
	}

	public EInputAction? GetInputAction(BattleInputData? inputData)
	{
		if (InputActionInternal != EInputAction.None)
		{
			return InputActionInternal;
		}
		if (inputData == null)
		{
			return null;
		}
		EInputAction? action = inputData.GetAction(NameInternal);
		if (!action.HasValue)
		{
			return null;
		}
		InputActionInternal = action.Value;
		return InputActionInternal;
	}

	public EInputAxis? GetInputAxis(BattleInputData? inputData)
	{
		if (InputAxisInternal != EInputAxis.None)
		{
			return InputAxisInternal;
		}
		if (inputData == null)
		{
			return null;
		}
		EInputAxis? axis = inputData.GetAxis(NameInternal);
		if (!axis.HasValue)
		{
			return null;
		}
		InputAxisInternal = axis.Value;
		return InputAxisInternal;
	}
}
