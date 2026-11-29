using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

[Controller(0)]
public class ActivityFunPlayController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenActivityFunPlayView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				Dictionary<int, ActivityBaseData> allActivityMap = ActivityModel.Instance.GetAllActivityMap();
				ActivityFunPlayData activityFunPlayData = null;
				Dictionary<int, ActivityBaseData>.ValueCollection.Enumerator enumerator = allActivityMap.Values.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ActivityBaseData current = enumerator.Current;
						if ((int)current.Type == 59)
						{
							activityFunPlayData = current as ActivityFunPlayData;
							break;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (activityFunPlayData != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.ActivityFunPlayView, activityFunPlayData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenActivityFunPlayView_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				result = false;
				goto end_IL_0007;
				IL_00d0:
				result = val.GetResult().HasValue;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestEnterChallengeAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int challengeId;

		public ActivityFunPlayController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunPlayController activityFunPlayController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				}
				Nullable funPlayActivityChallenge = ActivityFunPlayConfig.Instance.GetFunPlayActivityChallenge(challengeId);
				if (funPlayActivityChallenge.HasValue)
				{
					FunPlayCtx val2 = FunPlayCtx.Create();
					val2.ChallengeId = challengeId;
					FunPlayActivityChallenge value = funPlayActivityChallenge.Value;
					List<int> enterChallengeRoleIds = activityFunPlayController.GetEnterChallengeRoleIds(value.InstId);
					Log.Instance.Info((ELogModule)289, (ELogAuthor)88, "进入趣味活动副本", new ReadOnlySpan<(string, object)>(("挑战id", (object)challengeId)));
					InstanceDungeonModel.Instance.InstanceEnterContentText.FunPlayCtx = val2;
					InstanceDungeonController instance = InstanceDungeonController.Instance;
					value = funPlayActivityChallenge.Value;
					val = instance.PrewarTeamFightRequest(value.InstId, enterChallengeRoleIds).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestEnterChallengeAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0135;
				}
				Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "找不到对应的趣味活动挑战配置", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0135:
				val.GetResult();
				end_IL_000e:;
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

	public ActivityFunPlayData? Data;

	private static ActivityFunPlayController? _Instance;

	public static ActivityFunPlayController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityInterestMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewFunPlay();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityFunPlayData();
		return Data;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26927, (Action<IMessage, CallbackStatus>)OnFunPlayChallengeInfoUpdateNotify);
	}

	private void OnFunPlayChallengeInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (FunPlayChallengeInfo funPlayChallengeInfo in ((FunPlayChallengeInfoUpdateNotify)msg).FunPlayChallengeInfos)
		{
			ActivityFunPlayModel.Instance?.UpdateChallengeData(funPlayChallengeInfo);
		}
		EventSystem.Instance.Emit(EEventName.ActivityFunPlayInfoRefresh);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26927);
	}

	public void ChallengeAwardRequest(int challengeId)
	{
		FunPlayChallengeAwardRequest val = FunPlayChallengeAwardRequest.Create();
		val.ChallengeId = challengeId;
		Net.Instance.Call((ERequestMessageId)19969, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			FunPlayChallengeAwardResponse val2 = (FunPlayChallengeAwardResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "领取奖励回包为空", default(ReadOnlySpan<(string, object)>));
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19969);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestEnterChallengeAsync_003Ed__10))]
	public UniTask RequestEnterChallengeAsync(int challengeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEnterChallengeAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.challengeId = challengeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEnterChallengeAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<int> GetEnterChallengeRoleIds(int instId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instId);
		if (!config.HasValue)
		{
			return FormationModel.Instance.CurrentFormationData?.RoleIdList ?? new List<int>();
		}
		InstanceDungeon value = config.Value;
		int trialRoleFormation = value.TrialRoleFormation;
		if (trialRoleFormation != 0)
		{
			Nullable trialRoleConfig = InstanceDungeonConfig.Instance.GetTrialRoleConfig(trialRoleFormation);
			if (trialRoleConfig.HasValue)
			{
				InstanceTrialRoleConfig value2 = trialRoleConfig.Value;
				int num;
				if (value2.MaleFormationLength > 0)
				{
					value2 = trialRoleConfig.Value;
					num = ((value2.FemaleFormationLength > 0) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				bool flag = (byte)num != 0;
				value2 = trialRoleConfig.Value;
				if (value2.OnlyTrial & flag)
				{
					return new List<int>();
				}
			}
		}
		FormationConfig instance = FormationConfig.Instance;
		value = config.Value;
		Nullable fightFormationConfig = instance.GetFightFormationConfig(value.FightFormationId);
		object obj;
		if (!fightFormationConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			FightFormation valueOrDefault = fightFormationConfig.GetValueOrDefault();
			obj = valueOrDefault.AutoRole();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return FormationModel.Instance.CurrentFormationData?.RoleIdList ?? new List<int>();
		}
		List<int> list = new List<int>();
		int[] array2 = array;
		foreach (int id in array2)
		{
			list.Add(RoleConfig.Instance.GetTrialRoleIdConfigByGroupId(id));
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003COpenActivityFunPlayView_003Ed__12))]
	public UniTask<bool> OpenActivityFunPlayView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenActivityFunPlayView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenActivityFunPlayView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ActivityFunPlayController GetOrCreateInstance()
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
		_Instance = new ActivityFunPlayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityFunPlayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
