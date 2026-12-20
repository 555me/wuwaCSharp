using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using Google.Protobuf;
using UnrealEngine;

public class CharacterSkillCdComponent : BaseSkillCdComponent, ISkillTableChangeListener
{
	private const int DEFAULT_PROPORTTION_VALUE = 10000;

	private BaseSkillComponent? SkillComp;

	private BaseAttributeComponent? AttrComp;

	private WorldSkillCdData? CurWorldSkillCdData;

	private Dictionary<long, GroupSkillCdInfo>? GroupSkillCdInfoMap;

	private Dictionary<long, SSkillInfo>? SkillInfoMap;

	private readonly Dictionary<int, List<GroupSkillCdInfo>> SkillGenreGroupCdInfoMap = new Dictionary<int, List<GroupSkillCdInfo>>();

	private bool SkillGenreGroupCdInfoDirty = true;

	private MultiSkillData? MultiSkillData;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInit()
	{
		base.OnInit();
		SkillComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseSkillComponent>();
		AttrComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		CurWorldSkillCdData = SkillCdModel.Instance.GetCurWorldSkillCdData();
		GroupSkillCdInfoMap = new Dictionary<long, GroupSkillCdInfo>();
		SkillInfoMap = new Dictionary<long, SSkillInfo>();
		SkillGenreGroupCdInfoMap.Clear();
		SkillGenreGroupCdInfoDirty = true;
		MultiSkillData = CurWorldSkillCdData.InitMultiSkill(((ObjectBase)((EntityComponent)this).Entity).Id);
		MultiSkillData.Init(((ObjectBase)((EntityComponent)this).Entity).Id);
		return true;
	}

	protected override bool OnStart()
	{
		if (SkillComp != null)
		{
			foreach (int item in SkillComp.GetAllSkillId())
			{
				SSkillInfo skillInfo = SkillComp.GetSkillInfo(item);
				if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
				{
					InitSkillCdBySkillInfo(item, skillInfo);
				}
			}
		}
		InitSkillCdTags();
		if (GlobalData.IsPlayInEditor)
		{
			foreach (GroupSkillCdInfo value in GroupSkillCdInfoMap.Values)
			{
				value.CheckConfigValid();
			}
		}
		EventSystem.Instance.AddWithTarget<double>(((EntityComponent)this).Entity, EEventName.OnChangeRoleCoolDownChanged, GoDown);
		SkillComp?.AddSkillTableChangeListener(this);
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		SkillComp?.RemoveSkillTableChangeListener(this);
		SkillGenreGroupCdInfoMap.Clear();
		SkillGenreGroupCdInfoDirty = true;
		foreach (GroupSkillCdInfo value in GroupSkillCdInfoMap.Values)
		{
			value.ClearCdTags(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
		if (CurWorldSkillCdData != null)
		{
			CurWorldSkillCdData.RemoveEntity(((EntityComponent)this).Entity);
			CurWorldSkillCdData = null;
		}
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnChangeRoleCoolDownChanged, (Delegate)new Action<double>(GoDown));
		return true;
	}

	public MultiSkillInfo? GetMultiSkillInfo(int skillId)
	{
		return MultiSkillData.GetMultiSkillInfo(skillId);
	}

	public long GetNextMultiSkillId(int skillId)
	{
		if (GlobalData.IsPlayInEditor)
		{
			foreach (KeyValuePair<long, SSkillInfo> item in SkillInfoMap)
			{
				if (item.Key == skillId)
				{
					if (!IsMultiSkill(item.Value))
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "获取多段技能下一段技能Id时，传入的技能Id不是多段技能", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
					}
					break;
				}
			}
		}
		return MultiSkillData.GetNextMultiSkillId(skillId);
	}

	public bool IsMultiSkill(SSkillInfo skillInfo)
	{
		return MultiSkillData.IsMultiSkill(skillInfo);
	}

	public bool CanStartMultiSkill(Skill skill)
	{
		SkillCdModel instance = SkillCdModel.Instance;
		if (instance != null && instance.SkillDebugMode)
		{
			return true;
		}
		return MultiSkillData.CanStartMultiSkill(skill);
	}

