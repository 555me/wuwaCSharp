using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

public class MoveCapability : CapabilityBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveActorToWorldPosition_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MoveCapability _003C_003E4__this;

		public Vector targetWorldPosition;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveCapability moveCapability = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (moveCapability.Role.IsActorValid())
				{
					moveCapability.FaceActorTowardsWorldPosition(targetWorldPosition);
					if (HasKuroAnimInstance(moveCapability.Role))
					{
						val = moveCapability.PerformMoveAnim(targetWorldPosition).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMoveActorToWorldPosition_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_0099;
					}
					goto IL_00a6;
				}
				result = false;
				goto end_IL_000e;
				IL_0099:
				if (val.GetResult())
				{
					goto IL_00a6;
				}
				result = false;
				goto end_IL_000e;
				IL_00a6:
				moveCapability.Role.SetActorWorldLocation(targetWorldPosition);
				result = true;
				end_IL_000e:;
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
	private struct _003CMoveActorVisuallyTowardsAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveCapability _003C_003E4__this;

		public float maxStepDistance;

		public Vector targetWorldPosition;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveCapability moveCapability = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				}
				if (moveCapability.Role.IsActorValid() && !(maxStepDistance <= 0f))
				{
					Nullable worldLocation = moveCapability.Role.GetWorldLocation();
					if (worldLocation.HasValue)
					{
						FVectorDouble value = worldLocation.Value;
						double num2 = targetWorldPosition.X - value.X;
						double num3 = targetWorldPosition.Y - value.Y;
						double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
						if (!(num4 < 5.0))
						{
							double num5 = Math.Min(maxStepDistance, num4);
							Vector val2 = Vector.Create();
							val2.Set(value.X + num2 / num4 * num5, value.Y + num3 / num4 * num5, value.Z);
							val = moveCapability.MoveActorToWorldPosition(val2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMoveActorVisuallyTowardsAsync_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_013d;
						}
					}
				}
				goto end_IL_000e;
				IL_013d:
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
	private struct _003CMoveToGrid_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveCapability _003C_003E4__this;

		public WuWaGoGrid grid;

		private WuWaGoModel _003CwuWaGoModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveCapability moveCapability = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020e;
				}
				if (moveCapability.Role.IsActorValid() && grid != null)
				{
					if (!grid.IsOccupied || grid.OccupiedUnitId == moveCapability.Role.Id)
					{
						_003CwuWaGoModel_003E5__2 = WuWaGoModel.Instance;
						Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(_003CwuWaGoModel_003E5__2.GameData.OriginTransform, grid.Coordinate);
						double z = worldPositionByCoordinate.Z;
						USkeletalMeshComponent? mesh = moveCapability.Role.Mesh;
						worldPositionByCoordinate.Z = z - (double)((mesh != null) ? ((USceneComponent)mesh).RelativeLocation.Z : 0f);
						if (moveCapability.Role is WuWaGoMainControlRole)
						{
							string text = AudioSystem.Instance.parseAudioEventPath("play_interact_waves_go_move");
							UObject actorAsObject = moveCapability.Role.GetActorAsObject();
							if (text != null)
							{
								AActor val2 = (AActor)(object)((actorAsObject is AActor) ? actorAsObject : null);
								if (val2 != null && ((UnrealObject)val2).IsValid())
								{
									AudioSystem.Instance.PostEvent(text, val2, (Nullable)null);
								}
							}
						}
						val = moveCapability.MoveActorToWorldPosition(worldPositionByCoordinate).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMoveToGrid_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_020e;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("roleId", moveCapability.Role.Id);
					buffer[1] = ("gridId", grid.Id);
					buffer[2] = ("occupiedUnitId", grid.OccupiedUnitId);
					instance.Error((ELogModule)351, (ELogAuthor)19, "MoveToGrid：目标格已被占据，无法移动", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_020e:
				val.GetResult();
				WuWaGoGrid gridById = _003CwuWaGoModel_003E5__2.GetGridById(moveCapability.Role.StandGridId);
				moveCapability.Role.SetStandGrid(grid, gridById);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CwuWaGoModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CwuWaGoModel_003E5__2 = null;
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
	private struct _003CMoveToWorldPosition_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveCapability _003C_003E4__this;

		public Vector targetWorldPosition;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveCapability moveCapability = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (moveCapability.Role.IsActorValid())
				{
					Vector val2 = Vector.Create((IVector)(object)targetWorldPosition);
					val = moveCapability.MoveActorToWorldPosition(val2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMoveToWorldPosition_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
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
	private struct _003CPerformMoveAnim_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MoveCapability _003C_003E4__this;

		public Vector targetLocation;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveCapability moveCapability = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				Nullable worldLocation = moveCapability.Role.GetWorldLocation();
				if (!worldLocation.HasValue)
				{
					result = false;
				}
				else
				{
					UCharacterMovementComponent characterMovement = moveCapability.Role.CharacterMovement;
					float characterMoveSpeed = moveCapability.GetCharacterMoveSpeed(characterMovement);
					double num2 = Vector.Create((IVector)(object)worldLocation).Subtraction(targetLocation, Vector.Create()).Size();
					if (!(num2 <= 5.0))
					{
						double num3 = num2 / (double)characterMoveSpeed * 1000.0;
						double num4 = Math.Max(40.0, num3 * 1.5 + 60.0);
						val = new MoveTickDriver(moveCapability.Role, targetLocation, characterMoveSpeed, (float)num4).Run().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPerformMoveAnim_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0122;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_0122:
				result = val.GetResult();
				end_IL_000e:;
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

	private const int ARRIVE_TOLERANCE = 5;

	private const int FALLBACK_WALK_SPEED = 200;

	private const int TICK_INTERVAL_MS = 20;

	private const int SETTLE_DURATION_MS = 60;

	private const float SAFE_TIMEOUT_RATIO = 1.5f;

	private const string MAIN_CONTROL_MOVE_AUDIO_KEY = "play_interact_waves_go_move";

	[StaticVariableRuleIgnore]
	private static readonly Rotator WorldRotationTemp = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator LocalRotationTemp = Rotator.Create();

	public MoveCapability(WuWaGoRole role)
		: base(role)
	{
	}

	[AsyncStateMachine(typeof(_003CMoveToGrid_003Ed__9))]
	public UniTask MoveToGrid(WuWaGoGrid? grid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveToGrid_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.grid = grid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveToGrid_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveToWorldPosition_003Ed__10))]
	public UniTask MoveToWorldPosition(Vector targetWorldPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveToWorldPosition_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetWorldPosition = targetWorldPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveToWorldPosition_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveActorVisuallyTowardsAsync_003Ed__11))]
	public UniTask MoveActorVisuallyTowardsAsync(Vector targetWorldPosition, float maxStepDistance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveActorVisuallyTowardsAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetWorldPosition = targetWorldPosition;
		obj.maxStepDistance = maxStepDistance;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveActorVisuallyTowardsAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FaceTowardsGrid(WuWaGoGrid? grid)
	{
		if (Role.IsActorValid() && grid != null)
		{
			Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(WuWaGoModel.Instance.GameData.OriginTransform, grid.Coordinate);
			FaceActorTowardsWorldPosition(worldPositionByCoordinate);
		}
	}

	[AsyncStateMachine(typeof(_003CMoveActorToWorldPosition_003Ed__13))]
	private UniTask<bool> MoveActorToWorldPosition(Vector targetWorldPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveActorToWorldPosition_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.targetWorldPosition = targetWorldPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveActorToWorldPosition_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FaceActorTowardsWorldPosition(Vector targetWorldPosition)
	{
		if (Role.IsActorValid())
		{
			Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
			WuWaGoUtil.ComputeFaceTowardsRotations(Role, targetWorldPosition, originTransform, WorldRotationTemp, LocalRotationTemp);
			Role.SetActorWorldRotation(WorldRotationTemp);
			Role.SetRotator(LocalRotationTemp);
		}
	}

	private static bool HasKuroAnimInstance(WuWaGoRole role)
	{
		UKuroAnimInstanceChar? animInstance = role.GetAnimInstance();
		return ((animInstance != null) ? animInstance.LogicParams : null) != null;
	}

	[AsyncStateMachine(typeof(_003CPerformMoveAnim_003Ed__16))]
	private UniTask<bool> PerformMoveAnim(Vector targetLocation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformMoveAnim_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.targetLocation = targetLocation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformMoveAnim_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private float GetCharacterMoveSpeed(UCharacterMovementComponent? charMove)
	{
		int? num = WuWaGoGlobal.Setting?.CharacterMoveSpeed;
		if (num.HasValue && num.GetValueOrDefault() > 0)
		{
			return num.Value;
		}
		float? num2 = ((charMove != null) ? new float?(charMove.MaxWalkSpeed) : ((float?)null));
		if (num2.HasValue && num2.GetValueOrDefault() > 0f)
		{
			return charMove.MaxWalkSpeed;
		}
		return 200f;
	}
}
