using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class ExtraEffectLibrary
{
	public class BuffExtraEffectLibrary
	{
		public static RequireAndLimits ResolveRequireAndLimits(long buffId, ExtraEffectParameters parameters, int level)
		{
			//IL_0642: Unknown result type (might be due to invalid IL or missing references)
			RequireAndLimits requireAndLimits = new RequireAndLimits();
			requireAndLimits.CheckType = (ERequirementsCheckType)parameters.ExtraEffectRequirementSetting;
			List<IRequirement> list = new List<IRequirement>();
			int[] extraEffectRequirement = parameters.ExtraEffectRequirement;
			string[] extraEffectRequirementPara = parameters.ExtraEffectRequirementPara;
			if (extraEffectRequirement != null && extraEffectRequirementPara != null)
			{
				int num = ((extraEffectRequirement.Length < extraEffectRequirementPara.Length) ? extraEffectRequirement.Length : extraEffectRequirementPara.Length);
				for (int i = 0; i < num; i++)
				{
					EExtraEffectRequire eExtraEffectRequire = (EExtraEffectRequire)extraEffectRequirement[i];
					string[] array = extraEffectRequirementPara[i].Split('#');
					switch (eExtraEffectRequire)
					{
					case EExtraEffectRequire.SpecifiedLifeInterval:
						if (array.Length >= 5)
						{
							string text = array[0];
							int num14 = int.Parse(array[1]);
							int num15 = int.Parse(array[2]);
							float lowerBound = float.Parse(array[3]);
							float upperBound = float.Parse(array[4]);
							RequirementAttributeInterval item22 = new RequirementAttributeInterval
							{
								RequireTargetType = ((!(text == "0")) ? ERequirementTargetType.Target : ERequirementTargetType.Self),
								RequireInterval = new AttributeIntervalCheck((EAttributeType)num14, lowerBound, upperBound, num15 == 1)
							};
							list.Add(item22);
						}
						break;
					case EExtraEffectRequire.ShouldCritical:
						if (array.Length >= 1)
						{
							RequirementCritical item9 = new RequirementCritical
							{
								IsCritical = (array[0] == "1")
							};
							list.Add(item9);
						}
						break;
					case EExtraEffectRequire.SpecifiedTagExistence:
						if (array.Length >= 2)
						{
							List<int> list2 = new List<int>();
							for (int num8 = 2; num8 < array.Length; num8++)
							{
								list2.Add(GameplayTagUtils.GetTagIdByName(array[num8]));
							}
							RequirementTagExistence item15 = new RequirementTagExistence
							{
								RequireTargetType = (ERequirementTargetType)int.Parse(array[0]),
								IsExist = (array[1] == "1"),
								RequireTagContainer = list2.ToArray()
							};
							list.Add(item15);
						}
						break;
					case EExtraEffectRequire.SpecifiedPartTag:
					{
						int[] array15 = new int[array.Length];
						for (int num12 = 0; num12 < array.Length; num12++)
						{
							array15[num12] = GameplayTagUtils.GetTagIdByName(array[num12]);
						}
						RequirementPartTag item19 = new RequirementPartTag
						{
							RequirePartTags = array15
						};
						list.Add(item19);
						break;
					}
					case EExtraEffectRequire.SpecifiedBulletTag:
					{
						int[] array4 = new int[array.Length];
						for (int l = 0; l < array.Length; l++)
						{
							array4[l] = GameplayTagUtils.GetTagIdByName(array[l]);
						}
						RequirementBulletTag item5 = new RequirementBulletTag
						{
							RequireBulletTags = array4
						};
						list.Add(item5);
						break;
					}
					case EExtraEffectRequire.MonsterGenre:
						if (array.Length >= 1)
						{
							int[] array11 = new int[array.Length - 1];
							for (int num6 = 1; num6 < array.Length; num6++)
							{
								array11[num6 - 1] = int.Parse(array[num6]);
							}
							RequirementMonsterGenre item13 = new RequirementMonsterGenre
							{
								RequireTargetType = (ERequirementTargetType)int.Parse(array[0]),
								MonsterGenres = array11
							};
							list.Add(item13);
						}
						break;
					case EExtraEffectRequire.SpecifiedSkillId:
					{
						long[] array5 = new long[array.Length];
						for (int m = 0; m < array.Length; m++)
						{
							array5[m] = long.Parse(array[m]);
						}
						RequirementSkillId item6 = new RequirementSkillId
						{
							SkillIds = array5
						};
						list.Add(item6);
						break;
					}
					case EExtraEffectRequire.SpecifiedSkillGenre:
					{
						int[] array14 = new int[array.Length];
						for (int num11 = 0; num11 < array.Length; num11++)
						{
							array14[num11] = int.Parse(array[num11]);
						}
						RequirementSkillGenre item18 = new RequirementSkillGenre
						{
							SkillGenres = array14
						};
						list.Add(item18);
						break;
					}
					case EExtraEffectRequire.SpecifiedSmashType:
					{
						int[] array8 = new int[array.Length];
						for (int num3 = 0; num3 < array.Length; num3++)
						{
							array8[num3] = int.Parse(array[num3]);
						}
						RequirementSmashType item10 = new RequirementSmashType
						{
							SmashTypes = array8
						};
						list.Add(item10);
						break;
					}
					case EExtraEffectRequire.SpecifiedBulletId:
					{
						long[] array3 = new long[array.Length];
						for (int k = 0; k < array.Length; k++)
						{
							array3[k] = long.Parse(array[k]);
						}
						RequirementBulletId item4 = new RequirementBulletId
						{
							BulletIds = array3
						};
						list.Add(item4);
						break;
					}
					case EExtraEffectRequire.SpecifiedDamageId:
					{
						long[] array16 = new long[array.Length];
						for (int num13 = 0; num13 < array.Length; num13++)
						{
							array16[num13] = long.Parse(array[num13]);
						}
						RequirementDamageId item20 = new RequirementDamageId
						{
							DamageIds = array16
						};
						list.Add(item20);
						break;
					}
					case EExtraEffectRequire.SpecifiedElementType:
					{
						EElementType[] array13 = new EElementType[array.Length];
						for (int num9 = 0; num9 < array.Length; num9++)
						{
							array13[num9] = (EElementType)int.Parse(array[num9]);
						}
						RequirementElementType item16 = new RequirementElementType
						{
							ElementTypes = array13
						};
						list.Add(item16);
						break;
					}
					case EExtraEffectRequire.SpecifiedWeaponType:
					{
						int[] array10 = new int[array.Length];
						for (int num5 = 0; num5 < array.Length; num5++)
						{
							array10[num5] = int.Parse(array[num5]);
						}
						RequirementWeaponType item12 = new RequirementWeaponType
						{
							WeaponTypes = array10
						};
						list.Add(item12);
						break;
					}
					case EExtraEffectRequire.SpecifiedDamageGenre:
					{
						int[] array7 = new int[array.Length];
						for (int num2 = 0; num2 < array.Length; num2++)
						{
							array7[num2] = int.Parse(array[num2]);
						}
						RequirementDamageGenre item8 = new RequirementDamageGenre
						{
							DamageTypes = array7
						};
						list.Add(item8);
						break;
					}
					case EExtraEffectRequire.DamageSubType:
						if (array.Length >= 1)
						{
							int[] array2 = new int[array.Length - 1];
							for (int j = 1; j < array.Length; j++)
							{
								array2[j - 1] = int.Parse(array[j]);
							}
							RequirementDamageSubType item2 = new RequirementDamageSubType
							{
								IncludeType = (ERequirementsIncludeType)int.Parse(array[0]),
								DamageSubTypes = array2
							};
							list.Add(item2);
						}
						break;
					case EExtraEffectRequire.BuffStackCount:
						if (array.Length >= 4)
						{
							RequirementBuffStackCount item21 = new RequirementBuffStackCount
							{
								BuffId = long.Parse(array[0]),
								RequireTargetType = (ERequirementTargetType)int.Parse(array[1]),
								MinStack = int.Parse(array[2]),
								MaxStack = int.Parse(array[3])
							};
							list.Add(item21);
						}
						break;
					case EExtraEffectRequire.SpecifiedFollowTagExistence:
						if (array.Length >= 4)
						{
							List<int> list3 = new List<int>();
							for (int num10 = 4; num10 < array.Length; num10++)
							{
								list3.Add(GameplayTagUtils.GetTagIdByName(array[num10]));
							}
							RequirementFollowTagExistence item17 = new RequirementFollowTagExistence
							{
								RequireTargetType = (ERequirementTargetType)int.Parse(array[0]),
								SummonType = (ESummonType)int.Parse(array[1]),
								SummonIndex = int.Parse(array[2]),
								IsExist = (array[3] == "1"),
								RequireTagContainer = list3.ToArray()
							};
							list.Add(item17);
						}
						break;
					case EExtraEffectRequire.CalculateType:
					{
						ECalculationType[] array12 = new ECalculationType[array.Length];
						for (int num7 = 0; num7 < array.Length; num7++)
						{
							array12[num7] = (ECalculationType)int.Parse(array[num7]);
						}
						RequirementCalculationType item14 = new RequirementCalculationType
						{
							CalculationTypes = array12
						};
						list.Add(item14);
						break;
					}
					case EExtraEffectRequire.BattleFlags:
					{
						string[] array9 = new string[array.Length];
						for (int num4 = 0; num4 < array.Length; num4++)
						{
							array9[num4] = array[num4];
						}
						RequirementBattleFlags item11 = new RequirementBattleFlags
						{
							BattleFlags = array9
						};
						list.Add(item11);
						break;
					}
					case EExtraEffectRequire.DamageSourceType:
						if (array.Length >= 1)
						{
							DamageSourceType[] array6 = new DamageSourceType[array.Length - 1];
							for (int n = 1; n < array.Length; n++)
							{
								array6[n - 1] = (DamageSourceType)int.Parse(array[n]);
							}
							RequirementDamageSourceType item7 = new RequirementDamageSourceType
							{
								CheckInclude = (int.Parse(array[0]) == 0),
								DamageSourceTypes = array6
							};
							list.Add(item7);
						}
						break;
					case EExtraEffectRequire.ChangeWeaknessType:
					{
						RequirementChangeWeaknessType item3 = new RequirementChangeWeaknessType
						{
							ChangeWeaknessType = ((array.Length != 0) ? ((EChangeWeaknessType)int.Parse(array[0])) : EChangeWeaknessType.NotWeakness)
						};
						list.Add(item3);
						break;
					}
					case EExtraEffectRequire.Relationship:
						if (array.Length >= 3)
						{
							RequirementRelationship item = new RequirementRelationship
							{
								RequireTargetType1 = (ERequirementTargetType)int.Parse(array[0]),
								RequireTargetType2 = (ERequirementTargetType)int.Parse(array[1]),
								Relationship = (ERelation)int.Parse(array[2])
							};
							list.Add(item);
						}
						break;
					default:
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("requireType", eExtraEffectRequire);
						buffer[1] = ("buffId", buffId);
						instance.Error((ELogModule)29, (ELogAuthor)20, "未知的ExtraEffect条件类型", (ReadOnlySpan<(string, object)>)buffer);
						break;
					}
					}
				}
			}
			requireAndLimits.Requirements = list.ToArray();
			EffectLimits limits = requireAndLimits.Limits;
			limits.ExtraEffectCd = AbilityUtils.GetLevelValue(parameters.ExtraEffectCd, level, -1f);
			limits.ExtraEffectCdForTarget = AbilityUtils.GetLevelValue(parameters.ExtraEffectCdForTarget, level, -1f);
			if (parameters.ExtraEffectId == EExtraEffectId.AddBullet)
			{
				limits.ExtraEffectCd = Math.Max(limits.ExtraEffectCd, 0.5f);
			}
			limits.ExtraEffectRemoveStackNum = parameters.ExtraEffectRemoveStackNum;
			limits.ExtraEffectProbability = AbilityUtils.GetLevelValue(parameters.ExtraEffectProbability, level, 10000f);
			return requireAndLimits;
		}
	}

	private const float ADD_BULLET_MIN_INTERVAL = 0.5f;
}
