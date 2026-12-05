using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class PendingProcessControllerRuleConfigInstance : Singleton
{
	public readonly IReadOnlyList<PendingProcessControllerRuleConfigBase> PendingProcessExCheckList = new _003C_003Ez__ReadOnlyArray<PendingProcessControllerRuleConfigBase>(new PendingProcessControllerRuleConfigBase[2]
	{
		new SpringManorPendingProcessControllerRuleConfig(),
		new RecallInstancePendingProcessControllerRuleConfig()
	});

	private static PendingProcessControllerRuleConfigInstance? _instance;

	public static PendingProcessControllerRuleConfigInstance Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PendingProcessControllerRuleConfigInstance();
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
		PendingProcessControllerRuleConfigInstance? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PendingProcessControllerRuleConfigInstance()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
