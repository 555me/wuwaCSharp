using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.DangoBrawl.Structure;
using CSharpScript.Game.Effect;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlSkillPerformer
{
	private const string TagBornPlayerEffect = "Born_PlayerEffect";

	private const string TagBornNpcEffect = "Born_NPCEffect";

	private const string TagBornPlayer = "Born_Player";

	private const string TagBornNpc = "Born_NPC";

	private string OffsetGroupKey;

	private bool HoldsOffsetOrigin;

	private Vector? RegisteredOffset;

	private float ElapsedMs;

	private int NextSegmentIndex;

	private int NextHitSegmentIndex;

	private int HitTotalCount;

	private int WeaponFxHandle;

	private readonly List<int> HitFxHandles;

	private int SkillFxHandle;

	private bool SkillFxSpawnRequested;

	private float SkillFxSpawnedAtMs;

	private UCurveFloat? FlightCurve;

	private int PendingOneShotCount;

	private bool LoopStopped;

	private bool LoopStopRequested;

	private bool HasStartedFx;

	private bool IsDestroyed;

	public DangoBrawlBattleSkillManager Manager { get; }

	public SDangoBrawlSkillEffectInfo Config { get; }

	public DangoBrawlFightActionSkillCastInfo SkillCast { get; }

	public FTransformDouble WeaponTransform
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FTransformDouble FlightStartTransform
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FTransformDouble FlightEndTransform
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public DangoBrawlSkillPerformer(DangoBrawlBattleSkillManager manager, SDangoBrawlSkillEffectInfo config, DangoBrawlFightActionSkillCastInfo skillCast)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		WeaponTransform = new FTransformDouble();
		FlightStartTransform = new FTransformDouble();
		FlightEndTransform = new FTransformDouble();
		OffsetGroupKey = string.Empty;
		HitFxHandles = new List<int>();
		base._002Ector();
		Manager = manager;
		Config = config;
		SkillCast = skillCast;
	}

	public void Start()
	{
		InitTransform();
		SpawnAllEffects();
	}

	private void InitTransform()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected Obj, but got Unknown
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected Obj, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ResolveIsSelfCaster();
		(Vector loc, Rotator rot) tuple = ResolveWeaponBase(flag, Config.WeaponTargetSelf);
		Vector item = tuple.loc;
		Rotator item2 = tuple.rot;
		OffsetGroupKey = BuildOffsetGroupKey(flag, Config.OffsetGroupName);
		HoldsOffsetOrigin = Manager.TryClaimOffsetOrigin(OffsetGroupKey);
		Vector val = ((!HoldsOffsetOrigin) ? BestCandidateInRange(Config.OffsetMin, Config.OffsetMax, Config.RandomDistance, Manager.GetActiveOffsets(OffsetGroupKey)) : new Vector());
		Manager.RegisterOffset(OffsetGroupKey, val);
		RegisteredOffset = val;
		Vector val2 = new Vector();
		FVector weaponOffset = Config.WeaponOffset;
		val2.FromUeVector(ref weaponOffset);
		if (!flag)
		{
			val2.X = 0.0 - val2.X;
		}
		val2.AdditionEqual(val);
		FRotator val3 = item2.ToUeRotator();
		FVectorDouble val4 = item.ToUeVector(false);
		weaponOffset = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble val5 = new FTransformDouble(ref val3, ref val4, ref weaponOffset);
		FVectorDouble val6 = UKismetMathLibrary.D_TransformLocation(ref val5, val2.ToUeVector(false));
		Vector val7 = new Vector();
		val7.FromUeVector(ref val6);
		Vector actorLocationByTag = GetActorLocationByTag(flag ? "Born_NPC" : "Born_Player");
		bool towardOpposite = Config.TowardOpposite;
		Vector actorLocationByTag2 = GetActorLocationByTag(flag ? "Born_Player" : "Born_NPC");
		Vector val8 = new Vector();
		val8.X = actorLocationByTag.X - actorLocationByTag2.X;
		val8.Y = actorLocationByTag.Y - actorLocationByTag2.Y;
		val8.Z = actorLocationByTag.Z - actorLocationByTag2.Z;
		val8.GetSafeNormal(val8, 9.99999993922529E-09);
		FRotator val10;
		if (towardOpposite)
		{
			Vector val9 = new Vector
			{
				X = actorLocationByTag.X - val7.X,
				Y = actorLocationByTag.Y - val7.Y,
				Z = actorLocationByTag.Z - val7.Z
			};
			val9.GetSafeNormal(val9, 9.99999993922529E-09);
			val4 = val9.ToUeVector(false);
			val10 = UKismetMathLibrary.D_MakeRotFromYZ(ref val4, ref Vector.UpVectorDouble);
		}
		else
		{
			val4 = val8.ToUeVector(false);
			val10 = UKismetMathLibrary.D_MakeRotFromYZ(ref val4, ref Vector.UpVectorDouble);
		}
		val4 = val7.ToUeVector(false);
		weaponOffset = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		WeaponTransform = new FTransformDouble(ref val10, ref val4, ref weaponOffset);
		Vector val11 = new Vector();
		weaponOffset = Config.SkillOffset;
		val11.FromUeVector(ref weaponOffset);
		FTransformDouble weaponTransform = WeaponTransform;
		FVectorDouble val12 = UKismetMathLibrary.D_TransformLocation(ref weaponTransform, val11.ToUeVector(false));
		Vector val13 = new Vector();
		val13.FromUeVector(ref val12);
		Vector val14 = new Vector();
		FRotator val16;
		if (towardOpposite)
		{
			Vector val15 = new Vector
			{
				X = actorLocationByTag.X - val13.X,
				Y = actorLocationByTag.Y - val13.Y,
				Z = actorLocationByTag.Z - val13.Z
			};
			val15.GetSafeNormal(val15, 9.99999993922529E-09);
			val4 = val15.ToUeVector(false);
			val16 = UKismetMathLibrary.D_MakeRotFromYZ(ref val4, ref Vector.UpVectorDouble);
			val14.DeepCopy(actorLocationByTag);
		}
		else
		{
			val4 = val8.ToUeVector(false);
			val16 = UKismetMathLibrary.D_MakeRotFromYZ(ref val4, ref Vector.UpVectorDouble);
			double num = val8.DotProduct(actorLocationByTag.X - val13.X, actorLocationByTag.Y - val13.Y, actorLocationByTag.Z - val13.Z);
			val14.X = val13.X + val8.X * num;
			val14.Y = val13.Y + val8.Y * num;
			val14.Z = val13.Z + val8.Z * num;
		}
		val4 = val13.ToUeVector(false);
		weaponOffset = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FlightStartTransform = new FTransformDouble(ref val16, ref val4, ref weaponOffset);
		val4 = val14.ToUeVector(false);
		weaponOffset = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FlightEndTransform = new FTransformDouble(ref val16, ref val4, ref weaponOffset);
	}

	public void Tick(float delta)
	{
		if (!IsDestroyed)
		{
			ElapsedMs += delta;
			TickDamageSegments();
			TickHitSpawn();
			TickSkillSpawn();
			TickFlightMove();
			TickLoopStop();
			TryFinishSelf();
		}
	}

	private void TickFlightMove()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (SkillFxHandle != 0 && !(Config.SkillMoveTime <= 0f))
		{
			float num = (ElapsedMs - SkillFxSpawnedAtMs) / (Config.SkillMoveTime * 1000f);
			if (num < 0f)
			{
				num = 0f;
			}
			else if (num > 1f)
			{
				num = 1f;
			}
			float num2 = ((FlightCurve != null) ? FlightCurve.GetFloatValue(num) : num);
			FTransformDouble val = FlightStartTransform;
			FVectorDouble translation = val.GetTranslation();
			val = FlightEndTransform;
			FVectorDouble location = UKismetMathLibrary.D_VLerp(translation, val.GetTranslation(), (double)num2);
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(SkillFxHandle);
			if (effectActor.IsValid())
			{
				FHitResult sweepHitResult = new FHitResult();
				effectActor.D_K2_SetActorLocation(in location, bSweep: false, ref sweepHitResult, bTeleport: true);
			}
		}
	}

	private void TickDamageSegments()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlDamageInfo damageInfo = SkillCast.DamageInfo;
		RepeatedField<DangoBrawlDamageSegment> val = ((damageInfo != null) ? damageInfo.Damages : null);
		if (val == null || val.Count == 0 || NextSegmentIndex >= val.Count)
		{
			return;
		}
		DangoBrawlDamageReporter dangoBrawlDamageReporter = DangoBrawlModel.Instance.GetBattleManager()?.Damage;
		if (dangoBrawlDamageReporter == null)
		{
			return;
		}
		bool isCrit = SkillCast.DamageInfo.IsCrit;
		float elapsedMs = ElapsedMs;
		while (NextSegmentIndex < val.Count)
		{
			int segmentHitDelayMs = Manager.GetSegmentHitDelayMs(SkillCast.SkillConfigId, NextSegmentIndex);
			if (elapsedMs < (float)segmentHitDelayMs)
			{
				break;
			}
			DangoBrawlDamageSegment val2 = val[NextSegmentIndex];
			int num;
			if (val2.BuffConfigId > 0)
			{
				Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(val2.BuffConfigId);
				if (!buffConfigById.HasValue)
				{
					num = 0;
				}
				else
				{
					DangoBrawlBuff valueOrDefault = buffConfigById.GetValueOrDefault();
					num = (valueOrDefault.IsShow ? 1 : 0);
				}
			}
			else
			{
				num = 0;
			}
			bool flag = (byte)num != 0;
			dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
			{
				Source = (flag ? EDangoBrawlDamageSource.BuffWeaponDamage : EDangoBrawlDamageSource.Weapon),
				SourceConfigId = (flag ? val2.BuffConfigId : SkillCast.WeaponItemId),
				SourceFighterUid = SkillCast.SourceFighterUId,
				TargetFighterUid = SkillCast.TargetFighterUId,
				Value = val2.Damage,
				IsCrit = isCrit,
				ShowType = val2.ShowType,
				SourceItemUid = SkillCast.WeaponItemUId
			});
			NextSegmentIndex++;
		}
	}

	private void TickHitSpawn()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (NextHitSegmentIndex >= HitTotalCount)
		{
			return;
		}
		float elapsedMs = ElapsedMs;
		while (NextHitSegmentIndex < HitTotalCount)
		{
			int segmentHitDelayMs = Manager.GetSegmentHitDelayMs(SkillCast.SkillConfigId, NextHitSegmentIndex);
			if (!(elapsedMs < (float)segmentHitDelayMs))
			{
				int num = SpawnOneShot(((FSoftObjectPtr)Config.HitAssetPath).ToAssetPathName(), FlightEndTransform, $"hitFx#{NextHitSegmentIndex}");
				if (num != 0)
				{
					HitFxHandles.Add(num);
				}
				NextHitSegmentIndex++;
				continue;
			}
			break;
		}
	}

	private void TickSkillSpawn()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (SkillFxSpawnRequested)
		{
			return;
		}
		float num = ((Config.PlayTimeDelay > 0f) ? (Config.PlayTimeDelay * 1000f) : 0f);
		if (!(ElapsedMs < num))
		{
			SkillFxSpawnRequested = true;
			SkillFxHandle = SpawnLoop(((FSoftObjectPtr)Config.SkillAssetPath).ToAssetPathName(), FlightStartTransform, "skillFx");
			if (SkillFxHandle == 0)
			{
				LoopStopped = true;
				TryFinishSelf();
			}
			else
			{
				SkillFxSpawnedAtMs = ElapsedMs;
			}
		}
	}

	private void TickLoopStop()
	{
		if (!LoopStopRequested && SkillFxHandle != 0 && !(ElapsedMs - SkillFxSpawnedAtMs < Config.SkillMoveTime * 1000f))
		{
			LoopStopRequested = true;
			EffectSystem.Instance.StopEffectById(SkillFxHandle, "[DangoBrawlSkillPerformer] loop end", immediately: true);
		}
	}

	public void Destroy()
	{
		if (IsDestroyed)
		{
			return;
		}
		IsDestroyed = true;
		StopIfAlive(ref WeaponFxHandle, "[DangoBrawlSkillPerformer.Destroy] weapon");
		StopIfAlive(ref SkillFxHandle, "[DangoBrawlSkillPerformer.Destroy] skill");
		for (int i = 0; i < HitFxHandles.Count; i++)
		{
			int num = HitFxHandles[i];
			if (num != 0)
			{
				EffectSystem.Instance.StopEffectById(num, "[DangoBrawlSkillPerformer.Destroy] hit", immediately: true);
			}
		}
		HitFxHandles.Clear();
		if (HoldsOffsetOrigin)
		{
			Manager.ReleaseOffsetOrigin(OffsetGroupKey);
			HoldsOffsetOrigin = false;
		}
		if (RegisteredOffset != null)
		{
			Manager.UnregisterOffset(OffsetGroupKey, RegisteredOffset);
			RegisteredOffset = null;
		}
		Manager.Unregister(this);
	}

	private void SpawnAllEffects()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		WeaponFxHandle = SpawnOneShot(((FSoftObjectPtr)Config.WeaponAssetPath).ToAssetPathName(), WeaponTransform, "weaponFx");
		bool flag = IsValidPath(((FSoftObjectPtr)Config.HitAssetPath).ToAssetPathName());
		DangoBrawlDamageInfo damageInfo = SkillCast.DamageInfo;
		int valueOrDefault = ((damageInfo == null) ? ((int?)null) : damageInfo.Damages?.Count).GetValueOrDefault();
		HitTotalCount = (flag ? valueOrDefault : 0);
		ValidateAndPrepareSkill();
		HasStartedFx = true;
		TryFinishSelf();
	}

	private void ValidateAndPrepareSkill()
	{
		bool flag = IsValidPath(((FSoftObjectPtr)Config.SkillAssetPath).ToAssetPathName());
		float skillMoveTime = Config.SkillMoveTime;
		if (flag && skillMoveTime > 0f)
		{
			FlightCurve = Config.SkillCurve;
			return;
		}
		if (!flag && skillMoveTime == 0f)
		{
			LoopStopped = true;
			SkillFxSpawnRequested = true;
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("skillConfigId", SkillCast.SkillConfigId);
		buffer[1] = ("effectId", Config.Id);
		buffer[2] = ("hasSkillDa", flag);
		buffer[3] = ("skillMoveTime", skillMoveTime);
		instance.Error((ELogModule)345, (ELogAuthor)78, "[SkillPerformer] Skill DA / SkillMoveTime 配置非法组合, 跳过 Skill 起播", (ReadOnlySpan<(string, object)>)buffer);
		LoopStopped = true;
		SkillFxSpawnRequested = true;
	}

	private int SpawnOneShot(string? path, FTransformDouble transform, string tag)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValidPath(path))
		{
			return 0;
		}
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(transform), path, "[DangoBrawlSkillPerformer] " + tag, null, EEffectType.Fight);
		if (num == 0)
		{
			return 0;
		}
		PendingOneShotCount++;
		EffectSystem.Instance.AddFinishCallback(num, OnOneShotFinish);
		return num;
	}

	private int SpawnLoop(string path, FTransformDouble transform, string tag)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(transform), path, "[DangoBrawlSkillPerformer] " + tag, null, EEffectType.Fight);
		if (num == 0)
		{
			return 0;
		}
		EffectSystem.Instance.AddFinishCallback(num, OnLoopStopped);
		return num;
	}

	private void OnOneShotFinish(int handle)
	{
		if (IsDestroyed)
		{
			return;
		}
		PendingOneShotCount--;
		if (handle == WeaponFxHandle)
		{
			WeaponFxHandle = 0;
		}
		else
		{
			for (int i = 0; i < HitFxHandles.Count; i++)
			{
				if (HitFxHandles[i] == handle)
				{
					HitFxHandles[i] = 0;
					break;
				}
			}
		}
		TryFinishSelf();
	}

	private void OnLoopStopped(int handle)
	{
		if (!IsDestroyed)
		{
			LoopStopped = true;
			if (handle == SkillFxHandle)
			{
				SkillFxHandle = 0;
			}
			TryFinishSelf();
		}
	}

	private void TryFinishSelf()
	{
		if (!IsDestroyed && HasStartedFx && PendingOneShotCount <= 0 && NextHitSegmentIndex >= HitTotalCount && LoopStopped)
		{
			DangoBrawlDamageInfo damageInfo = SkillCast.DamageInfo;
			int valueOrDefault = ((damageInfo == null) ? ((int?)null) : damageInfo.Damages?.Count).GetValueOrDefault();
			if (NextSegmentIndex >= valueOrDefault)
			{
				Destroy();
			}
		}
	}

	private void StopIfAlive(ref int handle, string reason)
	{
		if (handle != 0)
		{
			int handle2 = handle;
			handle = 0;
			EffectSystem.Instance.StopEffectById(handle2, reason, immediately: true);
		}
	}

	private static bool IsValidPath(string? path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			return path != "None";
		}
		return false;
	}

	private static string BuildOffsetGroupKey(bool isSelfCaster, string? groupName)
	{
		return $"{isSelfCaster}:{groupName ?? string.Empty}";
	}

	private bool ResolveIsSelfCaster()
	{
		return DangoBrawlModel.Instance.GetBattleManager()?.GetIsSelfByFighterUid(SkillCast.SourceFighterUId) ?? false;
	}

	private (Vector loc, Rotator rot) ResolveWeaponBase(bool isSelfCaster, bool targetSelf)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		string tag = (isSelfCaster ? "Born_PlayerEffect" : "Born_NPCEffect");
		string tag2 = (isSelfCaster ? "Born_NPCEffect" : "Born_PlayerEffect");
		AActor? actorByTag = GetActorByTag(tag);
		Nullable val = ((actorByTag != null) ? new Nullable(actorByTag.D_GetTransformWithUpdate()) : ((Nullable)null));
		Rotator val2 = new Rotator();
		Vector val3 = new Vector();
		FTransformDouble value;
		if (val.HasValue)
		{
			value = val.Value;
			FRotator val4 = value.Rotator();
			val2.FromUeRotator(ref val4);
			value = val.Value;
			FVectorDouble translation = value.GetTranslation();
			val3.FromUeVector(ref translation);
		}
		Vector val5 = new Vector();
		if (targetSelf)
		{
			val5.DeepCopy(val3);
		}
		else
		{
			AActor? actorByTag2 = GetActorByTag(tag2);
			Nullable val6 = ((actorByTag2 != null) ? new Nullable(actorByTag2.D_GetTransformWithUpdate()) : ((Nullable)null));
			if (val6.HasValue)
			{
				value = val6.Value;
				FVectorDouble translation = value.GetTranslation();
				val5.FromUeVector(ref translation);
			}
		}
		return (loc: val5, rot: val2);
	}

	private static AActor? GetActorByTag(string tag)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(tag) ?? FName.NAME_None, (ECollectActorType)0);
	}

	private static Vector GetActorLocationByTag(string tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Vector val = new Vector();
		AActor? actorByTag = GetActorByTag(tag);
		Nullable val2 = ((actorByTag != null) ? new Nullable(actorByTag.D_GetTransformWithUpdate()) : ((Nullable)null));
		if (val2.HasValue)
		{
			FTransformDouble value = val2.Value;
			FVectorDouble translation = value.GetTranslation();
			val.FromUeVector(ref translation);
		}
		return val;
	}

	private static Vector RandomInRange(FVector min, FVector max)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		Random random = MathUtils.Instance.Random;
		return new Vector
		{
			X = min.X + (max.X - min.X) * random.NextSingle(),
			Y = min.Y + (max.Y - min.Y) * random.NextSingle(),
			Z = min.Z + (max.Z - min.Z) * random.NextSingle()
		};
	}

	private static Vector BestCandidateInRange(FVector min, FVector max, float minDistance, List<Vector> existing)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (minDistance <= 0f || existing.Count == 0)
		{
			return RandomInRange(min, max);
		}
		float num = minDistance * minDistance;
		Vector val = RandomInRange(min, max);
		float num2 = -1f;
		for (int i = 0; i < 20; i++)
		{
			Vector val2 = (Vector)((i == 0) ? ((object)val) : ((object)RandomInRange(min, max)));
			float num3 = float.MaxValue;
			for (int j = 0; j < existing.Count; j++)
			{
				Vector val3 = existing[j];
				float num4 = (float)(val2.X - val3.X);
				float num5 = (float)(val2.Y - val3.Y);
				float num6 = (float)(val2.Z - val3.Z);
				float num7 = num4 * num4 + num5 * num5 + num6 * num6;
				if (num7 < num3)
				{
					num3 = num7;
				}
			}
			if (num3 >= num)
			{
				return val2;
			}
			if (num3 > num2)
			{
				num2 = num3;
				val = val2;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("k", 20);
		buffer[1] = ("minDistance", minDistance);
		buffer[2] = ("bestDist", (float)Math.Sqrt(Math.Max(num2, 0f)));
		buffer[3] = ("box", $"({min.X},{min.Y},{min.Z})~({max.X},{max.Y},{max.Z})");
		buffer[4] = ("existingCount", existing.Count);
		instance.Warn((ELogModule)345, (ELogAuthor)78, "[DangoRandom] k 次未达标, 返回最远兜底(可能挤/盒子太小)", (ReadOnlySpan<(string, object)>)buffer);
		return val;
	}
}