	public bool StartMultiSkill(Skill skill, bool bCheck = true)
	{
		if (SkillCdModel.Instance.SkillDebugMode)
		{
			return true;
		}
		return MultiSkillData.StartMultiSkill(skill, bCheck);
	}

	public void ResetMultiSkills(int skillId)
	{
		MultiSkillData.ResetMultiSkills(skillId);
	}

	private void GoDown(double coolDownTime)
	{
		MultiSkillData.ResetOnChangeRole();
	}

	public void OnSkillIdsChanged(IReadOnlyList<int> candidateSkillIds)
	{
		SkillGenreGroupCdInfoDirty = true;
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
		foreach (int candidateSkillId in candidateSkillIds)
		{
			if (!GroupSkillCdInfoMap.ContainsKey(candidateSkillId))
			{
				SSkillInfo sSkillInfo = SkillComp?.GetSkillInfo(candidateSkillId);
				if ((UnrealScriptStructProxy)(object)sSkillInfo != (UnrealScriptStructProxy)null)
				{
					InitSkillCdBySkillInfo(candidateSkillId, sSkillInfo)?.InitCdTags(handleByEntity);
				}
			}
		}
	}

	public GroupSkillCdInfo? InitSkillCdBySkillInfo(int skillId, SSkillInfo skillInfo)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (GroupSkillCdInfoMap.TryGetValue(skillId, out GroupSkillCdInfo value))
		{
			return value;
		}
		try
		{
			SSkillCooldownInfo cooldownConfig = skillInfo.CooldownConfig;
			if (cooldownConfig.SectionCount - cooldownConfig.SectionRemaining > 1)
			{
				return null;
			}
			value = CurWorldSkillCdData.InitSkillCd(((EntityComponent)this).Entity, skillId, skillInfo);
			GroupSkillCdInfoMap[skillId] = value;
			SkillInfoMap[skillId] = skillInfo;
			SkillGenreGroupCdInfoDirty = true;
			return value;
		}
		catch (Exception ex)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("skillId", skillId);
			buffer[1] = ("skillId", skillInfo?.SkillName);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity, "初始化技能CD异常", ex, buffer);
		}
		return null;
	}

	private void InitSkillCdTags()
	{
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
		foreach (GroupSkillCdInfo value in GroupSkillCdInfoMap.Values)
		{
			value.InitCdTags(handleByEntity);
		}
	}

	public GroupSkillCdInfo GetGroupSkillCdInfo(int skillId)
	{
		return GroupSkillCdInfoMap.GetValueOrDefault(skillId);
	}

	public bool IsSkillInCd(int skillId, bool checkCount = true)
	{
		if (!GroupSkillCdInfoMap.TryGetValue(skillId, out GroupSkillCdInfo value))
		{
			return false;
		}
		if (checkCount)
		{
			return !value.HasRemainingCount();
		}
		return value.IsInCd();
	}

	public bool ModifyCdInfo(int skillId, float skillCd)
	{
		if (GroupSkillCdInfoMap == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "角色技能组件还没有初始化，不允许修改技能CD", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!GroupSkillCdInfoMap.TryGetValue(skillId, out GroupSkillCdInfo value))
		{
			return false;
		}
		value.SkillCdInfoMap[skillId].SkillCd = skillCd;
		return true;
	}

	public void ModifyCdTime(long[]? skillIds, float modifyTime, float changeTimePercentage)
	{
		if (skillIds == null || skillIds.Length == 0)
		{
			return;
		}
		if (skillIds.Length == 1)
		{
			if (GroupSkillCdInfoMap.TryGetValue(skillIds[0], out GroupSkillCdInfo value))
			{
				value.ModifyRemainingCd(modifyTime, changeTimePercentage);
			}
			return;
		}
		HashSet<GroupSkillCdInfo> hashSet = new HashSet<GroupSkillCdInfo>();
		foreach (long key in skillIds)
		{
			if (GroupSkillCdInfoMap.TryGetValue(key, out GroupSkillCdInfo value2))
			{
				hashSet.Add(value2);
			}
		}
		foreach (GroupSkillCdInfo item in hashSet)
		{
			item.ModifyRemainingCd(modifyTime, changeTimePercentage);
		}
	}

	public void ModifyCdTimeBySkillGenres(int[] skillGenres, float modifyTime, float changeTimePercentage)
	{
		if (skillGenres.Length == 0)
		{
			return;
		}
		RefreshSkillGenreGroupCdInfo();
		HashSet<GroupSkillCdInfo> hashSet = new HashSet<GroupSkillCdInfo>();
		foreach (int key in skillGenres)
		{
			if (!SkillGenreGroupCdInfoMap.TryGetValue(key, out List<GroupSkillCdInfo> value))
			{
				continue;
			}
			foreach (GroupSkillCdInfo item in value)
			{
				hashSet.Add(item);
			}
		}
		foreach (GroupSkillCdInfo item2 in hashSet)
		{
			item2.ModifyRemainingCd(modifyTime, changeTimePercentage);
		}
	}

	private void RefreshSkillGenreGroupCdInfo()
	{
		if (!SkillGenreGroupCdInfoDirty)
		{
			return;
		}
		Dictionary<int, HashSet<GroupSkillCdInfo>> dictionary = new Dictionary<int, HashSet<GroupSkillCdInfo>>();
		foreach (KeyValuePair<long, SSkillInfo> item in SkillInfoMap)
		{
			if (!GroupSkillCdInfoMap.TryGetValue(item.Key, out GroupSkillCdInfo value))
			{
				continue;
			}
			ESkillGenre[] skillGenres = SkillUtils.GetSkillGenres(item.Value);
			for (int i = 0; i < skillGenres.Length; i++)
			{
				int key = (int)skillGenres[i];
				if (!dictionary.TryGetValue(key, out var value2))
				{
					value2 = new HashSet<GroupSkillCdInfo>();
					dictionary.Add(key, value2);
				}
				value2.Add(value);
			}
		}
		SkillGenreGroupCdInfoMap.Clear();
		foreach (KeyValuePair<int, HashSet<GroupSkillCdInfo>> item2 in dictionary)
		{
			SkillGenreGroupCdInfoMap.Add(item2.Key, new List<GroupSkillCdInfo>(item2.Value));
		}
		SkillGenreGroupCdInfoDirty = false;
	}

	public bool StartCd(int skillId, IReadOnlyList<ESkillGenre> skillGenres)
	{
		if (!GroupSkillCdInfoMap.TryGetValue(skillId, out GroupSkillCdInfo value))
		{
			return false;
		}
		float cdProportion = (AttrComp?.GetCurrentValue((EAttributeType)12) ?? 10000f) / 10000f;
		value.StartCd(skillId, cdProportion, CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity), this, skillGenres);
		return true;
	}

	public bool StartTargetCd(int skillId, float targetCd)
	{
		if (!GroupSkillCdInfoMap.TryGetValue(skillId, out GroupSkillCdInfo value))
		{
			return false;
		}
		IReadOnlyList<ESkillGenre> readOnlyList = SkillComp?.GetSkillGenres(skillId);
		if (readOnlyList == null)
		{
			return false;
		}
		float cdProportion = (AttrComp?.GetCurrentValue((EAttributeType)12) ?? 10000f) / 10000f;
		value.StartTargetCd(skillId, targetCd, cdProportion, CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity), this, readOnlyList);
		return true;
	}

	public float CalcExtraEffectCd(float skillCd, int skillId, IReadOnlyList<ESkillGenre> skillGenres)
	{
		float num = 0f;
		float num2 = 1f;
		if (HasModifyCdEffect)
		{
			foreach (ModifyCd item in BuffComp.BuffEffectManager.FilterById<ModifyCd>(EExtraEffectId.ModifyCd))
			{
				if (IsBuffEffectSkillCd(item, skillId, skillGenres))
				{
					if (item.ModifyType == EModifyCdType.Add || item.ModifyType == EModifyCdType.AddPerTenThousand)
					{
						num += item.ModifyValue;
					}
					else if (item.ModifyType == EModifyCdType.Multiply)
					{
						num2 *= item.ModifyValue;
					}
				}
			}
		}
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		BaseSkillCdComponent obj = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseSkillCdComponent>() : null);
		if (obj != null && obj.HasModifyCdEffect)
		{
			BaseBuffComponent baseBuffComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseBuffComponent>() : null);
			if (baseBuffComponent != null)
			{
				foreach (ModifyCd item2 in baseBuffComponent.BuffEffectManager.FilterById<ModifyCd>(EExtraEffectId.ModifyCd))
				{
					if (IsBuffEffectSkillCd(item2, skillId, skillGenres))
					{
						if (item2.ModifyType == EModifyCdType.Add || item2.ModifyType == EModifyCdType.AddPerTenThousand)
						{
							num += item2.ModifyValue;
						}
						else if (item2.ModifyType == EModifyCdType.Multiply)
						{
							num2 *= item2.ModifyValue;
						}
					}
				}
			}
		}
		return (skillCd + num) * num2;
	}

	private bool IsBuffEffectSkillCd(ModifyCd effect, int skillId, IReadOnlyList<ESkillGenre> skillGenres)
	{
		if (effect.SkillType == 0)
		{
			return effect.SkillIdOrGenres.Contains(skillId);
		}
		if (effect.SkillType == 1)
		{
			for (int i = 0; i < skillGenres.Count; i++)
			{
				if (effect.SkillIdOrGenres.Contains((int)skillGenres[i]))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public bool SetLimitCount(int skillId, int? limitCount = null)
	{
		GroupSkillCdInfo groupSkillCdInfo = GroupSkillCdInfoMap?.GetValueOrDefault(skillId);
		if (groupSkillCdInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("limitCount", limitCount);
			buffer[2] = ("skillID", skillId);
			instance.Error((ELogModule)35, (ELogAuthor)17, "SetLimitCount 不存在该技能:", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		groupSkillCdInfo.SetLimitCount(limitCount);
		return true;
	}

	public bool AddLimitCount(int skillId, int limitCount)
	{
		GroupSkillCdInfo groupSkillCdInfo = GroupSkillCdInfoMap?.GetValueOrDefault(skillId);
		if (groupSkillCdInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("limitCount", limitCount);
			buffer[2] = ("skillID", skillId);
			instance.Error((ELogModule)35, (ELogAuthor)17, "AddLimitCount 不存在该技能:", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		groupSkillCdInfo.AddLimitCount(limitCount);
		return true;
	}

	public bool ResetCdDelayTime(int skillId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (!GroupSkillCdInfoMap.TryGetValue(skillId, out GroupSkillCdInfo value))
		{
			return false;
		}
		if (value.ResetDelayCd())
		{
			InterruptSkillInDelayPush message = new InterruptSkillInDelayPush
			{
				SkillId = skillId
			};
			CombatNet.Instance.Send((EPushMessageId)26341, ((EntityComponent)this).Entity, (IMessage)(object)message);
			MultiSkillData?.ResetMultiSkills(skillId, ignoreIsReset: true);
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSkillCdComponent characterSkillCdComponent = (CharacterSkillCdComponent)(object)componentTemplate;
		if (characterSkillCdComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterSkillCdComponent.AttrComp == null)
		{
			AttrComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttrComp), "AttrComp"))
		{
			return false;
		}
		if (characterSkillCdComponent.CurWorldSkillCdData == null)
		{
			CurWorldSkillCdData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurWorldSkillCdData), "CurWorldSkillCdData"))
		{
			return false;
		}
		if (characterSkillCdComponent.GroupSkillCdInfoMap == null)
		{
			GroupSkillCdInfoMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GroupSkillCdInfoMap), "GroupSkillCdInfoMap"))
		{
			return false;
		}
		if (characterSkillCdComponent.SkillInfoMap == null)
		{
			SkillInfoMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillInfoMap), "SkillInfoMap"))
		{
			return false;
		}
		if (characterSkillCdComponent.SkillGenreGroupCdInfoMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillGenreGroupCdInfoMap), "SkillGenreGroupCdInfoMap"))
		{
			return false;
		}
		SkillGenreGroupCdInfoDirty = characterSkillCdComponent.SkillGenreGroupCdInfoDirty;
		if (characterSkillCdComponent.MultiSkillData == null)
		{
			MultiSkillData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MultiSkillData), "MultiSkillData"))
		{
			return false;
		}
		return true;
	}
}
