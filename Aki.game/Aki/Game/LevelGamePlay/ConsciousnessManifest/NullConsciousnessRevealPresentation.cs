using System;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

internal class NullConsciousnessRevealPresentation : Singleton, IConsciousnessRevealPresentation
{
	private static NullConsciousnessRevealPresentation? _instance;

	public static NullConsciousnessRevealPresentation Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new NullConsciousnessRevealPresentation();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void CaptureInitialState()
	{
	}

	public void SetVisible(bool visible)
	{
	}

	public bool RestoreInitialState()
	{
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		NullConsciousnessRevealPresentation? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static NullConsciousnessRevealPresentation()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
