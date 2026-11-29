using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Module.InstanceDungeon;

public class RoleInstance : RoleDataBase
{
	protected int CreateTime;

	public RoleInstance(int id)
		: base(id)
	{
	}

	public override bool IsTrialRole()
	{
		return false;
	}

	public void SetRoleName(string name)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!StringUtils.IsEmpty(name))
		{
			Name = name;
			return;
		}
		RoleInfo roleConfig = GetRoleConfig();
		Name = RoleConfig.Instance.GetRoleName(roleConfig.Name);
	}

	public override string GetName(int? playerId = null)
	{
		if (PlayerInfoModel.Instance.IsPlayerId(Id, playerId))
		{
			return FunctionModel.Instance.GetPlayerName();
		}
		return GetRoleRealName();
	}

	public string GetRoleRealName()
	{
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(GetRoleSkinId());
		return RoleConfig.Instance.GetRoleName(roleSkinData.GetName());
	}

	public int GetSkillInfoLevel(long infoId)
	{
		return GetSkillData().GetReferencedSkillLevel(infoId, ERoleSkillReferenceType.SkillInfo);
	}

	public override int GetRoleId()
	{
		return Id;
	}

	public override int GetRoleCreateTime()
	{
		return CreateTime;
	}

	public void RefreshSkillInfo(int skillId, int skillLevel)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		RoleSkillData skillData = GetSkillData();
		skillData.SetSkillLevel(skillId, skillLevel);
		skillData.SetSkillReferenceMapBySkillId(skillId);
		ArrayIntInt val = new ArrayIntInt();
		val.Key = skillId;
		val.Value = skillLevel;
		EventSystem.Instance.EmitWithTarget<int, ArrayIntInt>(this, EEventName.RoleSkillLevelUp, GetRoleId(), val);
	}

	public void RefreshRoleAttr(IReadOnlyList<ArrayIntInt> baseAttr, IReadOnlyList<ArrayIntInt> addAttr)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		RoleAttributeData attributeData = GetAttributeData();
		Dictionary<int, int> oldRoleBaseAttr = attributeData.GetOldRoleBaseAttr();
		attributeData.ClearRoleBaseAttr();
		foreach (ArrayIntInt item in baseAttr)
		{
			attributeData.SetRoleBaseAttr(item.Key, item.Value);
			oldRoleBaseAttr[item.Key] = item.Value;
		}
		Dictionary<int, int> oldRoleAddAttr = attributeData.GetOldRoleAddAttr();
		attributeData.ClearRoleAddAttr();
		foreach (ArrayIntInt item2 in addAttr)
		{
			attributeData.SetRoleAddAttr(item2.Key, item2.Value);
			oldRoleAddAttr[item2.Key] = item2.Value;
		}
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId != 0)
		{
			InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
			if (value.ShareAttri == 0)
			{
				oldRoleBaseAttr.Remove(3);
				oldRoleAddAttr.Remove(3);
			}
		}
		EventSystem.Instance.EmitWithTarget((object)this, EEventName.RoleRefreshAttribute, (IReadOnlyDictionary<int, int>)oldRoleBaseAttr, (IReadOnlyDictionary<int, int>)oldRoleAddAttr);
		EventSystem.Instance.Emit(EEventName.RoleRefreshAttribute, (IReadOnlyDictionary<int, int>)oldRoleBaseAttr, (IReadOnlyDictionary<int, int>)oldRoleAddAttr);
	}

	public void RefreshRoleInfo(roleInfo roleInfo)
	{
		SetRoleName(roleInfo.Name);
		CreateTime = (int)roleInfo.CreateTime;
		RoleLevelData levelData = GetLevelData();
		levelData.SetLevel(roleInfo.Level);
		levelData.SetExp(roleInfo.Exp);
		levelData.SetBreachLevel(roleInfo.Breakthrough);
		RoleSkillData skillData = GetSkillData();
		foreach (ArrayIntInt skill in roleInfo.Skills)
		{
			skillData.SetSkillLevel(skill.Key, skill.Value);
			skillData.SetSkillReferenceMapBySkillId(skill.Key);
		}
		RolePhantomData phantomData = GetPhantomData();
		foreach (ArrayIntInt item in roleInfo.Phantom)
		{
			phantomData.RefreshPhantom(item.Key, item.Value);
		}
		int count = roleInfo.SkillNodeState.Count;
		Dictionary<int, SkillNodeDataInfo> dictionary = new Dictionary<int, SkillNodeDataInfo>();
		for (int i = 0; i < count; i++)
		{
			ArraySkillNode val = roleInfo.SkillNodeState[i];
			int skillNodeId = val.SkillNodeId;
			SkillNodeDataInfo value = new SkillNodeDataInfo(skillNodeId, val.IsActive, val.SkillId);
			dictionary.Add(skillNodeId, value);
		}
		skillData.SetSkillNodeStateData(dictionary);
		RefreshRoleAttr((IReadOnlyList<ArrayIntInt>)roleInfo.BaseProp, (IReadOnlyList<ArrayIntInt>)roleInfo.AddProp);
		foreach (ResonInfo item2 in roleInfo.Reson)
		{
			RefreshResonance(item2);
		}
		GetResonanceData().SetResonantChainGroupIndex(roleInfo.ResonantChainGroupIndex);
		SetRoleSkinId(roleInfo.SkinId);
		SetBackgroundMusicEnabled(roleInfo.EnableSelfBgm);
		if (RoleLangCustomModel.Instance.GetStartLoadingInited())
		{
			RoleLangCustomModel.Instance.ApplyPlayerVoice(roleInfo.RoleId);
		}
	}

	public void RefreshResonance(ResonInfo resonance)
	{
		RoleResonanceData resonanceData = GetResonanceData();
		ResonanceDataInfo resonance2 = new ResonanceDataInfo(resonance.ResonId, resonance.IsOpen, resonance.Increase);
		resonanceData.SetResonance(resonance2);
	}

	public override bool CanChangeName()
	{
		if (!PlayerInfoModel.Instance.IsPlayerId(Id))
		{
			return true;
		}
		return !PlayerInfoConfig.Instance.GetIsUseAccountName();
	}

	public override bool IsOnlineRole()
	{
		return false;
	}

	public override bool GetIsNew()
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoleDataItem, Id);
	}

	public override bool TryRemoveNewFlag()
	{
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoleDataItem, Id))
		{
			NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.RoleDataItem, Id);
			return true;
		}
		return false;
	}
}
