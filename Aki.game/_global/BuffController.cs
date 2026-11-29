using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Config;
using CSharpScript.Core.Framework;
using UnrealEngine;

[TickController(0)]
public class BuffController : ControllerBase
{
	private const bool UseBuffConfigCache = true;

	private const string BuffDbName = "db_buff.db";

	private HashSet<BaseBuffComponent> ComponentsWithPendingCues = new HashSet<BaseBuffComponent>();

	private Action? ReloadCallback;

	public TimeLimit CueTimeLimit = new TimeLimit((long?)1000L);

	[StaticVariableRuleIgnore]
	private static readonly Stat AddBuffRefStat;

	private static BuffController? _Instance;

	public static BuffController Instance => _Instance;

	protected override bool OnInit()
	{
		PreloadAllBuffDefs();
		return ((ControllerBase)this).OnInit();
	}

	private void PreloadAllBuffDefs()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			return;
		}
		IReadOnlyList<Buff> configList = ConfigBuffGetAll.GetConfigList(false);
		if (configList != null)
		{
			foreach (Buff item in configList)
			{
				AddBuffRef(item);
			}
			Log.Instance.Info((ELogModule)147, (ELogAuthor)103, "[热更][db_buff.db] 全量预热完成", new ReadOnlySpan<(string, object)>(("预热条数", (object)configList.Count)));
		}
		else
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)103, "[Buff] 预热全表失败：GetConfigList 返回空，解析后缓存未重建，将依赖运行时懒加载", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void OnConfigReload()
	{
		BuffModel.Instance.ClearAllDefs();
		PreloadAllBuffDefs();
		Log.Instance.Info((ELogModule)147, (ELogAuthor)103, "[热更][db_buff.db] 配置热更回调：已清空并重建解析后缓存", default(ReadOnlySpan<(string, object)>));
	}

	protected override bool OnClear()
	{
		if (ReloadCallback != null)
		{
			ConfigReloadHub.UnregisterReloadCallback("db_buff.db", ReloadCallback);
			ReloadCallback = null;
		}
		ComponentsWithPendingCues.Clear();
		return ((ControllerBase)this).OnClear();
	}

	public void RegisterBuffComponent(BaseBuffComponent component)
	{
		ComponentsWithPendingCues.Add(component);
	}

	public void UnregisterBuffComponent(BaseBuffComponent component)
	{
		ComponentsWithPendingCues.Remove(component);
	}

	protected override void OnTick(float delta)
	{
		CueTimeLimit.ResetCost();
		foreach (BaseBuffComponent componentsWithPendingCue in ComponentsWithPendingCues)
		{
			componentsWithPendingCue.ProcessPendingCues();
			if (CueTimeLimit.IsTimeLimitExceeded())
			{
				break;
			}
		}
	}

	public void SetHandlePrefix(int prefix, int handleIdStart)
	{
		int num = 15;
		if (prefix < 0 || prefix > num)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("prefix", prefix);
			buffer[1] = ("handleStart", handleIdStart);
			instance.Error((ELogModule)29, (ELogAuthor)20, "Invalid Buff Handle prefix.", (ReadOnlySpan<(string, object)>)buffer);
			prefix &= num;
		}
		BuffModel instance2 = BuffModel.Instance;
		instance2.HandlePrefix = prefix << 28;
		instance2.LastHandle = Math.Max(handleIdStart, instance2.LastHandle);
	}

	public int GenerateHandle()
	{
		BuffModel instance = BuffModel.Instance;
		return (++instance.LastHandle & 0xFFFFFFF) + (instance.HandlePrefix & -268435456);
	}

	public BuffDefinition? GetBuffDefinition(long buffId, string? reason = null)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		BuffDefinition buffDefinition = BuffModel.Instance.Get(buffId);
		if (buffDefinition != null)
		{
			return buffDefinition;
		}
		if (buffId == -3)
		{
			return null;
		}
		Nullable config = ConfigBuffById.GetConfig(buffId, true);
		if (!config.HasValue)
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BuffId", buffId);
			buffer[1] = ("原因", reason ?? "");
			instance.Error(CombatLog.EDebugModule.Buff, null, "无法查找到对应编号的Buff。", buffer);
			return null;
		}
		return AddBuffRef(config.Value);
	}

	protected ExtraEffectParameters? ParseExtraEffect(Buff buff, int index)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (buff.ExtraEffectID == 0)
		{
			return null;
		}
		ExtraEffectParameters extraEffectParameters = new ExtraEffectParameters();
		extraEffectParameters.ExtraEffectId = (EExtraEffectId)buff.ExtraEffectID;
		extraEffectParameters.ExtraEffectParameters_ = GetStringArray(buff, buff.ExtraEffectParametersLength, (Func<int, string?>)((Buff)(object)buff).ExtraEffectParameters);
		extraEffectParameters.ExtraEffectGrowParameters1 = ConvertIntArrayToFloat(buff.GetExtraEffectParametersGrow1Array());
		extraEffectParameters.ExtraEffectGrowParameters2 = ConvertIntArrayToFloat(buff.GetExtraEffectParametersGrow2Array());
		extraEffectParameters.ExtraEffectGrowParameters3 = GetStringArray(buff, buff.ExtraEffectParametersGrow3Length, (Func<int, string?>)((Buff)(object)buff).ExtraEffectParametersGrow3);
		extraEffectParameters.ExtraEffectRequirement = buff.GetExtraEffectRequirementsArray();
		extraEffectParameters.ExtraEffectRequirementPara = GetStringArray(buff, buff.ExtraEffectReqParaLength, (Func<int, string?>)((Buff)(object)buff).ExtraEffectReqPara);
		extraEffectParameters.ExtraEffectRequirementSetting = buff.ExtraEffectReqSetting;
		extraEffectParameters.ExtraEffectCd = buff.GetExtraEffectCDArray();
		extraEffectParameters.ExtraEffectCdForTarget = buff.GetExtraEffectCdForTargetArray();
		extraEffectParameters.ExtraEffectRemoveStackNum = buff.ExtraEffectRemoveStackNum;
		extraEffectParameters.ExtraEffectProbability = ConvertIntArrayToFloat(buff.GetExtraEffectProbabilityArray());
		RequireAndLimits requireAndLimits = ExtraEffectLibrary.BuffExtraEffectLibrary.ResolveRequireAndLimits(buff.Id, extraEffectParameters, 1);
		Type buffExecutionClass = ExtraEffectDefine.GetBuffExecutionClass((EExtraEffectId)buff.ExtraEffectID);
		if (buffExecutionClass != null)
		{
			extraEffectParameters.ExecutionEffect = BuffExecution.Create(buffExecutionClass, buff.Id, index, requireAndLimits, extraEffectParameters);
		}
		return extraEffectParameters;
	}

	private static string[] GetStringArray(Buff buff, int length, Func<int, string?> getter)
	{
		string[] array = new string[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = getter(i) ?? "";
		}
		return array;
	}

	private static float[] ConvertIntArrayToFloat(int[]? intArray)
	{
		if (intArray == null)
		{
			return Array.Empty<float>();
		}
		float[] array = new float[intArray.Length];
		for (int i = 0; i < intArray.Length; i++)
		{
			array[i] = intArray[i];
		}
		return array;
	}

	private List<Buff> GetEffectBuffs(Buff buff)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<Buff> list = new List<Buff> { buff };
		for (int i = 0; i < buff.RelatedExtraEffectBuffIdLength; i++)
		{
			Nullable config = ConfigBuffById.GetConfig(buff.RelatedExtraEffectBuffId(i), true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		return list;
	}

	private List<Buff> GetAttributeBuffs(Buff buff)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<Buff> list = new List<Buff> { buff };
		for (int i = 0; i < buff.RelatedAttributeBuffIdLength; i++)
		{
			Nullable config = ConfigBuffById.GetConfig(buff.RelatedAttributeBuffId(i), true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		return list;
	}

	[Conditional("DEBUG")]
	public void AssignDesc(BuffDefinition newRef, string desc)
	{
	}

	public BuffDefinition AddBuffRef(Buff buff)
	{
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		BuffDefinition buffDefinition = new BuffDefinition();
		buffDefinition.Id = buff.Id;
		buffDefinition.StackLimitCount = buff.StackLimitCount;
		buffDefinition.FormationPolicy = (EBuffFormationPolicy)buff.FormationPolicy;
		buffDefinition.StackingType = (EBuffStackingType)buff.StackingType;
		buffDefinition.DefaultStackCount = buff.DefaultStackCount;
		buffDefinition.StackAppendCount = buff.StackAppendCount;
		buffDefinition.Probability = buff.Probability;
		buffDefinition.DurationMagnitude = buff.GetDurationMagnitudeArray();
		buffDefinition.DurationPolicy = (EBuffDurationType)buff.DurationPolicy;
		buffDefinition.DurationMagnitude2 = buff.GetDurationMagnitude2Array();
		buffDefinition.DurationCalculationPolicy = buff.GetDurationCalculationPolicyArray();
		buffDefinition.DurationAffectedByBulletTime = buff.BDurationAffectedByBulletTime;
		buffDefinition.Period = buff.Period;
		buffDefinition.PeriodicInhibitionPolicy = (EBuffPeriodicInhibitionPolicy)buff.PeriodicInhibitionPolicy;
		buffDefinition.ExecutePeriodicOnAdd = buff.BExecutePeriodicEffectOnApplication;
		buffDefinition.StackDurationRefreshPolicy = (EBuffStackDurationRefreshPolicy)buff.StackDurationRefreshPolicy;
		buffDefinition.StackPeriodResetPolicy = (EBuffStackPeriodResetPolicy)buff.StackPeriodResetPolicy;
		buffDefinition.StackExpirationRemoveNumber = buff.StackExpirationRemoveNumber;
		buffDefinition.DenyOverflowAdd = buff.BDenyOverflowApplication;
		buffDefinition.ClearStackOnOverflow = buff.BClearStackOnOverflow;
		if (buff.BOnlyLocalAdd)
		{
			if (buff.GameAttributeID == 0 && buff.RelatedAttributeBuffIdLength == 0 && buff.GrantedTagsLength == 0 && buff.RemoveBuffWithTagsLength == 0 && buff.RemoveBuffWithTags2Length == 0 && buff.OverflowEffectsLength == 0 && buff.RoutineExpirationEffectsLength == 0 && buff.PrematureExpirationEffectsLength == 0 && buff.RelatedExtraEffectBuffIdLength == 0 && buff.ExtraEffectID == 0 && buff.BuffActionLength == 0)
			{
				buffDefinition.OnlyLocalAdd = buff.BOnlyLocalAdd;
			}
			else
			{
				CombatLog instance = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("BuffId", buff.Id);
				buffer[1] = ("BuffDesc", buff.GeDesc ?? "");
				instance.Error(CombatLog.EDebugModule.Buff, null, "非纯特效Buff，被标记为仅本地添加，请检查Buff配置", buffer);
			}
		}
		List<Buff> attributeBuffs = GetAttributeBuffs(buff);
		List<IBuffModifierData> list = new List<IBuffModifierData>(buffDefinition.Modifiers);
		for (int i = 0; i < attributeBuffs.Count; i++)
		{
			Buff val = attributeBuffs[i];
			if (val.GameAttributeID > 0)
			{
				list.Add(new BuffModifierData
				{
					AttributeId = (EAttributeType)val.GameAttributeID,
					Value1 = ConvertIntArrayToFloat(val.GetModifierMagnitudeArray()),
					Value2 = ConvertIntArrayToFloat(val.GetModifierMagnitude2Array()),
					CalculationPolicy = val.GetCalculationPolicyArray()
				});
			}
		}
		buffDefinition.Modifiers = list.ToArray();
		buffDefinition.PrematureExpirationEffects = ((buff.PrematureExpirationEffectsLength == 0) ? Array.Empty<long>() : buff.GetPrematureExpirationEffectsArray());
		buffDefinition.RoutineExpirationEffects = ((buff.RoutineExpirationEffectsLength == 0) ? Array.Empty<long>() : buff.GetRoutineExpirationEffectsArray());
		buffDefinition.OverflowEffects = ((buff.OverflowEffectsLength == 0) ? Array.Empty<long>() : buff.GetOverflowEffectsArray());
		buffDefinition.GameplayCueIds = ((buff.GameplayCueIdsLength == 0) ? Array.Empty<long>() : buff.GetGameplayCueIdsArray());
		buffDefinition.DeadRemove = buff.DeadRemove;
		if (buff.RemoveBuffWithTagsLength > 0)
		{
			List<int> list2 = new List<int>();
			for (int j = 0; j < buff.RemoveBuffWithTagsLength; j++)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(buff.RemoveBuffWithTags(j));
				if (tagIdByName != 0)
				{
					list2.Add(tagIdByName);
				}
			}
			buffDefinition.RemoveBuffWithTags = list2.ToArray();
		}
		if (buff.RemoveBuffWithTags2Length > 0)
		{
			List<int> list3 = new List<int>();
			for (int k = 0; k < buff.RemoveBuffWithTags2Length; k++)
			{
				int tagIdByName2 = GameplayTagUtils.GetTagIdByName(buff.RemoveBuffWithTags2(k));
				if (tagIdByName2 != 0)
				{
					list3.Add(tagIdByName2);
				}
			}
			buffDefinition.RemoveBuffWithTags2 = list3.ToArray();
		}
		if (buff.GrantedTagsLength > 0)
		{
			List<int> list4 = new List<int>();
			for (int l = 0; l < buff.GrantedTagsLength; l++)
			{
				int tagIdByName3 = GameplayTagUtils.GetTagIdByName(buff.GrantedTags(l));
				if (tagIdByName3 != 0)
				{
					list4.Add(tagIdByName3);
				}
			}
			buffDefinition.GrantedTags = list4.ToArray();
		}
		if (buff.ApplicationSourceTagRequirementsLength > 0)
		{
			List<int> list5 = new List<int>();
			for (int m = 0; m < buff.ApplicationSourceTagRequirementsLength; m++)
			{
				int tagIdByName4 = GameplayTagUtils.GetTagIdByName(buff.ApplicationSourceTagRequirements(m));
				if (tagIdByName4 != 0)
				{
					list5.Add(tagIdByName4);
				}
			}
			buffDefinition.AddInstigatorTagRequirements = list5.ToArray();
		}
		if (buff.ApplicationSourceTagIgnoresLength > 0)
		{
			List<int> list6 = new List<int>();
			for (int n = 0; n < buff.ApplicationSourceTagIgnoresLength; n++)
			{
				int tagIdByName5 = GameplayTagUtils.GetTagIdByName(buff.ApplicationSourceTagIgnores(n));
				if (tagIdByName5 != 0)
				{
					list6.Add(tagIdByName5);
				}
			}
			buffDefinition.AddInstigatorTagIgnores = list6.ToArray();
		}
		if (buff.ApplicationTagRequirementsLength > 0)
		{
			List<int> list7 = new List<int>();
			for (int num = 0; num < buff.ApplicationTagRequirementsLength; num++)
			{
				int tagIdByName6 = GameplayTagUtils.GetTagIdByName(buff.ApplicationTagRequirements(num));
				if (tagIdByName6 != 0)
				{
					list7.Add(tagIdByName6);
				}
			}
			buffDefinition.AddTagRequirements = list7.ToArray();
		}
		if (buff.ApplicationTagIgnoresLength > 0)
		{
			List<int> list8 = new List<int>();
			for (int num2 = 0; num2 < buff.ApplicationTagIgnoresLength; num2++)
			{
				int tagIdByName7 = GameplayTagUtils.GetTagIdByName(buff.ApplicationTagIgnores(num2));
				if (tagIdByName7 != 0)
				{
					list8.Add(tagIdByName7);
				}
			}
			buffDefinition.AddTagIgnores = list8.ToArray();
		}
		if (buff.OngoingTagRequirementsLength > 0)
		{
			List<int> list9 = new List<int>();
			for (int num3 = 0; num3 < buff.OngoingTagRequirementsLength; num3++)
			{
				int tagIdByName8 = GameplayTagUtils.GetTagIdByName(buff.OngoingTagRequirements(num3));
				if (tagIdByName8 != 0)
				{
					list9.Add(tagIdByName8);
				}
			}
			buffDefinition.ActivateTagRequirements = list9.ToArray();
		}
		if (buff.OngoingTagIgnoresLength > 0)
		{
			List<int> list10 = new List<int>();
			for (int num4 = 0; num4 < buff.OngoingTagIgnoresLength; num4++)
			{
				int tagIdByName9 = GameplayTagUtils.GetTagIdByName(buff.OngoingTagIgnores(num4));
				if (tagIdByName9 != 0)
				{
					list10.Add(tagIdByName9);
				}
			}
			buffDefinition.ActivateTagIgnores = list10.ToArray();
		}
		if (buff.RemovalTagRequirementsLength > 0)
		{
			List<int> list11 = new List<int>();
			for (int num5 = 0; num5 < buff.RemovalTagRequirementsLength; num5++)
			{
				int tagIdByName10 = GameplayTagUtils.GetTagIdByName(buff.RemovalTagRequirements(num5));
				if (tagIdByName10 != 0)
				{
					list11.Add(tagIdByName10);
				}
			}
			buffDefinition.RemoveTagExistAll = list11.ToArray();
		}
		if (buff.RemovalTagIgnoresLength > 0)
		{
			List<int> list12 = new List<int>();
			for (int num6 = 0; num6 < buff.RemovalTagIgnoresLength; num6++)
			{
				int tagIdByName11 = GameplayTagUtils.GetTagIdByName(buff.RemovalTagIgnores(num6));
				if (tagIdByName11 != 0)
				{
					list12.Add(tagIdByName11);
				}
			}
			buffDefinition.RemoveTagIgnores = list12.ToArray();
		}
		if (buff.GrantedApplicationImmunityTagsLength > 0)
		{
			List<int> list13 = new List<int>();
			for (int num7 = 0; num7 < buff.GrantedApplicationImmunityTagsLength; num7++)
			{
				int tagIdByName12 = GameplayTagUtils.GetTagIdByName(buff.GrantedApplicationImmunityTags(num7));
				if (tagIdByName12 != 0)
				{
					list13.Add(tagIdByName12);
				}
			}
			buffDefinition.ImmuneTags = list13.ToArray();
		}
		if (buff.GrantedApplicationImmunityTagIgnoresLength > 0)
		{
			List<int> list14 = new List<int>();
			for (int num8 = 0; num8 < buff.GrantedApplicationImmunityTagIgnoresLength; num8++)
			{
				int tagIdByName13 = GameplayTagUtils.GetTagIdByName(buff.GrantedApplicationImmunityTagIgnores(num8));
				if (tagIdByName13 != 0)
				{
					list14.Add(tagIdByName13);
				}
			}
			buffDefinition.ImmuneTagIgnores = list14.ToArray();
		}
		List<Buff> effectBuffs = GetEffectBuffs(buff);
		List<ExtraEffectParameters> list15 = null;
		for (int num9 = 0; num9 < effectBuffs.Count; num9++)
		{
			Buff buff2 = effectBuffs[num9];
			if (!CheckExtraEffectParams(buff2))
			{
				continue;
			}
			switch ((EExtraEffectId)buff2.ExtraEffectID)
			{
			case EExtraEffectId.RemoveSelfByTag:
			{
				List<int> list17 = ((buffDefinition.RemoveTagExistAny != null) ? new List<int>(buffDefinition.RemoveTagExistAny) : new List<int>());
				string text2 = buff2.ExtraEffectParameters(0);
				if (text2 != null)
				{
					string[] array = text2.Split('#');
					for (int num10 = 0; num10 < array.Length; num10++)
					{
						int tagIdByName14 = GameplayTagUtils.GetTagIdByName(array[num10]?.Trim());
						if (tagIdByName14 != 0)
						{
							list17.Add(tagIdByName14);
						}
					}
				}
				buffDefinition.RemoveTagExistAny = list17.ToArray();
				break;
			}
			case EExtraEffectId.GetBuffByStackCountOnRemoved:
			{
				List<long> list16 = ((buffDefinition.BuffsAddedByStackCountOnRemoved != null) ? new List<long>(buffDefinition.BuffsAddedByStackCountOnRemoved) : new List<long>());
				string text = buff2.ExtraEffectParameters(0);
				if (text != null)
				{
					string[] array = text.Split('#');
					foreach (string s in array)
					{
						list16.Add(long.Parse(s));
					}
				}
				buffDefinition.BuffsAddedByStackCountOnRemoved = list16.ToArray();
				break;
			}
			default:
			{
				ExtraEffectParameters extraEffectParameters = ParseExtraEffect(buff2, num9);
				if (extraEffectParameters != null)
				{
					(list15 ?? (list15 = new List<ExtraEffectParameters>())).Add(extraEffectParameters);
				}
				break;
			}
			}
		}
		buffDefinition.EffectInfos = list15?.ToArray() ?? Array.Empty<ExtraEffectParameters>();
		if (buff.BuffActionLength > 0)
		{
			List<TBuffAction> list18 = new List<TBuffAction>();
			for (int num11 = 0; num11 < buff.BuffActionLength; num11++)
			{
				string text3 = buff.BuffAction(num11);
				if (text3 == null)
				{
					continue;
				}
				string[] array2 = text3.Split('#');
				string[] array3 = new string[array2.Length];
				for (int num12 = 0; num12 < array2.Length; num12++)
				{
					array3[num12] = array2[num12].Trim();
				}
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("BuffId", buff.Id);
				buffer2[1] = ("Action", text3);
				ReadOnlySpan<(string, object)> pairs = buffer2;
				if (array3.Length < 2)
				{
					CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "BuffAction参数过少", pairs);
					continue;
				}
				EBuffActionType eBuffActionType = (EBuffActionType)int.Parse(array3[0]);
				switch (eBuffActionType)
				{
				case EBuffActionType.RemoveBuffWhenInstigatorHasSomeBuff:
				case EBuffActionType.RemoveBuffWhenInstigatorHasEveryBuff:
				case EBuffActionType.RemoveBuffWhenInstigatorNotHasSomeBuff:
				case EBuffActionType.RemoveBuffWhenInstigatorNotHasEveryBuff:
				case EBuffActionType.InactiveBuffWhenInstigatorHasSomeBuff:
				case EBuffActionType.InactiveBuffWhenInstigatorHasEveryBuff:
				case EBuffActionType.InactiveBuffWhenInstigatorNotHasSomeBuff:
				case EBuffActionType.InactiveBuffWhenInstigatorNotHasEveryBuff:
				case EBuffActionType.RemoveBuffWhenVictimHasSomeBuff:
				case EBuffActionType.RemoveBuffWhenVictimHasEveryBuff:
				case EBuffActionType.RemoveBuffWhenVictimNotHasSomeBuff:
				case EBuffActionType.RemoveBuffWhenVictimNotHasEveryBuff:
				case EBuffActionType.InactiveBuffWhenVictimHasSomeBuff:
				case EBuffActionType.InactiveBuffWhenVictimHasEveryBuff:
				case EBuffActionType.InactiveBuffWhenVictimNotHasSomeBuff:
				case EBuffActionType.InactiveBuffWhenVictimNotHasEveryBuff:
					try
					{
						List<long> list21 = new List<long>();
						for (int num15 = 1; num15 < array3.Length; num15++)
						{
							list21.Add(long.Parse(array3[num15]));
						}
						list18.Add(new TBuffAction
						{
							Type = eBuffActionType,
							Buffs = list21.ToArray()
						});
					}
					catch (Exception e2)
					{
						CombatLog.Instance.ErrorWithStack(CombatLog.EDebugModule.Buff, null, "BuffAction参数解析失败", e2, pairs);
					}
					break;
				case EBuffActionType.RemoveBuffWhenInstigatorHasSomeTag:
				case EBuffActionType.RemoveBuffWhenInstigatorHasEveryTag:
				case EBuffActionType.RemoveBuffWhenInstigatorNotHasSomeTag:
				case EBuffActionType.RemoveBuffWhenInstigatorNotHasEveryTag:
				case EBuffActionType.InactiveBuffWhenInstigatorHasSomeTag:
				case EBuffActionType.InactiveBuffWhenInstigatorHasEveryTag:
				case EBuffActionType.InactiveBuffWhenInstigatorNotHasSomeTag:
				case EBuffActionType.InactiveBuffWhenInstigatorNotHasEveryTag:
				case EBuffActionType.RemoveBuffWhenVictimHasSomeTag:
				case EBuffActionType.RemoveBuffWhenVictimHasEveryTag:
				case EBuffActionType.RemoveBuffWhenVictimNotHasSomeTag:
				case EBuffActionType.RemoveBuffWhenVictimNotHasEveryTag:
				case EBuffActionType.InactiveBuffWhenVictimHasSomeTag:
				case EBuffActionType.InactiveBuffWhenVictimHasEveryTag:
				case EBuffActionType.InactiveBuffWhenVictimNotHasSomeTag:
				case EBuffActionType.InactiveBuffWhenVictimNotHasEveryTag:
				{
					List<int> list20 = new List<int>();
					for (int num14 = 1; num14 < array3.Length; num14++)
					{
						int tagIdByName15 = GameplayTagUtils.GetTagIdByName(array3[num14]);
						if (tagIdByName15 == 0)
						{
							CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "BuffAction找不到对应的Tag", pairs);
						}
						else
						{
							list20.Add(tagIdByName15);
						}
					}
					list18.Add(new TBuffAction
					{
						Type = eBuffActionType,
						Tags = list20.ToArray()
					});
					break;
				}
				case EBuffActionType.RemoveBuffWhenInstigatorDeadOrRemoved:
					try
					{
						List<int> list19 = new List<int>();
						for (int num13 = 1; num13 < array3.Length; num13++)
						{
							list19.Add(int.Parse(array3[num13]));
						}
						list18.Add(new TBuffAction
						{
							Type = eBuffActionType,
							CustomParams = list19.ToArray()
						});
					}
					catch (Exception e)
					{
						CombatLog.Instance.ErrorWithStack(CombatLog.EDebugModule.Buff, null, "BuffAction自定义参数解析失败", e, pairs);
					}
					break;
				default:
					CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "BuffAction参数不合法", pairs);
					break;
				}
			}
			buffDefinition.BuffAction = list18.ToArray();
		}
		buffDefinition.HasBuffEffect = HasBuffEffects(buffDefinition.EffectInfos);
		buffDefinition.HasBuffPeriodExecution = HasBuffPeriodExecutions(buffDefinition.EffectInfos);
		int replaceBuffIdsLength = buff.ReplaceBuffIdsLength;
		if (replaceBuffIdsLength > 0)
		{
			int replaceConditionsLength = buff.ReplaceConditionsLength;
			if (replaceConditionsLength != replaceBuffIdsLength)
			{
				CombatLog instance2 = CombatLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("BuffId", buff.Id);
				buffer3[1] = ("ReplaceBuffIds长度", replaceBuffIdsLength);
				buffer3[2] = ("ReplaceConditions长度", replaceConditionsLength);
				instance2.Error(CombatLog.EDebugModule.Buff, null, "ConfigOverride配置错误：ReplaceBuffIds和ReplaceConditions长度不一致", buffer3);
			}
			else
			{
				List<IConfigOverrideRule> list22 = new List<IConfigOverrideRule>();
				for (int num16 = 0; num16 < replaceBuffIdsLength; num16++)
				{
					long overrideConfigId = buff.ReplaceBuffIds(num16);
					string text4 = buff.ReplaceConditions(num16);
					string[] array4 = text4.Split('#');
					if (array4.Length < 1)
					{
						CombatLog instance3 = CombatLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("BuffId", buff.Id);
						buffer4[1] = ("Condition", text4);
						instance3.Error(CombatLog.EDebugModule.Buff, null, "ConfigOverride条件字符串格式错误", buffer4);
						continue;
					}
					EConfigOverrideConditionType eConfigOverrideConditionType = (EConfigOverrideConditionType)int.Parse(array4[0]);
					if (eConfigOverrideConditionType != EConfigOverrideConditionType.None)
					{
						ConfigOverrideConditionListener.ConfigOverrideRule item = new ConfigOverrideConditionListener.ConfigOverrideRule
						{
							OverrideConfigId = overrideConfigId,
							ConditionType = eConfigOverrideConditionType,
							ConditionString = text4
						};
						list22.Add(item);
					}
				}
				buffDefinition.ConfigOverrides = list22.ToArray();
			}
		}
		BuffModel.Instance.Add(buff.Id, buffDefinition);
		return buffDefinition;
	}

	public BuffDefinition CreateDynamicBuffRef()
	{
		return new BuffDefinition
		{
			Id = -3L,
			DurationPolicy = EBuffDurationType.Infinite
		};
	}

	private bool CheckExtraEffectParams(Buff buff)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		switch ((EExtraEffectId)buff.ExtraEffectID)
		{
		case EExtraEffectId.LockValue:
			if (buff.ExtraEffectParametersLength < 2)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "带有锁定属性额外效果14的Buff配置的效果参数过少 < 2，此效果无效", ("BuffId", (object)buff.Id));
				return false;
			}
			break;
		case EExtraEffectId.LockUpperBound:
		case EExtraEffectId.LockLowerBound:
			if (buff.ExtraEffectParametersLength >= 1)
			{
				EAttributeType val = (EAttributeType)int.Parse(buff.ExtraEffectParameters(0) ?? "0");
				if (!CharacterAttributeTypes.stateAttributeIds.Contains(val))
				{
					CombatLog instance = CombatLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("BuffId", buff.Id);
					buffer[1] = ("AttributeId", val);
					instance.Error(CombatLog.EDebugModule.Buff, null, "带有锁定属性上下限额外效果的Buff配置的属性Id不是状态属性（生命、能量等），此效果无效(如锁定生命，应该填生命属性的Id而不是上限属性的Id)", buffer);
					return false;
				}
				break;
			}
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "带有锁定上下限属性额外效果15或16的Buff配置的效果参数过少 < 1，此效果无效", ("BuffId", (object)buff.Id));
			return false;
		}
		return true;
	}

	public bool HasBuffEffects(IReadOnlyList<ExtraEffectParameters> effectInfos)
	{
		foreach (ExtraEffectParameters effectInfo in effectInfos)
		{
			if (ExtraEffectDefine.GetBuffEffectClass(effectInfo.ExtraEffectId) != null)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasBuffPeriodExecutions(IReadOnlyList<ExtraEffectParameters> effectInfos)
	{
		foreach (ExtraEffectParameters effectInfo in effectInfos)
		{
			if (ExtraEffectIdSets.periodExecutionIds.Contains(effectInfo.ExtraEffectId))
			{
				return true;
			}
		}
		return false;
	}

	public static long[] GetBuffIdsByGroup(int buffGroupId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBuffGroupById.GetConfig(buffGroupId, true);
		if (config.HasValue)
		{
			BuffGroup value = config.Value;
			return value.GetBuffsArray();
		}
		return Array.Empty<long>();
	}

	public static BuffController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BuffController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuffController()
	{
		AddBuffRefStat = Stat.Create("BuffController.AddBuffRef", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public BuffController()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
	}
}
