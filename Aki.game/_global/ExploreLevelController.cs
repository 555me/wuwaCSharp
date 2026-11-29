using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ExploreLevelController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCountryExploreScoreInfoAsyncRequest_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int countryId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected Obj, but got Unknown
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					CountryExploreScoreInfoRequest val = CountryExploreScoreInfoRequest.Create();
					val.CountryId = countryId;
					Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "客户端请求国家探索评分信息 CountryExploreScoreInfoRequest", new ReadOnlySpan<(string, object)>(("request", (object)val)));
					val2 = Net.Instance.CallAsync((ERequestMessageId)24803, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCountryExploreScoreInfoAsyncRequest_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CountryExploreScoreInfoResponse val3 = (CountryExploreScoreInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "服务端返回国家探索评分信息 CountryExploreScoreInfoResponse", new ReadOnlySpan<(string, object)>(("response", (object)val3)));
					ExploreLevelModel instance = ExploreLevelModel.Instance;
					IEnumerator<ExploreProgressRewardTake> enumerator = val3.ExploreProgressRewardTakes.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ExploreProgressRewardTake current = enumerator.Current;
							int areaId = current.AreaId;
							IEnumerator<int> enumerator2 = current.ExploreProgress.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									int current2 = enumerator2.Current;
									instance.SetCountryExploreScoreReceived(areaId, current2, bReceived: true);
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator2?.Dispose();
								}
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
					instance.SetCountryExploreScore(countryId, val3.CountryExploreScore);
					EventSystem.Instance.Emit(EEventName.OnCountryExploreScoreInfoResponse);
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

	private static ExploreLevelController? _Instance;

	public static ExploreLevelController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26861, (Action<IMessage, CallbackStatus>)ExploreLevelNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26861);
	}

	private void ExploreLevelNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ExploreLevelNotify val = (ExploreLevelNotify)msg;
		Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "服务端通知探索等级 ExploreLevelNotify", new ReadOnlySpan<(string, object)>(("notify", (object)val)));
		ExploreLevelModel instance = ExploreLevelModel.Instance;
		foreach (CountryExploreLevel item in val.CountryExploreLevel)
		{
			instance.SetCountryExploreLevel(item.CountryId, item.ExploreLevel);
		}
		EventSystem.Instance.Emit(EEventName.OnExploreLevelNotify);
	}

	public void MultiExploreScoreRewardRequest(Dictionary<int, int> areaIdToProgress)
	{
		MulExploreScoreRewardRequest val = MulExploreScoreRewardRequest.Create();
		foreach (KeyValuePair<int, int> item in areaIdToProgress)
		{
			val.Rewards[item.Key] = item.Value;
		}
		Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "客户端请求请求探索进度评分奖励 ExploreScoreRewardRequest", new ReadOnlySpan<(string, object)>(("request", (object)val)));
		Net.Instance.Call((ERequestMessageId)18692, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)MultiExploreScoreRewardResponse, 0);
	}

	private void MultiExploreScoreRewardResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		MulExploreScoreRewardResponse val = (MulExploreScoreRewardResponse)msg;
		Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "服务端返回探索评分奖励 ExploreScoreRewardResponse", new ReadOnlySpan<(string, object)>(("response", (object)val)));
		if ((int)val.ErrorCode == 0)
		{
			EventSystem.Instance.Emit(EEventName.OnExploreScoreRewardResponse);
		}
	}

	public void CountryExploreScoreInfoRequest(int countryId, Action? onResponse = null)
	{
		CountryExploreScoreInfoRequest val = CountryExploreScoreInfoRequest.Create();
		val.CountryId = countryId;
		Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "客户端请求国家探索评分信息 CountryExploreScoreInfoRequest", new ReadOnlySpan<(string, object)>(("request", (object)val)));
		Net.Instance.Call((ERequestMessageId)24803, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)CountryExploreScoreInfoResponse, 0);
		void CountryExploreScoreInfoResponse(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			CountryExploreScoreInfoResponse val2 = (CountryExploreScoreInfoResponse)msg;
			Log.Instance.Info((ELogModule)225, (ELogAuthor)64, "服务端返回国家探索评分信息 CountryExploreScoreInfoResponse", new ReadOnlySpan<(string, object)>(("response", (object)val2)));
			if (onResponse != null)
			{
				onResponse();
			}
			ExploreLevelModel instance = ExploreLevelModel.Instance;
			foreach (ExploreProgressRewardTake exploreProgressRewardTake in val2.ExploreProgressRewardTakes)
			{
				int areaId = exploreProgressRewardTake.AreaId;
				foreach (int item in exploreProgressRewardTake.ExploreProgress)
				{
					instance.SetCountryExploreScoreReceived(areaId, item, bReceived: true);
				}
			}
			instance.SetCountryExploreScore(countryId, val2.CountryExploreScore);
			EventSystem.Instance.Emit(EEventName.OnCountryExploreScoreInfoResponse);
		}
	}

	[AsyncStateMachine(typeof(_003CCountryExploreScoreInfoAsyncRequest_003Ed__6))]
	public UniTask CountryExploreScoreInfoAsyncRequest(int countryId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCountryExploreScoreInfoAsyncRequest_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.countryId = countryId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCountryExploreScoreInfoAsyncRequest_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ExploreLevelController GetOrCreateInstance()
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
		_Instance = new ExploreLevelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreLevelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
