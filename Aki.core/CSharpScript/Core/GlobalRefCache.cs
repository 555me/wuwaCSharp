using System;
using UnrealEngine;

namespace CSharpScript.Core;

public class GlobalRefCache : Singleton
{
	public FHitResult HitResult = new FHitResult();

	private static GlobalRefCache? _instance;

	public static GlobalRefCache Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GlobalRefCache();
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
		GlobalRefCache? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GlobalRefCache()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public GlobalRefCache()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
