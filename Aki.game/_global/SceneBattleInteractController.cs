using System;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Module;

[TickController(2)]
public class SceneBattleInteractController : ControllerBase
{
	private static SceneBattleInteractController? _Instance;

	public static SceneBattleInteractController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		if (!SceneBattleInteractModel.Instance.Open)
		{
			return;
		}
		foreach (SceneBattleInteractEffect value in SceneBattleInteractModel.Instance.EffectMap.Values)
		{
			value.OnTick(delta * Time.Instance.TimeDilation);
		}
	}

	public static SceneBattleInteractController GetOrCreateInstance()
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
		_Instance = new SceneBattleInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneBattleInteractController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
