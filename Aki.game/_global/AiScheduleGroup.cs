using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class AiScheduleGroup : IStaticVariableResetter
{
	private enum EDistributeRule
	{
		RightFirst,
		MiddleFirst,
		LeftFirst
	}

	public class AiAndScore : IStaticVariableResetter
	{
		private static List<AiAndScore>? _pool;

		public AiController? Ai;

		public double Score;

		private static List<AiAndScore> Pool => _pool;

		public static AiAndScore? Get()
		{
			if (Pool.Count == 0)
			{
				return new AiAndScore();
			}
			List<AiAndScore> pool = Pool;
			AiAndScore result = pool[pool.Count - 1];
			Pool.RemoveAt(Pool.Count - 1);
			return result;
		}

		public static void Release(AiAndScore item)
		{
			item.Ai = null;
			Pool.Add(item);
		}

		public static void ReleaseArray(List<AiAndScore> array)
		{
			foreach (AiAndScore item in array)
			{
				item.Ai = null;
				Pool.Add(item);
			}
			array.Clear();
		}

		private AiAndScore()
		{
		}

		public static int Compare(AiAndScore a, AiAndScore b)
		{
			return a.Score.CompareTo(b.Score);
		}

		static AiAndScore()
		{
			StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		}

		public static void CreateStaticDefaultValue()
		{
			_pool = new List<AiAndScore>();
		}

		public static void ResetStaticDefaultValue()
		{
			_pool = null;
		}
	}

	private const string BLACKBOARD_KEY_AREA_INDEX = "TeamIndex";

	private const string BLACKBOARD_KEY_ATTACKER = "TeamAttacker";

	private const float MAX_OUT_ZONE_ANGLE_PER_ONE_RADIUS = 0.333f;

	private const float MAX_IN_ZONE_ANGLE_PER_ONE_RADIUS = 2f;

	private const int MAX_ELITE_TYPE = 3;

	private const int MAX_CHAR_TYPE = 6;

	private const float MIN_RADIUS = 30f;

	private const float MAX_RADIUS = 100f;

	private const float MINUS_HALF_CIRCLE = -180f;

	private readonly Dictionary<AiController, AiAreaMemberData> MemberDataMap = new Dictionary<AiController, AiAreaMemberData>();

	private readonly CharacterActorComponent? TargetActorComp;

	private readonly HashSet<AiController> Attackers = new HashSet<AiController>();

	private bool HasNewMember;

	private float NextScheduleMoveTime;

	private readonly List<List<AiController>> AreaAiList = new List<List<AiController>>();

	public readonly Quat GravityQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Quat InverseGravityQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private static List<AiAndScore>? _scoreArray;

	private static Dictionary<AiController, double>? _angleMap;

	private static Dictionary<AiController, double>? _distanceMap;

	private static HashSet<AiController>? _notDistributeAi;

	private static List<AiController>? _tmpDeleteArray;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpCtrlForward;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector;

	private readonly AiTeam AiTeam;

	private static List<AiAndScore> ScoreArray => _scoreArray;

	private static Dictionary<AiController, double> AngleMap => _angleMap;

	private static Dictionary<AiController, double> DistanceMap => _distanceMap;

	private static HashSet<AiController> NotDistributeAi => _notDistributeAi;

	private static List<AiController> TmpDeleteArray => _tmpDeleteArray;

	public EntityHandle Target { get; set; }

	public AiScheduleGroup(AiTeam aiTeam, EntityHandle target)
	{
		AiTeam = aiTeam;
		Target = target;
		int count = aiTeam.AiTeamAreas.Count;
		for (int i = 0; i < count; i++)
		{
			AreaAiList.Add(new List<AiController>());
		}
		WorldEntity? entity = Target.Entity;
		TargetActorComp = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
	}

	public AiAreaMemberData? GetMemberData(AiController ai)
	{
		if (!MemberDataMap.TryGetValue(ai, out AiAreaMemberData value))
		{
			return null;
		}
		return value;
	}

	public bool TryAdd(AiController ai)
	{
		if (MemberDataMap.ContainsKey(ai))
		{
			return false;
		}
		MemberDataMap[ai] = new AiAreaMemberData(this);
		HasNewMember = true;
		return true;
	}

	public bool Remove(AiController ai)
	{
		if (!MemberDataMap.Remove(ai))
		{
			return false;
		}
		CharacterAiComponent? charAiDesignComp = ai.CharAiDesignComp;
		if (charAiDesignComp != null && ((EntityComponent)charAiDesignComp).Valid)
		{
			int id = ((ObjectBase)((EntityComponent)ai.CharAiDesignComp).Entity).Id;
			BlackboardController.Instance.RemoveValueByEntity(id, "TeamIndex");
			BlackboardController.Instance.RemoveValueByEntity(id, "TeamAttacker");
		}
		Attackers.Remove(ai);
		return true;
	}

	public bool IsEmpty()
	{
		return MemberDataMap.Count == 0;
	}

	public void CheckTargetAndRemove()
	{
		foreach (AiController item in new List<AiController>(MemberDataMap.Keys))
		{
			if (!AiTeam.TeamMemberToGroup.ContainsKey(item))
			{
				MemberDataMap.Remove(item);
				Attackers.Remove(item);
				continue;
			}
			EntityHandle currentTarget = item.AiHateList.GetCurrentTarget();
			if (currentTarget == null || !currentTarget.Valid || currentTarget != Target)
			{
				MemberDataMap.Remove(item);
				Attackers.Remove(item);
			}
		}
	}

	public void ScheduleGroup()
	{
		if ((double)NextScheduleMoveTime < Time.Instance.WorldTime || HasNewMember)
		{
			ScheduleMove();
		}
		else
		{
			RefreshAreaEntityLocation();
		}
		ScheduleAttack();
		HasNewMember = false;
	}

	private void ScheduleMove()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Nullable aiTeamLevel = AiTeam.AiTeamLevel;
		double worldTime = Time.Instance.WorldTime;
		MathUtils instance = MathUtils.Instance;
		AiTeamLevelNew value = aiTeamLevel.Value;
		FloatRange value2 = value.AllocationPeriodic.Value;
		double num = value2.Min;
		value = aiTeamLevel.Value;
		value2 = value.AllocationPeriodic.Value;
		NextScheduleMoveTime = (float)(worldTime + instance.GetRandomRange(num, (double)value2.Max));
		var (targetLocation, controllerYaw, targetRadius) = GetTargetLocationYawRadius();
		AngleMap.Clear();
		DistanceMap.Clear();
		DistributeArea(targetLocation, controllerYaw);
		DistributeAngleAndDistance(targetRadius);
		AngleMap.Clear();
		DistanceMap.Clear();
	}

	private void DistributeArea(Vector targetLocation, float controllerYaw)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		NotDistributeAi.Clear();
		double num = 1.0;
		foreach (AiController key in MemberDataMap.Keys)
		{
			Vector actorLocationProxy = key.CharActorComp.ActorLocationProxy;
			actorLocationProxy.Subtraction(targetLocation, TmpVector);
			float num2;
			for (num2 = GravityUtils.Instance.GetYawInInverseQuat(TmpVector, InverseGravityQuat) - controllerYaw; num2 > 180f; num2 -= 360f)
			{
			}
			for (; 0f - num2 > 180f; num2 += 360f)
			{
			}
			AngleMap[key] = num2;
			double num3 = Vector.DistSquared2D(actorLocationProxy, targetLocation);
			if (num3 > num)
			{
				num = num3;
			}
			DistanceMap[key] = num3;
			NotDistributeAi.Add(key);
		}
		num++;
		int num4 = 0;
		AiBase value;
		foreach (AiTeamAreaNew aiTeamArea in AiTeam.AiTeamAreas)
		{
			AiTeamAreaNew current2 = aiTeamArea;
			Dictionary<int, int> dictionary = AiTeam.AreaCharTypeToPriority[num4];
			Dictionary<int, int> dictionary2 = ((num4 + 1 < AiTeam.AiTeamAreas.Count) ? AiTeam.AreaCharTypeToPriority[num4 + 1] : null);
			ScoreArray.Clear();
			foreach (AiController item in NotDistributeAi)
			{
				value = item.AiBase.Value;
				if (dictionary.TryGetValue(value.MonsterType, out var value2))
				{
					AiAndScore aiAndScore = AiAndScore.Get();
					aiAndScore.Ai = item;
					aiAndScore.Score = (double)value2 + DistanceMap[item] / num;
					ScoreArray.Add(aiAndScore);
				}
			}
			ScoreArray.Sort(AiAndScore.Compare);
			List<AiController> list = AreaAiList[num4];
			list.Clear();
			int i = 0;
			using (List<AiAndScore>.Enumerator enumerator4 = ScoreArray.GetEnumerator())
			{
				for (; enumerator4.MoveNext(); i++)
				{
					AiAndScore current4 = enumerator4.Current;
					if (i >= current2.MaxCharacter && dictionary2 != null)
					{
						value = current4.Ai.AiBase.Value;
						if (dictionary2.ContainsKey(value.MonsterType))
						{
							continue;
						}
					}
					list.Add(current4.Ai);
					NotDistributeAi.Remove(current4.Ai);
				}
			}
			AiAndScore.ReleaseArray(ScoreArray);
			num4++;
		}
		if (NotDistributeAi.Count > 0)
		{
			using (HashSet<AiController>.Enumerator enumerator3 = NotDistributeAi.GetEnumerator())
			{
				if (enumerator3.MoveNext())
				{
					AiController current5 = enumerator3.Current;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					AiTeamLevelNew value3 = AiTeam.AiTeamLevel.Value;
					reference = ("TeamId", value3.Id);
					ref(string, object) reference2 = ref buffer[1];
					value = current5.AiBase.Value;
					reference2 = ("CharType", value.MonsterType);
					instance.Warn((ELogModule)97, (ELogAuthor)6, "NotDistributeAi", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			foreach (AiController item2 in NotDistributeAi)
			{
				MemberDataMap[item2].AreaIndex = -1;
			}
			NotDistributeAi.Clear();
		}
		num4 = 0;
		foreach (AiTeamAreaNew aiTeamArea2 in AiTeam.AiTeamAreas)
		{
			AiTeamAreaNew current7 = aiTeamArea2;
			foreach (AiController item3 in AreaAiList[num4])
			{
				AiAreaMemberData aiAreaMemberData = MemberDataMap[item3];
				double worldTime = Time.Instance.WorldTime;
				MathUtils instance2 = MathUtils.Instance;
				FloatRange value4 = current7.ReactionTime.Value;
				double num5 = value4.Min;
				value4 = current7.ReactionTime.Value;
				aiAreaMemberData.NextUpdateCenterTime = (float)(worldTime + instance2.GetRandomRange(num5, (double)value4.Max));
				aiAreaMemberData.CachedTargetLocation.DeepCopy(targetLocation);
				aiAreaMemberData.CachedControllerYaw = controllerYaw;
			}
			num4++;
		}
	}

	private void DistributeAngleAndDistance(float targetRadius)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float prevInZoneUsedAngle = 0f;
		foreach (AiTeamAreaNew aiTeamArea in AiTeam.AiTeamAreas)
		{
			AiTeamAreaNew current = aiTeamArea;
			List<AiController> list = AreaAiList[num];
			if (list.Count == 0)
			{
				num++;
				continue;
			}
			ScoreArray.Clear();
			foreach (AiController item in list)
			{
				AiAndScore aiAndScore = AiAndScore.Get();
				aiAndScore.Ai = item;
				aiAndScore.Score = AngleMap[item];
				ScoreArray.Add(aiAndScore);
			}
			ScoreArray.Sort(AiAndScore.Compare);
			for (int i = 0; i < ScoreArray.Count; i++)
			{
				list[i] = ScoreArray[i].Ai;
			}
			AiAndScore.ReleaseArray(ScoreArray);
			int num2 = Math.Min(list.Count, current.MaxCharacter);
			int num3 = list.Count - num2;
			int num4 = (int)Math.Ceiling((double)num3 / 2.0);
			int num5 = num3 - num4;
			FloatRange value = current.AreaDistance.Value;
			float max = value.Max;
			value = current.AreaDistance.Value;
			float num6 = (max - value.Min) * 0.5f;
			value = current.AreaDistance.Value;
			float distanceCenter = targetRadius + value.Min + num6;
			if (num4 > 0)
			{
				DistributeAngleAndDistanceOneSide(num, 0, num4, -180f, 0f - current.AreaAngle, 0.333f, EDistributeRule.RightFirst, inZone: false, distanceCenter, num6);
			}
			prevInZoneUsedAngle = ((num2 <= 0) ? 0f : DistributeAngleAndDistanceOneSide(num, num4, num4 + num2, 0f - current.AreaAngle, current.AreaAngle, 2f, EDistributeRule.MiddleFirst, inZone: true, distanceCenter, num6, prevInZoneUsedAngle));
			if (num5 > 0)
			{
				DistributeAngleAndDistanceOneSide(num, num4 + num2, list.Count, current.AreaAngle, 180f, 0.333f, EDistributeRule.LeftFirst, inZone: false, distanceCenter, num6);
			}
			num++;
		}
	}

	private float DistributeAngleAndDistanceOneSide(int areaIndex, int startIndex, int endIndex, float startDegree, float endDegree, float maxAnglePerOneRadius, EDistributeRule distributeRule, bool inZone, float distanceCenter, float maxDistanceOffset, float prevInZoneUsedAngle = 0f)
	{
		List<AiController> list = AreaAiList[areaIndex];
		float num = 0f;
		for (int i = startIndex; i < endIndex; i++)
		{
			AiController aiController = list[i];
			num += MathUtils.Instance.Clamp(aiController.CharActorComp.Radius, 30f, 100f);
		}
		float num2 = Math.Min(maxAnglePerOneRadius, (endDegree - startDegree) / num);
		float num3 = 0f;
		num3 = distributeRule switch
		{
			EDistributeRule.RightFirst => endDegree - num2 * num, 
			EDistributeRule.MiddleFirst => (startDegree + endDegree - num2 * num) * 0.5f, 
			_ => startDegree, 
		};
		for (int j = startIndex; j < endIndex; j++)
		{
			AiController aiController2 = list[j];
			AiAreaMemberData aiAreaMemberData = MemberDataMap[aiController2];
			aiAreaMemberData.AreaIndex = areaIndex;
			aiAreaMemberData.InZone = inZone;
			aiAreaMemberData.MaxAngleOffset = num2 * MathUtils.Instance.Clamp(aiController2.CharActorComp.Radius, 30f, 100f) * 0.5f;
			aiAreaMemberData.AngleCenter = num3 + aiAreaMemberData.MaxAngleOffset;
			aiAreaMemberData.DistanceCenter = distanceCenter;
			aiAreaMemberData.MaxDistanceOffset = maxDistanceOffset;
			num3 += aiAreaMemberData.MaxAngleOffset * 2f;
		}
		return 0f;
	}

	private void RefreshAreaEntityLocation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Vector val = null;
		float cachedControllerYaw = 0f;
		int num = 0;
		foreach (AiTeamAreaNew aiTeamArea in AiTeam.AiTeamAreas)
		{
			AiTeamAreaNew current = aiTeamArea;
			foreach (AiController item3 in AreaAiList[num])
			{
				if (MemberDataMap.TryGetValue(item3, out AiAreaMemberData value) && !(Time.Instance.WorldTime <= (double)value.NextUpdateCenterTime))
				{
					if (val == null)
					{
						(Vector, float, float) targetLocationYawRadius = GetTargetLocationYawRadius();
						Vector item = targetLocationYawRadius.Item1;
						float item2 = targetLocationYawRadius.Item2;
						val = item;
						cachedControllerYaw = item2;
					}
					AiAreaMemberData aiAreaMemberData = value;
					double worldTime = Time.Instance.WorldTime;
					MathUtils instance = MathUtils.Instance;
					FloatRange value2 = current.ReactionTime.Value;
					double num2 = value2.Min;
					value2 = current.ReactionTime.Value;
					aiAreaMemberData.NextUpdateCenterTime = (float)(worldTime + instance.GetRandomRange(num2, (double)value2.Max));
					value.CachedTargetLocation.DeepCopy(val);
					value.CachedControllerYaw = cachedControllerYaw;
				}
			}
			num++;
		}
	}

	private void ScheduleAttack()
	{
		CharacterActorComponent targetActorComp = TargetActorComp;
		GravityUtils.Instance.GetBaseQuatInGravityForActor(targetActorComp, GravityQuat);
		GravityQuat.Inverse(InverseGravityQuat);
		ScoreArray.Clear();
		int newAttackerCount = DeleteAttackersAndCollectWatchers();
		SelectNewAttackers(newAttackerCount);
		AiAndScore.ReleaseArray(ScoreArray);
	}

	private int DeleteAttackersAndCollectWatchers()
	{
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		Nullable aiTeamLevel = AiTeam.AiTeamLevel;
		TmpDeleteArray.Clear();
		AiTeamLevelNew value;
		FloatRange value2;
		foreach (AiController attacker in Attackers)
		{
			AiAreaMemberData aiAreaMemberData = MemberDataMap[attacker];
			if (((EntityComponent)attacker.CharActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"]))
			{
				if (!aiAreaMemberData.NextScheduleTimeBeAttack.HasValue)
				{
					double worldTime = Time.Instance.WorldTime;
					MathUtils instance = MathUtils.Instance;
					value = aiTeamLevel.Value;
					value2 = value.BeAttackCountDown.Value;
					double num = value2.Min;
					value = aiTeamLevel.Value;
					value2 = value.BeAttackCountDown.Value;
					aiAreaMemberData.NextScheduleTimeBeAttack = (float)(worldTime + instance.GetRandomRange(num, (double)value2.Max));
				}
				else if (aiAreaMemberData.NextScheduleTimeBeAttack.Value < Time.Instance.WorldTime)
				{
					TmpDeleteArray.Add(attacker);
					continue;
				}
			}
			else
			{
				aiAreaMemberData.NextScheduleTimeBeAttack = null;
			}
			if (!aiAreaMemberData.HasAttack)
			{
				if (aiAreaMemberData.NextScheduleTimeNoAttack < Time.Instance.WorldTime)
				{
					TmpDeleteArray.Add(attacker);
				}
				else if (((EntityComponent)attacker.CharActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
				{
					aiAreaMemberData.HasAttack = true;
					BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)((EntityComponent)attacker.CharAiDesignComp).Entity).Id, "TeamAttacker");
				}
			}
			else if (aiAreaMemberData.NextScheduleTimeAttack < Time.Instance.WorldTime && (!((EntityComponent)attacker.CharActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || aiAreaMemberData.NextScheduleTimeOut < Time.Instance.WorldTime))
			{
				TmpDeleteArray.Add(attacker);
			}
		}
		value = aiTeamLevel.Value;
		int num2 = Math.Min(value.AttackerNum - (Attackers.Count - TmpDeleteArray.Count), MemberDataMap.Count - Attackers.Count);
		if (num2 > 0)
		{
			(Vector, float, float) targetLocationYawRadius = GetTargetLocationYawRadius();
			Vector item = targetLocationYawRadius.Item1;
			float item2 = targetLocationYawRadius.Item2;
			int num3 = 0;
			foreach (List<AiController> areaAi in AreaAiList)
			{
				AiTeamAttack val = AiTeam.AiTeamAttacks[num3];
				foreach (AiController item3 in areaAi)
				{
					AiAreaMemberData valueOrDefault = MemberDataMap.GetValueOrDefault(item3);
					if (valueOrDefault != null && valueOrDefault.InZone && !valueOrDefault.IsAttacker && !((EntityComponent)item3.CharActorComp).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
					{
						Vector actorLocationProxy = item3.CharActorComp.ActorLocationProxy;
						actorLocationProxy.Subtraction(item, TmpVector);
						float num4;
						for (num4 = GravityUtils.Instance.GetYawInInverseQuat(TmpVector, InverseGravityQuat) - item2; num4 > 180f; num4 -= 360f)
						{
						}
						for (; 0f - num4 > 180f; num4 += 360f)
						{
						}
						num4 = Math.Abs(num4);
						double num5 = Math.Abs(Vector.Dist2D(actorLocationProxy, item) - (double)valueOrDefault.DistanceCenter);
						double score = (double)(val.ExtraWeight - val.AngleCoefficient * num4 / (valueOrDefault.MaxAngleOffset * 2f)) - (double)val.DistanceCoefficient * num5 / (double)(valueOrDefault.MaxDistanceOffset * 2f);
						AiAndScore aiAndScore = AiAndScore.Get();
						aiAndScore.Ai = item3;
						aiAndScore.Score = score;
						ScoreArray.Add(aiAndScore);
					}
				}
				num3++;
			}
			foreach (AiController item4 in TmpDeleteArray)
			{
				MemberDataMap[item4].IsAttacker = false;
				Attackers.Remove(item4);
				BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)((EntityComponent)item4.CharAiDesignComp).Entity).Id, "TeamAttacker");
			}
		}
		else
		{
			foreach (AiController item5 in TmpDeleteArray)
			{
				AiAreaMemberData aiAreaMemberData2 = MemberDataMap[item5];
				double worldTime2 = Time.Instance.WorldTime;
				MathUtils instance2 = MathUtils.Instance;
				value = aiTeamLevel.Value;
				value2 = value.AttackCountDown.Value;
				double num6 = value2.Min;
				value = aiTeamLevel.Value;
				value2 = value.AttackCountDown.Value;
				aiAreaMemberData2.NextScheduleTimeAttack = (float)(worldTime2 + instance2.GetRandomRange(num6, (double)value2.Max));
				MathUtils instance3 = MathUtils.Instance;
				value = aiTeamLevel.Value;
				value2 = value.NoAttackCountDown.Value;
				double num7 = value2.Min;
				value = aiTeamLevel.Value;
				value2 = value.NoAttackCountDown.Value;
				double randomRange = instance3.GetRandomRange(num7, (double)value2.Max);
				aiAreaMemberData2.NextScheduleTimeNoAttack = Time.Instance.WorldTime + randomRange;
				aiAreaMemberData2.NextScheduleTimeOut = Time.Instance.WorldTime + randomRange * 2.0;
				aiAreaMemberData2.HasAttack = false;
				BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)item5.CharAiDesignComp).Entity).Id, "TeamAttacker", value: true);
			}
		}
		return num2;
	}

	private void SelectNewAttackers(int newAttackerCount)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		ScoreArray.Sort(AiAndScore.Compare);
		int num = 0;
		int num2 = 0;
		int[] array = new int[6];
		AiBase value;
		foreach (AiAndScore item in ScoreArray)
		{
			value = item.Ai.AiBase.Value;
			if (value.MonsterType <= 3)
			{
				num++;
			}
			else
			{
				num2++;
			}
			value = item.Ai.AiBase.Value;
			array[value.MonsterType - 1]++;
		}
		int[] array2 = new int[6];
		Nullable aiTeamLevel = AiTeam.AiTeamLevel;
		AiTeamLevelNew value2;
		for (int i = 0; i < newAttackerCount; i++)
		{
			bool flag = false;
			if (num > 0 && num2 > 0)
			{
				MathUtils instance = MathUtils.Instance;
				value2 = aiTeamLevel.Value;
				float num3 = value2.EliteRatio()[0];
				value2 = aiTeamLevel.Value;
				double randomRange = instance.GetRandomRange(0.0, (double)(num3 + value2.EliteRatio()[1]));
				value2 = aiTeamLevel.Value;
				flag = randomRange < (double)value2.EliteRatio()[0];
			}
			else if (num > 0)
			{
				flag = true;
			}
			else
			{
				if (num2 <= 0)
				{
					break;
				}
				flag = false;
			}
			int num4 = 0;
			if (flag)
			{
				num--;
				num4 = 0;
			}
			else
			{
				num2--;
				num4 = 3;
			}
			float num5 = 0f;
			int num6 = 0;
			for (int j = 0; j < 3; j++)
			{
				if (array[num4 + j] > 0)
				{
					float num7 = num5;
					value2 = aiTeamLevel.Value;
					num5 = num7 + value2.RangeRatio()[j];
					double randomRange2 = MathUtils.Instance.GetRandomRange(0.0, (double)num5);
					value2 = aiTeamLevel.Value;
					if (randomRange2 < (double)value2.RangeRatio()[j])
					{
						num6 = num4 + j;
					}
				}
			}
			array[num6]--;
			array2[num6]++;
		}
		for (int num8 = ScoreArray.Count - 1; num8 >= 0; num8--)
		{
			AiAndScore aiAndScore = ScoreArray[num8];
			value = aiAndScore.Ai.AiBase.Value;
			if (array2[value.MonsterType - 1] > 0)
			{
				value = aiAndScore.Ai.AiBase.Value;
				array2[value.MonsterType - 1]--;
				AiAreaMemberData aiAreaMemberData = MemberDataMap[aiAndScore.Ai];
				aiAreaMemberData.IsAttacker = true;
				aiAreaMemberData.HasAttack = false;
				double worldTime = Time.Instance.WorldTime;
				MathUtils instance2 = MathUtils.Instance;
				value2 = aiTeamLevel.Value;
				FloatRange value3 = value2.AttackCountDown.Value;
				double num9 = value3.Min;
				value2 = aiTeamLevel.Value;
				value3 = value2.AttackCountDown.Value;
				aiAreaMemberData.NextScheduleTimeAttack = worldTime + instance2.GetRandomRange(num9, (double)value3.Max);
				MathUtils instance3 = MathUtils.Instance;
				value2 = aiTeamLevel.Value;
				value3 = value2.NoAttackCountDown.Value;
				double num10 = value3.Min;
				value2 = aiTeamLevel.Value;
				value3 = value2.NoAttackCountDown.Value;
				double randomRange3 = instance3.GetRandomRange(num10, (double)value3.Max);
				aiAreaMemberData.NextScheduleTimeNoAttack = Time.Instance.WorldTime + randomRange3;
				aiAreaMemberData.NextScheduleTimeOut = Time.Instance.WorldTime + randomRange3 * 2.0;
				aiAreaMemberData.NextScheduleTimeBeAttack = null;
				BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)aiAndScore.Ai.CharAiDesignComp).Entity).Id, "TeamAttacker", value: true);
				Attackers.Add(aiAndScore.Ai);
			}
		}
	}

	private (Vector, float, float) GetTargetLocationYawRadius()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent targetActorComp = TargetActorComp;
		CharacterInputComponent component = ((Entity)Target.Entity).GetComponent<CharacterInputComponent>();
		float item = 0f;
		if (component != null && ((EntityComponent)component).Valid && component.CharacterController != null)
		{
			Vector tmpCtrlForward = TmpCtrlForward;
			FVector actorForwardVector = ((AActor)component.CharacterController).GetActorForwardVector();
			FVectorDouble val = FVectorDouble.op_Implicit(ref actorForwardVector);
			tmpCtrlForward.DeepCopy(ref val);
			if (targetActorComp.MoveComp != null && !targetActorComp.MoveComp.IsStandardGravity && Math.Abs(targetActorComp.MoveComp.GravityUp.DotProduct(TmpCtrlForward)) > 0.9999)
			{
				Vector tmpCtrlForward2 = TmpCtrlForward;
				actorForwardVector = ((AActor)component.CharacterController).GetActorUpVector();
				val = FVectorDouble.op_Implicit(ref actorForwardVector);
				tmpCtrlForward2.DeepCopy(ref val);
			}
			item = GravityUtils.Instance.GetYawInInverseQuat(TmpCtrlForward, InverseGravityQuat);
		}
		return (targetActorComp.ActorLocationProxy, item, targetActorComp.ScaledRadius);
	}

	static AiScheduleGroup()
	{
		TmpCtrlForward = Vector.Create();
		TmpVector = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_scoreArray = new List<AiAndScore>();
		_angleMap = new Dictionary<AiController, double>();
		_distanceMap = new Dictionary<AiController, double>();
		_notDistributeAi = new HashSet<AiController>();
		_tmpDeleteArray = new List<AiController>();
	}

	public static void ResetStaticDefaultValue()
	{
		_scoreArray = null;
		_angleMap = null;
		_distanceMap = null;
		_notDistributeAi = null;
		_tmpDeleteArray = null;
	}
}
