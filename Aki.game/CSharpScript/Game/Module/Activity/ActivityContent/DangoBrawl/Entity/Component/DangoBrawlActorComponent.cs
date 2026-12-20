using System;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;

public class DangoBrawlActorComponent : ActivityGameplayComponentBase<IDangoBrawlEntityData>
{
	private ACharacter? Actor;

	private UniTaskCompletionSource? SpawnSource;

	private bool IsDisposed;

	private CharRenderingComponent? RenderComp;

	private double BornLocationZ;

	public override Type[] Dependencies => new Type[1] { typeof(DangoBrawlDataComponent) };

	public ACharacter? SpawnedActor => Actor;

	public bool IsAnimationReady { get; private set; }

	public USkeletalMeshComponent? GetBodyMesh()
	{
		ACharacter? actor = Actor;
		if (actor == null)
		{
			return null;
		}
		return actor.Mesh;
	}

	public double GetBornLocationZ()
	{
		return BornLocationZ;
	}

	public double GetActorLocationZ()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (Actor == null)
		{
			return BornLocationZ;
		}
		return ((AActor)Actor).D_K2_GetActorLocation().Z;
	}

	public FVectorDouble GetActorWorldLocation(double zOffset = 0.0)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Actor == null)
		{
			return new FVectorDouble(0.0, 0.0, BornLocationZ + zOffset);
		}
		FVectorDouble result = ((AActor)Actor).D_K2_GetActorLocation();
		result.Z += zOffset;
		return result;
	}

	public void SetActorLocationZ(double z)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Actor != null)
		{
			FVectorDouble val = ((AActor)Actor).D_K2_GetActorLocation();
			val.Z = z;
			FHitResult val2 = null;
			((AActor)Actor).D_K2_SetActorLocation(val, false, ref val2, true);
		}
	}

	public Nullable GetRootBoneTransform()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ACharacter? actor = Actor;
		USkeletalMeshComponent val = ((actor != null) ? actor.Mesh : null);
		if (val == null)
		{
			return null;
		}
		return ((USceneComponent)val).D_GetSocketTransform(FNameUtil.GetDynamicFName("Root").Value, (ERelativeTransformSpace)0);
	}

	public UAnimInstance? GetAnimInstance()
	{
		if (Actor == null)
		{
			return null;
		}
		USkeletalMeshComponent mesh = Actor.Mesh;
		UAnimInstance val = ((mesh != null) ? mesh.GetAnimInstance() : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent 获取 AnimInstance 失败：AnimInstance 为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return val;
	}

	public UniTask SpawnAsync()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected Obj, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		if (IsDisposed)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent 已 End，禁止 SpawnAsync", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		if (SpawnSource != null)
		{
			return SpawnSource.Task;
		}
		DangoBrawlDataComponent dangoBrawlDataComponent = OwnerEntity.CheckGetComponent<DangoBrawlDataComponent>();
		if (dangoBrawlDataComponent == null)
		{
			return UniTask.CompletedTask;
		}
		int dangoId = dangoBrawlDataComponent.Data.DangoId;
		string actorClassPath = "";
		string abpPath = "";
		bool isSelf = dangoBrawlDataComponent.Data.Identity == EDangoBrawlSide.Self;
		if (isSelf)
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(dangoId);
			object obj;
			DangoBrawlRole valueOrDefault;
			if (!roleConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = roleConfigById.GetValueOrDefault();
				obj = valueOrDefault.BlueprintPath;
			}
			if (obj == null)
			{
				obj = "";
			}
			actorClassPath = (string)obj;
			object obj2;
			if (!roleConfigById.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = roleConfigById.GetValueOrDefault();
				obj2 = valueOrDefault.ABpPath;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			abpPath = (string)obj2;
		}
		else
		{
			Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(dangoId);
			object obj3;
			DangoBrawlOpponent valueOrDefault2;
			if (!opponentConfigById.HasValue)
			{
				obj3 = null;
			}
			else
			{
				valueOrDefault2 = opponentConfigById.GetValueOrDefault();
				obj3 = valueOrDefault2.BlueprintPath;
			}
			if (obj3 == null)
			{
				obj3 = "";
			}
			actorClassPath = (string)obj3;
			object obj4;
			if (!opponentConfigById.HasValue)
			{
				obj4 = null;
			}
			else
			{
				valueOrDefault2 = opponentConfigById.GetValueOrDefault();
				obj4 = valueOrDefault2.ABpPath;
			}
			if (obj4 == null)
			{
				obj4 = "";
			}
			abpPath = (string)obj4;
		}
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(isSelf ? "Born_Player" : "Born_NPC").Value, (ECollectActorType)0);
		FTransformDouble bornTransform;
		if (actorWithTag != null)
		{
			bornTransform = actorWithTag.D_GetTransformWithUpdate();
		}
		else
		{
			Log instance = Log.Instance;
			(string, object) reference = ("positionTag", isSelf ? "Born_Player" : "Born_NPC");
			instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent 找不到出生点 Actor", new ReadOnlySpan<(string, object)>(in reference));
			FRotator val = new FRotator(0f, 0f, 0f);
			FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
			FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
			FVector val4 = FVectorDouble.op_Implicit(ref val3);
			bornTransform = new FTransformDouble(ref val, ref val2, ref val4);
		}
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		SpawnSource = tcs;
		BornLocationZ = bornTransform.GetTranslation().Z;
		if (!string.IsNullOrEmpty(actorClassPath) && !actorClassPath.EndsWith("_C"))
		{
			actorClassPath += "_C";
		}
		if (!string.IsNullOrEmpty(abpPath) && !abpPath.EndsWith("_C"))
		{
			abpPath += "_C";
		}
		ResourceSystem.Instance.LoadAsync<UBlueprintGeneratedClass>(actorClassPath, (Action<UBlueprintGeneratedClass, string>)((UBlueprintGeneratedClass? loadedClass, string _) =>
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			if (IsDisposed)
			{
				tcs.TrySetResult();
			}
			else if (loadedClass == null)
			{
				Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent 加载蓝图失败", new ReadOnlySpan<(string, object)>(("actorClassPath", (object)actorClassPath)));
				tcs.TrySetResult();
			}
			else
			{
				DangoBrawlActorComponent dangoBrawlActorComponent = this;
				AActor val5 = UKuroActorManager.D_SpawnActor((UObject)(object)Info.Instance.World, TSubclassOf<AActor>.op_Implicit((UClass)(object)loadedClass), ref bornTransform, (ESpawnActorCollisionHandlingMethod)1, (AActor)null, (APawn)null, false);
				dangoBrawlActorComponent.Actor = (ACharacter?)(object)((val5 is ACharacter) ? val5 : null);
				if (Actor == null)
				{
					Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent Spawn 失败", new ReadOnlySpan<(string, object)>(("actorClassPath", (object)actorClassPath)));
					tcs.TrySetResult();
				}
				else
				{
					RenderComp = ((AActor)Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
					if (RenderComp != null && !RenderComp.CheckInit())
					{
						RenderComp.Init(ECharacterRenderingType.Default);
					}
					if (string.IsNullOrEmpty(abpPath))
					{
						Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent ABpPath 为空，蒙太奇将无法播放", new ReadOnlySpan<(string, object)>(("dangoId", (object)dangoId)));
						tcs.TrySetResult();
					}
					else
					{
						AudioSystem.Instance.SetRtpcValue("sys_game_3_7_tuanzi_pan", (float)((!isSelf) ? 1 : (-1)), (Nullable)new SetRtpcValueArgs((int?)null, (Nullable)null, (AActor)(object)Actor));
						ResourceSystem.Instance.LoadAsync<UClass>(abpPath, (Action<UClass, string>)((UClass? animClass, string text) =>
						{
							//IL_0076: Unknown result type (might be due to invalid IL or missing references)
							if (IsDisposed)
							{
								tcs.TrySetResult();
							}
							else if (animClass == null)
							{
								Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "DangoBrawlActorComponent 加载动画蓝图失败", new ReadOnlySpan<(string, object)>(("abpPath", (object)abpPath)));
								tcs.TrySetResult();
							}
							else
							{
								ACharacter? actor = Actor;
								if (actor != null)
								{
									USkeletalMeshComponent mesh = actor.Mesh;
									if (mesh != null)
									{
										mesh.SetAnimClass(animClass.ClassStackOnlyPtr);
									}
								}
								UAnimInstance animInstance = GetAnimInstance();
								IsAnimationReady = animInstance != null;
								tcs.TrySetResult();
							}
						}), 100, "js_undefined");
					}
				}
			}
		}), 100, "js_undefined");
		return tcs.Task;
	}

	protected override void OnEnd()
	{
		IsDisposed = true;
		IsAnimationReady = false;
		RenderComp = null;
		if (Actor != null)
		{
			((AActor)Actor).K2_DestroyActor();
			Actor = null;
		}
	}
}
