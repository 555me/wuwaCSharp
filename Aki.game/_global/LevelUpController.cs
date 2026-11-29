using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class LevelUpController : UiControllerBase
{
	private static LevelUpController? _Instance;

	public static LevelUpController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
		EventSystem.Instance.Add<int, int, int>(EEventName.OnPlayerExpChanged, OnPlayerExpChanged);
		EventSystem.Instance.Add(EEventName.OnFinishLoadingState, (Action)OnShowLevelOnly);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnPlayerLevelChanged, (Delegate)new Action<int, int, int, int, int, int, int>(OnPlayerLevelChanged));
		EventSystem.Instance.Remove(EEventName.OnPlayerExpChanged, (Delegate)new Action<int, int, int>(OnPlayerExpChanged));
		EventSystem.Instance.Remove(EEventName.OnFinishLoadingState, (Action)OnShowLevelOnly);
	}

	private void OnPlayerExpChanged(int currentExp, int lastExp, int maxExp)
	{
		int? playerLevel = FunctionModel.Instance.GetPlayerLevel();
		int? hiddenLevelUpLevel = LevelUpConfig.Instance.GetHiddenLevelUpLevel();
		if (!hiddenLevelUpLevel.HasValue || playerLevel.GetValueOrDefault() >= hiddenLevelUpLevel.Value)
		{
			int differenceExp = FunctionConfig.Instance.GetDifferenceExp(playerLevel.Value, lastExp, playerLevel.Value, currentExp);
			LevelUpModel.Instance.SetExpChange(playerLevel.Value, currentExp, lastExp, maxExp, differenceExp);
		}
	}

	private void OnPlayerLevelChanged(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp)
	{
		KuroSdkReport.Instance.OnPlayerLevelChange(currentLevel);
		int? hiddenLevelUpLevel = LevelUpConfig.Instance.GetHiddenLevelUpLevel();
		if (!hiddenLevelUpLevel.HasValue || currentLevel >= hiddenLevelUpLevel.Value)
		{
			int differenceExp = FunctionConfig.Instance.GetDifferenceExp(lastLevel, lastExp, currentLevel, currentExp);
			LevelUpModel.Instance.SetLevelUp(lastLevel, currentLevel, currentExp, lastExp, addExp, currentMaxExp, lastMaxExp, differenceExp);
		}
	}

	private void OnShowLevelOnly()
	{
		int? playerLevel = FunctionModel.Instance.GetPlayerLevel();
		int? hiddenLevelUpLevel = LevelUpConfig.Instance.GetHiddenLevelUpLevel();
		if (!hiddenLevelUpLevel.HasValue || playerLevel.GetValueOrDefault() >= hiddenLevelUpLevel.Value)
		{
			LevelUpModel.Instance.SetShowLevelOnly(playerLevel.Value);
		}
	}

	public static LevelUpController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LevelUpController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelUpController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
