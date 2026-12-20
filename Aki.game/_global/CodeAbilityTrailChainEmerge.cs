using System;
using System.Collections.Generic;
using UnrealEngine;

public class CodeAbilityTrailChainEmerge(CharacterSpecialSkillComponent specialSkillComponent, string abilityName) : CodeAbilityBase(specialSkillComponent, abilityName)
{
	private const float FALLBACK_EXTRA_LENGTH = 20f;

	private const float REFERENCE_FPS = 60f;

	private string HeadBoneName = "";

	private float MaxSegDist = 160f;

	private float MinSegDist = 110f;

	private float ElasticRecovery = 0.15f;

	private float StretchInterpSpeed = 100f;

	private float CompactRatio = 0.02f;

	private float CompactLinearSpeed = 50f;

	private float TrailSampleStep = 2f;

	private bool IsHeadFirstDeform = true;

	private USkeletalMeshComponent? Mesh;

	private FName HeadBoneFName = FNameUtil.NONE;

	private UKuroIntEventBinder? PartActivateBinder;

	private readonly List<int> PartChainIndices = new List<int>();

	private readonly List<FName> PartBoneNames = new List<FName>();

	private readonly List<float> SegLengths = new List<float>();

	private float TotalLength;

	private float PrevTotalLength;

	private float CommittedArc;

	private FVectorDouble BornLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble HeadLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble LastHeadLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble LastCommittedLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble NewestSampleLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private float TeleportDistance = 300f;

	private int NextPartIndex;

