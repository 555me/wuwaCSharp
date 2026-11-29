using System;

namespace CSharpScript.Game.Render;

public class EffectGlobal : Singleton
{
	public bool EnableSpawnLog = true;

	public bool GlobalGamePaused;

	public Vector LastCameraLocation = Vector.Create(0.0, 0.0, 0.0);

	public Vector CameraLocation = Vector.Create(0.0, 0.0, 0.0);

	public bool HasPlayer0;

	public double GameTimeInSeconds;

	public double GlobalTimeDilation = 1.0;

	public bool AllowEffectOutPool = true;

	public bool AllowEffectInPool = true;

	public bool SceneObjectWaterEffectShowDebugTrace;

	public bool SceneObjectAirWallEffectShowDebugTrace;

	public bool CgMode;

	private static EffectGlobal? _instance;

	public static EffectGlobal Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EffectGlobal();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EffectGlobal? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EffectGlobal()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
