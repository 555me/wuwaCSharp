using System;

public class TimerSystem : IStaticVariableResetter
{
	private static TimerSystemInstance? _instance;

	private static TimerSystemInstance? _realTimeInstance;

	private static TimerSystemInstance? _flowTimeInstance;

	private static TimerSystemInstance? _gameplayTimeInstance;

	public static TimerSystemInstance Instance => _instance;

	public static TimerSystemInstance RealTimeInstance => _realTimeInstance;

	public static TimerSystemInstance FlowTimeInstance => _flowTimeInstance;

	public static TimerSystemInstance GameplayTimeInstance => _gameplayTimeInstance;

	static TimerSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_instance = new TimerSystemInstance();
		_realTimeInstance = new TimerSystemInstance();
		_flowTimeInstance = new TimerSystemInstance();
		_gameplayTimeInstance = new TimerSystemInstance();
	}

	public static void ResetStaticDefaultValue()
	{
		_instance = null;
		_realTimeInstance = null;
		_flowTimeInstance = null;
		_gameplayTimeInstance = null;
	}
}
