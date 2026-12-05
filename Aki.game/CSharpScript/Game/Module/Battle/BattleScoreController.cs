using System;
using Aki.Protocol;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Battle;

[Controller(0)]
public class BattleScoreController : ControllerBase
{
	private static BattleScoreController? _Instance;

	public static BattleScoreController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)25993, (Action<IMessage, CallbackStatus>)HandleBattleScoreNotify);
		Net.Instance.Register((ENotifyMessageId)24023, (Action<IMessage, CallbackStatus>)HandleBattleScoreEnableNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25993);
		Net.Instance.UnRegister((ENotifyMessageId)24023);
		return true;
	}

	private static void HandleBattleScoreNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BattleScoreNotify notify = (BattleScoreNotify)msg;
		BattleScoreModel.Instance.HandleBattleScoreNotify(notify);
	}

	private static void HandleBattleScoreEnableNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BattleScoreEnableNotify notify = (BattleScoreEnableNotify)msg;
		BattleScoreModel.Instance.HandleBattleScoreEnableNotify(notify);
	}

	public static BattleScoreController GetOrCreateInstance()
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
		_Instance = new BattleScoreController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleScoreController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
