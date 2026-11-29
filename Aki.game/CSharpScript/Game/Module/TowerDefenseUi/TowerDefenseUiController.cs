using System;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TowerDefenseUi.HeadState;

namespace CSharpScript.Game.Module.TowerDefenseUi;

[TickController(0)]
public class TowerDefenseUiController : ControllerBase
{
	private Stat TickStat = Stat.Create("TowerDefenseUiController.OnTick", "", "");

	public TowerDefenseHeadStateManager? HeadStateManager;

	public bool IsEnable;

	private static TowerDefenseUiController? _Instance;

	public static TowerDefenseUiController Instance => _Instance;

	protected override bool OnInit()
	{
		HeadStateManager = new TowerDefenseHeadStateManager();
		HeadStateManager.Init();
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		HeadStateManager?.Clear();
		IsEnable = false;
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		if (HeadStateManager != null)
		{
			HeadStateManager.Clear();
			HeadStateManager = null;
		}
		IsEnable = false;
		return true;
	}

	private void OnWorldDone()
	{
		IsEnable = KuroSimpleCombatController.Instance.CurSubController != null;
		if (IsEnable)
		{
			HeadStateManager?.OnWorldDone();
		}
	}

	protected override void OnTick(float delta)
	{
		if (IsEnable)
		{
			HeadStateManager?.Tick(delta);
		}
	}

	public static TowerDefenseUiController GetOrCreateInstance()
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
		_Instance = new TowerDefenseUiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerDefenseUiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
