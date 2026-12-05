using System;
using System.Collections.Generic;

public class ActionClasses : IStaticVariableResetter
{
	private static Dictionary<EPerformAction, Func<PerformActionBase>>? _sActionClasses;

	private static Dictionary<EPerformAction, Func<PerformActionBase>> SActionClasses => _sActionClasses;

	static ActionClasses()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static PerformActionBase CreateAction(EPerformAction action)
	{
		return SActionClasses[action]();
	}

	public static void CreateStaticDefaultValue()
	{
		_sActionClasses = new Dictionary<EPerformAction, Func<PerformActionBase>>
		{
			[EPerformAction.PlayMontage] = () => new PerformPlayMontage(),
			[EPerformAction.StopMontage] = () => new PerformStopMontage(),
			[EPerformAction.Turn] = () => new PerformTurn(),
			[EPerformAction.SwitchState] = () => new PerformSwitchState(),
			[EPerformAction.StartMove] = () => new PerformStartMove(),
			[EPerformAction.StopMove] = () => new PerformStopMove()
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_sActionClasses = null;
	}
}
