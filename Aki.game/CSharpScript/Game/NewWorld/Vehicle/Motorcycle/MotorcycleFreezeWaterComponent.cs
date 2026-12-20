using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Data.Fight.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Common.Capability;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using CSharpScript.Game.Utils.Priority;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleFreezeWaterComponent : EntityComponent
{
	public interface IEffectContext
	{
		string AssetPath { get; set; }

		string ComponentName { get; set; }

		FName Socket { get; set; }

		int? EffectHandleId { get; set; }
	}

	public class EffectContextImpl : IEffectContext
	{
		public string AssetPath { get; set; }

		public string ComponentName { get; set; }

		public FName Socket
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int? EffectHandleId { get; set; }
	}

	public interface IEffectConfig
	{
		string Config { get; set; }

		int TagId { get; set; }

		string? EffectPath { get; set; }
	}

	public class EffectConfigImpl : IEffectConfig
	{
		public string Config { get; set; }

		public int TagId { get; set; }

		public string? EffectPath { get; set; }
	}

	public enum EFreezeWaterType
	{
		SetPositionByMaterialParameterCollection,
		MovementTrailCollision
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CCreateFreezeWaterDependencyByTaskGraph_003Eb__59_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleFreezeWaterComponent _003C_003E4__this;

		private void MoveNext()
		{
			MotorcycleFreezeWaterComponent motorcycleFreezeWaterComponent = _003C_003E4__this;
			try
			{
				motorcycleFreezeWaterComponent.CreateFreezeWaterDependency();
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
	private struct _003CCreateFreezeWaterDependencyByTaskGraph_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleFreezeWaterComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleFreezeWaterComponent CS_0024_003C_003E8__locals3 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Dictionary<string, IGraphNode> nodeMap = new Dictionary<string, IGraphNode>
					{
						{
							"LoadBPType",
							new GraphNodeImpl
							{
								Run = LoadBlueprintTypeAsync
							}
						},
						{
							"LoadKuroTrailCollisionAsset",
							new GraphNodeImpl
							{
								Run = () =>
								{
									//IL_0007: Unknown result type (might be due to invalid IL or missing references)
									return CS_0024_003C_003E8__locals3.LoadKuroTrailCollisionAsset<UKuroTrailCollisionAsset>(CS_0024_003C_003E8__locals3.KuroTrailCollisionAssetPath);
								}
							}
						},
						{
							"CreateDependency",
							new GraphNodeImpl
							{
								Run = [AsyncStateMachine(typeof(_003C_003CCreateFreezeWaterDependencyByTaskGraph_003Eb__59_1_003Ed))] () =>
								{
									//IL_0002: Unknown result type (might be due to invalid IL or missing references)
									//IL_0007: Unknown result type (might be due to invalid IL or missing references)
									//IL_0031: Unknown result type (might be due to invalid IL or missing references)
									_003C_003CCreateFreezeWaterDependencyByTaskGraph_003Eb__59_1_003Ed obj = default;
									obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
									obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
									obj._003C_003E1__state = -1;
									obj._003C_003Et__builder.Start<_003C_003CCreateFreezeWaterDependencyByTaskGraph_003Eb__59_1_003Ed>(ref obj);
									return obj._003C_003Et__builder.Task;
								}
							}
						}
					};
					List<(string, string)> dependencies = new List<(string, string)>
					{
						("LoadKuroTrailCollisionAsset", "LoadBPType"),
						("LoadKuroTrailCollisionAsset", "CreateDependency")
					};
					UniTask val = new TaskGraph(nodeMap, dependencies).Run();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFreezeWaterDependencyByTaskGraph_003Ed__59>(ref val2, ref this);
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
	private struct _003CLoadBlueprintTypeAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)16), (Action)(() =>
					{
						promise.SetResult();
					}), "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadBlueprintTypeAsync_003Ed__60>(ref val, ref this);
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
	private struct _003CLoadKuroTrailCollisionAsset_003Ed__61<T> : IAsyncStateMachine where T : notnull, UKuroTrailCollisionAsset
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleFreezeWaterComponent _003C_003E4__this;

		public string path;

		private Awaiter<UPrimaryDataAsset?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UPrimaryDataAsset> val;
				if (num != 0)
				{
					MotorcycleFreezeWaterComponent motorcycleFreezeWaterComponent = _003C_003E4__this;
					CustomPromise<UPrimaryDataAsset?> promise = new CustomPromise<UPrimaryDataAsset>();
					ResourceSystem.Instance.LoadAsync<T>(path, (Action<T, string>)((T? asset, string assetPath) =>
					{
						promise.SetResult((UPrimaryDataAsset)(object)asset);
						motorcycleFreezeWaterComponent.KuroTrailCollisionAsset = (UKuroTrailCollisionAsset?)(object)asset;
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UPrimaryDataAsset>, _003CLoadKuroTrailCollisionAsset_003Ed__61<T>>(ref val, ref this);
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

	private const string LOAD_BP_TYPE = "LoadBPType";

	private const string LOAD_KURO_TRAIL_COLLISION_ASSET = "LoadKuroTrailCollisionAsset";

	private const string CREATE_DEPENDENCY = "CreateDependency";

	[StaticVariableRuleIgnore]
	private static int freezeWaterEffectTag = GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冻结水面.特效1"];

	[StaticVariableRuleIgnore]
	private static int freezeMotorSlideEffectTag = GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冻结水面.特效2"];

	[StaticVariableRuleIgnore]
	private static int freezeRunningWaterTag = GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.冰面行驶.启用流体冰面"];

	private MotorcycleTraceWaterCapability? TraceWaterCapability;

	private FreezeWaterRenderCapability? FreezeWaterRenderCapability1;

	private MovementTrailCollisionCapability? MovementTrailCollisionCapability;

	private readonly List<WaterDetectedCapability> GameCapabilities = new List<WaterDetectedCapability>();

	private MotorcycleActorComponent? ActorComp;

	private MotorcycleMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private UKuroEnviInteractionComponent? InteractionComp;

	private Nullable OriginMotorcycleToKuroWaterCollisionResponse;

	protected UKuroTrailCollisionAsset? KuroTrailCollisionAsset;

	private bool InNavWaterAreaInternal;

	private bool DetectedWaterInternal;

	private Dictionary<int, FHitResult>? TempWheelHitResults;

	private Dictionary<int, FHitResult?>? WheelHitResults;

	private bool IsAutonomousProxy;

	[StaticVariableRuleIgnore]
	private static readonly IEffectConfig[] FreezeWaterEffectConfigs = new IEffectConfig[2]
	{
		new EffectConfigImpl
		{
			Config = "FreezeWaterEffect",
			TagId = freezeWaterEffectTag
		},
		new EffectConfigImpl
		{
			Config = "FreezeMotorSlideEffect",
			TagId = freezeMotorSlideEffectTag
		}
	};

	private string KuroTrailCollisionAssetPath = "";

	private readonly Dictionary<int, List<IEffectContext>> FreezeWaterEffectTagToContexts = new Dictionary<int, List<IEffectContext>>();

	private readonly List<ITagTask> TagTasks = new List<ITagTask>();

	private ITagTask? FreezeRunningWaterTagTask;

	private CustomPriorityManager<EFreezeWaterType>? FreezeWaterPriorityManager;

	private bool? IsFunctionOpenOverride;

	private Action<bool>? FreezeWaterEnterExitHandler;

	private Action<float, Vector, Vector>? FreezeWaterTickHandler;

	private EffectContext? EffectSystemContext;

	[StaticVariableRuleIgnore]
	private Vector TmpVector = Vector.Create();

	private bool InNavWaterArea
	{
		get
		{
			return InNavWaterAreaInternal;
		}
		set
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Invalid comparison between Unknown and I4
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			if (InNavWaterAreaInternal == value)
			{
				return;
			}
			InNavWaterAreaInternal = value;
			if (!IsFunctionOpen())
			{
				return;
			}
			if (value)
			{
				MotorcycleMoveComponent? moveComp = MoveComp;
				Nullable val;
				if (moveComp == null)
				{
					val = null;
				}
				else
				{
					UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
					if (vehicleMovement == null)
					{
						val = null;
					}
					else
					{
						UPrimitiveComponent updatedPrimitive = ((UMovementComponent)vehicleMovement).UpdatedPrimitive;
						val = ((updatedPrimitive != null) ? new Nullable(updatedPrimitive.GetCollisionResponseToChannel(KuroCollisionChannel.KuroWater)) : ((Nullable)null));
					}
				}
				Nullable val2 = val;
				OriginMotorcycleToKuroWaterCollisionResponse = (val2.HasValue ? new Nullable(TEnumAsByte<ECollisionResponse>.op_Implicit(val2.GetValueOrDefault())) : ((Nullable)null));
				if ((int)OriginMotorcycleToKuroWaterCollisionResponse.GetValueOrDefault() != 2)
				{
					MotorcycleMoveComponent? moveComp2 = MoveComp;
					if (moveComp2 != null)
					{
						UKuroVehicleMovementComponent? vehicleMovement2 = moveComp2.VehicleMovement;
						if (vehicleMovement2 != null)
						{
							UPrimitiveComponent updatedPrimitive2 = ((UMovementComponent)vehicleMovement2).UpdatedPrimitive;
							if (updatedPrimitive2 != null)
							{
								updatedPrimitive2.SetCollisionResponseToChannel(KuroCollisionChannel.KuroWater, (ECollisionResponse)2);
							}
						}
					}
					MotorcycleMoveComponent? moveComp3 = MoveComp;
					if (moveComp3 != null)
					{
						UKuroVehicleMovementComponent? vehicleMovement3 = moveComp3.VehicleMovement;
						if (vehicleMovement3 != null)
						{
							vehicleMovement3.InitVehicleShapes();
						}
					}
				}
				else
				{
					OriginMotorcycleToKuroWaterCollisionResponse = null;
				}
			}
			else
			{
				if (!OriginMotorcycleToKuroWaterCollisionResponse.HasValue || OriginMotorcycleToKuroWaterCollisionResponse == (Nullable)0)
				{
					return;
				}
				MotorcycleMoveComponent? moveComp4 = MoveComp;
				if (moveComp4 != null)
				{
					UKuroVehicleMovementComponent? vehicleMovement4 = moveComp4.VehicleMovement;
					if (vehicleMovement4 != null)
					{
						UPrimitiveComponent updatedPrimitive3 = ((UMovementComponent)vehicleMovement4).UpdatedPrimitive;
						if (updatedPrimitive3 != null)
						{
							updatedPrimitive3.SetCollisionResponseToChannel(KuroCollisionChannel.KuroWater, OriginMotorcycleToKuroWaterCollisionResponse.Value);
						}
					}
				}
				MotorcycleMoveComponent? moveComp5 = MoveComp;
				if (moveComp5 != null)
				{
					UKuroVehicleMovementComponent? vehicleMovement5 = moveComp5.VehicleMovement;
					if (vehicleMovement5 != null)
					{
						vehicleMovement5.InitVehicleShapes();
					}
				}
				OriginMotorcycleToKuroWaterCollisionResponse = null;
			}
		}
	}

	private bool DetectedWater
	{
		get
		{
			return DetectedWaterInternal;
		}
		set
		{
			if (DetectedWaterInternal == value)
			{
				return;
			}
			DetectedWaterInternal = value;
			if (!IsFunctionOpen())
			{
				return;
			}
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)5);
			if (summonedEntity != null && summonedEntity.Valid)
			{
				WorldEntity? entity = summonedEntity.Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					((Entity)summonedEntity.Entity).GetComponent<FollowShooterComponent>()?.SetEnable(value, BPEEnableFollowShooter.AutoDetectedFreezeWater);
				}
			}
			if (value)
			{
				BaseTagComponent? tagComp = TagComp;
				if (tagComp == null || !tagComp.HasTag(freezeWaterEffectTag))
				{
					TagComp?.AddTag(freezeWaterEffectTag);
				}
				if (FormationDataController.Instance.HasPlayerTag(CreatureModel.Instance.GetPlayerId(), freezeRunningWaterTag))
				{
					FreezeWaterPriorityManager?.TryEnter(EFreezeWaterType.SetPositionByMaterialParameterCollection, "DetectedWater");
				}
				else
				{
					FreezeWaterPriorityManager?.TryEnter(EFreezeWaterType.MovementTrailCollision, "DetectedWater");
				}
				FreezeWaterEnterExitHandler?.Invoke(value);
			}
			else
			{
				TagComp?.RemoveTag(freezeWaterEffectTag);
				FreezeWaterPriorityManager?.TryExitAll("Not DetectedWater");
			}
		}
	}

	public override Type[] Dependencies => new Type[5]
	{
		typeof(CreatureDataComponent),
		typeof(VehicleActorComponent),
		typeof(BaseTagComponent),
		typeof(MotorcycleMoveComponent),
		typeof(MotorcycleWaterComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		KuroTrailCollisionAssetPath = ConfigCommonParamById.GetStringConfig("KuroTrailCollisionAsset") ?? "";
		IReadOnlyList<string> obj = ConfigCommonParamById.GetStringArrayConfig("FreezeWaterEffectComponentNames") ?? Array.Empty<string>();
		FreezeWaterEffectTagToContexts.Clear();
		foreach (string item in obj)
		{
			foreach (KeyValuePair<string, string> item2 in StringUtils.ParseCSVStringToMap(item))
			{
				string key = item2.Key;
				string value = item2.Value;
				if (StringUtils.IsBlank(key) || StringUtils.IsBlank(value))
				{
					Log.Instance.Error((ELogModule)311, (ELogAuthor)73, "FreezeWaterEffectComponentNames 配置错误, 格式为 ComponentName:SocketName", new ReadOnlySpan<(string, object)>(("Content", (object)item)));
					continue;
				}
				IEffectConfig[] freezeWaterEffectConfigs = FreezeWaterEffectConfigs;
				foreach (IEffectConfig effectConfig in freezeWaterEffectConfigs)
				{
					if (effectConfig.EffectPath == null)
					{
						effectConfig.EffectPath = ConfigCommonParamById.GetStringConfig(effectConfig.Config) ?? "";
					}
					if (!FreezeWaterEffectTagToContexts.ContainsKey(effectConfig.TagId))
					{
						FreezeWaterEffectTagToContexts[effectConfig.TagId] = new List<IEffectContext>();
					}
					FreezeWaterEffectTagToContexts[effectConfig.TagId].Add(new EffectContextImpl
					{
						AssetPath = effectConfig.EffectPath,
						ComponentName = key,
						Socket = FNameUtil.GetDynamicFName(value).Value
					});
				}
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<MotorcycleActorComponent>();
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		MoveComp = ((EntityComponent)this).Entity.CheckGetComponent<MotorcycleMoveComponent>();
		int num = creatureDataComponent?.GetPlayerId() ?? 0;
		IsAutonomousProxy = num == CreatureModel.Instance.GetPlayerId();
		TraceWaterCapability = ((EntityComponent)this).Entity.CheckGetComponent<MotorcycleWaterComponent>()?.TraceWaterCapability;
		TempWheelHitResults = new Dictionary<int, FHitResult>
		{
			{
				0,
				new FHitResult()
			},
			{
				1,
				new FHitResult()
			}
		};
		WheelHitResults = new Dictionary<int, FHitResult>
		{
			{ 0, null },
			{ 1, null }
		};
		foreach (int key in FreezeWaterEffectTagToContexts.Keys)
		{
			ITagTask tagTask = TagComp?.ListenForTagAddOrRemove(key, OnFreezeWaterEffectTagAddOrRemove);
			if (tagTask != null)
			{
				TagTasks.Add(tagTask);
			}
		}
		EffectSystemContext = new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id);
		InteractionComp = FreezeWaterRenderCapability.CheckKuroWaterDetectedInterface(ActorComp?.Owner);
		EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.MotorcycleWaterAreaChange, OnMotorcycleWaterAreaChange);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		FreezeWaterPriorityManager = new CustomPriorityManager<EFreezeWaterType>($"MotorcycleFreezeWaterComponent {((ObjectBase)((EntityComponent)this).Entity).Id}");
		FreezeWaterPriorityManager.Register(EFreezeWaterType.MovementTrailCollision, new CustomPriorityConfig<EFreezeWaterType>
		{
			Enable = false,
			EnterCallback = MovementTrailCollisionEnterCallback,
			ExitCallback = MovementTrailCollisionExitCallback
		});
		FreezeWaterPriorityManager.Register(EFreezeWaterType.SetPositionByMaterialParameterCollection, new CustomPriorityConfig<EFreezeWaterType>
		{
			Enable = false,
			EnterCallback = SetPositionByMaterialParameterCollectionEnterCallback,
			ExitCallback = SetPositionByMaterialParameterCollectionExitCallback
		});
		return true;
	}

	protected override bool OnEnd()
	{
		FreezeWaterEnterExitHandler = null;
		FreezeWaterTickHandler = null;
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.MotorcycleWaterAreaChange, OnMotorcycleWaterAreaChange);
		EffectSystemContext = null;
		foreach (ITagTask tagTask in TagTasks)
		{
			tagTask.EndTask();
		}
		TagTasks.Clear();
		InNavWaterArea = false;
		DetectedWater = false;
		TraceWaterCapability = null;
		MoveComp = null;
		TagComp = null;
		ActorComp = null;
		InteractionComp = null;
		TempWheelHitResults?.Clear();
		TempWheelHitResults = null;
		WheelHitResults?.Clear();
		WheelHitResults = null;
		ClearFreezeWaterEffect();
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.Deactivate();
		}
		GameCapabilities.Clear();
		FreezeWaterPriorityManager?.TryExitAll("OnEnd");
		FreezeWaterPriorityManager?.ClearObject();
		FreezeWaterPriorityManager = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		if (!IsFunctionOpen() || !InNavWaterArea)
		{
			return;
		}
		MotorcycleActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		TsBaseVehicle? vehicleOwner = ActorComp.VehicleOwner;
		if (vehicleOwner == null || !((UnrealObject)vehicleOwner).IsValid() || TraceWaterCapability == null)
		{
			return;
		}
		bool flag = false;
		TraceWaterResult traceWaterResult = null;
		if (IsAutonomousProxy)
		{
			if (WheelHitResults == null)
			{
				return;
			}
			foreach (int key in WheelHitResults.Keys)
			{
				flag = CheckWheelHitResultIsWater(key) | flag;
			}
			int num = 0;
			MathUtils.Instance.CommonTempVector.Set(0.0, 0.0, 0.0);
			MathUtils.Instance.CommonTempVector2.Set(0.0, 0.0, 0.0);
			foreach (FHitResult value in WheelHitResults.Values)
			{
				if (!((UnrealScriptStructProxy)(object)value == (UnrealScriptStructProxy)null))
				{
					num++;
					Vector impactPoint = TraceWaterCapability.ImpactPoint;
					FVector_NetQuantize impactPoint2 = value.ImpactPoint;
					impactPoint.FromUeVector(ref impactPoint2);
					Vector impactNormal = TraceWaterCapability.ImpactNormal;
					FVector_NetQuantizeNormal impactNormal2 = value.ImpactNormal;
					impactNormal.FromUeVector(ref impactNormal2);
					if (SundryModel.Instance.GetModuleDebugLevel("MotorcycleFreezeWaterComponent") >= 1)
					{
						TmpVector.Set((double)value.ImpactPoint.X, (double)value.ImpactPoint.Y, (double)value.ImpactPoint.Z);
						TmpVector.MultiplyEqual(101.0);
						TsBaseVehicle? vehicleOwner2 = ActorComp.VehicleOwner;
						impactPoint2 = value.ImpactPoint;
						FVector val = FVector_NetQuantize.op_Implicit(ref impactPoint2);
						FVectorDouble val2 = TmpVector.ToUeVector(false);
						UKismetSystemLibrary.DrawDebugArrow((UObject)(object)vehicleOwner2, val, FVectorDouble.op_Implicit(ref val2), 100f, ColorUtils.LinearGreen, 0f, 0f);
					}
					MathUtils.Instance.CommonTempVector.AdditionEqual(TraceWaterCapability.ImpactPoint);
					MathUtils.Instance.CommonTempVector2.AdditionEqual(TraceWaterCapability.ImpactNormal);
				}
			}
			if (num > 0)
			{
				MathUtils.Instance.CommonTempVector.DivisionEqual((double)num);
				MathUtils.Instance.CommonTempVector2.DivisionEqual((double)num);
				FIntVector worldOriginLocation = UGameplayStatics.GetWorldOriginLocation((UObject)(object)ActorComp.VehicleOwner);
				Vector val3 = Vector.Create((double)worldOriginLocation.X, (double)worldOriginLocation.Y, (double)worldOriginLocation.Z);
				traceWaterResult = new TraceWaterResult
				{
					FoundWater = true,
					MinWaterHeight = (float)MathUtils.Instance.CommonTempVector.Z,
					ImpactPoint = MathUtils.Instance.CommonTempVector.Addition(val3, Vector.Create()),
					ImpactNormal = Vector.Create((IVector)(object)MathUtils.Instance.CommonTempVector2)
				};
			}
		}
		else
		{
			traceWaterResult = TraceWaterCapability.TraceWater(100.0, -100.0);
			if (traceWaterResult.FoundWater && !TraceWaterCapability.CeilingCheck(traceWaterResult.MinWaterHeight))
			{
				flag = true;
			}
		}
		DetectedWater = flag;
		if (DetectedWater && traceWaterResult?.ImpactNormal != null && traceWaterResult?.ImpactPoint != null)
		{
			FreezeWaterTickHandler?.Invoke(delta, traceWaterResult.ImpactPoint, traceWaterResult.ImpactNormal);
		}
	}

	private void MovementTrailCollisionHandler(bool value)
	{
		MotorcycleActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		TsBaseVehicle? vehicleOwner = ActorComp.VehicleOwner;
		if (vehicleOwner == null || !((UnrealObject)vehicleOwner).IsValid())
		{
			return;
		}
		UKuroEnviInteractionComponent? interactionComp = InteractionComp;
		if (interactionComp == null || !((UnrealObject)interactionComp).IsValid())
		{
			return;
		}
		if (value)
		{
			CreateFreezeWaterDependency();
			foreach (WaterDetectedCapability gameCapability in GameCapabilities)
			{
				gameCapability.OnWaterDetectedStart();
			}
			FKuroWaterDetectedInterfaceHelper.Execute_BroadcastWaterDetectedStart((UObject)(object)InteractionComp);
			return;
		}
		foreach (WaterDetectedCapability gameCapability2 in GameCapabilities)
		{
			gameCapability2.OnWaterDetectedEnd();
		}
		FKuroWaterDetectedInterfaceHelper.Execute_BroadcastWaterDetectedEnd((UObject)(object)InteractionComp);
	}

	private void MovementTrailCollisionTickHandler(float delta, Vector impactPoint, Vector impactNormal)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		UKuroEnviInteractionComponent? interactionComp = InteractionComp;
		if (interactionComp == null || !((UnrealObject)interactionComp).IsValid())
		{
			return;
		}
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.OnWaterDetectedTick(delta, impactPoint, impactNormal);
		}
		UKuroEnviInteractionComponent? interactionComp2 = InteractionComp;
		float num = (float)impactPoint.Z;
		FVectorDouble val = impactPoint.ToUeVector(false);
		FKuroWaterDetectedInterfaceHelper.Execute_BroadcastWaterDetectedTick((UObject)(object)interactionComp2, delta, num, FVectorDouble.op_Implicit(ref val));
	}

	private void SetPositionByMaterialParameterCollectionHandler(bool value)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (value)
		{
			return;
		}
		MotorcycleActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			TsBaseVehicle? vehicleOwner = actorComp.VehicleOwner;
			if (((vehicleOwner != null) ? new bool?(((UnrealObject)vehicleOwner).IsValid()) : ((bool?)null)) == true && IsAutonomousProxy)
			{
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)ActorComp.VehicleOwner, RenderDataManager.Instance.GetGlobalShaderParameters(), CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MovementTrailCollisionCapability.iceRiderPositionName, ref ColorUtils.LinearClear);
			}
		}
	}

	private void SetPositionByMaterialParameterCollectionTickHandler(float delta, Vector impactPoint, Vector impactNormal)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			TsBaseVehicle? vehicleOwner = actorComp.VehicleOwner;
			if (((vehicleOwner != null) ? new bool?(((UnrealObject)vehicleOwner).IsValid()) : ((bool?)null)) == true && IsAutonomousProxy)
			{
				FVector val = ((AActor)ActorComp.VehicleOwner).K2_GetActorLocation();
				TsBaseVehicle? vehicleOwner2 = ActorComp.VehicleOwner;
				UMaterialParameterCollection? globalShaderParameters = RenderDataManager.Instance.GetGlobalShaderParameters();
				FName iceRiderPositionName = CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MovementTrailCollisionCapability.iceRiderPositionName;
				FLinearColor val2 = new FLinearColor(val.X, val.Y, val.Z, 2f);
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)vehicleOwner2, globalShaderParameters, iceRiderPositionName, ref val2);
			}
		}
	}

	public void SetIsFunctionOpenOverride(bool? value)
	{
		IsFunctionOpenOverride = value;
	}

	private bool IsFunctionOpen()
	{
		if (IsFunctionOpenOverride.HasValue)
		{
			return IsFunctionOpenOverride.Value;
		}
		return FunctionModel.Instance.IsOpen(EFunctionType.MotorFreezeWater);
	}

	private bool CheckWheelHitResultIsWater(int wheelIndex)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		WheelHitResults[wheelIndex] = null;
		if (TempWheelHitResults == null || !TempWheelHitResults.TryGetValue(wheelIndex, out FHitResult value))
		{
			return false;
		}
		MotorcycleMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
			if (((vehicleMovement != null) ? new bool?(((UnrealObject)vehicleMovement).IsValid()) : ((bool?)null)) == true)
			{
				bool flag = false;
				switch (wheelIndex)
				{
				case 0:
					flag = MoveComp.VehicleMovement.GetFrontMotorHitResult(ref value);
					break;
				case 1:
					flag = MoveComp.VehicleMovement.GetBackMotorHitResult(ref value);
					break;
				default:
					return false;
				}
				if (!flag)
				{
					return false;
				}
				FHitResult val = value;
				if (!val.bBlockingHit)
				{
					return false;
				}
				if (!val.Component.IsValid(false, false))
				{
					return false;
				}
				if (UKuroCollisionLibrary.GetCollisionProfileName(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.Component), val.Item) != MotorcycleTraceWaterCapability.waterCollisionProfileName)
				{
					return false;
				}
				WheelHitResults[wheelIndex] = val;
				return true;
			}
		}
		return false;
	}

	private void OnFreezeWaterEffectTagAddOrRemove(int tagId, bool tagExist)
	{
		if (IsFunctionOpen())
		{
			if (tagExist)
			{
				StartSummonedEntityFreezeWaterEffect(tagId);
			}
			else
			{
				EndSummonedEntityFreezeWaterEffect(tagId);
			}
		}
	}

	private void StartSummonedEntityFreezeWaterEffect(int tagId)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)5);
		if (summonedEntity == null || !summonedEntity.Valid)
		{
			return;
		}
		WorldEntity? entity = summonedEntity.Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		CharacterActorComponent characterActorComponent = ((Entity)summonedEntity.Entity).CheckGetComponent<CharacterActorComponent>();
		if (characterActorComponent == null || !characterActorComponent.IsAutonomousProxy)
		{
			return;
		}
		BaseActorComponent component = ((Entity)summonedEntity.Entity).GetComponent<BaseActorComponent>();
		if (component == null)
		{
			return;
		}
		AActor? owner = component.Owner;
		if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) != true)
		{
			return;
		}
		TArray<UActorComponent> val = component.Owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		Dictionary<string, USkeletalMeshComponent> dictionary = new Dictionary<string, USkeletalMeshComponent>();
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			dictionary[((UnrealUObject)val2).GetName()] = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
		}
		List<IEffectContext> valueOrDefault = FreezeWaterEffectTagToContexts.GetValueOrDefault(tagId);
		if (valueOrDefault == null || valueOrDefault.Count == 0)
		{
			return;
		}
		foreach (IEffectContext item in valueOrDefault)
		{
			dictionary.TryGetValue(item.ComponentName, out var value);
			if (value != null && ((UnrealObject)value).IsValid())
			{
				int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)component.Owner, new Nullable(MathUtils.Instance.DefaultTransformDouble), item.AssetPath, "[OnMotorcycleWaterDetectedStart]", EffectSystemContext, EEffectType.Fight);
				item.EffectHandleId = num;
				EffectSystem.Instance.GetEffectActor(num).K2_AttachToComponent((USceneComponent?)(object)value, item.Socket, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
			}
		}
	}

	private void EndSummonedEntityFreezeWaterEffect(int tagId)
	{
		FreezeWaterEffectTagToContexts.TryGetValue(tagId, out List<IEffectContext> value);
		if (value == null || value.Count == 0)
		{
			return;
		}
		foreach (IEffectContext item in value)
		{
			int? effectHandleId = item.EffectHandleId;
			if (effectHandleId.HasValue)
			{
				EffectSystem.Instance.StopEffectById(effectHandleId.Value, $"EndSummonedEntityFreezeWaterEffect:{tagId}", immediately: false);
				item.EffectHandleId = null;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateFreezeWaterDependencyByTaskGraph_003Ed__59))]
	protected UniTask CreateFreezeWaterDependencyByTaskGraph()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFreezeWaterDependencyByTaskGraph_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFreezeWaterDependencyByTaskGraph_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadBlueprintTypeAsync_003Ed__60))]
	private static UniTask LoadBlueprintTypeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBlueprintTypeAsync_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBlueprintTypeAsync_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadKuroTrailCollisionAsset_003Ed__61<>))]
	private UniTask LoadKuroTrailCollisionAsset<T>(string path) where T : UKuroTrailCollisionAsset
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadKuroTrailCollisionAsset_003Ed__61<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadKuroTrailCollisionAsset_003Ed__61<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateFreezeWaterDependency()
	{
		if (!IsFunctionOpen() || GameCapabilities.Count > 0)
		{
			return;
		}
		MotorcycleActorComponent? actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		AActor? owner = actorComp.Owner;
		if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) != true)
		{
			return;
		}
		string text = ConfigCommonParamById.GetStringConfig("KuroTrailCollisionAsset") ?? "";
		UKuroTrailCollisionAsset val = ResourceSystem.Instance.Load<UKuroTrailCollisionAsset>(text, "js_undefined");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)73, "MotorcycleFreezeWaterComponent: kuroTrailCollisionAsset is invalid", new ReadOnlySpan<(string, object)>(("path", (object)text)));
			return;
		}
		FreezeWaterRenderCapability1 = new FreezeWaterRenderCapability(ActorComp.Owner, val);
		MovementTrailCollisionCapability = new MovementTrailCollisionCapability(ActorComp.Owner, FreezeWaterRenderCapability1.Actor, val);
		GameCapabilities.Add(FreezeWaterRenderCapability1);
		GameCapabilities.Add(MovementTrailCollisionCapability);
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.Activate();
		}
	}

	private void ClearFreezeWaterEffect()
	{
		foreach (int key in FreezeWaterEffectTagToContexts.Keys)
		{
			EndSummonedEntityFreezeWaterEffect(key);
		}
	}

	private void OnMotorcycleWaterAreaChange(bool inArea)
	{
		InNavWaterArea = inArea;
	}

	private void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver)
		{
			ClearFreezeWaterEffect();
			InNavWaterArea = false;
			DetectedWater = false;
			FreezeRunningWaterTagTask?.EndTask();
			FreezeRunningWaterTagTask = null;
			FreezeWaterPriorityManager?.TryExitAll();
		}
	}

	private void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (!info.IsDriver)
		{
			return;
		}
		Entity? passengerEntity = info.PassengerEntity;
		int valueOrDefault = ((passengerEntity == null) ? ((int?)null) : passengerEntity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId()).GetValueOrDefault();
		if (valueOrDefault == CreatureModel.Instance.GetPlayerId())
		{
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(valueOrDefault);
			PlayerTagComponent playerTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).CheckGetComponent<PlayerTagComponent>() : null);
			if (playerTagComponent != null)
			{
				FreezeRunningWaterTagTask = playerTagComponent.ListenForTagAddOrRemove(freezeRunningWaterTag, OnFreezeRunningWaterTagChanged);
			}
		}
	}

	private void OnFreezeRunningWaterTagChanged(int tagId, bool tagExist)
	{
		if (tagId == freezeRunningWaterTag && IsFunctionOpen())
		{
			if (tagExist)
			{
				FreezeWaterPriorityManager?.TryEnter(EFreezeWaterType.SetPositionByMaterialParameterCollection, "OnFreezeRunningWaterTagChanged");
				return;
			}
			FreezeWaterPriorityManager?.TryExit(EFreezeWaterType.SetPositionByMaterialParameterCollection, "OnFreezeRunningWaterTagChanged");
			FreezeWaterPriorityManager?.TryEnter(EFreezeWaterType.MovementTrailCollision, "OnFreezeRunningWaterTagChanged");
		}
	}

	private bool MovementTrailCollisionEnterCallback(ICustomPriorityCallbackParam param)
	{
		if (IsFunctionOpen() && DetectedWater)
		{
			MovementTrailCollisionHandler(value: true);
		}
		FreezeWaterEnterExitHandler = MovementTrailCollisionHandler;
		FreezeWaterTickHandler = MovementTrailCollisionTickHandler;
		return true;
	}

	private bool MovementTrailCollisionExitCallback(ICustomPriorityCallbackParam param)
	{
		MovementTrailCollisionHandler(value: false);
		FreezeWaterEnterExitHandler = null;
		FreezeWaterTickHandler = null;
		return true;
	}

	private bool SetPositionByMaterialParameterCollectionEnterCallback(ICustomPriorityCallbackParam param)
	{
		if (IsFunctionOpen() && FormationDataController.Instance.HasPlayerTag(CreatureModel.Instance.GetPlayerId(), freezeRunningWaterTag) && DetectedWater)
		{
			SetPositionByMaterialParameterCollectionHandler(value: true);
		}
		FreezeWaterEnterExitHandler = SetPositionByMaterialParameterCollectionHandler;
		FreezeWaterTickHandler = SetPositionByMaterialParameterCollectionTickHandler;
		return true;
	}

	private bool SetPositionByMaterialParameterCollectionExitCallback(ICustomPriorityCallbackParam param)
	{
		SetPositionByMaterialParameterCollectionHandler(value: false);
		FreezeWaterEnterExitHandler = null;
		FreezeWaterTickHandler = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleFreezeWaterComponent motorcycleFreezeWaterComponent = (MotorcycleFreezeWaterComponent)(object)componentTemplate;
		if (motorcycleFreezeWaterComponent.TraceWaterCapability == null)
		{
			TraceWaterCapability = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceWaterCapability), "TraceWaterCapability"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.FreezeWaterRenderCapability1 == null)
		{
			FreezeWaterRenderCapability1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeWaterRenderCapability1), "FreezeWaterRenderCapability1"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.MovementTrailCollisionCapability == null)
		{
			MovementTrailCollisionCapability = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementTrailCollisionCapability), "MovementTrailCollisionCapability"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.GameCapabilities != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameCapabilities), "GameCapabilities"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.InteractionComp == null)
		{
			InteractionComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractionComp), "InteractionComp"))
		{
			return false;
		}
		OriginMotorcycleToKuroWaterCollisionResponse = motorcycleFreezeWaterComponent.OriginMotorcycleToKuroWaterCollisionResponse;
		if (motorcycleFreezeWaterComponent.KuroTrailCollisionAsset == null)
		{
			KuroTrailCollisionAsset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KuroTrailCollisionAsset), "KuroTrailCollisionAsset"))
		{
			return false;
		}
		InNavWaterAreaInternal = motorcycleFreezeWaterComponent.InNavWaterAreaInternal;
		DetectedWaterInternal = motorcycleFreezeWaterComponent.DetectedWaterInternal;
		if (motorcycleFreezeWaterComponent.TempWheelHitResults == null)
		{
			TempWheelHitResults = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempWheelHitResults), "TempWheelHitResults"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.WheelHitResults == null)
		{
			WheelHitResults = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WheelHitResults), "WheelHitResults"))
		{
			return false;
		}
		IsAutonomousProxy = motorcycleFreezeWaterComponent.IsAutonomousProxy;
		KuroTrailCollisionAssetPath = motorcycleFreezeWaterComponent.KuroTrailCollisionAssetPath;
		if (motorcycleFreezeWaterComponent.FreezeWaterEffectTagToContexts != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeWaterEffectTagToContexts), "FreezeWaterEffectTagToContexts"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.TagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagTasks), "TagTasks"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.FreezeRunningWaterTagTask == null)
		{
			FreezeRunningWaterTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeRunningWaterTagTask), "FreezeRunningWaterTagTask"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.FreezeWaterPriorityManager == null)
		{
			FreezeWaterPriorityManager = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeWaterPriorityManager), "FreezeWaterPriorityManager"))
		{
			return false;
		}
		IsFunctionOpenOverride = motorcycleFreezeWaterComponent.IsFunctionOpenOverride;
		if (motorcycleFreezeWaterComponent.FreezeWaterEnterExitHandler == null)
		{
			FreezeWaterEnterExitHandler = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeWaterEnterExitHandler), "FreezeWaterEnterExitHandler"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.FreezeWaterTickHandler == null)
		{
			FreezeWaterTickHandler = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeWaterTickHandler), "FreezeWaterTickHandler"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.EffectSystemContext == null)
		{
			EffectSystemContext = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EffectSystemContext), "EffectSystemContext"))
		{
			return false;
		}
		if (motorcycleFreezeWaterComponent.TmpVector == null)
		{
			TmpVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		return true;
	}
}
