using System;
using System.Collections.Generic;

internal class AkComponentStatic : IStaticVariableResetter
{
	public static bool Init;

	public static EAkMoveState AkMoveState;

	public static Dictionary<EAkMoveState, int> AkMoveStateMap;

	static AkComponentStatic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool Load()
	{
		if (Init)
		{
			return true;
		}
		AudioSystem.Instance.SetState("role_move", "Normal", true);
		Init = true;
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		Init = false;
		AkMoveState = EAkMoveState.Normal;
		AkMoveStateMap = new Dictionary<EAkMoveState, int>
		{
			[EAkMoveState.Fall] = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.下落"],
			[EAkMoveState.Fly] = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.滑翔"],
			[EAkMoveState.HighSpeed] = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.高速移动"],
			[EAkMoveState.Sit] = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下"],
			[EAkMoveState.Slide] = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.滑坡"]
		};
	}

	public static void ResetStaticDefaultValue()
	{
		Init = false;
		AkMoveState = EAkMoveState.Normal;
		AkMoveStateMap = null;
	}
}
