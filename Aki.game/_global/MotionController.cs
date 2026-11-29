using System;
using Aki.Protocol;
using Google.Protobuf;

[Controller(0)]
public class MotionController : ControllerBase
{
	private static MotionController? _Instance;

	public static MotionController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnAddEvents()
	{
	}

	protected void OnRemoveEvents()
	{
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17901, (Action<IMessage, CallbackStatus>)OnRoleMotionNewCanUnLockNotify);
		Net.Instance.Register((ENotifyMessageId)19386, (Action<IMessage, CallbackStatus>)OnRoleMotionActiveNotify);
		Net.Instance.Register((ENotifyMessageId)22629, (Action<IMessage, CallbackStatus>)OnRoleMotionListNotify);
		Net.Instance.Register((ENotifyMessageId)29655, (Action<IMessage, CallbackStatus>)OnRoleMotionFinishConditionNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17901);
		Net.Instance.UnRegister((ENotifyMessageId)19386);
		Net.Instance.UnRegister((ENotifyMessageId)22629);
		Net.Instance.UnRegister((ENotifyMessageId)29655);
	}

	public void RequestUnlockMotion(int roleId, int motionId)
	{
		RoleMotionUnLockRequest val = RoleMotionUnLockRequest.Create();
		val.RoleId = roleId;
		val.UnLockId = motionId;
		Net.Instance.Call((ERequestMessageId)16440, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoleMotionUnLockResponse val2 = (RoleMotionUnLockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 17270);
				}
				else
				{
					MotionModel.Instance.OnMotionUnlock(val2.RoleId, val2.UnLockId);
				}
			}
		}), 0);
	}

	private void OnRoleMotionNewCanUnLockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleMotionNewCanUnLockNotify val = (RoleMotionNewCanUnLockNotify)msg;
		MotionModel.Instance.OnNewMotionCanUnlock(val.RoleId, val.CanUnLockId);
	}

	private void OnRoleMotionActiveNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleMotionActiveNotify message = (RoleMotionActiveNotify)msg;
		MotionModel.Instance.OnRoleMotionActive(message);
	}

	private void OnRoleMotionListNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleMotionListNotify message = (RoleMotionListNotify)msg;
		MotionModel.Instance.OnGetAllRoleMotionInfo(message);
	}

	private void OnRoleMotionFinishConditionNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleMotionFinishConditionNotify message = (RoleMotionFinishConditionNotify)msg;
		MotionModel.Instance.OnMotionFinishCondition(message);
	}

	public static MotionController GetOrCreateInstance()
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
		_Instance = new MotionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
