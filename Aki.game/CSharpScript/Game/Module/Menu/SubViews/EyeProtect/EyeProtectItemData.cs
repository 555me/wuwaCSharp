namespace CSharpScript.Game.Module.Menu.SubViews.EyeProtect;

public class EyeProtectItemData
{
	protected bool IsActiveInternal;

	protected int ModeValue;

	protected string ModeName = "";

	protected EyeProtectViewModel? ViewModel;

	public EyeProtectItemData(int modeValue, string modeName, EyeProtectViewModel viewModel)
	{
		ModeValue = modeValue;
		ModeName = modeName;
		ViewModel = viewModel;
	}

	public int GetModeValue()
	{
		return ModeValue;
	}

	public string GetModeName()
	{
		return ModeName;
	}

	public bool IsCustom()
	{
		return ModeValue == 2;
	}

	public EyeProtectViewModel? GetViewModel()
	{
		return ViewModel;
	}
}
