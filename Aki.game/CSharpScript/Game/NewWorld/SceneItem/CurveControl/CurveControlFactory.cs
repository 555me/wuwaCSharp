using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.CurveControl;

public class CurveControlFactory : Singleton
{
	private readonly Dictionary<ECurveControlType, Func<CurveControlBase>> CurveControlTypeMap = new Dictionary<ECurveControlType, Func<CurveControlBase>> { 
	{
		(ECurveControlType)0,
		() => new ChargeSlashCurveControl()
	} };

	private static CurveControlFactory? _instance;

	public static CurveControlFactory Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CurveControlFactory();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public CurveControlBase? CreateCurveControl(Nullable type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!type.HasValue)
		{
			return null;
		}
		if (CurveControlTypeMap.TryGetValue(type.Value, out Func<CurveControlBase> value))
		{
			return value();
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CurveControlFactory? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CurveControlFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
