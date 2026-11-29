using System;

namespace CSharpScript.Game.AI.StateMachine;

public class AiStateMachineModel : ModelBase
{
	public AiStateMachineFactory? AiStateMachineFactory;

	private static AiStateMachineModel? _Instance;

	public static AiStateMachineModel Instance => _Instance;

	protected override bool OnInit()
	{
		AiStateMachineFactory = new AiStateMachineFactory();
		return true;
	}

	public static AiStateMachineModel GetOrCreateInstance()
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
		_Instance = new AiStateMachineModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AiStateMachineModel()
	{
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}
}
