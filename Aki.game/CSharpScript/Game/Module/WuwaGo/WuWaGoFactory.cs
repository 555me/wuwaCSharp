using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoFactory : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateApplique_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UStaticMesh mesh;

		public Rotator rotator;

		public Vector position;

		public string materialPath;

		private AActor _003CappliqueActor_003E5__2;

		private UStaticMeshComponent _003CstaticMeshComp_003E5__3;

		private Awaiter<UMaterialInstance?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AActor result;
			try
			{
				Awaiter<UMaterialInstance> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ef;
				}
				UStaticMesh val2 = mesh;
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					result = null;
				}
				else
				{
					_003CappliqueActor_003E5__2 = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
					AActor val3 = _003CappliqueActor_003E5__2;
					if (val3 == null || !((UnrealObject)val3).IsValid())
					{
						ActorSystem.Instance.Put("WuWaGoFactory.CreateApplique fail", _003CappliqueActor_003E5__2, (TClearFunction)null);
						result = null;
					}
					else
					{
						_003CappliqueActor_003E5__2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
						int num2 = WuWaGoGlobal.Setting.SingleGridSize / 100;
						Transform val4 = Transform.Create((IQuat)(object)rotator.Quaternion((Quat)null), (IVector)(object)position, (IVector)(object)Vector.Create((double)num2, (double)num2, (double)num2));
						AActor val5 = _003CappliqueActor_003E5__2;
						FTransformDouble val6 = val4.ToUeTransform();
						ActorExtensions.D_K2_SetActorTransform(val5, ref val6, false, (FHitResult)null, true);
						UActorComponent val7 = _003CappliqueActor_003E5__2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
						_003CstaticMeshComp_003E5__3 = (UStaticMeshComponent)(object)((val7 is UStaticMeshComponent) ? val7 : null);
						if (((UnrealObject)_003CstaticMeshComp_003E5__3).IsValid())
						{
							_003CstaticMeshComp_003E5__3.SetStaticMesh(mesh);
							CustomPromise<UMaterialInstance?> promise = new CustomPromise<UMaterialInstance>();
							ResourceSystem.Instance.LoadAsync<UMaterialInstance>(materialPath, (Action<UMaterialInstance, string>)((UMaterialInstance? result3, string _) =>
							{
								promise.SetResult(result3);
							}), 100, "js_undefined");
							val = promise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UMaterialInstance>, _003CCreateApplique_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_01ef;
						}
						result = _003CappliqueActor_003E5__2;
					}
				}
				goto end_IL_0007;
				IL_01ef:
				UMaterialInstance result2 = val.GetResult();
				if (result2 != null && ((UnrealObject)result2).IsValid())
				{
					((UPrimitiveComponent)_003CstaticMeshComp_003E5__3).SetMaterial(0, (UMaterialInterface)(object)result2);
				}
				((UPrimitiveComponent)_003CstaticMeshComp_003E5__3).SetCollisionEnabled((ECollisionEnabled)0);
				result = _003CappliqueActor_003E5__2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CappliqueActor_003E5__2 = null;
				_003CstaticMeshComp_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CappliqueActor_003E5__2 = null;
			_003CstaticMeshComp_003E5__3 = null;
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
	private struct _003CCreateCanMoveTipsApplique_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UStaticMesh mesh;

		public Vector position;

		public Rotator rotator;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				UStaticMesh val2 = mesh;
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					result = null;
				}
				else
				{
					if (((UnrealObject)mesh).IsValid())
					{
						val = CreateApplique(((FSoftObjectPtr)WuWaGoGlobal.Setting.CanMoveGridTipsMaterial1).ToAssetPathName(), position, rotator, mesh).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CCreateCanMoveTipsApplique_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_00b3;
					}
					result = null;
				}
				goto end_IL_0007;
				IL_00b3:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CCreateGridLinkApplique_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UStaticMesh mesh;

		public EWuWaGoGridLinkType gridLinkType;

		public Vector position;

		public Rotator rotator;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				UStaticMesh val2 = mesh;
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					result = null;
				}
				else
				{
					string appliqueMaterialPath = WuWaGoGlobal.GetAppliqueMaterialPath(gridLinkType);
					if (appliqueMaterialPath != null)
					{
						val = CreateApplique(appliqueMaterialPath, position, rotator, mesh).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CCreateGridLinkApplique_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_00a5;
					}
					result = null;
				}
				goto end_IL_0007;
				IL_00a5:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CCreateRole_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TsBaseCharacter> _003C_003Et__builder;

		public EWuWaGoRoleType type;

		public Rotator rotator;

		public Vector position;

		private TsBaseCharacter _003CroleActor_003E5__2;

		private Awaiter<UClass?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Invalid comparison between Unknown and I4
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsBaseCharacter result;
			try
			{
				Awaiter<UClass> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0367;
				}
				string roleClassPath = WuWaGoGlobal.GetRoleClassPath(type);
				if (roleClassPath != null && !StringUtils.IsBlank(roleClassPath))
				{
					CustomPromise<UClass?> promise = new CustomPromise<UClass>();
					ResourceSystem.Instance.LoadAsync<UClass>(roleClassPath, (Action<UClass, string>)((UClass? result4, string _) =>
					{
						promise.SetResult(result4);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UClass>, _003CCreateRole_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "创建角色失败，找不到RoleClass", new ReadOnlySpan<(string, object)>(("type", (object)type)));
				result = null;
				goto end_IL_0007;
				IL_0367:
				UClass result2 = val.GetResult();
				if (result2 != null && ((UnrealObject)result2).IsValid())
				{
					((ACharacter)_003CroleActor_003E5__2).Mesh.SetAnimClass(UClass.op_Implicit(result2));
				}
				UAnimInstance animInstance = ((ACharacter)_003CroleActor_003E5__2).Mesh.GetAnimInstance();
				((UKuroAnimInstanceMonster)((animInstance is UKuroAnimInstanceMonster) ? animInstance : null)).bInBattleState = true;
				goto IL_03af;
				IL_03af:
				UCharacterMovementComponent characterMovement = ((ACharacter)_003CroleActor_003E5__2).CharacterMovement;
				if (characterMovement != null)
				{
					characterMovement.GravityScale = 2f;
					characterMovement.SetMovementMode((EMovementMode)1, (byte)0);
				}
				USkeletalMeshComponent mesh = ((ACharacter)_003CroleActor_003E5__2).Mesh;
				UAnimInstance val2 = ((mesh != null) ? mesh.GetAnimInstance() : null);
				if (val2 != null)
				{
					UAnimInstance obj = ((val2 is UKuroAnimInstanceMonster) ? val2 : null);
					if (obj != null)
					{
						((UKuroAnimInstance)obj).OnComponentStart();
					}
				}
				result = _003CroleActor_003E5__2;
				goto end_IL_0007;
				IL_00f6:
				UClass result3 = val.GetResult();
				if (result3 == null || !((UnrealObject)result3).IsValid())
				{
					result = null;
				}
				else
				{
					Transform val3 = Transform.Create((IQuat)(object)rotator.Quaternion((Quat)null), (IVector)(object)position, (IVector)(object)Vector.OneVector);
					UWorld? world = GlobalData.World;
					TSubclassOf<AActor> val4 = TSubclassOf<AActor>.op_Implicit(result3);
					FTransformDouble val5 = val3.ToUeTransform();
					_003CroleActor_003E5__2 = UObjectPool.D_SpawnActor((UObject)(object)world, val4, ref val5, (ESpawnActorCollisionHandlingMethod)1, (AActor)null, (APawn)null) as TsBaseCharacter;
					if (((UnrealObject)_003CroleActor_003E5__2).IsValid())
					{
						double z = position.Z;
						USkeletalMeshComponent mesh2 = ((ACharacter)_003CroleActor_003E5__2).Mesh;
						double num2 = z - (double)((mesh2 != null) ? ((USceneComponent)mesh2).RelativeLocation.Z : 0f);
						FVectorDouble val6 = Vector.Create(position.X, position.Y, num2).ToUeVector(false);
						((AActor)_003CroleActor_003E5__2).D_K2_SetActorLocation(val6, false, ref WorldGlobal.SweepHitResult, true);
						if (!((APawn)_003CroleActor_003E5__2).AIControllerClass.IsValid())
						{
							((APawn)_003CroleActor_003E5__2).AIControllerClass = new TSubclassOf<AController>(AKuroAIController.StaticClass());
						}
						((APawn)_003CroleActor_003E5__2).SpawnDefaultController();
						((AActor)_003CroleActor_003E5__2).Kuro_SetRole((EKuroNetRole)2);
						_003CroleActor_003E5__2.RenderType = (((int)type != 0) ? ECharacterRenderingType.Monster : ECharacterRenderingType.LocalPlayer);
						CharRenderingComponent? charRenderingComponent = _003CroleActor_003E5__2.CharRenderingComponent;
						if (charRenderingComponent != null && ((UnrealObject)charRenderingComponent).IsValid() && !_003CroleActor_003E5__2.CharRenderingComponent.CheckInit())
						{
							_003CroleActor_003E5__2.CharRenderingComponent.Init(_003CroleActor_003E5__2.RenderType);
						}
						USkeletalMeshComponent mesh3 = ((ACharacter)_003CroleActor_003E5__2).Mesh;
						if (mesh3 != null && ((UnrealObject)mesh3).IsValid())
						{
							((AActor)_003CroleActor_003E5__2).SetActorEnableCollision((int)type == 0);
							string roleAnimClassPath = WuWaGoGlobal.GetRoleAnimClassPath(type);
							if (roleAnimClassPath != null && !StringUtils.IsBlank(roleAnimClassPath))
							{
								CustomPromise<UClass?> aBpPromise = new CustomPromise<UClass>();
								ResourceSystem.Instance.LoadAsync<UClass>(roleAnimClassPath, (Action<UClass, string>)((UClass? aBpClass, string _) =>
								{
									aBpPromise.SetResult(aBpClass);
								}), 100, "js_undefined");
								val = aBpPromise.Promise.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UClass>, _003CCreateRole_003Ed__7>(ref val, ref this);
									return;
								}
								goto IL_0367;
							}
						}
						goto IL_03af;
					}
					result = null;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleActor_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleActor_003E5__2 = null;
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

	private static Dictionary<AActor, Action>? _attackHitListeners;

	static WuWaGoFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_attackHitListeners = new Dictionary<AActor, Action>();
	}

	public static void ResetStaticDefaultValue()
	{
		_attackHitListeners = null;
	}

	public static void RegisterAttackHitListener(AActor? actor, Action listener)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			_attackHitListeners[actor] = listener;
		}
	}

	public static void UnregisterAttackHitListener(AActor? actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			_attackHitListeners?.Remove(actor);
		}
	}

	public static void DispatchAttackHit(AActor? actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid() && _attackHitListeners != null && _attackHitListeners.TryGetValue(actor, out Action value))
		{
			value();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateRole_003Ed__7))]
	public static UniTask<TsBaseCharacter?> CreateRole(EWuWaGoRoleType type, Vector position, Rotator rotator)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRole_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<TsBaseCharacter>.Create();
		obj.type = type;
		obj.position = position;
		obj.rotator = rotator;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRole_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static bool DestroyRole(AActor actor)
	{
		((TsBaseCharacter)(object)actor).CharRenderingComponent?.Destroy();
		UObjectPool.DespawnActor(actor, false);
		return true;
	}

	[AsyncStateMachine(typeof(_003CCreateGridLinkApplique_003Ed__9))]
	public static UniTask<AActor?> CreateGridLinkApplique(EWuWaGoGridLinkType gridLinkType, Vector position, Rotator rotator, UStaticMesh? mesh)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridLinkApplique_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj.gridLinkType = gridLinkType;
		obj.position = position;
		obj.rotator = rotator;
		obj.mesh = mesh;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridLinkApplique_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCanMoveTipsApplique_003Ed__10))]
	public static UniTask<AActor?> CreateCanMoveTipsApplique(Vector position, Rotator rotator, UStaticMesh? mesh)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCanMoveTipsApplique_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj.position = position;
		obj.rotator = rotator;
		obj.mesh = mesh;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCanMoveTipsApplique_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateApplique_003Ed__11))]
	private static UniTask<AActor?> CreateApplique(string materialPath, Vector position, Rotator rotator, UStaticMesh? mesh)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateApplique_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj.materialPath = materialPath;
		obj.position = position;
		obj.rotator = rotator;
		obj.mesh = mesh;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateApplique_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static bool DestroyApplique(AActor actor)
	{
		return ActorSystem.Instance.Put("WuWaGoFactory.DestroyApplique", actor, (TClearFunction)null);
	}
}
