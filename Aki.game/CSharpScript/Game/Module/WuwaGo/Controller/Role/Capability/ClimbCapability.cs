using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

public class ClimbCapability : CapabilityBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGroundToWall_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ClimbCapability _003C_003E4__this;

		public WuWaGoGrid targetVerticalGrid;

		private WuWaGoGrid _003CstandGrid_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ClimbCapability climbCapability = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d6;
				}
				_003CstandGrid_003E5__2 = climbCapability.GetStandGrid();
				if (_003CstandGrid_003E5__2 == null || (int)_003CstandGrid_003E5__2.GridShape != 1)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "GroundToWall:当前不在H格", new ReadOnlySpan<(string, object)>(("standGridId", (object)_003CstandGrid_003E5__2?.Id)));
				}
				else if ((int)targetVerticalGrid.GridShape != 0)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "GroundToWall:目标不是V格", new ReadOnlySpan<(string, object)>(("gridId", (object)targetVerticalGrid.Id)));
				}
				else if (climbCapability.Role.IsActorValid())
				{
					bool flag = targetVerticalGrid.Coordinate.Z <= _003CstandGrid_003E5__2.Coordinate.Z;
					climbCapability.FaceTowardsWallNormal(targetVerticalGrid);
					EWuWaGoClimbMontage action = ((!flag) ? EWuWaGoClimbMontage.Ground2Wall_Up : EWuWaGoClimbMontage.Ground2Wall_Down);
					UAnimMontage roleClimbMontage = WuWaGoGlobal.GetRoleClimbMontage(climbCapability.Role.Type, action);
					if (roleClimbMontage != null)
					{
						climbCapability.EnterClimbIdle();
						UniTask val2 = WuWaGoUtil.PlayMontageWithRootMotion(climbCapability.Role, roleClimbMontage);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGroundToWall_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_01d6;
					}
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "GroundToWall:缺少montage", new ReadOnlySpan<(string, object)>(("type", (object)climbCapability.Role.Type)));
				}
				goto end_IL_000e;
				IL_01d6:
				val.GetResult();
				climbCapability.Role.SetStandGrid(targetVerticalGrid, _003CstandGrid_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstandGrid_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstandGrid_003E5__2 = null;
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
	private struct _003CMoveOnWall_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ClimbCapability _003C_003E4__this;

		public WuWaGoGrid targetVertical;

		private WuWaGoGrid _003CstandGrid_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ClimbCapability climbCapability = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0269;
				}
				_003CstandGrid_003E5__2 = climbCapability.GetStandGrid();
				if (_003CstandGrid_003E5__2 == null || (int)_003CstandGrid_003E5__2.GridShape != 0)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "MoveOnWall:当前不在V格", new ReadOnlySpan<(string, object)>(("standGridId", (object)_003CstandGrid_003E5__2?.Id)));
				}
				else if ((int)targetVertical.GridShape != 0)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "MoveOnWall:目标不是V格", new ReadOnlySpan<(string, object)>(("gridId", (object)targetVertical.Id)));
				}
				else if (climbCapability.Role.IsActorValid())
				{
					EWuWaGoClimbMontage? eWuWaGoClimbMontage = climbCapability.PickWallMoveAction(_003CstandGrid_003E5__2, targetVertical);
					if (!eWuWaGoClimbMontage.HasValue)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("from", ((object)_003CstandGrid_003E5__2.Coordinate).ToString());
						buffer[1] = ("to", ((object)targetVertical.Coordinate).ToString());
						instance.Warn((ELogModule)348, (ELogAuthor)19, "MoveOnWall:不支持的相邻关系（如拐角V）", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						UAnimMontage roleClimbMontage = WuWaGoGlobal.GetRoleClimbMontage(climbCapability.Role.Type, eWuWaGoClimbMontage.Value);
						if (roleClimbMontage != null)
						{
							climbCapability.EnterClimbIdle();
							UniTask val2 = WuWaGoUtil.PlayMontageWithRootMotion(climbCapability.Role, roleClimbMontage, EWuWaGoMontageWaitMode.Ended);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveOnWall_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_0269;
						}
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("type", climbCapability.Role.Type);
						buffer2[1] = ("action", eWuWaGoClimbMontage);
						instance2.Error((ELogModule)348, (ELogAuthor)19, "MoveOnWall:缺少montage", (ReadOnlySpan<(string, object)>)buffer2);
					}
				}
				goto end_IL_000e;
				IL_0269:
				val.GetResult();
				climbCapability.Role.SetStandGrid(targetVertical, _003CstandGrid_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstandGrid_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstandGrid_003E5__2 = null;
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
	private struct _003CWallToGround_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ClimbCapability _003C_003E4__this;

		public WuWaGoGrid targetHorizontalGrid;

		private WuWaGoGrid _003CstandGrid_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Invalid comparison between Unknown and I4
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ClimbCapability climbCapability = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c8;
				}
				_003CstandGrid_003E5__2 = climbCapability.GetStandGrid();
				if (_003CstandGrid_003E5__2 == null || (int)_003CstandGrid_003E5__2.GridShape != 0)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "WallToGround:当前不在V格", new ReadOnlySpan<(string, object)>(("standGridId", (object)_003CstandGrid_003E5__2?.Id)));
				}
				else if ((int)targetHorizontalGrid.GridShape != 1)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "WallToGround:目标不是H格", new ReadOnlySpan<(string, object)>(("gridId", (object)targetHorizontalGrid.Id)));
				}
				else if (climbCapability.Role.IsActorValid())
				{
					climbCapability.ExitClimbIdle();
					EWuWaGoClimbMontage action = ((targetHorizontalGrid.Coordinate.Z > _003CstandGrid_003E5__2.Coordinate.Z) ? EWuWaGoClimbMontage.Wall2Ground_Up : EWuWaGoClimbMontage.Wall2Ground_Down);
					UAnimMontage roleClimbMontage = WuWaGoGlobal.GetRoleClimbMontage(climbCapability.Role.Type, action);
					if (roleClimbMontage != null)
					{
						UniTask val2 = WuWaGoUtil.PlayMontageWithRootMotion(climbCapability.Role, roleClimbMontage);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWallToGround_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_01c8;
					}
					Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "WallToGround:缺少montage", new ReadOnlySpan<(string, object)>(("type", (object)climbCapability.Role.Type)));
				}
				goto end_IL_000e;
				IL_01c8:
				val.GetResult();
				UCharacterMovementComponent characterMovement = climbCapability.Role.CharacterMovement;
				if (characterMovement != null && ((UnrealObject)characterMovement).IsValid())
				{
					characterMovement.SetMovementMode((EMovementMode)1, (byte)0);
				}
				Vector coordinateWorldPositionForActor = climbCapability.GetCoordinateWorldPositionForActor(targetHorizontalGrid.Coordinate, bAdjustMeshZ: true);
				climbCapability.Role.SetActorWorldLocation(coordinateWorldPositionForActor);
				climbCapability.Role.SetStandGrid(targetHorizontalGrid, _003CstandGrid_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstandGrid_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstandGrid_003E5__2 = null;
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

	[StaticVariableRuleIgnore]
	private static readonly Rotator WorldRotationTemp = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator LocalRotationTemp = Rotator.Create();

	public ClimbCapability(WuWaGoRole role)
		: base(role)
	{
	}

	[AsyncStateMachine(typeof(_003CGroundToWall_003Ed__3))]
	public UniTask GroundToWall(WuWaGoGrid targetVerticalGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGroundToWall_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetVerticalGrid = targetVerticalGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGroundToWall_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWallToGround_003Ed__4))]
	public UniTask WallToGround(WuWaGoGrid targetHorizontalGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWallToGround_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetHorizontalGrid = targetHorizontalGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWallToGround_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveOnWall_003Ed__5))]
	public UniTask MoveOnWall(WuWaGoGrid targetVertical)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveOnWall_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetVertical = targetVertical;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveOnWall_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EnterClimbIdle()
	{
		UAnimInstance? actorAnimInstance = WuWaGoUtil.GetActorAnimInstance(Role, "EnterClimbIdle");
		UKuroAnimInstanceMonster val = (UKuroAnimInstanceMonster)(object)((actorAnimInstance is UKuroAnimInstanceMonster) ? actorAnimInstance : null);
		if (val != null)
		{
			val.bIdleThreeState = true;
			UCharacterMovementComponent characterMovement = Role.CharacterMovement;
			if (characterMovement != null)
			{
				characterMovement.SetMovementMode((EMovementMode)5, (byte)0);
			}
			Role.SetIsClimbing(value: true);
		}
	}

	public void ExitClimbIdle()
	{
		UAnimInstance? actorAnimInstance = WuWaGoUtil.GetActorAnimInstance(Role, "EnterClimbIdle");
		UKuroAnimInstanceMonster val = (UKuroAnimInstanceMonster)(object)((actorAnimInstance is UKuroAnimInstanceMonster) ? actorAnimInstance : null);
		if (val != null)
		{
			val.bIdleThreeState = false;
			UCharacterMovementComponent characterMovement = Role.CharacterMovement;
			if (characterMovement != null)
			{
				characterMovement.SetMovementMode((EMovementMode)1, (byte)0);
			}
			Role.SetIsClimbing(value: false);
		}
	}

	private WuWaGoGrid? GetStandGrid()
	{
		return WuWaGoModel.Instance.GetGridById(Role.StandGridId);
	}

	private void FaceTowardsWallNormal(WuWaGoGrid vGrid)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldLocation = Role.GetWorldLocation();
		if (worldLocation.HasValue)
		{
			IWallFrame wallFrame = vGrid.WallFrame;
			if (wallFrame == null)
			{
				Log.Instance.Error((ELogModule)348, (ELogAuthor)19, "FaceTowardsWallNormal:拿不到wallFrame", new ReadOnlySpan<(string, object)>(("vGrid", (object)((object)vGrid.Coordinate).ToString())));
				return;
			}
			Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
			int num = wallFrame.WallNormalX * wallFrame.OwnerSign;
			int num2 = wallFrame.WallNormalY * wallFrame.OwnerSign;
			Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, vGrid.Coordinate);
			Vector worldPositionByCoordinate2 = WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, Vector.Create(vGrid.Coordinate.X + (double)num, vGrid.Coordinate.Y + (double)num2, vGrid.Coordinate.Z));
			Vector targetWorldPosition = Vector.Create(worldLocation.Value.X + (worldPositionByCoordinate2.X - worldPositionByCoordinate.X), worldLocation.Value.Y + (worldPositionByCoordinate2.Y - worldPositionByCoordinate.Y), worldLocation.Value.Z);
			WuWaGoUtil.ComputeFaceTowardsRotations(Role, targetWorldPosition, originTransform, WorldRotationTemp, LocalRotationTemp);
			Role.SetActorWorldRotation(WorldRotationTemp);
			Role.SetRotator(LocalRotationTemp);
		}
	}

	private Vector GetCoordinateWorldPositionForActor(Vector gridCoordinate, bool bAdjustMeshZ)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(WuWaGoModel.Instance.GameData.OriginTransform, gridCoordinate);
		if (bAdjustMeshZ)
		{
			USkeletalMeshComponent? mesh = Role.Mesh;
			float num = ((mesh != null) ? ((USceneComponent)mesh).RelativeLocation.Z : 0f);
			worldPositionByCoordinate.Z -= (double)num;
		}
		return worldPositionByCoordinate;
	}

	private EWuWaGoClimbMontage? PickWallMoveAction(WuWaGoGrid fromV, WuWaGoGrid toV)
	{
		double num = toV.Coordinate.X - fromV.Coordinate.X;
		double num2 = toV.Coordinate.Y - fromV.Coordinate.Y;
		double num3 = toV.Coordinate.Z - fromV.Coordinate.Z;
		if (MathUtils.Instance.IsNearlyZero(num, (double?)null) && MathUtils.Instance.IsNearlyZero(num2, (double?)null) && !MathUtils.Instance.IsNearlyZero(num3, (double?)null))
		{
			return (num3 > 0.0) ? EWuWaGoClimbMontage.Up : EWuWaGoClimbMontage.Down;
		}
		if (MathUtils.Instance.IsNearlyZero(num3, (double?)null))
		{
			IWallFrame wallFrame = fromV.WallFrame;
			if (wallFrame == null)
			{
				return null;
			}
			int num4 = wallFrame.WallNormalX * wallFrame.OwnerSign;
			int num5 = -(wallFrame.WallNormalY * wallFrame.OwnerSign);
			int num6 = num4;
			double num7 = num * (double)num5 + num2 * (double)num6;
			if (MathUtils.Instance.IsNearlyZero(num7, (double?)null))
			{
				return null;
			}
			return (num7 > 0.0) ? EWuWaGoClimbMontage.Right : EWuWaGoClimbMontage.Left;
		}
		return null;
	}
}
