using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Controller.Role;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class BowTrapController : GameplayEntityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecuteAction_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BowTrapController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BowTrapController bowTrapController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				int round = bowTrapController.GameData.Round;
				if (bowTrapController.BowTrap.CanShootInRound(round))
				{
					bowTrapController.BowTrap.MarkShotInRound(round);
					UniTask val2 = bowTrapController.PerformShoot();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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
	private struct _003CPerformShoot_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BowTrapController _003C_003E4__this;

		private IArrowShootResult _003CshootResult_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BowTrapController bowTrapController = _003C_003E4__this;
			try
			{
				UniTask val6;
				Awaiter val;
				switch (num)
				{
				default:
				{
					bowTrapController.BowTrap.SetState(EGameplayEntityState.Normal);
					bowTrapController.BowTrap.SetState(EGameplayEntityState.Activated);
					Vector direction = bowTrapController.BowTrap.Direction;
					Vector val2 = Vector.Create();
					Vector val3 = Vector.Create();
					val2.DeepCopy(bowTrapController.Entity.Coordinate);
					val3.DeepCopy(bowTrapController.Entity.Coordinate);
					WuWaGoUtil.RoundIfNotInteger((IVector)(object)val3);
					val2.Z -= 0.5;
					val3.Z--;
					Vector val4 = Vector.Create();
					_003CshootResult_003E5__2 = new ArrowShootResult
					{
						HitWall = false,
						TargetDistanceMeter = 20f
					};
					float gridSizeMeter = GetGridSizeMeter();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("trapId", bowTrapController.Entity.Id);
					buffer[1] = ("direction", direction);
					instance.Info((ELogModule)348, (ELogAuthor)19, "弓箭陷阱射击", (ReadOnlySpan<(string, object)>)buffer);
					Vector val5 = Vector.Create();
					for (int i = 0; i < 100; i++)
					{
						val5.DeepCopy(val3);
						val5.SubtractionEqual(val2);
						float num2 = (float)(val5.GetAbsMax() * (double)gridSizeMeter);
						if (num2 > 20f || bowTrapController.TryHitRoleAtPosition(val3, num2, _003CshootResult_003E5__2))
						{
							break;
						}
						if (bowTrapController.HasWallOnNextGrid(val3, direction, val4))
						{
							_003CshootResult_003E5__2.HitWall = true;
							_003CshootResult_003E5__2.TargetDistanceMeter = num2 + gridSizeMeter / 2f;
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
							buffer2[0] = ("trapId", bowTrapController.Entity.Id);
							buffer2[1] = ("wallPosition", val4);
							buffer2[2] = ("targetDistanceMeter", _003CshootResult_003E5__2.TargetDistanceMeter);
							instance2.Info((ELogModule)348, (ELogAuthor)19, "弓箭命中墙面", (ReadOnlySpan<(string, object)>)buffer2);
							break;
						}
						val3.AdditionEqual(direction);
					}
					if (_003CshootResult_003E5__2.HitRole != null)
					{
						val6 = bowTrapController.PlayArrowSequence(_003CshootResult_003E5__2.TargetDistanceMeter, shouldPlayHitEffect: true);
						val = val6.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformShoot_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_02db;
					}
					float arrowNoHitWaitMs = bowTrapController.GetArrowNoHitWaitMs(_003CshootResult_003E5__2.TargetDistanceMeter);
					UniTaskExtensions.Forget(bowTrapController.PlayArrowSequence(_003CshootResult_003E5__2.TargetDistanceMeter, _003CshootResult_003E5__2.HitWall));
					val6 = bowTrapController.WaitForNoHitPresentation(arrowNoHitWaitMs);
					val = val6.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformShoot_003Ed__16>(ref val, ref this);
						return;
					}
					break;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02db;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0348;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02db:
					val.GetResult();
					val6 = bowTrapController.TakeAttackOnRole(_003CshootResult_003E5__2.HitRole);
					val = val6.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformShoot_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0348;
					IL_0348:
					val.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CshootResult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CshootResult_003E5__2 = null;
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
	private struct _003CPlayArrowSequence_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BowTrapController _003C_003E4__this;

		public float targetDistanceMeter;

		public bool shouldPlayHitEffect;

		private int _003CmyToken_003E5__2;

		private SceneItemActorComponent _003CactorComp_003E5__3;

		private FGameplayTag _003Ctag_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BowTrapController bowTrapController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c9;
				}
				_003CmyToken_003E5__2 = bowTrapController.SequenceCancelToken;
				_003CactorComp_003E5__3 = bowTrapController.GetSceneItemActorComponent();
				if (_003CactorComp_003E5__3 != null)
				{
					int tagIdByName = GameplayTagUtils.GetTagIdByName(EGameplayEntityState.Completed.ToEnumString());
					if (tagIdByName == 0)
					{
						Log.Instance.Warn((ELogModule)348, (ELogAuthor)19, "弓箭陷阱射击Tag未配置", new ReadOnlySpan<(string, object)>(("tagName", (object)EGameplayEntityState.Completed)));
					}
					else
					{
						Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagIdByName);
						if (gameplayTagById.HasValue)
						{
							_003Ctag_003E5__4 = gameplayTagById.Value;
							_003CactorComp_003E5__3.PlayExtraEffect(_003Ctag_003E5__4, jumpToEnd: false);
							bowTrapController.ResetArrowTagActors(_003CactorComp_003E5__3, _003Ctag_003E5__4, hideAfterReset: false);
							_003CactorComp_003E5__3.PauseActiveTagSequence(_003Ctag_003E5__4);
							_003CactorComp_003E5__3.SetActiveTagSequencePlaybackProgress(_003Ctag_003E5__4, 0f);
							float arrowSequenceTargetProgress = bowTrapController.GetArrowSequenceTargetProgress(targetDistanceMeter);
							float arrowPresentationDurationMs = bowTrapController.GetArrowPresentationDurationMs(targetDistanceMeter);
							if (arrowPresentationDurationMs > 0f)
							{
								bowTrapController.ApplyArrowSequenceDurationOverride(_003CactorComp_003E5__3, _003Ctag_003E5__4);
								_003CactorComp_003E5__3.PlayActiveTagSequenceTo(_003Ctag_003E5__4, arrowSequenceTargetProgress);
								UniTask val2 = TimerSystem.Instance.Wait(arrowPresentationDurationMs, (Stat)null);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayArrowSequence_003Ed__21>(ref val, ref this);
									return;
								}
								goto IL_01c9;
							}
							goto IL_01d0;
						}
						Log.Instance.Warn((ELogModule)348, (ELogAuthor)19, "弓箭陷阱射击Tag未配置", new ReadOnlySpan<(string, object)>(("tagName", (object)EGameplayEntityState.Completed)));
					}
				}
				goto end_IL_000e;
				IL_01c9:
				val.GetResult();
				goto IL_01d0;
				IL_01d0:
				if (bowTrapController.IsDestroyed || _003CmyToken_003E5__2 != bowTrapController.SequenceCancelToken)
				{
					bowTrapController.CleanupArrowSequenceVisual();
				}
				else
				{
					if (shouldPlayHitEffect)
					{
						bowTrapController.PlayArrowEndEffect(_003CactorComp_003E5__3, _003Ctag_003E5__4);
					}
					_003CactorComp_003E5__3.StopExtraEffect(_003Ctag_003E5__4);
					bowTrapController.ResetArrowTagActors(_003CactorComp_003E5__3, _003Ctag_003E5__4, hideAfterReset: true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactorComp_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactorComp_003E5__3 = null;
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
	private struct _003CTakeAttackOnRole_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BowTrapController _003C_003E4__this;

		public WuWaGoRole role;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BowTrapController bowTrapController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				}
				WuWaGoRoleController roleController = bowTrapController.GameMode.GetRoleController(role.Id);
				if (roleController != null)
				{
					UniTask val2 = roleController.TakeAttack(playBeHitAnim: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttackOnRole_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0082;
				}
				goto end_IL_000e;
				IL_0082:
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
	private struct _003CWaitForNoHitPresentation_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float waitMs;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = TimerSystem.Instance.Wait(waitMs, (Stat)null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForNoHitPresentation_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private const int MAX_SHOOT_DISTANCE = 100;

	private const EGameplayEntityState ARROW_SEQUENCE_TAG_NAME = EGameplayEntityState.Completed;

	private const int ARROW_SEQUENCE_TOTAL_DISTANCE_METER = 20;

	private const int DEFAULT_BOW_DELAY_MS = 0;

	private const int DEFAULT_GRID_SIZE_METER = 3;

	private const int SECOND_TO_MILLISECOND = 1000;

	private const int CENTIMETER_TO_METER = 100;

	private bool IsDestroyed;

	private int SequenceCancelToken;

	private WuWaGoBowTrapEntity BowTrap => Entity as WuWaGoBowTrapEntity;

	public BowTrapController(WuWaGoGameplayEntityBase entity, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode)
		: base(entity, gameData, gameMode)
	{
	}

	protected override bool OnCreate()
	{
		if (!base.OnCreate())
		{
			return false;
		}
		RegisterAttachedGridMoveParticipant();
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UnregisterAttachedGridMoveParticipant();
		IsDestroyed = true;
		CleanupArrowSequenceVisual();
	}

	public override void OnRollbackRestore()
	{
		SequenceCancelToken++;
		CleanupArrowSequenceVisual();
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__15))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPerformShoot_003Ed__16))]
	private UniTask PerformShoot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformShoot_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformShoot_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool HasWallOnNextGrid(Vector currentPos, Vector direction, Vector wallCheckPos)
	{
		currentPos.Addition(direction, wallCheckPos);
		wallCheckPos.Z++;
		return GameData.GetGrid(wallCheckPos) != null;
	}

	private bool TryHitRoleAtPosition(Vector checkPos, float targetDistanceMeter, IArrowShootResult shootResult)
	{
		WuWaGoGrid grid = GameData.GetGrid(checkPos);
		if (grid == null)
		{
			return false;
		}
		if (!grid.IsOccupied)
		{
			return false;
		}
		if (!GameData.AllUnits.TryGetValue(grid.OccupiedUnitId, out WuWaGoBaseUnit value) || !(value is WuWaGoRole wuWaGoRole))
		{
			return false;
		}
		shootResult.HitRole = wuWaGoRole;
		shootResult.TargetDistanceMeter = targetDistanceMeter;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("trapId", Entity.Id);
		buffer[1] = ("targetId", wuWaGoRole.Id);
		buffer[2] = ("position", checkPos);
		buffer[3] = ("targetDistanceMeter", shootResult.TargetDistanceMeter);
		instance.Info((ELogModule)348, (ELogAuthor)19, "弓箭命中目标", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	[AsyncStateMachine(typeof(_003CTakeAttackOnRole_003Ed__19))]
	private UniTask TakeAttackOnRole(WuWaGoRole role)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTakeAttackOnRole_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.role = role;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTakeAttackOnRole_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForNoHitPresentation_003Ed__20))]
	private UniTask WaitForNoHitPresentation(float waitMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForNoHitPresentation_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.waitMs = waitMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForNoHitPresentation_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayArrowSequence_003Ed__21))]
	private UniTask PlayArrowSequence(float targetDistanceMeter, bool shouldPlayHitEffect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayArrowSequence_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetDistanceMeter = targetDistanceMeter;
		obj.shouldPlayHitEffect = shouldPlayHitEffect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayArrowSequence_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static float GetGridSizeMeter()
	{
		int? num = WuWaGoGlobal.Setting?.SingleGridSize;
		bool flag;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				flag = false;
				goto IL_003c;
			}
		}
		flag = true;
		goto IL_003c;
		IL_003c:
		if (flag)
		{
			return 3f;
		}
		return (float)num.Value * 0.01f;
	}

	private float GetArrowNoHitWaitMs(float targetDistanceMeter)
	{
		int? num = WuWaGoGlobal.Setting?.ArrowNoHitWaitMs;
		if (num.HasValue && num.GetValueOrDefault() > 0)
		{
			return num.Value;
		}
		return GetArrowPresentationDurationMs(targetDistanceMeter);
	}

	private float GetArrowPresentationDurationMs(float targetDistanceMeter)
	{
		return GetBowDelayMs() + GetBowFlyDurationMs(targetDistanceMeter);
	}

	private float GetBowDelayMs()
	{
		int? num = WuWaGoGlobal.Setting?.BowDelayMs;
		if (num.HasValue && num.GetValueOrDefault() >= 0 && float.IsFinite(num.Value))
		{
			return (float)num.Value / WuWaGoUtil.GetMontagePlayRate();
		}
		return 0f;
	}

	private float GetBowFlyDurationMs(float targetDistanceMeter)
	{
		float num = Math.Max(targetDistanceMeter, 0f);
		if (num <= 0f)
		{
			return 0f;
		}
		int? num2 = WuWaGoGlobal.Setting?.BowFlySpeed;
		if (num2.HasValue && num2.GetValueOrDefault() > 0 && float.IsFinite(num2.Value))
		{
			return num * 100f / ((float)num2.Value * WuWaGoUtil.GetMontagePlayRate()) * 1000f;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("trapId", Entity.Id);
		buffer[1] = ("targetDistanceMeter", num);
		buffer[2] = ("flySpeed", num2);
		instance.Warn((ELogModule)348, (ELogAuthor)19, "弓箭陷阱飞行速度未配置，飞行时长使用0兜底", (ReadOnlySpan<(string, object)>)buffer);
		return 0f;
	}

	private SceneItemActorComponent? GetSceneItemActorComponent()
	{
		EntityHandle? entityHandle = BowTrap.EntityHandle;
		if (entityHandle == null)
		{
			return null;
		}
		WorldEntity? entity = entityHandle.Entity;
		if (entity == null)
		{
			return null;
		}
		return ((Entity)entity).GetComponent<SceneItemActorComponent>();
	}

	private float GetArrowSequenceTargetProgress(float targetDistanceMeter)
	{
		return Math.Min(Math.Max(targetDistanceMeter / 20f, 0f), 1f);
	}

	private void ApplyArrowSequenceDurationOverride(SceneItemActorComponent actorComp, FGameplayTag tag)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		double? activeTagSequenceDurationTime = actorComp.GetActiveTagSequenceDurationTime(tag);
		if (activeTagSequenceDurationTime <= 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("trapId", Entity.Id);
			buffer[1] = ("tagName", EGameplayEntityState.Completed);
			instance.Warn((ELogModule)348, (ELogAuthor)19, "弓箭陷阱无法获取Sequence时长，使用默认播放速率兜底", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			actorComp.SetActiveTagSequenceDurationTime(tag, (float)(activeTagSequenceDurationTime / (double)WuWaGoUtil.GetMontagePlayRate()).Value);
		}
	}

	private void PlayArrowEndEffect(SceneItemActorComponent actorComp, FGameplayTag tag)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		BP_WuWaGo_C? setting = WuWaGoGlobal.Setting;
		string text = ((setting != null) ? ((FSoftObjectPtr)setting.BowHitFx).ToAssetPathName() : null);
		if (text != null && !StringUtils.IsBlank(text))
		{
			AActor firstValidArrowActor = GetFirstValidArrowActor(actorComp, tag);
			if (firstValidArrowActor != null)
			{
				EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(firstValidArrowActor.D_GetTransform()), text, "WuWaGo.BowTrap.ArrowEnd", new EffectContext(null, (UObject?)(object)firstValidArrowActor));
			}
		}
	}

	private AActor? GetFirstValidArrowActor(SceneItemActorComponent actorComp, FGameplayTag tag)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TArray<AActor> refActorsInSceneInteractionByTag = actorComp.GetRefActorsInSceneInteractionByTag(tag);
		if (refActorsInSceneInteractionByTag == null)
		{
			return null;
		}
		int i = 0;
		for (int num = refActorsInSceneInteractionByTag.Num(); i < num; i++)
		{
			AActor val = refActorsInSceneInteractionByTag.Get(i);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				return val;
			}
		}
		return null;
	}

	private void CleanupArrowSequenceVisual()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent sceneItemActorComponent = GetSceneItemActorComponent();
		if (sceneItemActorComponent == null)
		{
			return;
		}
		int tagIdByName = GameplayTagUtils.GetTagIdByName(EGameplayEntityState.Completed.ToEnumString());
		if (tagIdByName != 0)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagIdByName);
			if (gameplayTagById.HasValue)
			{
				FGameplayTag value = gameplayTagById.Value;
				sceneItemActorComponent.StopExtraEffect(value);
				ResetArrowTagActors(sceneItemActorComponent, value, hideAfterReset: true);
			}
		}
	}

	private void ResetArrowTagActors(SceneItemActorComponent actorComp, FGameplayTag tag, bool hideAfterReset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		TArray<AActor> refActorsInSceneInteractionByTag = actorComp.GetRefActorsInSceneInteractionByTag(tag);
		if (refActorsInSceneInteractionByTag == null)
		{
			return;
		}
		int i = 0;
		for (int num = refActorsInSceneInteractionByTag.Num(); i < num; i++)
		{
			AActor val = refActorsInSceneInteractionByTag.Get(i);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				Nullable actorInSceneInteractionOriginalRelTransform = actorComp.GetActorInSceneInteractionOriginalRelTransform(val);
				if (actorInSceneInteractionOriginalRelTransform.HasValue)
				{
					FTransformDouble value = actorInSceneInteractionOriginalRelTransform.Value;
					val.D_K2_SetActorRelativeLocation(value.GetLocation(), false, ref WorldGlobal.SweepHitResult, false);
					value = actorInSceneInteractionOriginalRelTransform.Value;
					val.K2_SetActorRelativeRotation(value.Rotator(), false, ref WorldGlobal.SweepHitResult, false);
				}
				val.SetActorHiddenInGame(hideAfterReset);
				val.SetActorEnableCollision(!hideAfterReset);
			}
		}
	}
}
