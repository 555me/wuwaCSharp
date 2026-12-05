using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

public class BattleSetting : IStaticVariableResetter
{
	private static Dictionary<BattleModule, bool>? _moduleNetworkState;

	private static Dictionary<BattleModule, bool> moduleNetworkState => _moduleNetworkState;

	static BattleSetting()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void RequestSetModuleNetworkState(BattleModule module, bool isClientControl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SwitchBattleModeRequest val = SwitchBattleModeRequest.Create();
		val.ClientControllerModule = module;
		val.Client = isClientControl;
		Net.Instance.Call((ERequestMessageId)18672, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			SwitchBattleModeResponse val2 = (SwitchBattleModeResponse)msg;
			ReceiveSetModuleNetworkState(module, val2.Client);
		}), 0);
	}

	public static bool IsModuleClientControl(BattleModule module)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (!moduleNetworkState.TryGetValue(module, out var value))
		{
			return true;
		}
		return value;
	}

	public static void ReceiveSetModuleNetworkState(BattleModule module, bool isClientControl)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		moduleNetworkState[module] = isClientControl;
	}

	public static void CreateStaticDefaultValue()
	{
		_moduleNetworkState = new Dictionary<BattleModule, bool>();
	}

	public static void ResetStaticDefaultValue()
	{
		_moduleNetworkState = null;
	}
}
