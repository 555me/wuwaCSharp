using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Common;

public class VehicleActionComponent : EntityComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartBounce_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VehicleActionComponent _003C_003E4__this;

		public BounceParam param;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleActionComponent vehicleActionComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025d;
				}
				VehicleSkillComponent? vehicleSkillComponent = vehicleActionComponent.VehicleSkillComponent;
				if (vehicleSkillComponent == null || !((EntityComponent)vehicleSkillComponent).Valid)
				{
					goto IL_0059;
				}
				VehicleActorComponent? vehicleActorComponent = vehicleActionComponent.VehicleActorComponent;
				if (vehicleActorComponent == null || !((EntityComponent)vehicleActorComponent).Valid)
				{
					goto IL_0059;
				}
				VehicleCatapultComponent? vehicleCatapultComponent = vehicleActionComponent.VehicleCatapultComponent;
				if (vehicleCatapultComponent == null || !((EntityComponent)vehicleCatapultComponent).Valid)
				{
					goto IL_0059;
				}
				if (!(vehicleActionComponent.VehicleActorComponent.ActorGravityDirectProxy.DotProduct(vehicleActionComponent.VehicleActorComponent.ActorUpProxy) > 0.0001))
				{
					string curvePath = param.CurvePath ?? "";
					if (param.UseLocalUp == true)
					{
						vehicleActionComponent.VehicleActorComponent.ActorUpProxy.Multiply((double)param.Height.Value, MathUtils.Instance.CommonTempVector);
						MathUtils.Instance.CommonTempVector.AdditionEqual(vehicleActionComponent.VehicleActorComponent.ActorLocationProxy);
					}
					else
					{
						MathUtils.Instance.CommonTempVector.DeepCopy(vehicleActionComponent.VehicleActorComponent.ActorLocationProxy);
						GravityUtils.Instance.AddZnInGravity(vehicleActionComponent.VehicleActorComponent.ActorGravityDirectProxy, MathUtils.Instance.CommonTempVector, param.Height.Value);
					}
					vehicleActionComponent.VehicleCatapultComponent.SetConfig(param.Time.GetValueOrDefault(), vehicleActionComponent.VehicleActorComponent.ActorLocationProxy, MathUtils.Instance.CommonTempVector, MathUtils.Instance.CommonTempVector, curvePath, 0f, null, vehicleActionComponent.VehicleActorComponent.ActorGravityDirectProxy);
					vehicleActionComponent.VehicleCatapultComponent.StartCatapult(takeOverMove: false, param.NotClearDownVelocity == true);
					if (param.SkillId.HasValue && param.SkillId.Value > 0)
					{
						val = vehicleActionComponent.VehicleSkillComponent.BeginSkillAsync(param.SkillId.Value, new SkillParam
						{
							Reason = "VehicleActionComponent.StartBounce"
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartBounce_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_025d;
					}
					goto IL_026a;
				}
				result = false;
				goto end_IL_000e;
				IL_026a:
				result = true;
				goto end_IL_000e;
				IL_0059:
				result = false;
				goto end_IL_000e;
				IL_025d:
				if (val.GetResult())
				{
					goto IL_026a;
				}
				result = false;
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
	private struct _003CStartCatapult_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VehicleActionComponent _003C_003E4__this;

		public int skillId;

		public Entity catapultEntity;

		public IMotorCatapultParam config;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleActionComponent vehicleActionComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				VehicleSkillComponent? vehicleSkillComponent = vehicleActionComponent.VehicleSkillComponent;
				if (vehicleSkillComponent != null && ((EntityComponent)vehicleSkillComponent).Valid)
				{
					VehicleActorComponent? vehicleActorComponent = vehicleActionComponent.VehicleActorComponent;
					if (vehicleActorComponent != null && ((EntityComponent)vehicleActorComponent).Valid)
					{
						VehicleCatapultComponent? vehicleCatapultComponent = vehicleActionComponent.VehicleCatapultComponent;
						if (vehicleCatapultComponent != null && ((EntityComponent)vehicleCatapultComponent).Valid)
						{
							if (skillId != 0)
							{
								val = vehicleActionComponent.VehicleSkillComponent.BeginSkillAsync(skillId, new SkillParam
								{
									Reason = "VehicleActionComponent.StartCatapult"
								}).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartCatapult_003Ed__16>(ref val, ref this);
									return;
								}
								goto IL_00e1;
							}
							goto IL_00f1;
						}
					}
				}
				result = false;
				goto end_IL_000e;
				IL_00e1:
				if (val.GetResult())
				{
					goto IL_00f1;
				}
				result = false;
				goto end_IL_000e;
				IL_00f1:
				FTransformDouble val2 = catapultEntity.GetComponent<CreatureDataComponent>().D_GetTransform();
				Vector val3 = Vector.Create((IVector)(object)val2.GetLocation());
				Quat val4 = Quat.Create(val2.GetRotation());
				float time = ((ICatapultParam)config).Time ?? 0.6f;
				float gravity = ((ICatapultParam)config).Gravity ?? 1960f;
				TmpVector.FromConfigVector(((ICatapultParam)config).P1);
				val4.RotateVector(TmpVector, TmpVector);
				TmpVector.AdditionEqual(val3);
				TmpVector2.FromConfigVector(((ICatapultParam)config).P2);
				val4.RotateVector(TmpVector2, TmpVector2);
				TmpVector2.AdditionEqual(val3);
				Rotator endRotator;
				if (config.P2Rot != null)
				{
					TmpRotator.Set(config.P2Rot.Y.GetValueOrDefault(), config.P2Rot.Z.GetValueOrDefault(), config.P2Rot.X.GetValueOrDefault());
					endRotator = TmpRotator;
				}
				else
				{
					endRotator = vehicleActionComponent.VehicleActorComponent.ActorRotationProxy;
				}
				vehicleActionComponent.VehicleCatapultComponent.SetConfig(time, val3, TmpVector, TmpVector2, ((ICatapultParam)config).MotionCurve ?? "", gravity, endRotator, vehicleActionComponent.VehicleActorComponent.ActorGravityDirectProxy, config.P2RotCurve ?? "");
				vehicleActionComponent.VehicleCatapultComponent.StartCatapult(takeOverMove: true);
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
	private struct _003CStartCatapultToTarget_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VehicleActionComponent _003C_003E4__this;

		public int skillId;

		public Vector targetLocation;

		public Vector locationOffset;

		public float heightOffset;

		public float gravityMagnitude;

		public bool preciseMode;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleActionComponent vehicleActionComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				VehicleActorComponent? vehicleActorComponent = vehicleActionComponent.VehicleActorComponent;
				if (vehicleActorComponent != null && ((EntityComponent)vehicleActorComponent).Valid)
				{
					VehicleCatapultComponent? vehicleCatapultComponent = vehicleActionComponent.VehicleCatapultComponent;
					if (vehicleCatapultComponent != null && ((EntityComponent)vehicleCatapultComponent).Valid)
					{
						VehicleSkillComponent? vehicleSkillComponent = vehicleActionComponent.VehicleSkillComponent;
						if (vehicleSkillComponent != null && ((EntityComponent)vehicleSkillComponent).Valid)
						{
							if (skillId > 0)
							{
								val = vehicleActionComponent.VehicleSkillComponent.BeginSkillAsync(skillId, new SkillParam
								{
									Reason = "VehicleActionComponent.StartCatapultToTarget"
								}).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartCatapultToTarget_003Ed__15>(ref val, ref this);
									return;
								}
								goto IL_00e2;
							}
							goto IL_00f2;
						}
					}
				}
				result = false;
				goto end_IL_000e;
				IL_00e2:
				if (val.GetResult())
				{
					goto IL_00f2;
				}
				result = false;
				goto end_IL_000e;
				IL_00f2:
				Vector actorLocationProxy = vehicleActionComponent.VehicleActorComponent.ActorLocationProxy;
				Vector actorGravityDirectProxy = vehicleActionComponent.VehicleActorComponent.ActorGravityDirectProxy;
				CatapultToTargetResult catapultResult = CatapultResult;
				ActionUtils.CalcCatapultToTargetConfigByGravity(actorLocationProxy, targetLocation, locationOffset, heightOffset, gravityMagnitude, actorGravityDirectProxy, vehicleActionComponent.VehicleActorComponent.ActorForwardProxy, catapultResult);
				vehicleActionComponent.VehicleCatapultComponent.SetConfig(catapultResult.Time1, catapultResult.StartPoint, catapultResult.MiddlePoint, catapultResult.EndPoint, "", catapultResult.GravityMagnitude, catapultResult.EndRotator, catapultResult.GravityDirect);
				vehicleActionComponent.VehicleCatapultComponent.StartCatapult(takeOverMove: true, notClearDownVelocity: false, preciseMode);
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

	private VehicleCatapultComponent? VehicleCatapultComponent;

	private VehicleSkillComponent? VehicleSkillComponent;

	private VehicleActorComponent? VehicleActorComponent;

	private const float DEFAULT_CATAPULT_TIME = 0.6f;

	private const float DEFAULT_CATAPULT_GRAVITY = 1960f;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly CatapultToTargetResult CatapultResult = new CatapultToTargetResult();

	public override Type[] Dependencies => new Type[3]
	{
		typeof(VehicleCatapultComponent),
		typeof(VehicleSkillComponent),
		typeof(VehicleActorComponent)
	};

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		VehicleCatapultComponent = ((EntityComponent)this).Entity.GetComponent<VehicleCatapultComponent>();
		VehicleSkillComponent = ((EntityComponent)this).Entity.GetComponent<VehicleSkillComponent>();
		VehicleActorComponent = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		return true;
	}

	[AsyncStateMachine(typeof(_003CStartBounce_003Ed__14))]
	public UniTask<bool> StartBounce(BounceParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartBounce_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartBounce_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartCatapultToTarget_003Ed__15))]
	public UniTask<bool> StartCatapultToTarget(Vector targetLocation, Vector locationOffset, float heightOffset, float gravityMagnitude = 1960f, bool preciseMode = true, int skillId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CStartCatapultToTarget_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.targetLocation = targetLocation;
		obj.locationOffset = locationOffset;
		obj.heightOffset = heightOffset;
		obj.gravityMagnitude = gravityMagnitude;
		obj.preciseMode = preciseMode;
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartCatapultToTarget_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartCatapult_003Ed__16))]
	public UniTask<bool> StartCatapult(Entity catapultEntity, IMotorCatapultParam config, int skillId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartCatapult_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.catapultEntity = catapultEntity;
		obj.config = config;
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartCatapult_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleActionComponent vehicleActionComponent = (VehicleActionComponent)(object)componentTemplate;
		if (vehicleActionComponent.VehicleCatapultComponent == null)
		{
			VehicleCatapultComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleCatapultComponent), "VehicleCatapultComponent"))
		{
			return false;
		}
		if (vehicleActionComponent.VehicleSkillComponent == null)
		{
			VehicleSkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleSkillComponent), "VehicleSkillComponent"))
		{
			return false;
		}
		if (vehicleActionComponent.VehicleActorComponent == null)
		{
			VehicleActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleActorComponent), "VehicleActorComponent"))
		{
			return false;
		}
		return true;
	}
}
