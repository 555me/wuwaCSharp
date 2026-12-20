using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.MailBind;

[Controller(0)]
public class MailBindController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMailBindInfoRequestAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				MailBindInfoRequest val = default;
				if (num != 0)
				{
					val = MailBindInfoRequest.Create();
				}
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						val2 = Net.Instance.CallAsync((ERequestMessageId)16594, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CMailBindInfoRequestAsync_003Ed__5>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					MailBindInfoResponse val3 = (MailBindInfoResponse)val2.GetResult();
					if (val3 == null)
					{
						result = false;
					}
					else
					{
						MailBindInfo mailBindInfo = val3.MailBindInfo;
						if (mailBindInfo == null)
						{
							result = false;
						}
						else
						{
							MailBindModel.Instance.UpdateByProtoMailBindInfo(mailBindInfo);
							EventSystem.Instance.Emit(EEventName.OnMailBindInfoResponse);
							result = true;
						}
					}
				}
				catch
				{
					result = false;
				}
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

	private static MailBindController? _Instance;

	public static MailBindController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)15429, (Action<IMessage, CallbackStatus>)OnMailBindInfoNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15429);
	}

	public void MainBindInfoRequest()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(MailBindInfoRequestAsync(), (Action<bool>)((bool result) =>
		{
			if (!result)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "请求邮箱绑定信息出错", default(ReadOnlySpan<(string, object)>));
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CMailBindInfoRequestAsync_003Ed__5))]
	public UniTask<bool> MailBindInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CMailBindInfoRequestAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMailBindInfoRequestAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void MailBindRequest()
	{
		MailBindRequest val = MailBindRequest.Create();
		Net.Instance.Call((ERequestMessageId)21989, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if ((int)(MailBindResponse)msg != 0)
			{
				EventSystem.Instance.Emit(EEventName.OnMailBindResponse);
			}
		}), 0);
	}

	public void MailBindRewardRequest()
	{
		MailBindRewardRequest val = MailBindRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)19317, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MailBindRewardResponse val2 = (MailBindRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24377);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnMailBindRewardResponse);
				}
			}
		}), 0);
	}

	private void OnMailBindInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		MailBindInfo mailBindInfo = ((MailBindInfoNotify)msg).MailBindInfo;
		if (mailBindInfo != null)
		{
			MailBindModel.Instance.UpdateByProtoMailBindInfo(mailBindInfo);
			EventSystem.Instance.Emit(EEventName.OnMailBindInfoNotify);
		}
	}

	private void OnWorldDone()
	{
		MainBindInfoRequest();
	}

	private void OnCrossDay()
	{
		if (!MailBindModel.Instance.GetIsBind())
		{
			EventSystem.Instance.Emit(EEventName.RefreshMailBindRedDot);
		}
	}

	public void RecordMailBindNextShowRedDotTime()
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		long? nextShowRedDotTime = MailBindModel.Instance.GetNextShowRedDotTime();
		if (!nextShowRedDotTime.HasValue || !(serverTimeStamp < (double)nextShowRedDotTime.Value))
		{
			DateTime dateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)serverTimeStamp).DateTime;
			dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 4, 0, 0, DateTimeKind.Utc);
			int dayOfWeek = (int)dateTime.DayOfWeek;
			int num = ((dayOfWeek < 1) ? (1 - dayOfWeek) : (7 - (dayOfWeek - 1)));
			long nextShowRedDotTime2 = new DateTimeOffset(dateTime, TimeSpan.Zero).ToUnixTimeMilliseconds() + num * 86400 * 1000;
			MailBindModel.Instance.SetNextShowRedDotTime(nextShowRedDotTime2);
			EventSystem.Instance.Emit(EEventName.RefreshMailBindRedDot);
		}
	}

	public void RecordMailBindClick()
	{
		MailBindClickEvent mailBindClickEvent = new MailBindClickEvent();
		mailBindClickEvent.i_language = LanguageSystem.Instance.GetLanguageDefineByCode(LanguageSystem.Instance.PackageLanguage).LanguageType;
		mailBindClickEvent.i_if_binded = (MailBindModel.Instance.GetIsBind() ? 1 : 0);
		LogReportController.Instance.LogReport(mailBindClickEvent);
	}

	public void RecordMailBindJumpToWebView()
	{
		MailBindJumpToWebViewEvent mailBindJumpToWebViewEvent = new MailBindJumpToWebViewEvent();
		mailBindJumpToWebViewEvent.i_language = LanguageSystem.Instance.GetLanguageDefineByCode(LanguageSystem.Instance.PackageLanguage).LanguageType;
		LogReportController.Instance.LogReport(mailBindJumpToWebViewEvent);
	}

	public static MailBindController GetOrCreateInstance()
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
		_Instance = new MailBindController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MailBindController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
