using System;

namespace CSharpScript.Game.TickScore;

public class TickScoreController : Singleton, ITickable
{
	private const int SWIM_MAX_COUNT = 3;

	public ScoreUpdateManager SwimTickScore;

	private static TickScoreController? _instance;

	public static TickScoreController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TickScoreController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		SwimTickScore = new ScoreUpdateManager(1f, 3);
	}

	public void Tick(float delta)
	{
		SwimTickScore.Update();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TickScoreController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TickScoreController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
