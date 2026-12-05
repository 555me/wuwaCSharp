using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.SubLevelLoading;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class RoleTowerController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CHandleLoadSubLevel_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass41_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass41_1 _003C_003E8__1;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_00be: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_018f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0194: Unknown result type (might be due to invalid IL or missing references)
				//IL_019c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0207: Unknown result type (might be due to invalid IL or missing references)
				//IL_020c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0214: Unknown result type (might be due to invalid IL or missing references)
				//IL_026b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0270: Unknown result type (might be due to invalid IL or missing references)
				//IL_0278: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0230: Unknown result type (might be due to invalid IL or missing references)
				//IL_0235: Unknown result type (might be due to invalid IL or missing references)
				//IL_0239: Unknown result type (might be due to invalid IL or missing references)
				//IL_023e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0151: Unknown result type (might be due to invalid IL or missing references)
				//IL_0156: Unknown result type (might be due to invalid IL or missing references)
				//IL_015a: Unknown result type (might be due to invalid IL or missing references)
				//IL_015f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_0253: Unknown result type (might be due to invalid IL or missing references)
				//IL_0255: Unknown result type (might be due to invalid IL or missing references)
				//IL_0174: Unknown result type (might be due to invalid IL or missing references)
				//IL_0176: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass41_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					UniTask val3;
					Awaiter val2;
					Awaiter<bool> val;
					switch (num)
					{
					default:
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass41_1();
						SubLevelLoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
						(string[], string[]) tuple = obj._003C_003E4__this.FilterSameSubLevel(obj.loadStep);
						_003C_003E8__1.unloads = tuple.Item1;
						_003C_003E8__1.newLoads = tuple.Item2;
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.SubLevelLoading, ELoadingPerform.CameraFade, "RoleTowerLoadSubLevel");
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHandleLoadSubLevel_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_00da;
					}
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00da;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ab;
					case 2:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0223;
					case 3:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0223:
						val2.GetResult();
						val = obj._003C_003E4__this.StepAdvanceLoadSubLevel().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CHandleLoadSubLevel_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_00da:
						val2.GetResult();
						if (_003C_003E8__1.unloads.Length != 0 || _003C_003E8__1.newLoads.Length != 0)
						{
							_003C_003E8__1.promise = new CustomPromise<bool>();
							SubLevelController.Instance.ChangeSubLevel(_003C_003E8__1.unloads, _003C_003E8__1.newLoads, EScreenEffectType.ScreenEffectNone, null, null, (bool flag) =>
							{
								if (!flag)
								{
									Log instance = Log.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer = default;
									buffer[0] = ("unloads", _003C_003E8__1.unloads);
									buffer[1] = ("newLoads", _003C_003E8__1.newLoads);
									instance.Error((ELogModule)4, (ELogAuthor)5, "[角色爬塔][子关加载] 子关切换失败", (ReadOnlySpan<(string, object)>)buffer);
								}
								_003C_003E8__1.promise.SetResult(flag);
							});
							val = _003C_003E8__1.promise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CHandleLoadSubLevel_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_01ab;
						}
						goto IL_01b3;
						IL_01b3:
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.SubLevelLoading, "RoleTowerLoadSubLevel", 1f);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHandleLoadSubLevel_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0223;
						IL_01ab:
						val.GetResult();
						goto IL_01b3;
					}
					val.GetResult();
					result = true;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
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

		public RoleTowerController _003C_003E4__this;

		public RoleTowerLoadSubLevelStepPbData loadStep;

		[AsyncStateMachine(typeof(_003C_003CHandleLoadSubLevel_003Eb__0_003Ed))]
		internal UniTask<bool> _003CHandleLoadSubLevel_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CHandleLoadSubLevel_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CHandleLoadSubLevel_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_1
	{
		public string[] unloads;

		public string[] newLoads;

		public CustomPromise<bool> promise;

		internal void _003CHandleLoadSubLevel_003Eb__1(bool result)
		{
			if (!result)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", unloads);
				buffer[1] = ("newLoads", newLoads);
				instance.Error((ELogModule)4, (ELogAuthor)5, "[角色爬塔][子关加载] 子关切换失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			promise.SetResult(result);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAttributeQueryRequest_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int challengeId;

		public int roleId;

		public bool useInitInstData;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerAttributeQueryRequest val = RoleTowerAttributeQueryRequest.Create();
					val.ChallengeId = challengeId;
					val.RoleIds.Add(roleId);
					val.UseInitInstData = useInitInstData;
					val2 = Net.Instance.CallAsync((ERequestMessageId)26515, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CAttributeQueryRequest_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerAttributeQueryResponse resp = (RoleTowerAttributeQueryResponse)val2.GetResult();
				RoleTowerModel.Instance.OnAttributeQueryResponse(roleId, resp);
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
	private struct _003CChallengeSettleRequest_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int challengeId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerChallengeSettleRequest val = RoleTowerChallengeSettleRequest.Create();
					val.ChallengeId = challengeId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19036, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CChallengeSettleRequest_003Ed__45>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerChallengeSettleResponse resp = (RoleTowerChallengeSettleResponse)val2.GetResult();
				RoleTowerModel.Instance.OnChallengeSettleResponse(resp);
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
	private struct _003CConsumeItemRequest_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerConsumeItemRequest val = RoleTowerConsumeItemRequest.Create();
					val.ItemId = itemId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)17781, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CConsumeItemRequest_003Ed__51>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerConsumeItemResponse resp = (RoleTowerConsumeItemResponse)val2.GetResult();
				RoleTowerModel.Instance.OnConsumeItemResponse(resp, itemId);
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
	private struct _003CRankRequest_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerRankRequest val = RoleTowerRankRequest.Create();
					val.ActivityId = activityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19891, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRankRequest_003Ed__46>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerRankResponse resp = (RoleTowerRankResponse)val2.GetResult();
				RoleTowerModel.Instance.OnRankResponse(resp);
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
	private struct _003CRankRewardReceiveRequest_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] challengeIds;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerRankRewardReceiveRequest val = RoleTowerRankRewardReceiveRequest.Create();
					val.ChallengeIds.AddRange((IEnumerable<int>)challengeIds);
					val2 = Net.Instance.CallAsync((ERequestMessageId)23829, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRankRewardReceiveRequest_003Ed__48>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerRankRewardReceiveResponse resp = (RoleTowerRankRewardReceiveResponse)val2.GetResult();
				RoleTowerModel.Instance.OnRankRewardReceiveResponse(resp);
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
	private struct _003CRewardTaskReceiveRequest_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] taskIds;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerRewardTaskReceiveRequest val = RoleTowerRewardTaskReceiveRequest.Create();
					val.TaskIds.AddRange((IEnumerable<int>)taskIds);
					val2 = Net.Instance.CallAsync((ERequestMessageId)29411, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRewardTaskReceiveRequest_003Ed__49>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerRewardTaskReceiveResponse resp = (RoleTowerRewardTaskReceiveResponse)val2.GetResult();
				RoleTowerModel.Instance.OnRewardTaskReceiveResponse(resp, taskIds);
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
	private struct _003CSaveDeleteRequest_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int challengeId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerSaveDeleteRequest val = RoleTowerSaveDeleteRequest.Create();
					val.ChallengeId = challengeId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29169, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSaveDeleteRequest_003Ed__35>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerSaveDeleteResponse resp = (RoleTowerSaveDeleteResponse)val2.GetResult();
				RoleTowerModel.Instance.OnSaveDeleteResponse(challengeId, resp);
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
	private struct _003CScoreRewardReceiveRequest_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] rewardIds;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerScoreRewardReceiveRequest val = RoleTowerScoreRewardReceiveRequest.Create();
					val.RewardIds.AddRange((IEnumerable<int>)rewardIds);
					val2 = Net.Instance.CallAsync((ERequestMessageId)20934, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CScoreRewardReceiveRequest_003Ed__50>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerScoreRewardReceiveResponse resp = (RoleTowerScoreRewardReceiveResponse)val2.GetResult();
				RoleTowerModel.Instance.OnScoreRewardReceiveResponse(resp, rewardIds);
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
	private struct _003CStageRetryRequest_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int challengeId;

		public RoleTowerPrepareSelection selection;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Expected Obj, but got Unknown
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerStageRetryRequest val = RoleTowerStageRetryRequest.Create();
					val.ChallengeId = challengeId;
					val.Selection = selection.Clone();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("challengeId", challengeId);
					buffer[1] = ("selection", selection);
					instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.StageRetry 请求", (ReadOnlySpan<(string, object)>)buffer);
					val2 = Net.Instance.CallAsync((ERequestMessageId)28382, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CStageRetryRequest_003Ed__44>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerStageRetryResponse resp = (RoleTowerStageRetryResponse)val2.GetResult();
				result = RoleTowerModel.Instance.OnStageRetryResponse(resp);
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
	private struct _003CStageSettleRequest_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleTowerStageSettleRequest val = RoleTowerStageSettleRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23809, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CStageSettleRequest_003Ed__43>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerStageSettleResponse resp = (RoleTowerStageSettleResponse)val2.GetResult();
				RoleTowerModel.Instance.OnStageSettleResponse(resp);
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
	private struct _003CStepAdvancePrepare_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public RoleTowerController _003C_003E4__this;

		private RoleTowerModel _003Cmodel_003E5__2;

		private int _003CchallengeId_003E5__3;

		private int _003CstageId_003E5__4;

		private RoleTowerPrepareSelection _003Cselection_003E5__5;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerController roleTowerController = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = RoleTowerModel.Instance;
					_003CchallengeId_003E5__3 = _003Cmodel_003E5__2.GetActiveChallengeId();
					_003CstageId_003E5__4 = _003Cmodel_003E5__2.GetActiveStageId();
					RoleTowerStepAdvanceRequest val = RoleTowerStepAdvanceRequest.Create();
					val.PrepareStepPbData = _003Cmodel_003E5__2.BuildPrepareStepData();
					_003Cselection_003E5__5 = val.PrepareStepPbData.PrepareSelection.Clone();
					val2 = roleTowerController.StepAdvanceRequest(val).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStepAdvancePrepare_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val2.GetResult();
				if (result)
				{
					_003Cmodel_003E5__2.ApplyBattleSelection(_003CchallengeId_003E5__3, _003CstageId_003E5__4, _003Cselection_003E5__5);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003Cselection_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
			_003Cselection_003E5__5 = null;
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
	private struct _003CStepAdvanceRequest_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public RoleTowerStepAdvanceRequest request;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected Obj, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "[角色爬塔][阶段推进] StepAdvanceRequest", new ReadOnlySpan<(string, object)>(("当前阶段", (object)request.StepPbDataCase)));
					val = Net.Instance.CallAsync((ERequestMessageId)23562, (IMessage)(object)request, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CStepAdvanceRequest_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleTowerStepAdvanceResponse resp = (RoleTowerStepAdvanceResponse)val.GetResult();
				result = RoleTowerModel.Instance.OnStepAdvanceResponse(resp);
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

	private bool IsDataLoaded;

	private int PendingDataTableLoadCount;

	private readonly List<int> DataTableLoadHandles = new List<int>();

	private static RoleTowerController? _Instance;

	public static RoleTowerController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25704, (Action<IMessage, CallbackStatus>)HandleStepUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20667, (Action<IMessage, CallbackStatus>)HandleTimerDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19870, (Action<IMessage, CallbackStatus>)HandleTimerDurationUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)15085, (Action<IMessage, CallbackStatus>)HandleChallengeSettleNotify);
		Net.Instance.Register((ENotifyMessageId)23293, (Action<IMessage, CallbackStatus>)HandleRewardTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24764, (Action<IMessage, CallbackStatus>)HandleScoreTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)28517, (Action<IMessage, CallbackStatus>)HandleScoreUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)21751, (Action<IMessage, CallbackStatus>)HandleChallengeUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18236, (Action<IMessage, CallbackStatus>)HandleTokenUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)22389, (Action<IMessage, CallbackStatus>)HandleFloorSettleNotify);
		Net.Instance.Register((ENotifyMessageId)20373, (Action<IMessage, CallbackStatus>)HandleUnlockTokenUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26184, (Action<IMessage, CallbackStatus>)HandleDieNotify);
		Net.Instance.Register((ENotifyMessageId)23300, (Action<IMessage, CallbackStatus>)HandleItemUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25704);
		Net.Instance.UnRegister((ENotifyMessageId)20667);
		Net.Instance.UnRegister((ENotifyMessageId)19870);
		Net.Instance.UnRegister((ENotifyMessageId)15085);
		Net.Instance.UnRegister((ENotifyMessageId)23293);
		Net.Instance.UnRegister((ENotifyMessageId)24764);
		Net.Instance.UnRegister((ENotifyMessageId)28517);
		Net.Instance.UnRegister((ENotifyMessageId)21751);
		Net.Instance.UnRegister((ENotifyMessageId)18236);
		Net.Instance.UnRegister((ENotifyMessageId)22389);
		Net.Instance.UnRegister((ENotifyMessageId)20373);
		Net.Instance.UnRegister((ENotifyMessageId)26184);
		Net.Instance.UnRegister((ENotifyMessageId)23300);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.OnSetGameModeDataDone, (Action)OnSetGameModeDataDone);
		EventSystem.Instance.Add(EEventName.BattleUiAllRoleDataChanged, (Action)OnBattleAllRoleDataChanged);
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnSetGameModeDataDone, (Action)OnSetGameModeDataDone);
		EventSystem.Instance.Remove(EEventName.BattleUiAllRoleDataChanged, (Action)OnBattleAllRoleDataChanged);
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RoleTowerModel.Instance.RemountTokenButtonAsync());
	}

	private void OnRoleChangeEnd()
	{
		RoleTowerModel.Instance.FixMainRoleInSlots();
	}

	private void OnBattleAllRoleDataChanged()
	{
		RoleTowerModel.Instance.TrySwitchToMainRoleOnRetry();
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.LevelUpView, CheckCanOpenLevelUpView, "RoleTowerController.CheckCanOpenLevelUpView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.LevelUpView, CheckCanOpenLevelUpView);
	}

	private bool CheckCanOpenLevelUpView(EUiViewName viewName, object param)
	{
		return !RoleTowerModel.Instance.IsInRoleTowerDungeon();
	}

	private void OnSetGameModeDataDone()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (instanceDungeon.HasValue)
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 67)
			{
				LoadDataTables();
			}
		}
	}

	public void LoadDataTables()
	{
		if (IsDataLoaded)
		{
			return;
		}
		IsDataLoaded = true;
		DataTableLoadHandles.Clear();
		PendingDataTableLoadCount = RoleTowerModel.DataTableConfigs.Count;
		if (PendingDataTableLoadCount <= 0)
		{
			RegisterGameplayCommonFightDataTables();
			return;
		}
		foreach (IRoleTowerDataTableConfig dataTableConfig in RoleTowerModel.DataTableConfigs)
		{
			IRoleTowerDataTableConfig configCopy = dataTableConfig;
			int item = ResourceSystem.Instance.LoadAsync<UDataTable>(dataTableConfig.Path, (Action<UDataTable, string>)((UDataTable? asset, string _) =>
			{
				if (IsDataLoaded)
				{
					if (asset == null || !((UnrealObject)asset).IsValid())
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Path", configCopy.Path);
						buffer[1] = ("PropertyName", configCopy.PropertyName);
						instance.Error((ELogModule)35, (ELogAuthor)18, "[RoleTower] 3.8爬塔配置, 加载 Common 战斗表失败", (ReadOnlySpan<(string, object)>)buffer);
					}
					SetDataTable(configCopy.PropertyName, asset);
					if (--PendingDataTableLoadCount <= 0)
					{
						RegisterGameplayCommonFightDataTables();
					}
				}
			}), 100, "js_undefined");
			DataTableLoadHandles.Add(item);
		}
	}

	private void UnloadDataTables()
	{
		if (!IsDataLoaded)
		{
			return;
		}
		foreach (int dataTableLoadHandle in DataTableLoadHandles)
		{
			if (dataTableLoadHandle != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(dataTableLoadHandle);
			}
		}
		DataTableLoadHandles.Clear();
		PendingDataTableLoadCount = 0;
		GameplayCommonFightDataTables.SetGameplayCommonFightDataTables(null);
		foreach (IRoleTowerDataTableConfig dataTableConfig in RoleTowerModel.DataTableConfigs)
		{
			SetDataTable(dataTableConfig.PropertyName, null);
		}
		IsDataLoaded = false;
	}

	protected override bool OnLeaveLevel()
	{
		UnloadDataTables();
		return true;
	}

	protected override bool OnClear()
	{
		UnloadDataTables();
		RoleTowerModel.Instance.ResetStageRetryState();
		return true;
	}

	private void RegisterGameplayCommonFightDataTables()
	{
		RoleTowerModel instance = RoleTowerModel.Instance;
		GameplayCommonFightDataTables.SetGameplayCommonFightDataTables(new GameplayCommonFightDataTables
		{
			RoleSkillDataTable = instance.CommonSkillInfoDataTable,
			BulletDataTable = instance.CommonBulletDataTable,
			HitEffectDataTable = instance.CommonHitEffectDataTable
		});
	}

	private void SetDataTable(string propertyName, UDataTable? dataTable)
	{
		RoleTowerModel instance = RoleTowerModel.Instance;
		switch (propertyName)
		{
		case "CommonSkillInfoDataTable":
			instance.CommonSkillInfoDataTable = dataTable;
			break;
		case "CommonBulletDataTable":
			instance.CommonBulletDataTable = dataTable;
			break;
		case "CommonHitEffectDataTable":
			instance.CommonHitEffectDataTable = dataTable;
			break;
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		if (RoleTowerModel.Instance.IsInRoleTowerDungeon())
		{
			RoleTowerModel.Instance.OpenExitButtonView();
			RoleTowerModel.Instance.OpenTokenButton();
			RoleTowerModel.Instance.SetInBattle(inBattle: true);
			RoleTowerModel.Instance.TryShowLevelGuide();
			return;
		}
		RoleTowerModel.Instance.CloseExitButtonView();
		RoleTowerModel.Instance.CloseTokenButton();
		if (RoleTowerModel.Instance.ConsumeOpenActivityMainAfterLeave())
		{
			SplashScreenController.Instance.PushSplashScreenTask(new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
			{
				RoleTowerModel.Instance.OpenActivityMainView();
			}));
		}
	}

	public void RoleTowerFormationInputHandler(string actionName)
	{
		if (actionName == "切换角色4")
		{
			RoleTowerModel.Instance.TriggerTokenButton();
		}
		else
		{
			CooperationController.Instance.FormationInputHandler(actionName);
		}
	}

	private void HandleStepUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerStepUpdateNotify val = (RoleTowerStepUpdateNotify)(object)((msg is RoleTowerStepUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnStepUpdateNotify(val);
		}
	}

	private void HandleTimerDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerTimerDataUpdateNotify val = (RoleTowerTimerDataUpdateNotify)(object)((msg is RoleTowerTimerDataUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnTimerDataUpdateNotify(val);
		}
	}

	private void HandleTimerDurationUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerTimerDurationUpdateNotify val = (RoleTowerTimerDurationUpdateNotify)(object)((msg is RoleTowerTimerDurationUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnTimerDurationUpdateNotify(val);
		}
	}

	private void HandleChallengeSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerChallengeSettleNotify val = (RoleTowerChallengeSettleNotify)(object)((msg is RoleTowerChallengeSettleNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnChallengeSettleNotify(val);
		}
	}

	private void HandleScoreUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerScoreUpdateNotify val = (RoleTowerScoreUpdateNotify)(object)((msg is RoleTowerScoreUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnScoreUpdateNotify(val);
		}
	}

	private void HandleRewardTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerRewardTaskUpdateNotify val = (RoleTowerRewardTaskUpdateNotify)(object)((msg is RoleTowerRewardTaskUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnRewardTaskUpdateNotify(val);
		}
	}

	private void HandleScoreTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerScoreTaskUpdateNotify val = (RoleTowerScoreTaskUpdateNotify)(object)((msg is RoleTowerScoreTaskUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnScoreTaskUpdateNotify(val);
		}
	}

	private void HandleChallengeUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerChallengeUpdateNotify val = (RoleTowerChallengeUpdateNotify)(object)((msg is RoleTowerChallengeUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnChallengeUpdateNotify(val);
		}
	}

	private void HandleTokenUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerTokenUpdateNotify val = (RoleTowerTokenUpdateNotify)(object)((msg is RoleTowerTokenUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnTokenUpdateNotify(val);
		}
	}

	private void HandleFloorSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerFloorSettleNotify val = (RoleTowerFloorSettleNotify)(object)((msg is RoleTowerFloorSettleNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnFloorSettleNotify(val);
		}
	}

	private void HandleUnlockTokenUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerUnlockTokenUpdateNotify val = (RoleTowerUnlockTokenUpdateNotify)(object)((msg is RoleTowerUnlockTokenUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnUnlockTokenUpdateNotify(val);
		}
	}

	private void HandleDieNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerDieNotify val = (RoleTowerDieNotify)(object)((msg is RoleTowerDieNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnDieNotify(val);
		}
	}

	private void HandleItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		RoleTowerItemUpdateNotify val = (RoleTowerItemUpdateNotify)(object)((msg is RoleTowerItemUpdateNotify) ? msg : null);
		if (val != null)
		{
			RoleTowerModel.Instance.OnItemUpdateNotify(val);
		}
	}

	[AsyncStateMachine(typeof(_003CSaveDeleteRequest_003Ed__35))]
	public UniTask SaveDeleteRequest(int challengeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveDeleteRequest_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.challengeId = challengeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveDeleteRequest_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStepAdvanceRequest_003Ed__36))]
	public UniTask<bool> StepAdvanceRequest(RoleTowerStepAdvanceRequest request)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStepAdvanceRequest_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.request = request;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStepAdvanceRequest_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStepAdvancePrepare_003Ed__37))]
	public UniTask<bool> StepAdvancePrepare()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStepAdvancePrepare_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStepAdvancePrepare_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask<bool> StepAdvanceSettle()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerStepAdvanceRequest val = RoleTowerStepAdvanceRequest.Create();
		val.SettleStepPbData = RoleTowerSettleStepPbData.Create();
		return StepAdvanceRequest(val);
	}

	public UniTask<bool> StepAdvanceTeamUpgrade()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerStepAdvanceRequest val = RoleTowerStepAdvanceRequest.Create();
		val.TeamUpgradeStepPbData = RoleTowerTeamUpgradeStepPbData.Create();
		return StepAdvanceRequest(val);
	}

	public UniTask<bool> StepAdvanceLoadSubLevel()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerStepAdvanceRequest val = RoleTowerStepAdvanceRequest.Create();
		val.LoadSubLevelStepPbData = RoleTowerLoadSubLevelStepPbData.Create();
		return StepAdvanceRequest(val);
	}

	public void HandleLoadSubLevel(RoleTowerLoadSubLevelStepPbData? loadStep)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass41_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass41_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.loadStep = loadStep;
		if (CS_0024_003C_003E8__locals4.loadStep == null)
		{
			UniTaskExtensions.Forget<bool>(StepAdvanceLoadSubLevel());
			return;
		}
		AsyncTask task = new AsyncTask("RoleTowerSubLevelChangeTask", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass41_0._003C_003CHandleLoadSubLevel_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass41_0._003C_003CHandleLoadSubLevel_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass41_0._003C_003CHandleLoadSubLevel_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}

	private (string[] unloads, string[] newLoads) FilterSameSubLevel(RoleTowerLoadSubLevelStepPbData loadStep)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (string unLoadSubLevel in loadStep.UnLoadSubLevels)
		{
			if (!loadStep.LoadSubLevels.Contains(unLoadSubLevel))
			{
				list.Add(unLoadSubLevel);
			}
		}
		foreach (string loadSubLevel in loadStep.LoadSubLevels)
		{
			if (!loadStep.UnLoadSubLevels.Contains(loadSubLevel))
			{
				list2.Add(loadSubLevel);
			}
		}
		return (unloads: list.ToArray(), newLoads: list2.ToArray());
	}

	[AsyncStateMachine(typeof(_003CStageSettleRequest_003Ed__43))]
	public UniTask StageSettleRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CStageSettleRequest_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStageSettleRequest_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStageRetryRequest_003Ed__44))]
	public UniTask<bool> StageRetryRequest(int challengeId, RoleTowerPrepareSelection selection)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStageRetryRequest_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.challengeId = challengeId;
		obj.selection = selection;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStageRetryRequest_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChallengeSettleRequest_003Ed__45))]
	public UniTask ChallengeSettleRequest(int challengeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CChallengeSettleRequest_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.challengeId = challengeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChallengeSettleRequest_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRankRequest_003Ed__46))]
	public UniTask RankRequest(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRankRequest_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRankRequest_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAttributeQueryRequest_003Ed__47))]
	public UniTask AttributeQueryRequest(int challengeId, int roleId, bool useInitInstData = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CAttributeQueryRequest_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.challengeId = challengeId;
		obj.roleId = roleId;
		obj.useInitInstData = useInitInstData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAttributeQueryRequest_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRankRewardReceiveRequest_003Ed__48))]
	public UniTask RankRewardReceiveRequest(int[] challengeIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRankRewardReceiveRequest_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.challengeIds = challengeIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRankRewardReceiveRequest_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRewardTaskReceiveRequest_003Ed__49))]
	public UniTask RewardTaskReceiveRequest(int[] taskIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRewardTaskReceiveRequest_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.taskIds = taskIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRewardTaskReceiveRequest_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CScoreRewardReceiveRequest_003Ed__50))]
	public UniTask ScoreRewardReceiveRequest(int[] rewardIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CScoreRewardReceiveRequest_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.rewardIds = rewardIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScoreRewardReceiveRequest_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CConsumeItemRequest_003Ed__51))]
	public UniTask ConsumeItemRequest(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CConsumeItemRequest_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConsumeItemRequest_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static RoleTowerController GetOrCreateInstance()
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
		_Instance = new RoleTowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleTowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
