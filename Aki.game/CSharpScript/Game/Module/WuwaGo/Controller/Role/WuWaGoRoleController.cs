using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role;

public abstract class WuWaGoRoleController : ExecutableUnitBase, IStaticVariableResetter
{
	private const int FORWARD_ANGLE_LIMIT_DEG = 45;

	protected static double ForwardAlignThresholdSquared;

	public abstract WuWaGoRole BaseRole { get; }

	public abstract EWuWaGoRoleType RoleType { get; }

	static WuWaGoRoleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ForwardAlignThresholdSquared = Math.Pow(Math.Cos(Math.PI / 4.0), 2.0);
	}

	public static void ResetStaticDefaultValue()
	{
		ForwardAlignThresholdSquared = Math.Pow(Math.Cos(Math.PI / 4.0), 2.0);
	}

	public abstract UniTask TakeAttack(bool playBeHitAnim, UAnimMontage? deathMontage = null);

	public abstract void SyncRuntimePresentationAfterCoordinateChanged();

	public abstract void HideAttackRangeEffect(string reason);

	public abstract void ShowAttackRangeEffect(string reason);

	public virtual void OnPlayIntroBegin()
	{
	}

	public virtual void OnEnterRunning()
	{
	}
}
public abstract class WuWaGoRoleController<TRole>(TRole role, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode) : WuWaGoRoleController where TRole : WuWaGoRole
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CGetRoleGridMoveParticipant_003Eb__42_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoRoleController<TRole> _003C_003E4__this;

		public IWuWaGoGridRelocationContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRoleController<TRole> wuWaGoRoleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = wuWaGoRoleController.OnAfterRoleGridMove(context);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CGetRoleGridMoveParticipant_003Eb__42_0_003Ed>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAfterRoleGridMove_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IWuWaGoGridRelocationContext context;

		public WuWaGoRoleController<TRole> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRoleController<TRole> wuWaGoRoleController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					wuWaGoRoleController.SyncRuntimePresentationAfterCoordinateChanged();
					wuWaGoRoleController.ShowAttackRangeEffect("WuWaGo.AttackRange.MovableFloor");
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterRoleGridMove_003Ed__38>(ref val, ref this);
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
	private struct _003COnBeforeAttack_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGrid targetGrid;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeAttack_003Ed__28>(ref val, ref this);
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
	private struct _003CTakeAttack_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoRoleController<TRole> _003C_003E4__this;

		public bool playBeHitAnim;

		public UAnimMontage deathMontage;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRoleController<TRole> wuWaGoRoleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = wuWaGoRoleController.Hurt.TakeAttack(playBeHitAnim, deathMontage);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttack_003Ed__18>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryAttackForward_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoRoleController<TRole> _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRoleController<TRole> wuWaGoRoleController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (num != 1)
				{
					if (wuWaGoRoleController.Role.IsMonster)
					{
						val = wuWaGoRoleController.TryAttackOnGrid(wuWaGoRoleController.FindHostileForwardGridIgnoringLinks(), requireGridLink: false).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryAttackForward_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					val = wuWaGoRoleController.TryAttackOnGrid(wuWaGoRoleController.FindRoleFrontGrid(wuWaGoRoleController.Role)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryAttackForward_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
				goto end_IL_000e;
				IL_0089:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryAttackOnGrid_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoGrid grid;

		public WuWaGoRoleController<TRole> _003C_003E4__this;

		public bool requireGridLink;

		private WuWaGoRoleController _003CtargetController_003E5__2;

		private IAttackSession _003Csession_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoRoleController<TRole> wuWaGoRoleController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (grid == null)
					{
						result = false;
					}
					else
					{
						WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(wuWaGoRoleController.Role.StandGridId);
						if (gridById == null)
						{
							result = false;
						}
						else if (requireGridLink && !gridById.IsBidirectionalLinkedTo(grid))
						{
							result = false;
						}
						else
						{
							WuWaGoRole hostileRoleOnGrid = wuWaGoRoleController.GetHostileRoleOnGrid(grid);
							if (hostileRoleOnGrid == null)
							{
								result = false;
							}
							else
							{
								_003CtargetController_003E5__2 = wuWaGoRoleController.GameMode.GetRoleController(hostileRoleOnGrid.Id);
								if (_003CtargetController_003E5__2 == null)
								{
									Log instance = Log.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer = default;
									buffer[0] = ("attackerId", wuWaGoRoleController.Role.Id);
									buffer[1] = ("targetId", hostileRoleOnGrid.Id);
									instance.Error((ELogModule)348, (ELogAuthor)19, "TryAttackOnGrid：目标 Controller 未注册", (ReadOnlySpan<(string, object)>)buffer);
									result = false;
								}
								else
								{
									if (wuWaGoRoleController.CanAttackTarget(hostileRoleOnGrid))
									{
										val2 = wuWaGoRoleController.OnBeforeAttack(grid);
										val = val2.GetAwaiter();
										if (!val.IsCompleted)
										{
											num = (_003C_003E1__state = 0);
											_003C_003Eu__1 = val;
											_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryAttackOnGrid_003Ed__27>(ref val, ref this);
											return;
										}
										goto IL_0198;
									}
									result = false;
								}
							}
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0198;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0210;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0210:
					val.GetResult();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						_003CtargetController_003E5__2.TakeAttack(playBeHitAnim: true),
						_003Csession_003E5__3.Finished
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryAttackOnGrid_003Ed__27>(ref val, ref this);
						return;
					}
					break;
					IL_0198:
					val.GetResult();
					_003Csession_003E5__3 = wuWaGoRoleController.Attack.Attack();
					val2 = _003Csession_003E5__3.HitOrFinished;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryAttackOnGrid_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0210;
				}
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtargetController_003E5__2 = null;
				_003Csession_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtargetController_003E5__2 = null;
			_003Csession_003E5__3 = null;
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

	public readonly AttackCapability Attack = new AttackCapability(role);

	public readonly HurtCapability Hurt = new HurtCapability(role);

	private readonly Vector TempForwardDir = Vector.Create();

	private readonly Vector TempStepCoordinate = Vector.Create();

	private WuWaGoGrid? RegisteredMoveGrid;

	private IWuWaGoGridMoveParticipant? RoleGridMoveParticipantInner;

	public readonly TRole Role = role;

	public readonly WuWaGoGameData GameData = gameData;

	protected readonly WuWaGoGameModeBase GameMode = gameMode;

	public override int Id => Role.Id;

	public override Enum Type
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Enum)(object)Role.Type;
		}
	}

	public override WuWaGoRole BaseRole => Role;

	public override EWuWaGoRoleType RoleType
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Role.Type;
		}
	}

	[AsyncStateMachine(typeof(WuWaGoRoleController<>._003CTakeAttack_003Ed__18))]
	public override UniTask TakeAttack(bool playBeHitAnim, UAnimMontage? deathMontage = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTakeAttack_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playBeHitAnim = playBeHitAnim;
		obj.deathMontage = deathMontage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTakeAttack_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SyncRuntimePresentationAfterCoordinateChanged()
	{
	}

	public override void HideAttackRangeEffect(string reason)
	{
	}

	public override void ShowAttackRangeEffect(string reason)
	{
	}

	public override void OnRollbackRestore()
	{
		WuWaGoUtil.ResetRoleRootMotionState(Role, "RoleController.RollbackRestore");
	}

	protected override bool OnCreate()
	{
		Role.AddStandGridChangedListener(OnRoleStandGridChanged);
		RefreshRoleGridMoveParticipant();
		return true;
	}

	protected override void OnDestroy()
	{
		Role.RemoveStandGridChangedListener(OnRoleStandGridChanged);
		UnregisterRoleGridMoveParticipant();
	}

	protected bool ShouldInterrupt()
	{
		return WuWaGoModel.Instance.GameData.MainControlRole?.IsDead ?? true;
	}

	[AsyncStateMachine(typeof(WuWaGoRoleController<>._003CTryAttackForward_003Ed__26))]
	protected UniTask<bool> TryAttackForward()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryAttackForward_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryAttackForward_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WuWaGoRoleController<>._003CTryAttackOnGrid_003Ed__27))]
	protected UniTask<bool> TryAttackOnGrid(WuWaGoGrid? grid, bool requireGridLink = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryAttackOnGrid_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.grid = grid;
		obj.requireGridLink = requireGridLink;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryAttackOnGrid_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WuWaGoRoleController<>._003COnBeforeAttack_003Ed__28))]
	protected virtual UniTask OnBeforeAttack(WuWaGoGrid targetGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeAttack_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.targetGrid = targetGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeAttack_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected WuWaGoRole? GetHostileRoleOnGrid(WuWaGoGrid? grid)
	{
		if (grid == null || !grid.IsOccupied)
		{
			return null;
		}
		if (!(WuWaGoModel.Instance.GetUnitById(grid.OccupiedUnitId) is WuWaGoRole wuWaGoRole) || wuWaGoRole == Role || wuWaGoRole.IsDead)
		{
			return null;
		}
		if (Role.IsMonster == wuWaGoRole.IsMonster)
		{
			return null;
		}
		return wuWaGoRole;
	}

	private WuWaGoGrid? FindHostileForwardGridIgnoringLinks()
	{
		WuWaGoGrid wuWaGoGrid = FindForwardGridIgnoringLinks();
		if (GetHostileRoleOnGrid(wuWaGoGrid) == null)
		{
			return null;
		}
		return wuWaGoGrid;
	}

	private WuWaGoGrid? FindForwardGridIgnoringLinks()
	{
		WuWaGoModel instance = WuWaGoModel.Instance;
		WuWaGoGrid gridById = instance.GetGridById(Role.StandGridId);
		if (gridById == null)
		{
			return null;
		}
		Role.Rotator.Quaternion((Quat)null).RotateVector(Vector.ForwardVectorProxy, TempForwardDir);
		WuWaGoUtil.RoundIfNotInteger((IVector)(object)TempForwardDir);
		if (TempForwardDir.IsNearlyZero(9.999999747378752E-05))
		{
			return null;
		}
		gridById.Coordinate.Addition(TempForwardDir, TempStepCoordinate);
		return instance.GetGrid(TempStepCoordinate);
	}

	protected bool CanAttackTarget(WuWaGoRole target)
	{
		if (!target.IsMonster)
		{
			return true;
		}
		WuWaGoGrid wuWaGoGrid = FindRoleFrontGrid(target);
		if (wuWaGoGrid == null)
		{
			return true;
		}
		return wuWaGoGrid.Id != Role.StandGridId;
	}

	protected WuWaGoGrid? FindRoleFrontGrid(WuWaGoRole role, int step = 1)
	{
		if (step < 1)
		{
			return null;
		}
		WuWaGoModel instance = WuWaGoModel.Instance;
		WuWaGoGrid gridById = instance.GetGridById(role.StandGridId);
		if (gridById == null || gridById.LinkedDirections.Count == 0)
		{
			return null;
		}
		role.Rotator.Quaternion((Quat)null).RotateVector(Vector.ForwardVectorProxy, TempForwardDir);
		WuWaGoGrid wuWaGoGrid = gridById;
		for (int i = 0; i < step; i++)
		{
			Vector val = PickForwardLinkDelta(wuWaGoGrid);
			if (val == null)
			{
				return null;
			}
			wuWaGoGrid.Coordinate.Addition(val, TempStepCoordinate);
			WuWaGoGrid grid = instance.GetGrid(TempStepCoordinate);
			if (grid == null || !wuWaGoGrid.IsBidirectionalLinkedTo(grid))
			{
				return null;
			}
			wuWaGoGrid = grid;
		}
		return wuWaGoGrid;
	}

	private Vector? PickForwardLinkDelta(WuWaGoGrid grid)
	{
		Vector tempForwardDir = TempForwardDir;
		Vector result = null;
		double num = WuWaGoRoleController.ForwardAlignThresholdSquared;
		foreach (Vector linkedDirection in grid.LinkedDirections)
		{
			double num2 = tempForwardDir.DotProduct(linkedDirection);
			if (num2 <= 0.0)
			{
				continue;
			}
			double num3 = linkedDirection.SizeSquared();
			if (!(num3 <= 0.0))
			{
				double num4 = num2 * num2 / num3;
				if (num4 > num)
				{
					num = num4;
					result = linkedDirection;
				}
			}
		}
		return result;
	}

	private IWuWaGoWorldMoveTarget? CreateRoleWorldMoveTarget(IWuWaGoGridRelocationContext context)
	{
		if (!Role.IsActorValid())
		{
			return null;
		}
		return new WuWaGoWorldMoveTarget
		{
			Unit = Role
		};
	}

	private void OnBeforeRoleGridMove(IWuWaGoGridRelocationContext context)
	{
		HideAttackRangeEffect("WuWaGo.AttackRange.MovableFloor");
	}

	private void OnCommitRoleGridMove(IWuWaGoGridRelocationContext context)
	{
		Role.SetCoordinate(context.TargetCoordinate);
	}

	[AsyncStateMachine(typeof(WuWaGoRoleController<>._003COnAfterRoleGridMove_003Ed__38))]
	private UniTask OnAfterRoleGridMove(IWuWaGoGridRelocationContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnAfterRoleGridMove_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAfterRoleGridMove_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRoleStandGridChanged(WuWaGoRole role, WuWaGoGrid? prevGrid, WuWaGoGrid? currentGrid)
	{
		RefreshRoleGridMoveParticipant(currentGrid, prevGrid);
	}

	private void RefreshRoleGridMoveParticipant(WuWaGoGrid? currentGrid = null, WuWaGoGrid? prevGrid = null)
	{
		WuWaGoGrid wuWaGoGrid = currentGrid ?? WuWaGoModel.Instance.GetGridById(Role.StandGridId);
		if (RegisteredMoveGrid != wuWaGoGrid)
		{
			IWuWaGoGridMoveParticipant roleGridMoveParticipant = GetRoleGridMoveParticipant();
			(prevGrid ?? RegisteredMoveGrid)?.UnregisterMoveParticipant(roleGridMoveParticipant);
			RegisteredMoveGrid = wuWaGoGrid;
			RegisteredMoveGrid?.RegisterMoveParticipant(roleGridMoveParticipant);
		}
	}

	private void UnregisterRoleGridMoveParticipant()
	{
		RegisteredMoveGrid?.UnregisterMoveParticipant(GetRoleGridMoveParticipant());
		RegisteredMoveGrid = null;
	}

	private IWuWaGoGridMoveParticipant GetRoleGridMoveParticipant()
	{
		if (RoleGridMoveParticipantInner == null)
		{
			RoleGridMoveParticipantInner = new WuWaGoGridMoveParticipant
			{
				ParticipantKey = $"Role:{Role.Id}",
				MovedRoleId = Role.Id,
				CreateWorldMoveTarget = CreateRoleWorldMoveTarget,
				BeforeGridMove = OnBeforeRoleGridMove,
				CommitGridMove = OnCommitRoleGridMove,
				AfterGridMove = [AsyncStateMachine(typeof(WuWaGoRoleController<>._003C_003CGetRoleGridMoveParticipant_003Eb__42_0_003Ed))] (IWuWaGoGridRelocationContext context) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0039: Unknown result type (might be due to invalid IL or missing references)
					_003C_003CGetRoleGridMoveParticipant_003Eb__42_0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = this;
					obj.context = context;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003CGetRoleGridMoveParticipant_003Eb__42_0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}
			};
		}
		return RoleGridMoveParticipantInner;
	}
}
