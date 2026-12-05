using System;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Battle;

[TickController(0)]
public class SkillCdController : ControllerBase
{
	private int _pauseState;

	private static SkillCdController? _Instance;

	public static SkillCdController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)29311, (Action<IMessage, CallbackStatus>)HandlePlayerSkillInfoPbNotify);
		Net.Instance.Register((ENotifyMessageId)17786, (Action<IMessage, CallbackStatus>)HandlePassiveSkillNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29311);
		Net.Instance.UnRegister((ENotifyMessageId)17786);
		return true;
	}

	private static void HandlePlayerSkillInfoPbNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PlayerSkillInfoPbNotify notify = (PlayerSkillInfoPbNotify)msg;
		SkillCdModel.Instance.HandlePlayerSkillInfoPbNotify(notify);
	}

	private static void HandlePassiveSkillNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PassiveSkillNotify notify = (PassiveSkillNotify)msg;
		SkillCdModel.Instance.HandlePassiveSkillNotify(notify);
	}

	protected override void OnTick(float delta)
	{
	}

	public void Pause(ESkillCdPauseReason reason, bool isPause)
	{
		bool flag = IsPause();
		_pauseState = VisibleStateUtil.SetVisible(_pauseState, !isPause, (int)reason);
		bool flag2 = IsPause();
		if (flag != flag2)
		{
			EventSystem.Instance.Emit(EEventName.CharSkillCdPauseStateChanged, flag2);
		}
	}

	public bool IsPause()
	{
		return _pauseState != 0;
	}

	public static SkillCdController GetOrCreateInstance()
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
		_Instance = new SkillCdController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkillCdController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
