using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Model.Role;

public abstract class WuWaGoRole(EWuWaGoRoleType type, Vector coordinate, Rotator rotator) : WuWaGoBaseUnit(coordinate, rotator)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyPetrifyMaterial_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoRole _003C_003E4__this;

		public BP_WuWaGo_C setting;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRole wuWaGoRole = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012a;
				}
				CharRenderingComponent charRenderingComponent = wuWaGoRole.ActorInner?.CharRenderingComponent;
				if (charRenderingComponent != null && ((UnrealObject)charRenderingComponent).IsValid())
				{
					double num2 = 0.0;
					PD_CharacterControllerData_C[] array = new PD_CharacterControllerData_C[2] { setting.PetrifyDissolveEffect_0, setting.PetrifyDissolveEffect_1 };
					foreach (PD_CharacterControllerData_C pD_CharacterControllerData_C in array)
					{
						if (pD_CharacterControllerData_C != null)
						{
							int num3 = charRenderingComponent.AddMaterialControllerData((UObject?)(object)pD_CharacterControllerData_C);
							if (num3 >= 0)
							{
								SMaterialControllerLoopTime loopTime = pD_CharacterControllerData_C.LoopTime;
								wuWaGoRole.PetrifyMaterialHandles[num3] = loopTime.End;
								float num4 = loopTime.Start + loopTime.Loop;
								num2 = Math.Max(num2, num4);
							}
						}
					}
					UniTask val2 = DelayAsync((float)num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyPetrifyMaterial_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_012a;
				}
				goto end_IL_000e;
				IL_012a:
				val.GetResult();
				TsBaseCharacter? actorInner = wuWaGoRole.ActorInner;
				USkeletalMeshComponent val3 = ((actorInner != null) ? ((ACharacter)actorInner).Mesh : null);
				if (val3 != null && ((UnrealObject)val3).IsValid())
				{
					val3.bPauseAnims = true;
				}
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
	private struct _003CCreate_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoRole _003C_003E4__this;

		private Vector _003CinitPosition_003E5__2;

		private Awaiter<TsBaseCharacter?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRole wuWaGoRole = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<TsBaseCharacter> val;
				if (num != 0)
				{
					WuWaGoGameData gameData = WuWaGoModel.Instance.GameData;
					_003CinitPosition_003E5__2 = WuWaGoUtil.GetWorldPositionByCoordinate(gameData.OriginTransform, wuWaGoRole.Coordinate);
					Rotator worldRotator = WuWaGoUtil.GetWorldRotator(gameData.OriginTransform, wuWaGoRole.Rotator);
					val = WuWaGoFactory.CreateRole(wuWaGoRole.Type, _003CinitPosition_003E5__2, worldRotator).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TsBaseCharacter>, _003CCreate_003Ed__34>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TsBaseCharacter result = val.GetResult();
				if (result == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("type", wuWaGoRole.Type);
					buffer[1] = ("id", wuWaGoRole.Id);
					buffer[2] = ("InitPosition", _003CinitPosition_003E5__2);
					instance.Error((ELogModule)348, (ELogAuthor)19, "创建角色失败", (ReadOnlySpan<(string, object)>)buffer);
					result2 = false;
				}
				else
				{
					wuWaGoRole.ActorInner = result;
					UCharacterMovementComponent characterMovement = ((ACharacter)result).CharacterMovement;
					if (characterMovement != null && ((UnrealObject)characterMovement).IsValid())
					{
						((ACharacter)result).CharacterMovement.bKuroStopUpdateBasedMovement = true;
					}
					result2 = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinitPosition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinitPosition_003E5__2 = null;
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
	private struct _003CDelayAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float ms;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (!(ms <= 0f))
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
					{
						promise.TrySetResult();
					}), Math.Max(ms, 20f), (Stat)null, (string)null, false, 1f);
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDelayAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00b8;
				}
				goto end_IL_0007;
				IL_00b8:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPetrifyDissolve_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoRole _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRole wuWaGoRole = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (wuWaGoRole.PetrifyMaterialHandles.Count != 0)
				{
					CharRenderingComponent charRenderingComponent = wuWaGoRole.ActorInner?.CharRenderingComponent;
					if (charRenderingComponent != null && ((UnrealObject)charRenderingComponent).IsValid())
					{
						double num2 = 0.0;
						Dictionary<int, double>.Enumerator enumerator = wuWaGoRole.PetrifyMaterialHandles.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								var (handle, val2) = enumerator.Current;
								charRenderingComponent.RemoveMaterialControllerDataWithEnding(handle);
								num2 = Math.Max(num2, val2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						wuWaGoRole.PetrifyMaterialHandles.Clear();
						UniTask val3 = DelayAsync((float)num2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPetrifyDissolve_003Ed__39>(ref val, ref this);
							return;
						}
						goto IL_0115;
					}
					goto IL_011c;
				}
				goto end_IL_000e;
				IL_0115:
				val.GetResult();
				goto IL_011c;
				IL_011c:
				TsBaseCharacter? actorInner = wuWaGoRole.ActorInner;
				USkeletalMeshComponent val4 = ((actorInner != null) ? ((ACharacter)actorInner).Mesh : null);
				if (val4 != null && ((UnrealObject)val4).IsValid())
				{
					val4.bPauseAnims = false;
				}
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

	private readonly HashSet<WuWaGoRoleStandGridChangedListener> StandGridChangedListeners = new HashSet<WuWaGoRoleStandGridChangedListener>();

	private readonly List<int> MaterialHandlesInner = new List<int>();

	private readonly Dictionary<int, double> PetrifyMaterialHandles = new Dictionary<int, double>();

	protected TsBaseCharacter? ActorInner;

	public readonly EWuWaGoRoleType Type = type;

	public USkeletalMeshComponent? Mesh
	{
		get
		{
			TsBaseCharacter? actorInner = ActorInner;
			if (actorInner == null)
			{
				return null;
			}
			return ((ACharacter)actorInner).Mesh;
		}
	}

	public UCharacterMovementComponent? CharacterMovement
	{
		get
		{
			TsBaseCharacter? actorInner = ActorInner;
			if (actorInner == null)
			{
				return null;
			}
			return ((ACharacter)actorInner).CharacterMovement;
		}
	}

	public int Hp { get; private set; } = 1;

	public bool IsClimbing { get; private set; }

	public bool IsDead => Hp == 0;

	public bool IsMonster
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)Type > 0;
		}
	}

	public int StandGridId { get; private set; }

	protected override AActor? GetActorRaw()
	{
		return (AActor?)(object)ActorInner;
	}

	public UKuroAnimInstanceChar? GetAnimInstance()
	{
		TsBaseCharacter? actorInner = ActorInner;
		object obj;
		if (actorInner == null)
		{
			obj = null;
		}
		else
		{
			USkeletalMeshComponent mesh = ((ACharacter)actorInner).Mesh;
			obj = ((mesh != null) ? mesh.GetAnimInstance() : null);
		}
		return (UKuroAnimInstanceChar?)((obj is UKuroAnimInstanceChar) ? obj : null);
	}

	public void SetAnimRootMotionTranslationScale(float scale)
	{
		TsBaseCharacter? actorInner = ActorInner;
		if (actorInner != null)
		{
			((ACharacter)actorInner).SetAnimRootMotionTranslationScale(scale);
		}
	}

	public float GetCapsuleHalfHeight()
	{
		TsBaseCharacter? actorInner = ActorInner;
		UCapsuleComponent val = ((actorInner != null) ? ((ACharacter)actorInner).CapsuleComponent : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return 0f;
		}
		return val.GetScaledCapsuleHalfHeight();
	}

	public bool GetActorEnableCollision()
	{
		TsBaseCharacter? actorInner = ActorInner;
		if (actorInner == null)
		{
			return false;
		}
		return ((AActor)actorInner).GetActorEnableCollision();
	}

	public void SetActorEnableCollision(bool enable)
	{
		TsBaseCharacter? actorInner = ActorInner;
		if (actorInner != null)
		{
			((AActor)actorInner).SetActorEnableCollision(enable);
		}
	}

	public void RegisterAttackHitListener(Action listener)
	{
		WuWaGoFactory.RegisterAttackHitListener((AActor?)(object)ActorInner, listener);
	}

	public void UnregisterAttackHitListener()
	{
		WuWaGoFactory.UnregisterAttackHitListener((AActor?)(object)ActorInner);
	}

	[AsyncStateMachine(typeof(_003CCreate_003Ed__34))]
	public UniTask<bool> Create()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreate_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreate_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Destroy()
	{
		ClearMaterialHandles();
		WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(StandGridId);
		gridById?.SetOccupiedUnit();
		StandGridId = 0;
		NotifyStandGridChanged(gridById, null);
		TsBaseCharacter? actorInner = ActorInner;
		if (actorInner != null && ((UnrealObject)actorInner).IsValid())
		{
			WuWaGoFactory.DestroyRole((AActor)(object)ActorInner);
		}
		ActorInner = null;
		StandGridChangedListeners.Clear();
		Hp = 1;
	}

	public void AddMaterialHandle(int handle)
	{
		MaterialHandlesInner.Add(handle);
	}

	public void ClearMaterialHandles()
	{
		if (MaterialHandlesInner.Count == 0)
		{
			return;
		}
		CharRenderingComponent charRenderingComponent = ActorInner?.CharRenderingComponent;
		if (charRenderingComponent != null && ((UnrealObject)charRenderingComponent).IsValid())
		{
			foreach (int item in MaterialHandlesInner)
			{
				charRenderingComponent.RemoveMaterialControllerData(item);
			}
			foreach (var (handle, _) in PetrifyMaterialHandles)
			{
				charRenderingComponent.RemoveMaterialControllerData(handle);
			}
		}
		MaterialHandlesInner.Clear();
		PetrifyMaterialHandles.Clear();
	}

	[AsyncStateMachine(typeof(_003CApplyPetrifyMaterial_003Ed__38))]
	public UniTask ApplyPetrifyMaterial(BP_WuWaGo_C setting)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyPetrifyMaterial_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.setting = setting;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyPetrifyMaterial_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPetrifyDissolve_003Ed__39))]
	public UniTask PlayPetrifyDissolve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPetrifyDissolve_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPetrifyDissolve_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDelayAsync_003Ed__40))]
	private static UniTask DelayAsync(float ms)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDelayAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.ms = ms;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDelayAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new RoleRollbackCapture<WuWaGoRole>(this);
	}

	public void SetStandGrid(WuWaGoGrid? grid, WuWaGoGrid? prevGrid = null)
	{
		WuWaGoGrid wuWaGoGrid = prevGrid ?? WuWaGoModel.Instance.GetGridById(StandGridId);
		int num = grid?.Id ?? 0;
		if (StandGridId != num)
		{
			MarkRollbackDirty();
		}
		if (wuWaGoGrid != null && wuWaGoGrid != grid && wuWaGoGrid.OccupiedUnitId == Id)
		{
			wuWaGoGrid.SetOccupiedUnit();
		}
		StandGridId = num;
		if (grid != null)
		{
			SetCoordinate(grid.Coordinate);
			grid.SetOccupiedUnit(Id);
		}
		if (wuWaGoGrid != grid)
		{
			NotifyStandGridChanged(wuWaGoGrid, grid);
		}
	}

	public void SetHp(int value)
	{
		int num = Math.Max(0, value);
		if (Hp != num)
		{
			MarkRollbackDirty();
			Hp = num;
		}
	}

	public void SetIsClimbing(bool value)
	{
		if (IsClimbing != value)
		{
			MarkRollbackDirty();
			IsClimbing = value;
		}
	}

	public void AddStandGridChangedListener(WuWaGoRoleStandGridChangedListener listener)
	{
		StandGridChangedListeners.Add(listener);
	}

	public void RemoveStandGridChangedListener(WuWaGoRoleStandGridChangedListener listener)
	{
		StandGridChangedListeners.Remove(listener);
	}

	private void NotifyStandGridChanged(WuWaGoGrid? prevGrid, WuWaGoGrid? currentGrid)
	{
		foreach (WuWaGoRoleStandGridChangedListener standGridChangedListener in StandGridChangedListeners)
		{
			standGridChangedListener(this, prevGrid, currentGrid);
		}
	}
}
