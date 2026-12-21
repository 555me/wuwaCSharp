using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public sealed class DiceGameOutgameController : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeLoadoutAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public ERequestMessageId requestId;

		public int loadoutIndex;

		public Func<IMessage> createRequest;

		public string operation;

		public EResponseMessageId responseId;

		private DiceGameActivityData _003Cowner_003E5__2;

		private int _003Cgeneration_003E5__3;

		private int _003CrequestSerial_003E5__4;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private Awaiter<DiceGameViewData?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Invalid comparison between Unknown and I4
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_010b;
				}
				if (LoadoutPending || !TryGetOpenOwner(activityId, out _003Cowner_003E5__2))
				{
					result = false;
				}
				else
				{
					DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(activityId);
					bool flag = (int)requestId == 23884;
					Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
					int num2;
					if (!activity.HasValue)
					{
						num2 = 0;
					}
					else
					{
						DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
						num2 = valueOrDefault.MaxPlanCount;
					}
					int num3 = num2;
					if (viewData == null)
					{
						result = false;
					}
					else if (flag && loadoutIndex == -1)
					{
						if (num3 <= 0 || viewData.Loadouts.Count < num3)
						{
							goto IL_00e6;
						}
						result = false;
					}
					else
					{
						if (loadoutIndex >= 0 && loadoutIndex < viewData.Loadouts.Count && (num3 <= 0 || loadoutIndex < num3))
						{
							goto IL_00e6;
						}
						result = false;
					}
				}
				goto end_IL_0007;
				IL_00e6:
				LoadoutPending = true;
				_003Cgeneration_003E5__3 = Generation;
				_003CrequestSerial_003E5__4 = ++LoadoutSerial;
				goto IL_010b;
				IL_010b:
				try
				{
					Awaiter<DiceGameViewData> val;
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02cd;
						}
						val2 = WaitForResponseAsync(requestId, createRequest(), _003Cgeneration_003E5__3).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CChangeLoadoutAsync_003Ed__12>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IMessage result2 = val2.GetResult();
					if (!OwnsRequest(activityId, _003Cowner_003E5__2, _003Cgeneration_003E5__3, _003CrequestSerial_003E5__4, LoadoutSerial))
					{
						result = false;
					}
					else
					{
						Nullable errorCode = GetErrorCode(result2);
						if (result2 != null && errorCode == (Nullable)0)
						{
							val = DiceGameEntryController.RefreshActivityAsync(activityId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CChangeLoadoutAsync_003Ed__12>(ref val, ref this);
								return;
							}
							goto IL_02cd;
						}
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] loadout {operation} failed Activity={activityId} Code={errorCode}", default(ReadOnlySpan<(string, object)>));
						ShowResponseError(errorCode, responseId);
						result = false;
					}
					goto end_IL_010b;
					IL_02cd:
					val.GetResult();
					result = OwnsActivity(activityId, _003Cowner_003E5__2, _003Cgeneration_003E5__3);
					end_IL_010b:;
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__3 == Generation && _003CrequestSerial_003E5__4 == LoadoutSerial)
					{
						LoadoutPending = false;
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CCheckLoadoutNameAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public int activityId;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode result2;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)17101, (IMessage)new DiceGameLoadoutNameCheckRequest
					{
						ActivityId = activityId,
						Name = name
					}, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCheckLoadoutNameAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val.GetResult();
				IMessage obj = ((result is DiceGameLoadoutNameCheckResponse) ? result : null);
				result2 = (ErrorCode)((obj == null) ? 3 : ((int)((DiceGameLoadoutNameCheckResponse)obj).ErrorCode));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CWaitForResponseAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IMessage> _003C_003Et__builder;

		public ERequestMessageId requestId;

		public IMessage request;

		public int generation;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IMessage result2;
			try
			{
				try
				{
					Awaiter<IMessage> val;
					if (num != 0)
					{
						val = Net.Instance.CallAsync(requestId, request, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CWaitForResponseAsync_003Ed__17>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IMessage result = val.GetResult();
					result2 = ((generation == Generation) ? result : null);
				}
				catch (Exception ex)
				{
					if (generation != Generation)
					{
						result2 = null;
					}
					else
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] outgame request failed request={requestId} error={ex.Message}", default(ReadOnlySpan<(string, object)>));
						result2 = null;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private static int Generation;

	private static int LoadoutSerial;

	private static bool LoadoutPending;

	static DiceGameOutgameController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Generation = 0;
		LoadoutSerial = 0;
		LoadoutPending = false;
	}

	public static void ResetStaticDefaultValue()
	{
		Generation++;
		LoadoutSerial++;
		LoadoutPending = false;
	}

	public static void Reset()
	{
		Generation++;
		LoadoutSerial++;
		LoadoutPending = false;
	}

	public static UniTask<bool> SaveLoadoutAsync(int activityId, int loadoutIndex, DiceGameLoadout loadout)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (loadout == null)
		{
			return UniTask.FromResult<bool>(false);
		}
		return ChangeLoadoutAsync(activityId, loadoutIndex, "save", (ERequestMessageId)23884, (EResponseMessageId)23987, () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			return (IMessage)new DiceGameLoadoutSaveRequest
			{
				ActivityId = activityId,
				LoadoutIndex = loadoutIndex,
				Loadout = loadout.Clone()
			};
		});
	}

	public static UniTask<bool> DeleteLoadoutAsync(int activityId, int loadoutIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		return ChangeLoadoutAsync(activityId, loadoutIndex, "delete", (ERequestMessageId)28661, (EResponseMessageId)20211, () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			return (IMessage)new DiceGameLoadoutDeleteRequest
			{
				ActivityId = activityId,
				LoadoutIndex = loadoutIndex
			};
		});
	}

	public static UniTask<bool> SwitchLoadoutAsync(int activityId, int loadoutIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		return ChangeLoadoutAsync(activityId, loadoutIndex, "switch", (ERequestMessageId)21271, (EResponseMessageId)29832, () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			return (IMessage)new DiceGameLoadoutSwitchRequest
			{
				ActivityId = activityId,
				LoadoutIndex = loadoutIndex
			};
		});
	}

	[AsyncStateMachine(typeof(_003CCheckLoadoutNameAsync_003Ed__10))]
	public static UniTask<ErrorCode> CheckLoadoutNameAsync(int activityId, string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckLoadoutNameAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.activityId = activityId;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckLoadoutNameAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static UniTask<bool> RenameLoadoutAsync(int activityId, int loadoutIndex, string name)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		name = name?.Trim() ?? string.Empty;
		Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
		int num;
		if (!activity.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.PlanNameMaxLength;
		}
		int num2 = num;
		if (string.IsNullOrEmpty(name) || (num2 > 0 && name.Length > num2))
		{
			return UniTask.FromResult<bool>(false);
		}
		return ChangeLoadoutAsync(activityId, loadoutIndex, "rename", (ERequestMessageId)20136, (EResponseMessageId)26555, () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Obj, but got Unknown
			return (IMessage)new DiceGameLoadoutRenameRequest
			{
				ActivityId = activityId,
				LoadoutIndex = loadoutIndex,
				Name = name
			};
		});
	}

	[AsyncStateMachine(typeof(_003CChangeLoadoutAsync_003Ed__12))]
	private static UniTask<bool> ChangeLoadoutAsync(int activityId, int loadoutIndex, string operation, ERequestMessageId requestId, EResponseMessageId responseId, Func<IMessage> createRequest)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeLoadoutAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.loadoutIndex = loadoutIndex;
		obj.operation = operation;
		obj.requestId = requestId;
		obj.responseId = responseId;
		obj.createRequest = createRequest;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeLoadoutAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static Nullable GetErrorCode(IMessage? response)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		DiceGameLoadoutSaveResponse val = (DiceGameLoadoutSaveResponse)(object)((response is DiceGameLoadoutSaveResponse) ? response : null);
		if (val == null)
		{
			DiceGameLoadoutDeleteResponse val2 = (DiceGameLoadoutDeleteResponse)(object)((response is DiceGameLoadoutDeleteResponse) ? response : null);
			if (val2 == null)
			{
				DiceGameLoadoutSwitchResponse val3 = (DiceGameLoadoutSwitchResponse)(object)((response is DiceGameLoadoutSwitchResponse) ? response : null);
				if (val3 == null)
				{
					DiceGameLoadoutRenameResponse val4 = (DiceGameLoadoutRenameResponse)(object)((response is DiceGameLoadoutRenameResponse) ? response : null);
					if (val4 != null)
					{
						return val4.ErrorCode;
					}
					return null;
				}
				return val3.ErrorCode;
			}
			return val2.ErrorCode;
		}
		return val.ErrorCode;
	}

	private static bool TryGetOpenOwner(int activityId, out DiceGameActivityData owner)
	{
		owner = DiceGameController.Instance.GetActivityData(activityId);
		if (activityId > 0 && owner != null && owner.CheckIfInOpenTime())
		{
			return owner.IsUnLock();
		}
		return false;
	}

	private static bool OwnsActivity(int activityId, DiceGameActivityData owner, int generation)
	{
		if (generation == Generation && DiceGameController.Instance.GetActivityData(activityId) == owner && owner.CheckIfInOpenTime())
		{
			return owner.IsUnLock();
		}
		return false;
	}

	private static bool OwnsRequest(int activityId, DiceGameActivityData owner, int generation, int requestSerial, int currentSerial)
	{
		if (requestSerial == currentSerial)
		{
			return OwnsActivity(activityId, owner, generation);
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CWaitForResponseAsync_003Ed__17))]
	private static UniTask<IMessage?> WaitForResponseAsync(ERequestMessageId requestId, IMessage request, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForResponseAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IMessage>.Create();
		obj.requestId = requestId;
		obj.request = request;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForResponseAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void ShowResponseError(Nullable errorCode, EResponseMessageId responseId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (errorCode.HasValue && (int)errorCode.Value != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(errorCode.Value, responseId);
		}
	}
}
