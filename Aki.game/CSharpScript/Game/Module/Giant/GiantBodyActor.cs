using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Role.FemaleXL.Xinyuehu.R2T1XinMd10011;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant;

public class GiantBodyActor : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public CustomPromise<UAnimMontage?> loaded;

		public CustomPromise<UniTaskVoid> blendOut;

		internal void _003CPlayMontage_003Eb__0(UAnimMontage? montage, string _)
		{
			loaded.SetResult(montage);
		}

		internal void _003CPlayMontage_003Eb__1()
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			blendOut.SetResult(default(UniTaskVoid));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayMontage_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GiantMontagePlayHandle> _003C_003Et__builder;

		public string montagePath;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		private Awaiter<UAnimMontage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiantMontagePlayHandle result;
			try
			{
				Awaiter<UAnimMontage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass17_0();
				if (!string.IsNullOrEmpty(montagePath))
				{
					_003C_003E8__1.loaded = new CustomPromise<UAnimMontage>();
					ResourceSystem.Instance.LoadAsync<UAnimMontage>(montagePath, (Action<UAnimMontage, string>)((UAnimMontage? montage, string _) =>
					{
						_003C_003E8__1.loaded.SetResult(montage);
					}), 100, "js_undefined");
					val = _003C_003E8__1.loaded.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAnimMontage>, _003CPlayMontage_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				result = new GiantMontagePlayHandle
				{
					IsHoldAtEnd = false,
					BlendOut = UniTask.CompletedTask
				};
				goto end_IL_0007;
				IL_00e0:
				UAnimMontage result2 = val.GetResult();
				if (result2 == null)
				{
					Log.Instance.Error((ELogModule)350, (ELogAuthor)19, "[GiantBodyActor] AnimMontage 加载失败", new ReadOnlySpan<(string, object)>(("path", (object)montagePath)));
					result = new GiantMontagePlayHandle
					{
						IsHoldAtEnd = false,
						BlendOut = UniTask.CompletedTask
					};
				}
				else
				{
					UAnimInstance animInstance = GetAnimInstance();
					if (animInstance == null)
					{
						result = new GiantMontagePlayHandle
						{
							IsHoldAtEnd = false,
							BlendOut = UniTask.CompletedTask
						};
					}
					else
					{
						ClearMontageBinding();
						CurrentMontage = result2;
						bool flag = !result2.bEnableAutoBlendOut;
						_003C_003E8__1.blendOut = new CustomPromise<UniTaskVoid>();
						if (!flag)
						{
							CurrentMontageBlendOutCallback = () =>
							{
								//IL_0008: Unknown result type (might be due to invalid IL or missing references)
								//IL_000e: Unknown result type (might be due to invalid IL or missing references)
								_003C_003E8__1.blendOut.SetResult(default(UniTaskVoid));
							};
							animInstance.OnMontageBlendingOut.Add((Action<UAnimMontage, bool>)OnMontageBlendingOut);
						}
						animInstance.Montage_Play(result2, 1f, (EMontagePlayReturnType)0, 0f, true);
						result = new GiantMontagePlayHandle
						{
							IsHoldAtEnd = flag,
							BlendOut = UniTask<UniTaskVoid>.op_Implicit(_003C_003E8__1.blendOut.Promise)
						};
					}
				}
				end_IL_0007:;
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

	private static AActor? Actor;

	private static ABP_GhostTitan_C? GhostTitanAnim;

	[StaticVariableRuleIgnore]
	private static readonly FVector SightTargetVector;

	private static UAnimMontage? CurrentMontage;

	private static Action? CurrentMontageBlendOutCallback;

	static GiantBodyActor()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SightTargetVector = new FVector(0f, 0f, 0f);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Actor = null;
		GhostTitanAnim = null;
		CurrentMontage = null;
		CurrentMontageBlendOutCallback = null;
	}

	public static void ResetStaticDefaultValue()
	{
		Actor = null;
		GhostTitanAnim = null;
		CurrentMontage = null;
		CurrentMontageBlendOutCallback = null;
	}

	public static void Spawn(Action? onSpawned = null)
	{
		string path = GiantConfig.GetGiantBodyActorClassPath();
		if (path == null)
		{
			return;
		}
		ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)31), (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? actorClass, string _) =>
			{
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				if (actorClass == null)
				{
					Log.Instance.Error((ELogModule)350, (ELogAuthor)19, "[GiantBodyActor] 巨人本体蓝图类加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				}
				else
				{
					FTransformDouble val = GiantConfig.GetGiantBodyTransform() ?? MathUtils.Instance.DefaultTransformDouble;
					AActor val2 = ActorSystem.Instance.Get(UClass.op_Implicit(actorClass), val, (AActor)null, true);
					if (val2 != null && ((UnrealObject)val2).IsValid())
					{
						FVector scale3D = val.GetScale3D();
						val2.D_SetActorScale3D(FVectorDouble.op_Implicit(ref scale3D));
						Actor = val2;
						onSpawned?.Invoke();
					}
				}
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	public static void SetBodyVisible(bool visible)
	{
		AActor actor = Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			actor.SetActorHiddenInGame(!visible);
		}
	}

	public static void Destroy()
	{
		ClearMontageBinding();
		GhostTitanAnim = null;
		AActor? actor = Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			ActorSystem.Instance.Put("GiantBodyActor.Destroy", Actor, (TClearFunction)null);
		}
		Actor = null;
	}

	public static bool IsSpawned()
	{
		AActor? actor = Actor;
		if (actor == null)
		{
			return false;
		}
		return ((UnrealObject)actor).IsValid();
	}

	public static AActor? GetActor()
	{
		return Actor;
	}

	public static void SetCurrentIdleAnimKey(string idleKey)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ABP_GhostTitan_C ghostTitanAnim = GetGhostTitanAnim();
		if (ghostTitanAnim != null)
		{
			ghostTitanAnim.CurrentIdleType = FNameUtil.GetDynamicFName(idleKey) ?? FNameUtil.NONE;
		}
	}

	public static void SetRestVariantIsA(bool value)
	{
		ABP_GhostTitan_C ghostTitanAnim = GetGhostTitanAnim();
		if (ghostTitanAnim != null)
		{
			ghostTitanAnim.RestVariantIsA = value;
		}
	}

	public static void SetSightTargetDirect(float x, float y, float z)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ABP_GhostTitan_C ghostTitanAnim = GetGhostTitanAnim();
		if (ghostTitanAnim != null)
		{
			FVector sightTargetVector = SightTargetVector;
			sightTargetVector.X = x;
			sightTargetVector.Y = y;
			sightTargetVector.Z = z;
			ghostTitanAnim.SightTargetDirect = sightTargetVector;
		}
	}

	public static void SetSightPlayingSpecial(bool value)
	{
		ABP_GhostTitan_C ghostTitanAnim = GetGhostTitanAnim();
		if (ghostTitanAnim != null)
		{
			ghostTitanAnim.IsPlayingSpecial = value;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayMontage_003Ed__17))]
	public static UniTask<GiantMontagePlayHandle> PlayMontage(string montagePath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMontage_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<GiantMontagePlayHandle>.Create();
		obj.montagePath = montagePath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMontage_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void StopCurrentMontage()
	{
		UAnimInstance animInstance = GetAnimInstance();
		UAnimMontage currentMontage = CurrentMontage;
		if (animInstance != null && currentMontage != null)
		{
			animInstance.Montage_Stop(0.25f, currentMontage);
		}
	}

	private static void OnMontageBlendingOut(UAnimMontage? montage, bool bInterrupted)
	{
		if (montage == CurrentMontage)
		{
			Action? currentMontageBlendOutCallback = CurrentMontageBlendOutCallback;
			ClearMontageBinding();
			currentMontageBlendOutCallback?.Invoke();
		}
	}

	private static void ClearMontageBinding()
	{
		UAnimInstance animInstance = GetAnimInstance();
		if (animInstance != null)
		{
			animInstance.OnMontageBlendingOut.Remove((Action<UAnimMontage, bool>)OnMontageBlendingOut);
		}
		CurrentMontage = null;
		CurrentMontageBlendOutCallback = null;
	}

	private static ABP_GhostTitan_C? GetGhostTitanAnim()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ABP_GhostTitan_C ghostTitanAnim = GhostTitanAnim;
		if (ghostTitanAnim != null && ((UnrealObject)ghostTitanAnim).IsValid())
		{
			return ghostTitanAnim;
		}
		UAnimInstance animInstance = GetAnimInstance();
		if (animInstance == null || !((UnrealUObject)animInstance).IsA(ABP_GhostTitan_C.StaticClass()))
		{
			return null;
		}
		return GhostTitanAnim = animInstance as ABP_GhostTitan_C;
	}

	private static UAnimInstance? GetAnimInstance()
	{
		USkeletalMeshComponent? skeletalMesh = GetSkeletalMesh();
		if (skeletalMesh == null)
		{
			return null;
		}
		return skeletalMesh.GetAnimInstance();
	}

	public static USkeletalMeshComponent? GetSkeletalMesh()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AActor actor = Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		return (USkeletalMeshComponent?)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
	}
}
