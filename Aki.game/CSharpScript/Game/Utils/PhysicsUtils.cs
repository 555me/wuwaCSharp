using System;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class PhysicsUtils : Singleton
{
	public FHitResult DefaultHitResult = new FHitResult();

	private static PhysicsUtils? _instance;

	public static PhysicsUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PhysicsUtils();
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
		PhysicsUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PhysicsUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public PhysicsUtils()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
