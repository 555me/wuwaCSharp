using System;
using System.Collections.Generic;

namespace CSharpScript.Game.World.EntityReadCode;

public class FbProperty : Singleton
{
	public readonly Dictionary<string, HashSet<string>> AllPropertySet = new Dictionary<string, HashSet<string>>();

	public readonly Dictionary<string, HashSet<string>> InitPropertySet = new Dictionary<string, HashSet<string>>();

	public readonly HashSet<string> CreateClassSet = new HashSet<string>();

	private static FbProperty? _instance;

	public static FbProperty Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new FbProperty();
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
		FbProperty? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static FbProperty()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
