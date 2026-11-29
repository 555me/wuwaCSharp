using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/BulletBlueprintFunctionLibrary.BulletBlueprintFunctionLibrary_C")]
public class BulletBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreateBulletForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public FString bulletRowName;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __CreateBulletFromGA_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;

		[FieldOffset(8)]
		public FString bulletRowName;

		[FieldOffset(32)]
		public FTransformDouble initialTransform;

		[FieldOffset(96)]
		public FString skillId;

		[FieldOffset(112)]
		public bool needSync;

		[FieldOffset(120)]
		public FVectorDouble targetLocation;

		[FieldOffset(144)]
		public FString trackTargetSocket;

		[FieldOffset(160)]
		public nint __WorldContext;

		[FieldOffset(168)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBulletActorById_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DestroyBullet_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public bool isSummonChildBullet;

		[FieldOffset(5)]
		public bool destroyEffectImmediately;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DestroyAllBullet_FunctionParams
	{
		[FieldOffset(0)]
		public bool summonChild;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __DestroySpecifiedBullet_FunctionParams
	{
		[FieldOffset(0)]
		public int ownerId;

		[FieldOffset(4)]
		public FName bulletName;

		[FieldOffset(16)]
		public bool summonChild;

		[FieldOffset(20)]
		public int includeTeammate;

		[FieldOffset(24)]
		public float interval;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSpecifiedBulletCount_FunctionParams
	{
		[FieldOffset(0)]
		public int ownerId;

		[FieldOffset(4)]
		public FName bulletName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCharacterLaunchedBulletIds_FunctionParams
	{
		[FieldOffset(0)]
		public int characterId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DebugShowBulletCollision_FunctionParams
	{
		[FieldOffset(0)]
		public bool isShow;

		[FieldOffset(4)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DebugShowBulletTrace_FunctionParams
	{
		[FieldOffset(0)]
		public bool isShow;

		[FieldOffset(4)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIsShowBulletCollision_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIsShowBulletTrace_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __FrozenBulletTimeByBulletName_FunctionParams
	{
		[FieldOffset(0)]
		public nint character;

		[FieldOffset(8)]
		public FString bulletDataName;

		[FieldOffset(24)]
		public float time;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetEntityIdByCustomKey_FunctionParams
	{
		[FieldOffset(0)]
		public int attackerId;

		[FieldOffset(8)]
		public FString customKey;

		[FieldOffset(24)]
		public int targetId;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllBullet_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetBulletTransform_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FTransformDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBulletAttacker_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBulletCollision_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBulletName_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetBulletStopHitTrue_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetBulletTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint character;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetBulletSummon_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SetBulletTransform_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(16)]
		public FTransformDouble newTransform;

		[FieldOffset(80)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetBeginSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public float newSpeed;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __CalcPipe_FunctionParams
	{
		[FieldOffset(0)]
		public FVector centerPoint;

		[FieldOffset(12)]
		public FVector forward;

		[FieldOffset(24)]
		public FVector up;

		[FieldOffset(36)]
		public float outsideRadius;

		[FieldOffset(40)]
		public float insideRadius;

		[FieldOffset(44)]
		public float height;

		[FieldOffset(48)]
		public int sectionNum;

		[FieldOffset(56)]
		public byte outVertices;

		[FieldOffset(72)]
		public byte outTriangles;

		[FieldOffset(88)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __CalcSector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector centerPoint;

		[FieldOffset(12)]
		public FVector forward;

		[FieldOffset(24)]
		public FVector up;

		[FieldOffset(36)]
		public float inAngle;

		[FieldOffset(40)]
		public float radius;

		[FieldOffset(44)]
		public float height;

		[FieldOffset(48)]
		public int sectionNum;

		[FieldOffset(56)]
		public byte verticesArray;

		[FieldOffset(72)]
		public byte trianglesArray;

		[FieldOffset(88)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2112)]
	protected ref struct __CalcBulletInitLocation_FunctionParams
	{
		[FieldOffset(0)]
		public byte dataMain;

		[FieldOffset(2000)]
		public nint attacker;

		[FieldOffset(2016)]
		public FTransformDouble target;

		[FieldOffset(2080)]
		public nint __WorldContext;

		[FieldOffset(2088)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2024)]
	protected ref struct __AttachToBone_FunctionParams
	{
		[FieldOffset(0)]
		public nint meshComp;

		[FieldOffset(8)]
		public nint bulletActor;

		[FieldOffset(16)]
		public byte dataMain;

		[FieldOffset(2016)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2112)]
	protected ref struct __CalcBulletInitRotator_FunctionParams
	{
		[FieldOffset(0)]
		public byte dataMain;

		[FieldOffset(2000)]
		public nint bulletActor;

		[FieldOffset(2008)]
		public nint attacker;

		[FieldOffset(2016)]
		public FTransformDouble target;

		[FieldOffset(2080)]
		public nint parentBulletActor;

		[FieldOffset(2088)]
		public nint __WorldContext;

		[FieldOffset(2096)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2072)]
	protected ref struct __CalcBulletRotator_FunctionParams
	{
		[FieldOffset(0)]
		public byte dataMain;

		[FieldOffset(2000)]
		public nint bulletActor;

		[FieldOffset(2008)]
		public nint attacker;

		[FieldOffset(2016)]
		public FVectorDouble target;

		[FieldOffset(2040)]
		public float delta;

		[FieldOffset(2048)]
		public nint __WorldContext;

		[FieldOffset(2056)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2048)]
	protected ref struct __CalcBulletLocation_FunctionParams
	{
		[FieldOffset(0)]
		public byte dataMain;

		[FieldOffset(2000)]
		public nint bulletActor;

		[FieldOffset(2008)]
		public float delta;

		[FieldOffset(2016)]
		public nint __WorldContext;

		[FieldOffset(2024)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCampRelationship_FunctionParams
	{
		[FieldOffset(0)]
		public int camp1;

		[FieldOffset(4)]
		public int camp2;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCamp_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __NotifyProcessKuroBulletOperationList_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __NotifyExistedImmediatelyOperation_FunctionParams
	{
		[FieldOffset(0)]
		public byte operation;

		[FieldOffset(88)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/BulletBlueprintFunctionLibrary.BulletBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float CreateBulletForDebug(TsBaseCharacter owner, string bulletRowName)
	{
		return BulletController.Instance.CreateBulletForDebug(owner, bulletRowName);
	}

	private static string GetSpecialBulletToSkillId(string bulletRowName, string skillId)
	{
		if (skillId != "")
		{
			return skillId;
		}
		int valueOrDefault = SpecialBulletToSkillIdMap.Values.GetValueOrDefault(bulletRowName, 0);
		if (valueOrDefault == 0)
		{
			return "";
		}
		return valueOrDefault.ToString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int CreateBulletFromGA(TsBaseCharacter owner, string bulletRowName, FTransformDouble initialTransform, string skillId, bool needSync = true, FVectorDouble targetLocation = default(FVectorDouble), string trackTargetSocket = "")
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		string specialBulletToSkillId = GetSpecialBulletToSkillId(bulletRowName, skillId);
		if (specialBulletToSkillId == "")
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)36, "CreateBulletFromGA的SkillId为空", new ReadOnlySpan<(string, object)>(("bullet", (object)bulletRowName)));
			return -1;
		}
		long? skillContextId = BulletUtil.GetSkillContextId(owner.GetEntityNoBlueprint(), int.Parse(specialBulletToSkillId));
		BulletController instance = BulletController.Instance;
		Nullable initialTransform2 = initialTransform;
		BulletController.BulletCreateParams bulletCreateParams = new BulletController.BulletCreateParams
		{
			SkillId = int.Parse(specialBulletToSkillId),
			SkillContextId = skillContextId,
			SyncType = (needSync ? EBulletSyncType.SyncCreate : EBulletSyncType.Local),
			InitTargetLocation = targetLocation
		};
		Entity? entityNoBlueprint = owner.GetEntityNoBlueprint();
		bulletCreateParams.BattleContext = ((entityNoBlueprint == null) ? null : entityNoBlueprint.GetComponent<BaseSkillComponent>()?.GetSkill(int.Parse(specialBulletToSkillId))?.BattleContext);
		bulletCreateParams.TrackTargetSocket = trackTargetSocket;
		return ((ObjectBase)(instance.CreateBulletCustomTarget(owner, bulletRowName, initialTransform2, bulletCreateParams, skillContextId, EBulletCreateSource.Skill)?)).Id ?? (-1);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static AActor? GetBulletActorById(int id)
	{
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return null;
		}
		return val.GetComponent<BulletActorComponent>().Owner;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool DestroyBullet(int id, bool isSummonChildBullet, bool destroyEffectImmediately = false)
	{
		BulletController.Instance.DestroyBullet(id, isSummonChildBullet, EBulletDestroyReason.Normal, destroyEffectImmediately);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DestroyAllBullet(bool summonChild = false)
	{
		BulletController.Instance.DestroyAllBullet(summonChild);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DestroySpecifiedBullet(int ownerId, FName bulletName, bool summonChild = false, int includeTeammate = 0, float interval = 0f)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		BulletController.Instance.DestroySpecifiedBullet(ownerId, bulletName, summonChild, includeTeammate, interval);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetSpecifiedBulletCount(int ownerId, FName bulletName)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BulletController.Instance.GetSpecifiedBulletCount(ownerId, bulletName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<int>? GetCharacterLaunchedBulletIds(int characterId)
	{
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(characterId);
		if (bulletSetByAttacker == null)
		{
			return null;
		}
		TArray<int> val = new TArray<int>();
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			val.Add(((ObjectBase)item).Id);
		}
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DebugShowBulletCollision(bool isShow, int entityId)
	{
		BulletModel.Instance.SetBulletCollisionDraw(entityId, isShow);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void DebugShowBulletTrace(bool isShow, int entityId)
	{
		BulletModel.Instance.SetBulletTraceDraw(entityId, isShow);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetIsShowBulletCollision(int entityId)
	{
		return BulletModel.Instance.ShowBulletCollision(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetIsShowBulletTrace(int entityId)
	{
		return BulletModel.Instance?.ShowBulletTrace(entityId) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void FrozenBulletTimeByBulletName(TsBaseCharacter character, string bulletDataName, float time)
	{
		BulletUtil.FrozenCharacterBullet(character.GetEntityIdNoBlueprint(), bulletDataName, time);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEntityIdByCustomKey(int attackerId, string customKey, int targetId)
	{
		BulletModel.Instance.SetEntityIdByCustomKey(attackerId, customKey, targetId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<int> GetAllBullet()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		TArray<int> val = new TArray<int>();
		foreach (OrderedSet<BulletEntity> item in BulletModel.Instance.GetAttackerBulletIterator())
		{
			Enumerator<BulletEntity> enumerator2 = item.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					BulletEntity current = enumerator2.Current;
					val.Add(((ObjectBase)current).Id);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FTransformDouble GetBulletTransform(int id)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		return GetBulletInfo(id)?.ActorComponent?.ActorTransform ?? FTransformDouble.Identity;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TsBaseCharacter? GetBulletAttacker(int id)
	{
		return GetBulletInfo(id)?.AttackerActorComp.Owner as TsBaseCharacter;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UPrimitiveComponent? GetBulletCollision(int id)
	{
		return GetBulletInfo(id)?.CollisionInfo.CollisionComponent;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string? GetBulletName(int id)
	{
		return GetBulletInfo(id)?.BulletDataMain.BulletName;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetBulletStopHitTrue(int id)
	{
		BulletCollisionInfo bulletCollisionInfo = GetBulletInfo(id)?.CollisionInfo;
		if (bulletCollisionInfo != null)
		{
			bulletCollisionInfo.StopHit = true;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetBulletTarget(int id, TsBaseCharacter character)
	{
		BulletInfo bulletInfo = GetBulletInfo(id);
		if (character != null)
		{
			bulletInfo?.SetTargetById(character.GetEntityIdNoBlueprint());
		}
		else
		{
			bulletInfo?.SetTargetById(0);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetBulletSummon(int id)
	{
		GetBulletInfo(id)?.ChildInfo?.SetIsActiveSummonChildBullet(value: true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetBulletTransform(int id, FTransformDouble newTransform)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		GetBulletInfo(id)?.ActorComponent.SetActorTransform(newTransform);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetBeginSpeed(int id, float newSpeed)
	{
		BulletController.Instance.SetBulletSpeedRatio(id, newSpeed);
	}

	private static BulletInfo? GetBulletInfo(int id)
	{
		return BulletModel.Instance.GetBulletEntityById(id)?.GetBulletInfo();
	}

	private static void CalSectorPoints(FVector centerPoint, FVector forward, FVector up, float angle, float radius, int sectionNum, TArray<FVector> outVectorArray)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		forward.Normalize(1E-08f);
		up.Normalize(1E-08f);
		float num = ((sectionNum > 0) ? (angle / (float)sectionNum) : angle);
		FVector val = forward.RotateAngleAxis(-1f * (angle / 2f), ref up);
		FVector val2 = (ref val) * radius;
		FVector val3 = (ref centerPoint) + (ref val2);
		outVectorArray.Add(val3);
		for (int i = 0; i < sectionNum; i++)
		{
			val2 = val2.RotateAngleAxis(num, ref up);
			FVector val4 = (ref centerPoint) + (ref val2);
			outVectorArray.Add(val4);
		}
	}

	private static void RectangleTriangles(int leftDown, int leftTop, int rightDown, int rightTop, TArray<int> outTriangles)
	{
		outTriangles.Add(rightDown);
		outTriangles.Add(rightTop);
		outTriangles.Add(leftTop);
		outTriangles.Add(rightDown);
		outTriangles.Add(leftTop);
		outTriangles.Add(leftDown);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CalcPipe(FVector centerPoint, FVector forward, FVector up, float outsideRadius, float insideRadius, float height, int sectionNum, ref TArray<FVector> outVertices, ref TArray<int> outTriangles)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		forward.Normalize(1E-08f);
		up.Normalize(1E-08f);
		Vector val = Vector.Create((IVector)(object)up);
		val.MultiplyEqual((double)height);
		Vector val2 = Vector.Create((IVector)(object)centerPoint);
		Vector val3 = Vector.Create();
		val2.Subtraction(val, val3);
		Vector val4 = Vector.Create();
		val2.Addition(val, val4);
		int num = 0;
		CalSectorPoints(val3.ToUeVectorOld(), forward, up, 360f, insideRadius, sectionNum, outVertices);
		int num2 = outVertices.Num();
		CalSectorPoints(val3.ToUeVectorOld(), forward, up, 360f, outsideRadius, sectionNum, outVertices);
		int num3 = outVertices.Num();
		CalSectorPoints(val4.ToUeVectorOld(), forward, up, 360f, insideRadius, sectionNum, outVertices);
		int num4 = outVertices.Num();
		CalSectorPoints(val4.ToUeVectorOld(), forward, up, 360f, outsideRadius, sectionNum, outVertices);
		for (int i = 0; i < num2 - 1; i++)
		{
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			num5 = num3 + i;
			num6 = num3 + i + 1;
			num7 = num4 + i;
			num8 = num4 + i + 1;
			RectangleTriangles(num5, num7, num6, num8, outTriangles);
			num5 = num + i + 1;
			num6 = num + i;
			num7 = num2 + i + 1;
			num8 = num2 + i;
			RectangleTriangles(num5, num7, num6, num8, outTriangles);
			num5 = num + i;
			num6 = num + i + 1;
			num7 = num3 + i;
			num8 = num3 + i + 1;
			RectangleTriangles(num5, num7, num6, num8, outTriangles);
			num5 = num2 + i + 1;
			num6 = num2 + i;
			num7 = num4 + i + 1;
			num8 = num4 + i;
			RectangleTriangles(num5, num7, num6, num8, outTriangles);
		}
	}

	private static void CircleTriangles(int centerIndex, int startIndex, int endIndex, bool bAnticlockwise, TArray<int> triangles)
	{
		for (int i = startIndex; i < endIndex; i++)
		{
			if (bAnticlockwise)
			{
				triangles.Add(centerIndex);
				triangles.Add(i + 1);
				triangles.Add(i);
			}
			else
			{
				triangles.Add(centerIndex);
				triangles.Add(i);
				triangles.Add(i + 1);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CalcSector(FVector centerPoint, FVector forward, FVector up, float inAngle, float radius, float height, int sectionNum, ref TArray<FVector> verticesArray, ref TArray<int> trianglesArray)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		forward.Normalize(1E-08f);
		up.Normalize(1E-08f);
		float num = ((inAngle > 360f) ? 360f : inAngle);
		FVector val = (ref up) * height;
		FVector val2 = (ref centerPoint) - (ref val);
		val = (ref up) * height;
		FVector val3 = (ref centerPoint) + (ref val);
		verticesArray.Add(val2);
		CalSectorPoints(val2, forward, up, num, radius, sectionNum, verticesArray);
		int num2 = 0;
		int num3 = verticesArray.Num() - 1;
		int num4 = verticesArray.Num();
		verticesArray.Add(val3);
		CalSectorPoints(val3, forward, up, num, radius, sectionNum, verticesArray);
		int num5 = verticesArray.Num() - 1;
		CircleTriangles(num2, num2 + 1, num3, bAnticlockwise: false, trianglesArray);
		CircleTriangles(num4, num4 + 1, num5, bAnticlockwise: true, trianglesArray);
		if (!MathUtils.Instance.IsNearlyEqual((double)num, 360.0, (double?)null))
		{
			RectangleTriangles(num2 + 1, num4 + 1, num2, num4, trianglesArray);
			RectangleTriangles(num2, num4, num3, num5, trianglesArray);
		}
		for (int i = 1; i < num3; i++)
		{
			int num6 = i;
			int num7 = i + 1;
			int rightTop = num4 + num6;
			int leftTop = num4 + num7;
			RectangleTriangles(num7, leftTop, num6, rightTop, trianglesArray);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble CalcBulletInitLocation(SReBulletDataMain dataMain, AActor attacker, FTransformDouble target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = attacker.D_GetTransform();
		Quat val2 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		Rotator.Create(0f, 90f, 0f).Quaternion(val2);
		FQuat val3 = val2.ToUeQuat();
		val.SetRotation(ref val3);
		FVector forwardVector;
		if (TEnumAsByte<EMoveTrajectory>.op_Implicit(dataMain.移动设置.运动轨迹类型) == EMoveTrajectory.围绕中心旋转)
		{
			FVectorDouble location;
			float yaw;
			FVectorDouble val4;
			if (dataMain.移动设置.运动轨迹参数目标 == TEnumAsByte<EBulletTarget>.op_Implicit(EBulletTarget.空) || dataMain.移动设置.运动轨迹参数目标 == TEnumAsByte<EBulletTarget>.op_Implicit(EBulletTarget.子弹发射者) || dataMain.移动设置.运动轨迹参数目标 == TEnumAsByte<EBulletTarget>.op_Implicit(EBulletTarget.队伍角色))
			{
				location = val.GetLocation();
				yaw = val.Rotator().Yaw;
				val3 = val.GetRotation();
				forwardVector = val3.GetForwardVector();
				val4 = FVectorDouble.op_Implicit(ref forwardVector);
			}
			else
			{
				location = target.GetLocation();
				val3 = target.GetRotation();
				yaw = val3.Rotator().Yaw;
				val3 = target.GetRotation();
				forwardVector = val3.Vector();
				val4 = FVectorDouble.op_Implicit(ref forwardVector);
			}
			FVector val5 = dataMain.移动设置.运动轨迹参数数据[0];
			FVectorDouble result = val4.RotateAngleAxis((double)val5.Y, ref Vector.UpVectorDouble);
			result.Z = (float)((0.0 - Math.Sin((yaw + val5.Y) * ((float)Math.PI / 180f))) * Math.Tan(val5.Z * ((float)Math.PI / 180f)));
			result.Normalize(9.99999993922529E-09);
			result = (ref result) * (double)val5.X;
			result = (ref result) + (ref location);
			return result;
		}
		Vector val6 = Vector.Create();
		Vector val7 = Vector.Create();
		forwardVector = dataMain.基础设置.出生位置偏移;
		val7.FromUeVector(ref forwardVector);
		switch (TEnumAsByte<EPositionStandard>.op_Implicit(dataMain.基础设置.出生位置基准))
		{
		case EPositionStandard.发射者位置:
		case EPositionStandard.队伍角色:
		{
			FVectorDouble val8 = val7.ToUeVector(false);
			FVectorDouble val9 = val.TransformPosition(ref val8);
			val6.FromUeVector(ref val9);
			break;
		}
		case EPositionStandard.技能目标位置:
		case EPositionStandard.世界位置:
		case EPositionStandard.父子弹或外部位置:
		case EPositionStandard.攻击者锁定目标位置:
		case EPositionStandard.自定义目标:
		case EPositionStandard.父子弹受击者:
		case EPositionStandard.父子弹目标:
		case EPositionStandard.前台角色锁定目标:
		case EPositionStandard.伴生物:
		{
			FVectorDouble val8 = val7.ToUeVector(false);
			FVectorDouble val9 = target.TransformPosition(ref val8);
			val6.FromUeVector(ref val9);
			break;
		}
		}
		return val6.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AttachToBone(USkeletalMeshComponent meshComp, AActor bulletActor, SReBulletDataMain dataMain)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		TEnumAsByte<EBulletFollowType> 子弹跟随类型 = dataMain.移动设置.子弹跟随类型;
		if (子弹跟随类型 == TEnumAsByte<EBulletFollowType>.op_Implicit(EBulletFollowType.跟随骨骼))
		{
			bulletActor.K2_AttachToComponent((USceneComponent)(object)meshComp, dataMain.移动设置.骨骼名字, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, true, true);
		}
		else if (子弹跟随类型 == TEnumAsByte<EBulletFollowType>.op_Implicit(EBulletFollowType.跟随骨骼位置旋转))
		{
			bulletActor.K2_AttachToComponent((USceneComponent)(object)meshComp, dataMain.移动设置.骨骼名字, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, true, true);
			FVectorDouble val = UKismetMathLibrary.Conv_VectorToVectorDouble(dataMain.基础设置.出生位置偏移);
			FHitResult val2 = null;
			bulletActor.D_K2_SetActorRelativeLocation(val, false, ref val2, false);
			FHitResult val3 = null;
			bulletActor.K2_SetActorRelativeRotation(Rotator.ZeroRotator, false, ref val3, true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FRotator CalcBulletInitRotator(SReBulletDataMain dataMain, AActor bulletActor, AActor attacker, FTransformDouble target, AActor parentBulletActor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		Rotator val = Rotator.Create();
		if (dataMain.移动设置.运动轨迹类型 == TEnumAsByte<EMoveTrajectory>.op_Implicit(EMoveTrajectory.围绕中心旋转))
		{
			return bulletActor.K2_GetActorRotation();
		}
		switch (TEnumAsByte<EInitialVelocityDirection>.op_Implicit(dataMain.移动设置.出生初速度方向基准))
		{
		case EInitialVelocityDirection.默认:
		{
			FVector actorForwardVector = bulletActor.GetActorForwardVector();
			FVector val4 = actorForwardVector.RotateAngleAxis(90f, ref Vector.UpVector);
			FRotator val2 = val4.Rotation();
			val.FromUeRotator(ref val2);
			break;
		}
		case EInitialVelocityDirection.面向发射者:
		case EInitialVelocityDirection.队伍角色:
		{
			FVectorDouble val3 = bulletActor.D_K2_GetActorLocation();
			FVectorDouble location = attacker.D_K2_GetActorLocation();
			FRotator val2 = UKismetMathLibrary.D_FindLookAtRotation(ref val3, ref location);
			val.FromUeRotator(ref val2);
			break;
		}
		case EInitialVelocityDirection.面向目标:
		case EInitialVelocityDirection.面向发射者锁定目标:
		case EInitialVelocityDirection.面向自定义目标:
		case EInitialVelocityDirection.父子弹受击者:
		case EInitialVelocityDirection.父子弹目标:
		case EInitialVelocityDirection.前台角色锁定目标:
		case EInitialVelocityDirection.伴生物:
		{
			FVectorDouble val3 = bulletActor.D_K2_GetActorLocation();
			FVectorDouble location = target.GetLocation();
			FRotator val2 = UKismetMathLibrary.D_FindLookAtRotation(ref val3, ref location);
			val.FromUeRotator(ref val2);
			break;
		}
		case EInitialVelocityDirection.父子弹方向:
		{
			FRotator val2 = parentBulletActor.K2_GetActorRotation();
			val.FromUeRotator(ref val2);
			break;
		}
		case EInitialVelocityDirection.跟随骨骼默认朝向:
		{
			FRotator val2 = bulletActor.K2_GetActorRotation();
			val.FromUeRotator(ref val2);
			break;
		}
		}
		_ = BulletConstant.Instance.OpenCreateLog;
		return val.ToUeRotator();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FRotator CalcBulletRotator(SReBulletDataMain dataMain, AActor bulletActor, AActor attacker, FVectorDouble target, float delta)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Rotator val = Rotator.Create();
		Vector val2 = Vector.Create();
		switch (TEnumAsByte<EMoveTrajectory>.op_Implicit(dataMain.移动设置.运动轨迹类型))
		{
		case EMoveTrajectory.默认:
		{
			FRotator val10 = bulletActor.K2_GetActorRotation();
			val.FromUeRotator(ref val10);
			break;
		}
		case EMoveTrajectory.限时命中子弹:
		{
			FVectorDouble val5 = bulletActor.D_K2_GetActorLocation();
			FRotator val10 = UKismetMathLibrary.D_FindLookAtRotation(ref val5, ref target);
			val.FromUeRotator(ref val10);
			break;
		}
		case EMoveTrajectory.围绕中心旋转:
		{
			FVector val3 = dataMain.移动设置.运动轨迹参数数据[0];
			float num = dataMain.移动设置.移动速度 * delta * 57.29578f / val3.X;
			val2.Set(0.0, Math.Sin(val3.Z * ((float)Math.PI / 180f)), Math.Cos(val3.Z * ((float)Math.PI / 180f)));
			EBulletTarget eBulletTarget = TEnumAsByte<EBulletTarget>.op_Implicit(dataMain.移动设置.运动轨迹参数目标);
			FVectorDouble val4 = ((eBulletTarget != EBulletTarget.空 && eBulletTarget != EBulletTarget.子弹发射者 && eBulletTarget != EBulletTarget.队伍角色) ? target : attacker.D_K2_GetActorLocation());
			FVectorDouble val5 = bulletActor.D_K2_GetActorLocation();
			FVectorDouble val6 = (ref val4) - (ref val5);
			double num2 = num;
			val5 = val2.ToUeVector(false);
			FVectorDouble val7 = val6.RotateAngleAxis(num2, ref val5);
			FVectorDouble val8 = (ref val4) + (ref val7);
			bulletActor.K2_SetActorRotation(UKismetMathLibrary.D_FindLookAtRotation(ref val4, ref val8), false);
			FHitResult val9 = null;
			bulletActor.D_K2_SetActorLocation(val8, false, ref val9, true);
			break;
		}
		}
		return val.ToUeRotator();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble CalcBulletLocation(SReBulletDataMain dataMain, AActor bulletActor, float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = bulletActor.D_K2_GetActorLocation();
		FVectorDouble val2 = bulletActor.D_GetActorForwardVector();
		FVectorDouble val3 = (ref val2) * (double)(dataMain.移动设置.移动速度 * delta);
		return (ref val) + (ref val3);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetCampRelationship(int camp1, int camp2)
	{
		return (int)CampUtils.GetCampRelationship((ECamp)camp1, (ECamp)camp2);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetCamp(int entityId)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle != null && handle.Valid)
		{
			WorldEntity? entity = handle.Entity;
			CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
			if (creatureDataComponent != null)
			{
				return (int)creatureDataComponent.GetEntityCamp();
			}
		}
		return -1;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void NotifyProcessKuroBulletOperationList()
	{
		BulletController.Instance.ProcessKuroBulletOperationList();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void NotifyExistedImmediatelyOperation(FBulletHitWorldEntityOperation operation)
	{
		BulletController.Instance.ProcessKuroBulletOperation(operation);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/BulletBlueprintFunctionLibrary.BulletBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BulletBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BulletBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BulletBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_CreateBulletForDebug_Implementation(__CreateBulletForDebug_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner);
		string bulletRowName = FString.ToString((void*)(&__Params->bulletRowName));
		__Params->__Result = CreateBulletForDebug(orCreateUObjectByNativePointer, bulletRowName);
	}

	protected unsafe static void __CPPCALL_CreateBulletFromGA_Implementation(__CreateBulletFromGA_FunctionParams* __Params)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->owner);
		string bulletRowName = FString.ToString((void*)(&__Params->bulletRowName));
		string skillId = FString.ToString((void*)(&__Params->skillId));
		string trackTargetSocket = FString.ToString((void*)(&__Params->trackTargetSocket));
		__Params->__Result = CreateBulletFromGA(orCreateUObjectByNativePointer, bulletRowName, __Params->initialTransform, skillId, __Params->needSync, __Params->targetLocation, trackTargetSocket);
	}

	protected unsafe static void __CPPCALL_GetBulletActorById_Implementation(__GetBulletActorById_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? bulletActorById = GetBulletActorById(__Params->id);
		*num = ((bulletActorById != null) ? ((UnrealObject)bulletActorById).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_DestroyBullet_Implementation(__DestroyBullet_FunctionParams* __Params)
	{
		__Params->__Result = DestroyBullet(__Params->id, __Params->isSummonChildBullet, __Params->destroyEffectImmediately);
	}

	protected unsafe static void __CPPCALL_DestroyAllBullet_Implementation(__DestroyAllBullet_FunctionParams* __Params)
	{
		DestroyAllBullet(__Params->summonChild);
	}

	protected unsafe static void __CPPCALL_DestroySpecifiedBullet_Implementation(__DestroySpecifiedBullet_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DestroySpecifiedBullet(__Params->ownerId, __Params->bulletName, __Params->summonChild, __Params->includeTeammate, __Params->interval);
	}

	protected unsafe static void __CPPCALL_GetSpecifiedBulletCount_Implementation(__GetSpecifiedBulletCount_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = GetSpecifiedBulletCount(__Params->ownerId, __Params->bulletName);
	}

	protected unsafe static void __CPPCALL_GetCharacterLaunchedBulletIds_Implementation(__GetCharacterLaunchedBulletIds_FunctionParams* __Params)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TArray<int>? characterLaunchedBulletIds = GetCharacterLaunchedBulletIds(__Params->characterId);
		if (characterLaunchedBulletIds != null)
		{
			((UnrealProxyObject)characterLaunchedBulletIds).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_DebugShowBulletCollision_Implementation(__DebugShowBulletCollision_FunctionParams* __Params)
	{
		DebugShowBulletCollision(__Params->isShow, __Params->entityId);
	}

	protected unsafe static void __CPPCALL_DebugShowBulletTrace_Implementation(__DebugShowBulletTrace_FunctionParams* __Params)
	{
		DebugShowBulletTrace(__Params->isShow, __Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetIsShowBulletCollision_Implementation(__GetIsShowBulletCollision_FunctionParams* __Params)
	{
		__Params->__Result = GetIsShowBulletCollision(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetIsShowBulletTrace_Implementation(__GetIsShowBulletTrace_FunctionParams* __Params)
	{
		__Params->__Result = GetIsShowBulletTrace(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FrozenBulletTimeByBulletName_Implementation(__FrozenBulletTimeByBulletName_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->character);
		string bulletDataName = FString.ToString((void*)(&__Params->bulletDataName));
		FrozenBulletTimeByBulletName(orCreateUObjectByNativePointer, bulletDataName, __Params->time);
	}

	protected unsafe static void __CPPCALL_SetEntityIdByCustomKey_Implementation(__SetEntityIdByCustomKey_FunctionParams* __Params)
	{
		string customKey = FString.ToString((void*)(&__Params->customKey));
		SetEntityIdByCustomKey(__Params->attackerId, customKey, __Params->targetId);
	}

	protected unsafe static void __CPPCALL_GetAllBullet_Implementation(__GetAllBullet_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<int> allBullet = GetAllBullet();
		if (allBullet != null)
		{
			((UnrealProxyObject)allBullet).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetBulletTransform_Implementation(__GetBulletTransform_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetBulletTransform(__Params->id));
	}

	protected unsafe static void __CPPCALL_GetBulletAttacker_Implementation(__GetBulletAttacker_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		TsBaseCharacter? bulletAttacker = GetBulletAttacker(__Params->id);
		*num = ((bulletAttacker != null) ? ((UnrealObject)bulletAttacker).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetBulletCollision_Implementation(__GetBulletCollision_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UPrimitiveComponent? bulletCollision = GetBulletCollision(__Params->id);
		*num = ((bulletCollision != null) ? ((UnrealObject)bulletCollision).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetBulletName_Implementation(__GetBulletName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBulletName(__Params->id));
	}

	protected unsafe static void __CPPCALL_SetBulletStopHitTrue_Implementation(__SetBulletStopHitTrue_FunctionParams* __Params)
	{
		SetBulletStopHitTrue(__Params->id);
	}

	protected unsafe static void __CPPCALL_SetBulletTarget_Implementation(__SetBulletTarget_FunctionParams* __Params)
	{
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(__Params->character);
		SetBulletTarget(__Params->id, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_SetBulletSummon_Implementation(__SetBulletSummon_FunctionParams* __Params)
	{
		SetBulletSummon(__Params->id);
	}

	protected unsafe static void __CPPCALL_SetBulletTransform_Implementation(__SetBulletTransform_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetBulletTransform(__Params->id, __Params->newTransform);
	}

	protected unsafe static void __CPPCALL_SetBeginSpeed_Implementation(__SetBeginSpeed_FunctionParams* __Params)
	{
		SetBeginSpeed(__Params->id, __Params->newSpeed);
	}

	protected unsafe static void __CPPCALL_CalcPipe_Implementation(__CalcPipe_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		TArray<FVector> outVertices = new TArray<FVector>((nint)(&__Params->outVertices), true, true);
		TArray<int> outTriangles = new TArray<int>((nint)(&__Params->outTriangles), true, true);
		CalcPipe(__Params->centerPoint, __Params->forward, __Params->up, __Params->outsideRadius, __Params->insideRadius, __Params->height, __Params->sectionNum, ref outVertices, ref outTriangles);
		if (outVertices != null)
		{
			((UnrealProxyObject)outVertices).CopyTo((nint)(&__Params->outVertices), default(UScriptStructStackOnlyPtr));
		}
		if (outTriangles != null)
		{
			((UnrealProxyObject)outTriangles).CopyTo((nint)(&__Params->outTriangles), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_CalcSector_Implementation(__CalcSector_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		TArray<FVector> verticesArray = new TArray<FVector>((nint)(&__Params->verticesArray), true, true);
		TArray<int> trianglesArray = new TArray<int>((nint)(&__Params->trianglesArray), true, true);
		CalcSector(__Params->centerPoint, __Params->forward, __Params->up, __Params->inAngle, __Params->radius, __Params->height, __Params->sectionNum, ref verticesArray, ref trianglesArray);
		if (verticesArray != null)
		{
			((UnrealProxyObject)verticesArray).CopyTo((nint)(&__Params->verticesArray), default(UScriptStructStackOnlyPtr));
		}
		if (trianglesArray != null)
		{
			((UnrealProxyObject)trianglesArray).CopyTo((nint)(&__Params->trianglesArray), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_CalcBulletInitLocation_Implementation(__CalcBulletInitLocation_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SReBulletDataMain dataMain = new SReBulletDataMain((nint)(&__Params->dataMain), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->attacker);
		Unsafe.Write(&__Params->__Result, CalcBulletInitLocation(dataMain, orCreateUObjectByNativePointer, __Params->target));
	}

	protected unsafe static void __CPPCALL_AttachToBone_Implementation(__AttachToBone_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->meshComp);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->bulletActor);
		SReBulletDataMain dataMain = new SReBulletDataMain((nint)(&__Params->dataMain), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		AttachToBone(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, dataMain);
	}

	protected unsafe static void __CPPCALL_CalcBulletInitRotator_Implementation(__CalcBulletInitRotator_FunctionParams* __Params)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SReBulletDataMain dataMain = new SReBulletDataMain((nint)(&__Params->dataMain), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->bulletActor);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->attacker);
		AActor orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->parentBulletActor);
		Unsafe.Write(&__Params->__Result, CalcBulletInitRotator(dataMain, orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, __Params->target, orCreateUObjectByNativePointer3));
	}

	protected unsafe static void __CPPCALL_CalcBulletRotator_Implementation(__CalcBulletRotator_FunctionParams* __Params)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		SReBulletDataMain dataMain = new SReBulletDataMain((nint)(&__Params->dataMain), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->bulletActor);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->attacker);
		Unsafe.Write(&__Params->__Result, CalcBulletRotator(dataMain, orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, __Params->target, __Params->delta));
	}

	protected unsafe static void __CPPCALL_CalcBulletLocation_Implementation(__CalcBulletLocation_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SReBulletDataMain dataMain = new SReBulletDataMain((nint)(&__Params->dataMain), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->bulletActor);
		Unsafe.Write(&__Params->__Result, CalcBulletLocation(dataMain, orCreateUObjectByNativePointer, __Params->delta));
	}

	protected unsafe static void __CPPCALL_GetCampRelationship_Implementation(__GetCampRelationship_FunctionParams* __Params)
	{
		__Params->__Result = GetCampRelationship(__Params->camp1, __Params->camp2);
	}

	protected unsafe static void __CPPCALL_GetCamp_Implementation(__GetCamp_FunctionParams* __Params)
	{
		__Params->__Result = GetCamp(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_NotifyProcessKuroBulletOperationList_Implementation(__NotifyProcessKuroBulletOperationList_FunctionParams* __Params)
	{
		NotifyProcessKuroBulletOperationList();
	}

	protected unsafe static void __CPPCALL_NotifyExistedImmediatelyOperation_Implementation(__NotifyExistedImmediatelyOperation_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		NotifyExistedImmediatelyOperation(new FBulletHitWorldEntityOperation((nint)(&__Params->operation), true, true));
	}
}
