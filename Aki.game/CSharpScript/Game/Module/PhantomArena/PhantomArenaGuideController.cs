using System;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;
using Google.Protobuf;

namespace CSharpScript.Game.Module.PhantomArena;

[Controller(0)]
public class PhantomArenaGuideController : ActivityControllerBase
{
	private static PhantomArenaGuideController? _Instance;

	public static PhantomArenaGuideController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_SoundRemnantArenaMainNew";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new PhantomArenaGuideSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new PhantomArenaGuideActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static void RequestReward(int activityId)
	{
		PhantomBattleGuideRewardRequest val = PhantomBattleGuideRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)26718, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleGuideRewardResponse val2 = (PhantomBattleGuideRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21038);
				}
				else
				{
					(ActivityModel.Instance.GetActivityById(activityId) as PhantomArenaGuideActivityData)?.UpdateReceiveState(isReceive: true);
				}
			}
		}), 0);
	}

	public static PhantomArenaGuideController GetOrCreateInstance()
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
		_Instance = new PhantomArenaGuideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomArenaGuideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
