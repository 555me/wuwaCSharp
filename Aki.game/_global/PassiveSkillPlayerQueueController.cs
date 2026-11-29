using System;

[Controller(0)]
public class PassiveSkillPlayerQueueController : ControllerBase
{
	private readonly PassiveSkillPlayerQueue Queue = new PassiveSkillPlayerQueue();

	private static PassiveSkillPlayerQueueController? _Instance;

	public static PassiveSkillPlayerQueueController Instance => _Instance;

	protected override bool OnInit()
	{
		Queue.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		Queue.Clear();
		return true;
	}

	public bool DoAction(TPassiveSkillQueueCallback func)
	{
		return Queue.DoActionCheckCd(func);
	}

	public static PassiveSkillPlayerQueueController GetOrCreateInstance()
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
		_Instance = new PassiveSkillPlayerQueueController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PassiveSkillPlayerQueueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
