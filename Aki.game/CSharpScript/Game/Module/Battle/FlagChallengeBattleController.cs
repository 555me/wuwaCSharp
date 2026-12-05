using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Battle;

[Controller(0)]
public class FlagChallengeBattleController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveFlagChallengeInstance_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveFlagChallengeInstance_003Ed__3>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					FlagChallengeBattleModel.Instance.IsNeedShowMainView = true;
					FlagChallengeBattleModel.Instance.OnLeaveInstance();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static FlagChallengeBattleController? _Instance;

	public static FlagChallengeBattleController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)20785, (Action<IMessage, CallbackStatus>)OnTempRoleLevelNotify);
		Net.Instance.Register((ENotifyMessageId)28262, (Action<IMessage, CallbackStatus>)OnInstNotify);
		Net.Instance.Register((ENotifyMessageId)26883, (Action<IMessage, CallbackStatus>)OnSettleNotify);
		Net.Instance.Register((ENotifyMessageId)22380, (Action<IMessage, CallbackStatus>)OnBoxExpNotify);
		EventSystem.Instance.Add(EEventName.OnFlagChallengeStrongholdOccupied, (Delegate)new Action<int>(OnStrongholdOccupied));
		EventSystem.Instance.Add(EEventName.OnFlagChallengeFixedRoleLevelUpdate, (Delegate)new Action<int, int, int>(OnFixedRoleLevelUpdate));
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20785);
		Net.Instance.UnRegister((ENotifyMessageId)28262);
		Net.Instance.UnRegister((ENotifyMessageId)26883);
		Net.Instance.UnRegister((ENotifyMessageId)22380);
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeStrongholdOccupied, (Delegate)new Action<int>(OnStrongholdOccupied));
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeFixedRoleLevelUpdate, (Delegate)new Action<int, int, int>(OnFixedRoleLevelUpdate));
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		FlagChallengeBattleModel.Instance.OnLeaveInstance();
		return true;
	}

	[AsyncStateMachine(typeof(_003CLeaveFlagChallengeInstance_003Ed__3))]
	public UniTask LeaveFlagChallengeInstance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveFlagChallengeInstance_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveFlagChallengeInstance_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTempRoleLevelNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeTempRoleLevelNotify val = (FlagChallengeTempRoleLevelNotify)msg;
		int challengeLevelId = val.ChallengeLevelId;
		FlagChallengeRoleLevelInfo flagChallengeRoleLevelInfo = val.FlagChallengeRoleLevelInfo;
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		if (challengeLevelId == instance.LevelId && flagChallengeRoleLevelInfo != null)
		{
			instance.UpdateRoleTempLevelData(flagChallengeRoleLevelInfo.PerLevel, flagChallengeRoleLevelInfo.PerExp);
			int preTempLevel = instance.GetPreTempLevel();
			int tempLevel = instance.GetTempLevel();
			if (tempLevel != preTempLevel)
			{
				int calculatedLevel = instance.GetCalculatedLevel();
				FlagChallengeModel.Instance.GetFlagChallengeData(instance.ActivityId).CheckBuffStatusChange(calculatedLevel + preTempLevel, calculatedLevel + tempLevel);
			}
		}
	}

	private void OnInstNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeInstNotify val = (FlagChallengeInstNotify)msg;
		int challengeLevelId = val.ChallengeLevelId;
		FlagChallengeLevel value = FlagChallengeConfig.Instance.GetLevelConfig(challengeLevelId).Value;
		_ = value.ActivityId;
		FlagChallengeBattleModel.Instance.HandleInstNotify(val);
	}

	private void OnSettleNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int challengeLevelId = ((FlagChallengeSettleNotify)msg).ChallengeLevelId;
		FlagChallengeBattleModel.Instance.HandleSettleNotify(challengeLevelId);
		OpenSettleView();
	}

	private void OnBoxExpNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlagChallengeBoxExpNotify val = (FlagChallengeBoxExpNotify)msg;
		int challengeLevelId = val.ChallengeLevelId;
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		if (challengeLevelId == instance.LevelId)
		{
			int boxExp = val.BoxExp;
			instance.UpdateBoxExp(boxExp);
			int preTotalLevel = instance.GetPreTotalLevel();
			int totalLevel = instance.GetTotalLevel();
			if (totalLevel != preTotalLevel)
			{
				FlagChallengeModel.Instance.GetFlagChallengeData(instance.ActivityId).CheckBuffStatusChange(preTotalLevel, totalLevel);
			}
		}
	}

	private void OnStrongholdOccupied(int strongholdId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			OpenOccupiedSuccessView(strongholdId);
		}
	}

	private void OnFixedRoleLevelUpdate(int activityId, int level, int exp)
	{
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		if (activityId == instance.ActivityId)
		{
			instance.UpdateRoleLevelData(level, exp);
			int preTotalLevel = instance.GetPreTotalLevel();
			int totalLevel = instance.GetTotalLevel();
			if (totalLevel != preTotalLevel)
			{
				FlagChallengeModel.Instance.GetFlagChallengeData(activityId).CheckBuffStatusChange(preTotalLevel, totalLevel);
			}
		}
	}

	public void OpenOccupiedSuccessView(int strongholdId)
	{
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeOccupiedSuccessView, new FlagChallengeOccupiedSuccessViewParams
		{
			ActivityId = FlagChallengeBattleModel.Instance.ActivityId,
			StrongholdId = strongholdId
		});
	}

	public void OpenSettleView()
	{
		UiManager.Instance.OpenView(EUiViewName.FlagChallengeSettleView);
	}

	public void OpenPauseView()
	{
		UiManager.Instance.OpenView(EUiViewName.FlagChallengePauseView);
	}

	public static FlagChallengeBattleController GetOrCreateInstance()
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
		_Instance = new FlagChallengeBattleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlagChallengeBattleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
