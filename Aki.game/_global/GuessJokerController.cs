using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public class GuessJokerController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public int levelId;

		public string serverTime;

		public Action sucCallback;

		internal void _003CRequestJokerGuessRematch_003Eb__0(IMessage? msg, CallbackStatus? _)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass1_1 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass1_1();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.response = (JokerGuessStartNewResponse)msg;
			if (CS_0024_003C_003E8__locals6.response != null)
			{
				if ((int)CS_0024_003C_003E8__locals6.response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(CS_0024_003C_003E8__locals6.response.ErrorCode, 23928);
				}
				else
				{
					UniTaskExtensions.Forget(DoRematch());
				}
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass1_1._003C_003CRequestJokerGuessRematch_003Eg__DoRematch_007C1_003Ed))]
			UniTask DoRematch()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass1_1._003C_003CRequestJokerGuessRematch_003Eg__DoRematch_007C1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass1_1._003C_003CRequestJokerGuessRematch_003Eg__DoRematch_007C1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_1
	{
		public JokerGuessStartNewResponse response;

		public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;
	}

	private static GuessJokerController? _Instance;

	public static GuessJokerController Instance => _Instance;

	public void RequestJokerGuessStartNew(int levelId, Action? sucCallback = null)
	{
		JokerGuessStartNewRequest val = JokerGuessStartNewRequest.Create();
		val.LevelId = levelId;
		string serverTime = TimeUtil.Instance.GetServerTimeStamp().ToString();
		val.TraceId = serverTime;
		Net.Instance.Call((ERequestMessageId)16527, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			JokerGuessStartNewResponse val2 = (JokerGuessStartNewResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23928);
				}
				else
				{
					GuessJokerGamePlayModel.Instance.EnterGame(val2.InitData, levelId, serverTime);
					GuessJokerGamePlayModel.Instance.UpdateTaskData((IEnumerable<JokerGuessOp>)val2.Cmd);
					sucCallback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestJokerGuessRematch(int levelId, Action? sucCallback = null)
	{
		JokerGuessStartNewRequest val = JokerGuessStartNewRequest.Create();
		val.LevelId = levelId;
		string serverTime = TimeUtil.Instance.GetServerTimeStamp().ToString();
		val.TraceId = serverTime;
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals2;
		Net.Instance.Call((ERequestMessageId)16527, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass1_1 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass1_1();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals2;
			CS_0024_003C_003E8__locals7.response = (JokerGuessStartNewResponse)msg;
			if (CS_0024_003C_003E8__locals7.response != null)
			{
				if ((int)CS_0024_003C_003E8__locals7.response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(CS_0024_003C_003E8__locals7.response.ErrorCode, 23928);
				}
				else
				{
					UniTaskExtensions.Forget(DoRematch());
				}
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass1_1._003C_003CRequestJokerGuessRematch_003Eg__DoRematch_007C1_003Ed))]
			UniTask DoRematch()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass1_1._003C_003CRequestJokerGuessRematch_003Eg__DoRematch_007C1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals7;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass1_1._003C_003CRequestJokerGuessRematch_003Eg__DoRematch_007C1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
		}), 0);
	}

	public void RequestJokerGuessPlayCard(IEnumerable<int> cardIdList, Action? callback = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		JokerGuessPlayCardRequest val = JokerGuessPlayCardRequest.Create();
		JokerGuessCard val2 = new JokerGuessCard();
		val2.CardIds.AddRange(cardIdList);
		val.PlayCard = val2;
		Net.Instance.Call((ERequestMessageId)18688, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			JokerGuessPlayCardResponse val3 = (JokerGuessPlayCardResponse)msg;
			if (val3 != null)
			{
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 21209);
				}
				else
				{
					GuessJokerGamePlayModel.Instance.UpdateTaskData((IEnumerable<JokerGuessOp>)val3.Cmd);
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestJokerGuessDrawCard(int cardId, Action<int>? callback = null)
	{
		JokerGuessDrawCardRequest val = JokerGuessDrawCardRequest.Create();
		val.TargetCardId = cardId;
		Net.Instance.Call((ERequestMessageId)15275, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			JokerGuessDrawCardResponse val2 = (JokerGuessDrawCardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15111);
				}
				else
				{
					GuessJokerGamePlayModel.Instance.UpdateTaskData((IEnumerable<JokerGuessOp>)val2.Cmd);
					int drawCardResult = val2.DrawCardResult;
					callback?.Invoke(drawCardResult);
				}
			}
		}), 0);
	}

	public void JokerGuessUseSkillRequest(int skillId, bool isUse, Action? callback = null)
	{
		JokerGuessUseSkillRequest val = JokerGuessUseSkillRequest.Create();
		val.SkillId = skillId;
		val.Op = (JokerGuessSkillOp)(!isUse);
		Net.Instance.Call((ERequestMessageId)29045, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			JokerGuessUseSkillResponse val2 = (JokerGuessUseSkillResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24183);
				}
				else
				{
					GuessJokerGamePlayModel.Instance.UpdateTaskData((IEnumerable<JokerGuessOp>)val2.Cmd);
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public void JokerGuessRewardRequest(int levelId, Action? callback = null)
	{
		JokerGuessRewardRequest val = JokerGuessRewardRequest.Create();
		val.LevelId = levelId;
		Net.Instance.Call((ERequestMessageId)25573, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			JokerGuessRewardResponse val2 = (JokerGuessRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22194);
				}
				else
				{
					SpringManorData activityData = SpringManorModel.Instance.ActivityData;
					if (activityData != null)
					{
						activityData.UpdateLevelGetReward(levelId);
						callback?.Invoke();
					}
				}
			}
		}), 0);
	}

	public void OpenGuessJokerFloatTipsView(string textId, string[]? textParam = null)
	{
		GuessJokerTipsData param = new GuessJokerTipsData
		{
			TextId = textId,
			TextParam = textParam
		};
		UiManager.Instance.OpenView(EUiViewName.GuessJokerFloatTipsView, param);
	}

	public static GuessJokerController GetOrCreateInstance()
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
		_Instance = new GuessJokerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuessJokerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
