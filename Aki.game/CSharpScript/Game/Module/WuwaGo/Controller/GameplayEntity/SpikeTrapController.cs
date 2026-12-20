using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Controller.Role;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using CSharpScript.Game.Module.WuwaGo.Movement;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class SpikeTrapController : GameplayEntityControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public SpikeTrapController _003C_003E4__this;

		public int myToken;

		internal bool _003CPlaySinkOnRole_003Eb__0()
		{
			if (!_003C_003E4__this.IsDestroyed)
			{
				return myToken != _003C_003E4__this.SinkPresentationCancelToken;
			}
			return true;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecuteAction_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpikeTrapController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpikeTrapController spikeTrapController = _003C_003E4__this;
			try
			{
				Awaiter val;
				int? num2;
				WuWaGoBaseUnit value;
				switch (num)
				{
				default:
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0076;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0076;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0138:
					val.GetResult();
					goto end_IL_000e;
					IL_0076:
					val.GetResult();
					num2 = spikeTrapController.SpikeTrap.ConsumeEnterOccupantId();
					if (num2.HasValue && spikeTrapController.GameData.AllUnits.TryGetValue(num2.Value, out value) && value is WuWaGoRole wuWaGoRole)
					{
						UniTask val2;
						if (!spikeTrapController.SpikeTrap.OnStepped())
						{
							val2 = spikeTrapController.PlaySinkOnRole(wuWaGoRole, spikeTrapController.GetFirstSinkDepthCm(), FirstSinkDurationMs);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_0138;
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("trapId", spikeTrapController.Entity.Id);
						buffer[1] = ("targetId", wuWaGoRole.Id);
						instance.Info((ELogModule)351, (ELogAuthor)19, "地刺陷阱击杀", (ReadOnlySpan<(string, object)>)buffer);
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							spikeTrapController.PlaySinkOnRole(wuWaGoRole, FallSinkDepthCm, FallSinkDurationMs),
							spikeTrapController.TakeAttackOnRole(wuWaGoRole)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__14>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySinkOnRole_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpikeTrapController _003C_003E4__this;

		public WuWaGoRole role;

		public int depthCm;

		public int durationMs;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		private Vector _003CtargetWorldPosition_003E5__2;

		private Vector _003CstartWorldPosition_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpikeTrapController spikeTrapController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d3;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass17_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.myToken = spikeTrapController.SinkPresentationCancelToken;
				_003CtargetWorldPosition_003E5__2 = Vector.Create();
				if (spikeTrapController.TryResolveSinkTargetWorldPosition(role, depthCm, _003CtargetWorldPosition_003E5__2))
				{
					_003CstartWorldPosition_003E5__3 = Vector.Create((IVector)(object)role.GetWorldLocation());
					val = spikeTrapController.WaitSinkStartDelay(_003C_003E8__1.myToken).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaySinkOnRole_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				goto end_IL_000e;
				IL_01d3:
				val.GetResult();
				goto end_IL_000e;
				IL_00ef:
				if (val.GetResult())
				{
					val = new WuWaGoWorldMoveDriver(new WuWaGoWorldMoveDriverOptions
					{
						Targets = WuWaGoActorMoveHelper.BuildRoleMoveTargets(role),
						FromWorldPosition = _003CstartWorldPosition_003E5__3,
						ToWorldPosition = _003CtargetWorldPosition_003E5__2,
						DurationMs = durationMs,
						TickIntervalMs = SinkTickIntervalMs,
						SettleDurationMs = 0,
						ShouldAbort = () => _003C_003E8__1._003C_003E4__this.IsDestroyed || _003C_003E8__1.myToken != _003C_003E8__1._003C_003E4__this.SinkPresentationCancelToken,
						TimeStopPolicy = EWuWaGoTimeStopPolicy.Ignore
					}).Run().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaySinkOnRole_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_01d3;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtargetWorldPosition_003E5__2 = null;
				_003CstartWorldPosition_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtargetWorldPosition_003E5__2 = null;
			_003CstartWorldPosition_003E5__3 = null;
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
	private struct _003CTakeAttackOnRole_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoRole role;

		public SpikeTrapController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpikeTrapController spikeTrapController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				UAnimMontage deathMontage = (((int)role.Type == 0) ? WuWaGoGlobal.GetSpikeFallMontage() : null);
				WuWaGoRoleController roleController = spikeTrapController.GameMode.GetRoleController(role.Id);
				if (roleController != null)
				{
					UniTask val2 = roleController.TakeAttack(playBeHitAnim: false, deathMontage);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttackOnRole_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_009b;
				}
				goto end_IL_000e;
				IL_009b:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitSinkStartDelay_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SpikeTrapController _003C_003E4__this;

		public int expectedToken;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpikeTrapController spikeTrapController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num != 0)
				{
					CustomPromise<UniTaskVoid> promise = new CustomPromise<UniTaskVoid>();
					TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
					{
						//IL_0008: Unknown result type (might be due to invalid IL or missing references)
						//IL_000e: Unknown result type (might be due to invalid IL or missing references)
						promise.SetResult(default(UniTaskVoid));
					}), (float)SinkStartDelayMs, (Stat)null, (string)null, true, 1f);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CWaitSinkStartDelay_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = !spikeTrapController.IsDestroyed && expectedToken == spikeTrapController.SinkPresentationCancelToken;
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

	private static readonly int SinkStartDelayMs = 300;

	private static readonly int DefaultFirstSinkDepthCm = 40;

	private static readonly int FirstSinkDurationMs = 50;

	private static readonly int FallSinkDepthCm = 180;

	private static readonly int FallSinkDurationMs = 100;

	private static readonly int SinkTickIntervalMs = 20;

	private bool IsDestroyed;

	private int SinkPresentationCancelToken;

	private WuWaGoSpikeTrapEntity SpikeTrap => Entity as WuWaGoSpikeTrapEntity;

	public SpikeTrapController(WuWaGoGameplayEntityBase entity, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode)
		: base(entity, gameData, gameMode)
	{
	}

	protected override bool OnCreate()
	{
		if (!base.OnCreate())
		{
			return false;
		}
		IsDestroyed = false;
		int? num = GameData.GetGridById(Entity.StandGridId)?.OccupiedUnitId;
		SpikeTrap.ResetOccupantTrackingBaseline(num.GetValueOrDefault());
		RegisterAttachedGridMoveParticipant();
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		IsDestroyed = true;
		SinkPresentationCancelToken++;
		UnregisterAttachedGridMoveParticipant();
	}

	public override void OnRollbackRestore()
	{
		SinkPresentationCancelToken++;
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__14))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetFirstSinkDepthCm()
	{
		int? num = WuWaGoGlobal.Setting?.SpikeFallHeight;
		if (num.HasValue && num.GetValueOrDefault() > 0)
		{
			return num.Value;
		}
		return DefaultFirstSinkDepthCm;
	}

	[AsyncStateMachine(typeof(_003CTakeAttackOnRole_003Ed__16))]
	private UniTask TakeAttackOnRole(WuWaGoRole role)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTakeAttackOnRole_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.role = role;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTakeAttackOnRole_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySinkOnRole_003Ed__17))]
	private UniTask PlaySinkOnRole(WuWaGoRole role, int depthCm, int durationMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySinkOnRole_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.role = role;
		obj.depthCm = depthCm;
		obj.durationMs = durationMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySinkOnRole_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitSinkStartDelay_003Ed__18))]
	private UniTask<bool> WaitSinkStartDelay(int expectedToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitSinkStartDelay_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.expectedToken = expectedToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitSinkStartDelay_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryResolveSinkTargetWorldPosition(WuWaGoRole role, int depthCm, Vector @out)
	{
		WuWaGoGrid gridById = GameData.GetGridById(role.StandGridId);
		Transform originTransform = GameData.OriginTransform;
		if (gridById == null || originTransform == null || depthCm <= 0)
		{
			return false;
		}
		Vector val = Vector.Create();
		if (!TryResolveGridSurfaceNormalLocal(gridById, val))
		{
			return false;
		}
		Vector val2 = val.Multiply((double)(-depthCm), Vector.Create());
		Vector val3 = Vector.Create();
		originTransform.TransformVector(val2, val3);
		Vector.Create((IVector)(object)role.GetWorldLocation()).Addition(val3, @out);
		return true;
	}

	private bool TryResolveGridSurfaceNormalLocal(WuWaGoGrid grid, Vector @out)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		EGridShape gridShape = grid.GridShape;
		if ((int)gridShape != 0)
		{
			if ((int)gridShape == 1)
			{
				@out.DeepCopy(Vector.UpVectorProxy);
				return true;
			}
			return false;
		}
		if (grid.WallFrame == null)
		{
			return false;
		}
		@out.Set((double)(-grid.WallFrame.WallNormalX * grid.WallFrame.OwnerSign), (double)(-grid.WallFrame.WallNormalY * grid.WallFrame.OwnerSign), 0.0);
		return true;
	}
}
