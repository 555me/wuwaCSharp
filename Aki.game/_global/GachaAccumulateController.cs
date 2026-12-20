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
public class GachaAccumulateController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimAccumulateRewardAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int[] selectedIds;

		public int[] rewardIds;

		public int accumulateId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Expected Obj, but got Unknown
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				}
				if (selectedIds == null)
				{
					selectedIds = Array.Empty<int>();
				}
				if (rewardIds.Length != 0)
				{
					GachaAccumulateRewardRequest val2 = new GachaAccumulateRewardRequest
					{
						GachaAccumulateId = accumulateId
					};
					val2.RewardId.Add((IEnumerable<int>)rewardIds);
					val2.SelectedId.Add((IEnumerable<int>)selectedIds);
					val = Net.Instance.CallAsync((ERequestMessageId)29566, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CClaimAccumulateRewardAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00ea;
				}
				Log.Instance.Warn((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateController] 领取奖励 rewardIds 为空", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_0007;
				IL_00ea:
				GachaAccumulateRewardResponse val3 = (GachaAccumulateRewardResponse)val.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateController] 领取累抽奖励失败，响应为空", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)18126);
					result = false;
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.GachaAccumulateRewardClaimed, accumulateId);
					EventSystem.Instance.Emit(EEventName.GachaAccumulateRedDot);
					result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetResonantChainOptionLimitInfoAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ResonantChainOptionLimitInfo> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResonantChainOptionLimitInfo result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ResonantChainOptionalLimitRequest val = new ResonantChainOptionalLimitRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)25893, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGetResonantChainOptionLimitInfoAsync_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ResonantChainOptionalLimitResponse val3 = (ResonantChainOptionalLimitResponse)val2.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateController] 获取共鸣链选项限制信息失败，响应为空", default(ReadOnlySpan<(string, object)>));
					result = null;
				}
				else
				{
					result = new ResonantChainOptionLimitInfo(val3.Limit, val3);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenGachaChangedAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateController _003C_003E4__this;

		private List<int>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateController gachaAccumulateController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0081;
				}
				ProtoGachaInfo[] array = GachaModel.Instance?.GachaInfoArray;
				if (array != null)
				{
					List<int> list = new List<int>();
					ProtoGachaInfo[] array2 = array;
					foreach (ProtoGachaInfo protoGachaInfo in array2)
					{
						if (!list.Contains(protoGachaInfo.GachaAccumulateId) && protoGachaInfo.GachaAccumulateId > 0)
						{
							list.Add(protoGachaInfo.GachaAccumulateId);
						}
					}
					_003C_003E7__wrap1 = list.GetEnumerator();
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
				try
				{
					if (num != 0)
					{
						goto IL_00f7;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
					IL_00f0:
					val.GetResult();
					goto IL_00f7;
					IL_00f7:
					if (_003C_003E7__wrap1.MoveNext())
					{
						int current = _003C_003E7__wrap1.Current;
						UniTask val2 = gachaAccumulateController.RequestAccumulateInfoAsync(current);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnOpenGachaChangedAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00f0;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestAccumulateInfoAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int accumulateId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected Obj, but got Unknown
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected Obj, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				bool flag = GachaAccumulateModel.Instance.CheckAccumulateIfNeedRequest(accumulateId);
				if (accumulateId != 0 && flag)
				{
					GachaAccumulateInfoRequest val2 = new GachaAccumulateInfoRequest
					{
						GachaAccumulateId = accumulateId
					};
					val = Net.Instance.CallAsync((ERequestMessageId)18361, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestAccumulateInfoAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_0007;
				IL_00a3:
				GachaAccumulateInfoResponse val3 = (GachaAccumulateInfoResponse)val.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateController] 请求累抽信息失败，响应为空", default(ReadOnlySpan<(string, object)>));
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)19356);
				}
				else
				{
					GachaAccumulateInfo gachaAccumulateInfo = val3.GachaAccumulateInfo;
					if (gachaAccumulateInfo == null)
					{
						Log.Instance.Error((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateController] Response 中 GachaAccumulateInfo 为空", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						GachaAccumulateModel.Instance.UpdateAccumulateInfo(gachaAccumulateInfo);
						EventSystem.Instance.Emit(EEventName.GachaAccumulateDataUpdate, gachaAccumulateInfo.GachaAccumulateId);
					}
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

	private static GachaAccumulateController? _Instance;

	public static GachaAccumulateController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnOpenGachaChanged, (Action)OnOpenGachaChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnOpenGachaChanged, (Action)OnOpenGachaChanged);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29506, (Action<IMessage, CallbackStatus>)OnGachaAccumulateInfoNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29506);
	}

	private void OnOpenGachaChanged()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OnOpenGachaChangedAsync());
	}

	[AsyncStateMachine(typeof(_003COnOpenGachaChangedAsync_003Ed__6))]
	private UniTask OnOpenGachaChangedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenGachaChangedAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenGachaChangedAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnGachaAccumulateInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GachaAccumulateInfo gachaAccumulateInfo = ((GachaAccumulateInfoNotify)msg).GachaAccumulateInfo;
		if (gachaAccumulateInfo == null)
		{
			Log.Instance.Error((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateController] Notify 中 GachaAccumulateInfo 为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GachaAccumulateModel.Instance.UpdateAccumulateInfo(gachaAccumulateInfo);
		EventSystem.Instance.Emit(EEventName.GachaAccumulateRedDot);
		EventSystem.Instance.Emit(EEventName.GachaAccumulateDataUpdate, gachaAccumulateInfo.GachaAccumulateId);
	}

	[AsyncStateMachine(typeof(_003CRequestAccumulateInfoAsync_003Ed__8))]
	public UniTask RequestAccumulateInfoAsync(int accumulateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestAccumulateInfoAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.accumulateId = accumulateId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestAccumulateInfoAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClaimAccumulateRewardAsync_003Ed__9))]
	public UniTask<bool> ClaimAccumulateRewardAsync(int accumulateId, int[] rewardIds, int[]? selectedIds = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimAccumulateRewardAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.accumulateId = accumulateId;
		obj.rewardIds = rewardIds;
		obj.selectedIds = selectedIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimAccumulateRewardAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetResonantChainOptionLimitInfoAsync_003Ed__10))]
	public UniTask<ResonantChainOptionLimitInfo?> GetResonantChainOptionLimitInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetResonantChainOptionLimitInfoAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ResonantChainOptionLimitInfo>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetResonantChainOptionLimitInfoAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static GachaAccumulateController GetOrCreateInstance()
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
		_Instance = new GachaAccumulateController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GachaAccumulateController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
