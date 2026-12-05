using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class Calculation : IStaticVariableResetter
{
	private delegate double TFormula(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, params double[] parameters);

	private static Dictionary<int, TFormula>? _formulas;

	private static Dictionary<int, TFormula> Formulas => _formulas;

	static Calculation()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static double GetAttrFromSnapshots(SnapshotPayload snap, EAttrOwnerType attrOwnerType, EAttributeType attrId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attrId < 1 || (int)attrId >= 143)
		{
			return 0.0;
		}
		float num = ((attrOwnerType != EAttrOwnerType.Attacker) ? snap.TargetSnapshot.GetCurrentValue(attrId) : snap.AttackerSnapshot.GetCurrentValue(attrId));
		return num;
	}

	public static double CalculateHurt(SnapshotPayload snapshots, EElementType elementType, EAttackType attackType, EAttributeType attrId, double attrRate, bool isCritical, double augment, double amplify, double gameplayRatio, double formula = 0.0)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		AttributeSnapshot attackerSnapshot = snapshots.AttackerSnapshot;
		AttributeSnapshot? targetSnapshot = snapshots.TargetSnapshot;
		double num = attrRate * 9.999999747378752E-05;
		double elementDamageBonus = GetElementDamageBonus(attackerSnapshot, elementType);
		double num2 = Math.Min(GetElementDamageReduce(targetSnapshot, elementType), 1.0);
		double elementResistant = GetElementResistant(targetSnapshot, elementType);
		double elementIgnoreResistance = GetElementIgnoreResistance(attackerSnapshot, elementType);
		double num3;
		if (elementResistant - elementIgnoreResistance <= 0.0)
		{
			num3 = 1.0 - (elementResistant - elementIgnoreResistance) / 2.0;
		}
		else
		{
			num3 = ((!(elementResistant - elementIgnoreResistance < 0.8)) ? (1.0 / (1.0 + (elementResistant - elementIgnoreResistance) * 5.0)) : (1.0 - (elementResistant - elementIgnoreResistance)));
		}
		double attackTypeDamageBonus = GetAttackTypeDamageBonus(attackerSnapshot, attackType);
		double attrFromSnapshots = GetAttrFromSnapshots(snapshots, EAttrOwnerType.Attacker, attrId);
		float currentValue = targetSnapshot.GetCurrentValue((EAttributeType)10);
		float num4 = attackerSnapshot.GetCurrentValue((EAttributeType)99) * 0.0001f;
		float currentValue2 = attackerSnapshot.GetCurrentValue((EAttributeType)1);
		float num5 = Math.Min(2f, 1f / (currentValue * (1f - num4) / (800f + currentValue2 * 8f) + 1f));
		float num6 = attackerSnapshot.GetCurrentValue((EAttributeType)15) * 0.0001f;
		double num7 = (double)(1f + num6) + elementDamageBonus + attackTypeDamageBonus;
		EElementType targetElementType = (EElementType)targetSnapshot.GetCurrentValue((EAttributeType)97);
		double num8 = Math.Min(targetSnapshot.GetCurrentValue((EAttributeType)16) * 0.0001f, 1.0);
		float num9 = 1f + attackerSnapshot.GetCurrentValue((EAttributeType)95) * 0.0001f;
		double num10 = CalculateElementMatchUpRate(elementType, targetElementType);
		float num11 = attackerSnapshot.GetCurrentValue((EAttributeType)9) * 0.0001f;
		double num12 = (isCritical ? ((double)num11) : 1.0);
		double val = (num * attrFromSnapshots + augment + formula) * num12 * (double)num5 * num7 * num3 * (1.0 - num8) * (1.0 - num2) * (double)num9 * num10 * gameplayRatio * Math.Max(1.0 + amplify * 9.999999747378752E-05, 0.0);
		return Math.Max(0.0, val);
	}

	public static double GetElementResistant(AttributeSnapshot attrSet, EElementType elementType)
	{
		return elementType switch
		{
			EElementType.Physical => attrSet.GetCurrentValue((EAttributeType)28) * 0.0001f, 
			EElementType.Ice => attrSet.GetCurrentValue((EAttributeType)29) * 0.0001f, 
			EElementType.Fire => attrSet.GetCurrentValue((EAttributeType)30) * 0.0001f, 
			EElementType.Thunder => attrSet.GetCurrentValue((EAttributeType)31) * 0.0001f, 
			EElementType.Wind => attrSet.GetCurrentValue((EAttributeType)32) * 0.0001f, 
			EElementType.Light => attrSet.GetCurrentValue((EAttributeType)33) * 0.0001f, 
			EElementType.Dark => attrSet.GetCurrentValue((EAttributeType)34) * 0.0001f, 
			_ => 0f, 
		};
	}

	public static double GetElementIgnoreResistance(AttributeSnapshot attrSet, EElementType elementType)
	{
		return elementType switch
		{
			EElementType.Physical => attrSet.GetCurrentValue((EAttributeType)100) * 0.0001f, 
			EElementType.Ice => attrSet.GetCurrentValue((EAttributeType)101) * 0.0001f, 
			EElementType.Fire => attrSet.GetCurrentValue((EAttributeType)102) * 0.0001f, 
			EElementType.Thunder => attrSet.GetCurrentValue((EAttributeType)103) * 0.0001f, 
			EElementType.Wind => attrSet.GetCurrentValue((EAttributeType)104) * 0.0001f, 
			EElementType.Light => attrSet.GetCurrentValue((EAttributeType)105) * 0.0001f, 
			EElementType.Dark => attrSet.GetCurrentValue((EAttributeType)106) * 0.0001f, 
			_ => 0f, 
		};
	}

	public static double GetElementDamageReduce(AttributeSnapshot attrSet, EElementType elementType)
	{
		return elementType switch
		{
			EElementType.Physical => attrSet.GetCurrentValue((EAttributeType)37) * 0.0001f, 
			EElementType.Ice => attrSet.GetCurrentValue((EAttributeType)38) * 0.0001f, 
			EElementType.Fire => attrSet.GetCurrentValue((EAttributeType)39) * 0.0001f, 
			EElementType.Thunder => attrSet.GetCurrentValue((EAttributeType)40) * 0.0001f, 
			EElementType.Wind => attrSet.GetCurrentValue((EAttributeType)41) * 0.0001f, 
			EElementType.Light => attrSet.GetCurrentValue((EAttributeType)42) * 0.0001f, 
			EElementType.Dark => attrSet.GetCurrentValue((EAttributeType)43) * 0.0001f, 
			_ => 0f, 
		};
	}

	public static double GetElementDamageBonus(AttributeSnapshot attrSet, EElementType elementType)
	{
		return elementType switch
		{
			EElementType.Physical => attrSet.GetCurrentValue((EAttributeType)21) * 0.0001f, 
			EElementType.Ice => attrSet.GetCurrentValue((EAttributeType)22) * 0.0001f, 
			EElementType.Fire => attrSet.GetCurrentValue((EAttributeType)23) * 0.0001f, 
			EElementType.Thunder => attrSet.GetCurrentValue((EAttributeType)24) * 0.0001f, 
			EElementType.Wind => attrSet.GetCurrentValue((EAttributeType)25) * 0.0001f, 
			EElementType.Light => attrSet.GetCurrentValue((EAttributeType)26) * 0.0001f, 
			EElementType.Dark => attrSet.GetCurrentValue((EAttributeType)27) * 0.0001f, 
			_ => 0f, 
		};
	}

	public static double GetAttackTypeDamageBonus(AttributeSnapshot attrSet, EAttackType attackType)
	{
		return attackType switch
		{
			EAttackType.Auto => attrSet.GetCurrentValue((EAttributeType)17) * 0.0001f, 
			EAttackType.Cast => attrSet.GetCurrentValue((EAttributeType)18) * 0.0001f, 
			EAttackType.Ultra => attrSet.GetCurrentValue((EAttributeType)19) * 0.0001f, 
			EAttackType.QTE => attrSet.GetCurrentValue((EAttributeType)20) * 0.0001f, 
			EAttackType.NormalSkill => attrSet.GetCurrentValue((EAttributeType)14) * 0.0001f, 
			EAttackType.PhantomSkill => attrSet.GetCurrentValue((EAttributeType)114) * 0.0001f, 
			_ => 0f, 
		};
	}

	private static double CalculateHeal(SnapshotPayload snapshots, float baseValue, EAttributeType attrType, float attrRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		double attrFromSnapshots = GetAttrFromSnapshots(snapshots, EAttrOwnerType.Attacker, attrType);
		float num = attrRate * 0.0001f;
		float num2 = snapshots.TargetSnapshot.GetCurrentValue((EAttributeType)36) * 0.0001f;
		float num3 = snapshots.AttackerSnapshot.GetCurrentValue((EAttributeType)35) * 0.0001f;
		double val = ((double)num * attrFromSnapshots + (double)baseValue) * (double)Math.Max(0f, num2 + num3 + 1f);
		return Math.Max(0.0, val);
	}

	public static float ToughCalculation(AttributeSnapshot attackerAttr, AttributeSnapshot targetAttr, float rate)
	{
		return rate * (attackerAttr.GetCurrentValue((EAttributeType)87) * 0.0001f) * (targetAttr.GetCurrentValue((EAttributeType)88) * 0.0001f) * (targetAttr.GetCurrentValue((EAttributeType)107) * 0.0001f);
	}

	public static double LandingDamageCalculationRole(double lastSpeedZ, double time, double lifeMax)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("landing_damage_args_role");
		double num = lastSpeedZ / (double)intArrayConfig[0] - 1.0;
		double num2 = ((num > 0.0) ? num : 0.0);
		double y = (double)intArrayConfig[2] / 10000.0;
		double num3 = (double)intArrayConfig[3] / 10000.0;
		double num4 = Math.Pow(time, y) * num3;
		double num5 = num2 + num4;
		double num6 = Math.Floor(num5 * lifeMax);
		if (num6 > 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("上一帧速度", lastSpeedZ);
			buffer[1] = ("damage", num6);
			buffer[2] = ("time", time);
			buffer[3] = ("lifeMax", lifeMax);
			buffer[4] = ("landing_damage_args_role", intArrayConfig);
			buffer[5] = ("rateBase", num2);
			buffer[6] = ("rateT", num4);
			buffer[7] = ("rate", num5);
			instance.Info((ELogModule)35, (ELogAuthor)29, "角色跌落伤害", (ReadOnlySpan<(string, object)>)buffer);
			return num6;
		}
		return 0.0;
	}

	public static double LandingDamageCalculationMonster(double height, double lifeMax)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("landing_damage_args_monster");
		int num = intArrayConfig[0];
		if (height < (double)num)
		{
			return 0.0;
		}
		return Math.Floor(Math.Pow(height, (double)intArrayConfig[1] / 10000.0) * ((double)intArrayConfig[3] / 10000.0) * lifeMax / (double)intArrayConfig[2]);
	}

	public static double ReactionDamageRateCalculation(AttributeSnapshot attackerAttr, AttributeSnapshot targetAttr, double damageRate, int elementType, DamagePayload payload, double reactionEfficiency, bool isCritical)
	{
		double num = 2.0 - 3000.0 / (reactionEfficiency * 8.0 + 1830.0);
		float num2 = (EElementType)elementType switch
		{
			EElementType.Physical => attackerAttr.GetCurrentValue((EAttributeType)21), 
			EElementType.Ice => attackerAttr.GetCurrentValue((EAttributeType)22), 
			EElementType.Fire => attackerAttr.GetCurrentValue((EAttributeType)23), 
			EElementType.Thunder => attackerAttr.GetCurrentValue((EAttributeType)24), 
			EElementType.Wind => attackerAttr.GetCurrentValue((EAttributeType)25), 
			EElementType.Light => attackerAttr.GetCurrentValue((EAttributeType)26), 
			EElementType.Dark => attackerAttr.GetCurrentValue((EAttributeType)27), 
			_ => 0f, 
		} * 0.0001f;
		float num3 = attackerAttr.GetCurrentValue((EAttributeType)9) * 0.0001f;
		double num4 = (isCritical ? ((double)num3) : 1.0);
		float num5 = (float)payload.A * 0.0001f;
		float num6 = (float)payload.B * 0.0001f;
		float num7 = (float)payload.C * 0.0001f;
		float num8 = (float)payload.D * 0.0001f;
		float num9 = (float)payload.E * 0.0001f;
		float num10 = (float)payload.F * 0.0001f;
		float num11 = (float)payload.G * 0.0001f;
		float currentValue = attackerAttr.GetCurrentValue((EAttributeType)1);
		float currentValue2 = attackerAttr.GetCurrentValue((EAttributeType)7);
		float currentValue3 = targetAttr.GetCurrentValue((EAttributeType)1);
		double num12 = 0.1 / (2.5E-05 + 1.0 * Math.Pow(0.8, (double)(currentValue + 40f) * 0.5));
		return Math.Ceiling(damageRate * 9.999999747378752E-05 * (1.0 + num * (double)num5 + (double)(num6 * currentValue) + (double)num9) * num4 * (double)(1f + currentValue2 * num7) * (double)(1f + num2 * num8) * (double)(1f / (1f + currentValue3 / (num10 + currentValue * num11))) * num12);
	}

	public static double CalculateElementMatchUpRate(EElementType attackElementType, EElementType targetElementType)
	{
		return attackElementType switch
		{
			EElementType.Physical => 1.0, 
			EElementType.Ice => (targetElementType == EElementType.Wind) ? 1.0 : 1.0, 
			EElementType.Fire => (targetElementType == EElementType.Ice) ? 1.0 : 1.0, 
			EElementType.Thunder => (targetElementType == EElementType.Fire) ? 1.0 : 1.0, 
			EElementType.Wind => (targetElementType == EElementType.Thunder) ? 1.0 : 1.0, 
			EElementType.Light => (targetElementType == EElementType.Dark) ? 1.0 : 1.0, 
			EElementType.Dark => (targetElementType == EElementType.Light) ? 1.0 : 1.0, 
			_ => 1.0, 
		};
	}

	public static double CalculateFormula(TDamageParam inputParam, SnapshotPayload snapshots, bool isCritical, double augment, double amplify, double multiRatio, double gameplayRatio)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Damage damageData = inputParam.DamageData;
		int skillLevel = inputParam.SkillLevel;
		int formulaType = damageData.FormulaType;
		ECalculationType calculateType = (ECalculationType)damageData.CalculateType;
		double num = 0.0;
		if (formulaType == 0)
		{
			EAttributeType val = (EAttributeType)damageData.RelatedProperty;
			int levelValue = AbilityUtils.GetLevelValue(damageData.RateLv(), skillLevel, 0);
			if (calculateType == ECalculationType.Hurt)
			{
				num = CalculateHurt(snapshots, inputParam.Element, (EAttackType)damageData.Type, val, levelValue, isCritical, augment, amplify, gameplayRatio);
			}
			else
			{
				int levelValue2 = AbilityUtils.GetLevelValue(damageData.CureBaseValue(), skillLevel, 0);
				num = CalculateHeal(snapshots, levelValue2, val, levelValue);
			}
		}
		else
		{
			if (!Formulas.TryGetValue(formulaType, out TFormula value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("damageId", damageData.Id);
				buffer[1] = ("formula type", formulaType);
				instance.Error((ELogModule)35, (ELogAuthor)20, "unexpected formula type", (ReadOnlySpan<(string, object)>)buffer);
				return 0.0;
			}
			num = value(snapshots, calculateType, inputParam, skillLevel, isCritical, augment, amplify, inputParam.Accumulation, multiRatio, gameplayRatio, AbilityUtils.GetLevelValue(damageData.FormulaParam1(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam2(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam3(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam4(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam5(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam6(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam7(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam8(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam9(), skillLevel, 0), AbilityUtils.GetLevelValue(damageData.FormulaParam10(), skillLevel, 0));
		}
		int randomSeed = inputParam.RandomSeed;
		inputParam.RandomSeed = RandomSystem.GetNextRandomSeed(randomSeed, (ERandomReason)1);
		int levelValue3 = AbilityUtils.GetLevelValue(damageData.FluctuationUpper(), skillLevel, 10000);
		int levelValue4 = AbilityUtils.GetLevelValue(damageData.FluctuationLower(), skillLevel, 10000);
		float num2 = (float)((levelValue3 - levelValue4) * (randomSeed % 10000) + levelValue4) * 0.0001f;
		num = Math.Ceiling(num * (double)inputParam.ExtraRate * (double)num2);
		if (calculateType == ECalculationType.Heal)
		{
			num = 0.0 - num;
		}
		return num;
	}

	public static void CreateStaticDefaultValue()
	{
		_formulas = new Dictionary<int, TFormula>
		{
			{
				1,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) =>
				{
					//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
					//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
					//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
					//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
					//IL_00da: Unknown result type (might be due to invalid IL or missing references)
					double num = GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[3], (EAttributeType)(int)parameters[2]) * (parameters[4] * 9.999999747378752E-05) + parameters[5];
					double num2 = GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[8], (EAttributeType)(int)parameters[7]) * (parameters[6] * 9.999999747378752E-05) + parameters[9] + GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[1], (EAttributeType)(int)parameters[0]) * num;
					if (calculateType == ECalculationType.Heal)
					{
						float num3 = snap.TargetSnapshot.GetCurrentValue((EAttributeType)36) * 0.0001f;
						float num4 = snap.AttackerSnapshot.GetCurrentValue((EAttributeType)35) * 0.0001f;
						return Math.Max(num2 * (double)Math.Max(0f, 1f + num3 + num4), 0.0);
					}
					EElementType element = damageParam.Element;
					Damage damageData = damageParam.DamageData;
					int type = damageData.Type;
					damageData = damageParam.DamageData;
					int relatedProperty = damageData.RelatedProperty;
					damageData = damageParam.DamageData;
					return Math.Max(CalculateHurt(snap, element, (EAttackType)type, (EAttributeType)relatedProperty, AbilityUtils.GetLevelValue(damageData.RateLv(), level, 0), isCritical, augment, amplify, gameplayRatio, num2), 0.0);
				}
			},
			{
				2,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) =>
				{
					double num = GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[1], (EAttributeType)(int)parameters[0]) * (parameters[2] * 9.999999747378752E-05) + parameters[3];
					return (calculateType == ECalculationType.Heal) ? (0.0 - Math.Min((double)snap.TargetSnapshot.GetCurrentValue((EAttributeType)3) - num, 0.0)) : Math.Max((double)snap.TargetSnapshot.GetCurrentValue((EAttributeType)3) - num, 0.0);
				}
			},
			{
				3,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) => GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[1], (EAttributeType)(int)parameters[0]) * (parameters[2] * 9.999999747378752E-05) + parameters[3]
			},
			{
				4,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) => Math.Min(GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[1], (EAttributeType)(int)parameters[0]) * (parameters[2] * 9.999999747378752E-05) + parameters[3], accumulation * (parameters[4] * 9.999999747378752E-05))
			},
			{
				5,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) => (double)snap.TargetSnapshot.GetCurrentValue((EAttributeType)2) * (parameters[0] * 9.999999747378752E-05) / multiRatio + parameters[1]
			},
			{
				6,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) => Math.Max(GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[1], (EAttributeType)(int)parameters[0]) * (parameters[2] * 9.999999747378752E-05) + GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[4], (EAttributeType)(int)parameters[3]) * (parameters[5] * 9.999999747378752E-05), 0.0)
			},
			{
				7,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) =>
				{
					double val = GetAttrFromSnapshots(snap, (EAttrOwnerType)parameters[1], (EAttributeType)(int)parameters[0]) * (parameters[2] * 9.999999747378752E-05) + parameters[3];
					double val2 = (double)snap.TargetSnapshot.GetCurrentValue((EAttributeType)3) - ((double)snap.TargetSnapshot.GetCurrentValue((EAttributeType)2) * parameters[4] * 9.999999747378752E-05 + parameters[5]);
					return Math.Max(0.0, Math.Min(val, val2));
				}
			},
			{
				1001,
				(SnapshotPayload snap, ECalculationType calculateType, TDamageParam damageParam, int level, bool isCritical, double augment, double amplify, double accumulation, double multiRatio, double gameplayRatio, double[] parameters) =>
				{
					//IL_005a: Unknown result type (might be due to invalid IL or missing references)
					//IL_005f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0086: Unknown result type (might be due to invalid IL or missing references)
					//IL_008b: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
					//IL_00de: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
					//IL_0107: Unknown result type (might be due to invalid IL or missing references)
					//IL_010c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0130: Unknown result type (might be due to invalid IL or missing references)
					//IL_0135: Unknown result type (might be due to invalid IL or missing references)
					//IL_0159: Unknown result type (might be due to invalid IL or missing references)
					//IL_015e: Unknown result type (might be due to invalid IL or missing references)
					EElementType element = damageParam.Element;
					AttributeSnapshot attackerSnapshot = snap.AttackerSnapshot;
					AttributeSnapshot targetSnapshot = snap.TargetSnapshot;
					int num = (int)attackerSnapshot.GetCurrentValue((EAttributeType)1);
					AbnormalDamageConfig valueOrDefault;
					int num3;
					switch (element)
					{
					case EElementType.Ice:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num5;
						if (!config.HasValue)
						{
							num5 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num5 = valueOrDefault.Abnormal1003;
						}
						num3 = num5;
						break;
					}
					case EElementType.Fire:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num8;
						if (!config.HasValue)
						{
							num8 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num8 = valueOrDefault.Abnormal1004;
						}
						num3 = num8;
						break;
					}
					case EElementType.Thunder:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num6;
						if (!config.HasValue)
						{
							num6 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num6 = valueOrDefault.Abnormal1002;
						}
						num3 = num6;
						break;
					}
					case EElementType.Wind:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num9;
						if (!config.HasValue)
						{
							num9 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num9 = valueOrDefault.Abnormal1001;
						}
						num3 = num9;
						break;
					}
					case EElementType.Light:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num4;
						if (!config.HasValue)
						{
							num4 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num4 = valueOrDefault.Abnormal1005;
						}
						num3 = num4;
						break;
					}
					case EElementType.Dark:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num7;
						if (!config.HasValue)
						{
							num7 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num7 = valueOrDefault.Abnormal1006;
						}
						num3 = num7;
						break;
					}
					default:
					{
						Nullable config = ConfigAbnormalDamageConfigByLevel.GetConfig(num, true);
						int num2;
						if (!config.HasValue)
						{
							num2 = 0;
						}
						else
						{
							valueOrDefault = config.GetValueOrDefault();
							num2 = valueOrDefault.Abnormal1006;
						}
						num3 = num2;
						break;
					}
					}
					int num10 = num3;
					double num11 = parameters[0] * 9.999999747378752E-05;
					double num12 = Math.Min(GetElementDamageReduce(targetSnapshot, element), 1.0);
					double elementResistant = GetElementResistant(targetSnapshot, element);
					double elementIgnoreResistance = GetElementIgnoreResistance(attackerSnapshot, element);
					double num13 = ((elementResistant - elementIgnoreResistance <= 0.0) ? (1.0 - (elementResistant - elementIgnoreResistance) / 2.0) : ((!(elementResistant - elementIgnoreResistance < 0.8)) ? (1.0 / (1.0 + (elementResistant - elementIgnoreResistance) * 5.0)) : (1.0 - (elementResistant - elementIgnoreResistance))));
					float currentValue = targetSnapshot.GetCurrentValue((EAttributeType)10);
					float num14 = attackerSnapshot.GetCurrentValue((EAttributeType)99) * 0.0001f;
					float num15 = Math.Min(2f, 1f / (currentValue * (1f - num14) / (float)(800 + num * 8) + 1f));
					double num16 = Math.Min(targetSnapshot.GetCurrentValue((EAttributeType)16) * 0.0001f, 1.0);
					double num17 = Math.Max(attackerSnapshot.GetCurrentValue((EAttributeType)95) * 0.0001f, -1.0);
					return (double)num10 * num11 * (double)num15 * num13 * (1.0 - num16) * (1.0 - num12) * (1.0 + num17);
				}
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_formulas = null;
	}
}
