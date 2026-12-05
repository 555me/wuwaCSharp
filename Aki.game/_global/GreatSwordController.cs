using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class GreatSwordController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestGreatSwordChallengeMarkItemPanelInfo_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ITrialChallenge> _003C_003Et__builder;

		public int challengeId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected Obj, but got Unknown
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ITrialChallenge result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				if (challengeId != 0 && challengeId > 0)
				{
					BlackSwordChallengeMarkItemPanelInfoRequest val2 = BlackSwordChallengeMarkItemPanelInfoRequest.Create();
					val2.ChallengeId = challengeId;
					val = Net.Instance.CallAsync((ERequestMessageId)29544, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGreatSwordChallengeMarkItemPanelInfo_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				Log.Instance.Error((ELogModule)154, (ELogAuthor)89, "[WMQ] RequestGreatSwordChallengeMarkItemPanelInfo called with challengeId", new ReadOnlySpan<(string, object)>(("challengeId", (object)challengeId)));
				result = null;
				goto end_IL_0007;
				IL_00d1:
				BlackSwordChallengeMarkItemPanelInfoResponse val3 = (BlackSwordChallengeMarkItemPanelInfoResponse)val.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22114);
						result = null;
					}
					else
					{
						List<TrialSubChallenge> list = new List<TrialSubChallenge>();
						IEnumerator<BlackSwordChallengeInfo> enumerator = val3.LevelPlayUiInfoList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								BlackSwordChallengeInfo current = enumerator.Current;
								Nullable config = ConfigBlackSwordGameplayById.GetConfig(current.LevelPlayId, true);
								if (config.HasValue)
								{
									list.Add(new TrialSubChallenge
									{
										Config = config.Value,
										Unlocked = current.IsUnLocked,
										Completed = (current.CompleteNumber > 0)
									});
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						ITrialChallenge trialChallenge = new TrialChallenge
						{
							BoardId = challengeId,
							SubChallenges = list
						};
						GreatSwordChallengeModel.Instance?.InitChallenge(trialChallenge);
						result = trialChallenge;
					}
				}
				else
				{
					result = null;
				}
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

	private static GreatSwordController? _Instance;

	public static GreatSwordController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, ELevelPlayState, int>(EEventName.OnLevelPlayCompleteNumberChange, OnLevelPlayCompleteNumberChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLevelPlayCompleteNumberChange, (Delegate)new Action<int, ELevelPlayState, int>(OnLevelPlayCompleteNumberChange));
	}

	public void RequestGreatSwordInfoAndOpenView(int challengeId, int actionIncId)
	{
		if (challengeId == 0 || challengeId <= 0)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)89, "未能加载大剑挑战数据，UI 不显示", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)challengeId)));
			return;
		}
		BlackSwordChallengeInfoRequest val = BlackSwordChallengeInfoRequest.Create();
		val.ChallengeId = challengeId;
		Net.Instance.Call((ERequestMessageId)22114, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			BlackSwordChallengeInfoResponse val2 = (BlackSwordChallengeInfoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22114);
				}
				else
				{
					List<TrialSubChallenge> list = new List<TrialSubChallenge>();
					foreach (BlackSwordChallengeInfo levelPlayUiInfo in val2.LevelPlayUiInfoList)
					{
						Nullable config = ConfigBlackSwordGameplayById.GetConfig(levelPlayUiInfo.LevelPlayId, true);
						if (config.HasValue)
						{
							list.Add(new TrialSubChallenge
							{
								Config = config.Value,
								Unlocked = levelPlayUiInfo.IsUnLocked,
								Completed = (levelPlayUiInfo.CompleteNumber > 0)
							});
						}
					}
					ITrialChallenge challenge = new TrialChallenge
					{
						BoardId = challengeId,
						SubChallenges = list
					};
					int num = MapModel.Instance?.CurrentWorldMapConfigId ?? 0;
					Nullable config2 = ConfigBlackSwordChallengeById.GetConfig(challengeId, true);
					int num2;
					if (!config2.HasValue)
					{
						num2 = 0;
					}
					else
					{
						BlackSwordChallenge valueOrDefault = config2.GetValueOrDefault();
						num2 = valueOrDefault.RelativeDungeonId;
					}
					int num3 = num2;
					if (num == num3)
					{
						GreatSwordChallengeModel.Instance?.InitChallenge(challenge);
						UiManager.Instance.OpenView(EUiViewName.GreatSwordLevelSelectView);
						GreatSwordChallengeModel.Instance.SetActionIncId(actionIncId);
					}
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestGreatSwordChallengeMarkItemPanelInfo_003Ed__3))]
	public UniTask<ITrialChallenge?> RequestGreatSwordChallengeMarkItemPanelInfo(int challengeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGreatSwordChallengeMarkItemPanelInfo_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ITrialChallenge>.Create();
		obj.challengeId = challengeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGreatSwordChallengeMarkItemPanelInfo_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestGreatSwordLevelSelected(int instId, int levelId)
	{
		LevelPlayOpenRequest val = LevelPlayOpenRequest.Create();
		val.InstId = instId;
		val.LevelPlayId = levelId;
		Net.Instance.Call((ERequestMessageId)23577, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			LevelPlayOpenResponse val2 = (LevelPlayOpenResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					GreatSwordChallengeModel.Instance.SetIsStartChallenge(isStart: true);
					EventSystem.Instance.Emit(EEventName.GreatSwordLevelSelectedComplete, instId, levelId);
				}
				else
				{
					GreatSwordChallengeModel.Instance.SetIsStartChallenge(isStart: false);
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23577);
				}
			}
		}), 0);
	}

	private void OnLevelPlayCompleteNumberChange(int id, ELevelPlayState state, int completeNumber)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayInfo levelPlayInfo = LevelPlayModel.Instance.GetLevelPlayInfo(id);
		if (levelPlayInfo == null || (int)levelPlayInfo.LevelPlayType.GetValueOrDefault() != 14)
		{
			return;
		}
		bool unlocked = state != ELevelPlayState.Close;
		bool completed = completeNumber > 0;
		if (!ConfigBlackSwordGameplayById.GetConfig(id, true).HasValue)
		{
			return;
		}
		ITrialChallenge challenge = GreatSwordChallengeModel.Instance.GetChallenge();
		if (challenge == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < challenge.SubChallenges.Count; i++)
		{
			BlackSwordGameplay config = challenge.SubChallenges[i].Config;
			if (config.Id == id)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			GreatSwordChallengeModel.Instance.SetSubChallengeState(num, unlocked, completed);
			EventSystem.Instance.Emit(EEventName.GreatSwordLevelRefreshUI, challenge.SubChallenges);
		}
	}

	public static GreatSwordController GetOrCreateInstance()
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
		_Instance = new GreatSwordController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GreatSwordController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