	protected override bool OnInit(FKuroCodeFunctionPayload payload)
	{
		HeadBoneName = ((IReadOnlyDictionary<string, string>)payload.StringValues).GetValueOrDefault("起始骨骼", "");
		if (string.IsNullOrEmpty(HeadBoneName))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] payload 缺少String参数「起始骨骼」", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
			return false;
		}
		UObject val = default;
		if (payload.ObjectValues.TryGetValue("部位激活回调", ref val))
		{
			UKuroIntEventBinder val2 = (UKuroIntEventBinder)(object)((val is UKuroIntEventBinder) ? val : null);
			if (val2 != null)
			{
				PartActivateBinder = val2;
				MaxSegDist = MathF.Max(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("最大间距", 160f), 0.1f);
				MinSegDist = Math.Clamp(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("最小间距", 110f), 0f, MaxSegDist);
				ElasticRecovery = Math.Clamp(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("弹性恢复参数", 0.15f), 0f, 1f);
				StretchInterpSpeed = MathF.Max(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("拉长速度", 100f), 0f);
				CompactRatio = Math.Clamp(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("缩短比例速度", 0.02f), 0f, 1f);
				CompactLinearSpeed = MathF.Max(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("缩短聚拢线性速度", 50f), 0f);
				TrailSampleStep = MathF.Max(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("轨迹采样步长", 2f), 0.1f);
				IsHeadFirstDeform = ((IReadOnlyDictionary<string, bool>)payload.BoolValues).GetValueOrDefault("头部优先变形", defaultValue: true);
				TeleportDistance = MathF.Max(((IReadOnlyDictionary<string, float>)payload.FloatValues).GetValueOrDefault("瞬移判定距离", 300f), TrailSampleStep);
				return true;
			}
		}
		Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] payload 缺少Object参数「部位激活回调」(KuroIntEventBinder)", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
		return false;
	}

	protected override bool OnBegin()
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = GetOwnerEntity().GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			TsBaseCharacter actor = component.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				USkeletalMeshComponent? skeletalMesh = component.SkeletalMesh;
				if (skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid())
				{
					Mesh = component.SkeletalMesh;
					List<FName> list = CollectChainBones();
					if (list == null || !CollectParts(list))
					{
						return false;
					}
					int num = list.Count - 1;
					SegLengths.Clear();
					for (int i = 0; i < num; i++)
					{
						SegLengths.Add(MaxSegDist);
					}
					TotalLength = MaxSegDist * (float)num;
					PrevTotalLength = TotalLength;
					ReadHeadLocation();
					ResetBornLocation();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray9<(string, object)> buffer = default;
					buffer[0] = ("BornLocation", BornLocation);
					buffer[1] = ("SegCount", num);
					buffer[2] = ("PartCount", PartChainIndices.Count);
					buffer[3] = ("MaxSegDist", MaxSegDist);
					buffer[4] = ("MinSegDist", MinSegDist);
					buffer[5] = ("IsHeadFirstDeform", IsHeadFirstDeform);
					buffer[6] = ("ElasticRecovery", ElasticRecovery);
					buffer[7] = ("CompactRatio", CompactRatio);
					buffer[8] = ("CompactLinearSpeed", CompactLinearSpeed);
					instance.Info((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] Begin", (ReadOnlySpan<(string, object)>)buffer);
					NextPartIndex = 0;
					ActivatePassedParts(0f);
					return true;
				}
			}
		}
		Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] 实体没有有效的SkeletalMesh", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
		return false;
	}

	private void ResetBornLocation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		BornLocation = HeadLocation;
		LastHeadLocation = HeadLocation;
		LastCommittedLocation = HeadLocation;
		NewestSampleLocation = HeadLocation;
		CommittedArc = 0f;
	}

	protected override void OnTick(float delta)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent? mesh = Mesh;
		if (mesh == null || !((UnrealObject)mesh).IsValid())
		{
			End("MeshInvalid");
			return;
		}
		float deltaSeconds = MathF.Max(delta * (float)TimeUtil.Instance.Millisecond, 0.0001f);
		ReadHeadLocation();
		float num = (float)FVectorDouble.Dist(ref HeadLocation, ref LastHeadLocation);
		if (num > TeleportDistance)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FrameMoveDist", num);
			buffer[1] = ("OldBornLocation", BornLocation);
			buffer[2] = ("NewBornLocation", HeadLocation);
			instance.Warn((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] 头部瞬移，重置出生点", (ReadOnlySpan<(string, object)>)buffer);
			ResetBornLocation();
			num = 0f;
		}
		LastHeadLocation = HeadLocation;
		float num2 = UpdateHeadArc();
		UpdateTotalLength(deltaSeconds, num);
		UpdateSegmentLengths(deltaSeconds);
		ActivatePassedParts(num2);
		if (NextPartIndex < PartChainIndices.Count && num2 >= MaxSegDist * (float)SegLengths.Count + 20f)
		{
			while (NextPartIndex < PartChainIndices.Count)
			{
				ActivateNextPart(num2, -1f);
			}
		}
		if (NextPartIndex >= PartChainIndices.Count)
		{
			End("AllPartsActivated");
		}
	}

	protected override void OnEnd(string reason)
	{
		Mesh = null;
		PartActivateBinder = null;
		PartChainIndices.Clear();
		PartBoneNames.Clear();
		SegLengths.Clear();
	}

	private List<FName>? CollectChainBones()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		HeadBoneFName = FNameUtil.GetCheckDynamicFName(HeadBoneName);
		if (((USkinnedMeshComponent)Mesh).GetBoneIndex(HeadBoneFName) < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AbilityName", AbilityName);
			buffer[1] = ("HeadBone", HeadBoneName);
			instance.Error((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] 找不到起始骨骼", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		List<FName> list = new List<FName> { HeadBoneFName };
		int numBones = ((USkinnedMeshComponent)Mesh).GetNumBones();
		FName val = HeadBoneFName;
		while (true)
		{
			FName val2 = FNameUtil.NONE;
			for (int i = ((USkinnedMeshComponent)Mesh).GetBoneIndex(val) + 1; i < numBones; i++)
			{
				FName boneName = ((USkinnedMeshComponent)Mesh).GetBoneName(i);
				if (((USkinnedMeshComponent)Mesh).GetParentBone(boneName) == val)
				{
					val2 = boneName;
					break;
				}
			}
			if (val2 == FNameUtil.NONE)
			{
				break;
			}
			list.Add(val2);
			val = val2;
		}
		if (list.Count < 2)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("AbilityName", AbilityName);
			buffer2[1] = ("HeadBone", HeadBoneName);
			instance2.Error((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] 起始骨骼下没有子骨骼链", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		return list;
	}

	private bool CollectParts(List<FName> chainBoneNames)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		PartChainIndices.Clear();
		HashSet<string> hashSet = new HashSet<string>();
		int numChildrenComponents = ((USceneComponent)Mesh).GetNumChildrenComponents();
		for (int i = 0; i < numChildrenComponents; i++)
		{
			USceneComponent childComponent = ((USceneComponent)Mesh).GetChildComponent(i);
			if (childComponent != null && ((UnrealObject)childComponent).IsValid() && (((UnrealUObject)childComponent).IsA(UCapsuleComponent.StaticClass()) || ((UnrealUObject)childComponent).IsA(UBoxComponent.StaticClass())))
			{
				hashSet.Add(((UnrealUObject)childComponent).GetName());
			}
		}
		for (int j = 0; j < chainBoneNames.Count; j++)
		{
			if (hashSet.Contains(((object)chainBoneNames[j]/*cast due to constrained. prefix*/).ToString()))
			{
				PartChainIndices.Add(j);
				PartBoneNames.Add(chainBoneNames[j]);
			}
		}
		if (PartChainIndices.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AbilityName", AbilityName);
			buffer[1] = ("HeadBone", HeadBoneName);
			instance.Error((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] 链上骨骼没有同名的部位碰撞体", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private void ReadHeadLocation()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		HeadLocation = ((USceneComponent)Mesh).D_GetSocketLocation(HeadBoneFName);
	}

	private float UpdateHeadArc()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (FVectorDouble.Dist(ref HeadLocation, ref NewestSampleLocation) >= (double)TrailSampleStep)
		{
			CommittedArc += (float)FVectorDouble.Dist(ref NewestSampleLocation, ref LastCommittedLocation);
			LastCommittedLocation = NewestSampleLocation;
		}
		NewestSampleLocation = HeadLocation;
		return CommittedArc + (float)FVectorDouble.Dist(ref NewestSampleLocation, ref LastCommittedLocation);
	}

	private void UpdateTotalLength(float deltaSeconds, float frameMoveDist)
	{
		int count = SegLengths.Count;
		float max = MaxSegDist * (float)count;
		float num = MinSegDist * (float)count;
		float num2 = MathF.Pow(1f - CompactRatio, deltaSeconds * 60f);
		float num3 = (TotalLength - num) * num2;
		num3 = MathF.Max(0f, num3 - CompactLinearSpeed * deltaSeconds);
		TotalLength = num + num3;
		float num4 = Math.Clamp(TotalLength + frameMoveDist, num, max);
		if (StretchInterpSpeed <= 0f)
		{
			TotalLength = num4;
		}
		else
		{
			TotalLength += (num4 - TotalLength) * Math.Clamp(deltaSeconds * StretchInterpSpeed, 0f, 1f);
		}
	}

	private void UpdateSegmentLengths(float deltaSeconds)
	{
		int count = SegLengths.Count;
		if (!IsHeadFirstDeform)
		{
			float value = TotalLength / (float)count;
			for (int i = 0; i < count; i++)
			{
				SegLengths[i] = value;
			}
			PrevTotalLength = TotalLength;
			return;
		}
		float num = TotalLength - PrevTotalLength;
		for (int j = 0; j < count; j++)
		{
			if (!(MathF.Abs(num) > 0.0001f))
			{
				break;
			}
			float num2 = SegLengths[j];
			SegLengths[j] = Math.Clamp(num2 + num, MinSegDist, MaxSegDist);
			num -= SegLengths[j] - num2;
		}
		PrevTotalLength = TotalLength;
		if (!(ElasticRecovery <= 0f))
		{
			float num3 = 1f - MathF.Pow(1f - ElasticRecovery, deltaSeconds * 60f);
			for (int k = 0; k < count - 1; k++)
			{
				float num4 = SegLengths[k] + SegLengths[k + 1];
				SegLengths[k] += (num4 * 0.5f - SegLengths[k]) * num3;
				SegLengths[k + 1] = num4 - SegLengths[k];
			}
		}
	}

	private void ActivatePassedParts(float arcSinceBorn)
	{
		float num = 0f;
		int i = 0;
		while (NextPartIndex < PartChainIndices.Count)
		{
			for (int num2 = PartChainIndices[NextPartIndex]; i < num2; i++)
			{
				num += SegLengths[i];
			}
			if (!(arcSinceBorn < num))
			{
				ActivateNextPart(arcSinceBorn, num);
				continue;
			}
			break;
		}
	}

	private void ActivateNextPart(float arcSinceBorn, float partArc)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int nextPartIndex = NextPartIndex;
		NextPartIndex++;
		FName val = PartBoneNames[nextPartIndex];
		FVectorDouble val2 = ((USceneComponent)Mesh).D_GetSocketLocation(val);
		double num = FVectorDouble.Dist(ref val2, ref BornLocation);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("PartIndex", nextPartIndex);
		buffer[1] = ("BoneName", ((object)val/*cast due to constrained. prefix*/).ToString());
		buffer[2] = ("ArcSinceBorn", arcSinceBorn);
		buffer[3] = ("PartArc", partArc);
		buffer[4] = ("BoneToBornDist", num);
		instance.Info((ELogModule)35, (ELogAuthor)21, "[CodeAbilityTrailChainEmerge] 部位激活", (ReadOnlySpan<(string, object)>)buffer);
		UKuroIntEventBinder? partActivateBinder = PartActivateBinder;
		if (partActivateBinder != null && ((UnrealObject)partActivateBinder).IsValid())
		{
			PartActivateBinder.Callback.Broadcast(nextPartIndex);
		}
	}
}
