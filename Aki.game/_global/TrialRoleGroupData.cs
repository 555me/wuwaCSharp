using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;
using Google.Protobuf.Collections;

public class TrialRoleGroupData
{
	private Nullable ActivatedRoleConfigInternal;

	private RoleSpecialRobotData? ActivatedRoleDataInternal;

	private ETrialRoleStatus StatusInternal;

	private readonly List<TrialRoleInfo>? TrialRoleGroupConfigs;

	private bool? VisibleInFormationHandle;

	public int RealRoleId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable activatedRoleConfigInternal = ref ActivatedRoleConfigInternal;
			if (!activatedRoleConfigInternal.HasValue)
			{
				return 0;
			}
			TrialRoleInfo valueOrDefault = activatedRoleConfigInternal.GetValueOrDefault();
			return valueOrDefault.ParentId;
		}
	}

	public int TrialRoleId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable activatedRoleConfigInternal = ref ActivatedRoleConfigInternal;
			if (!activatedRoleConfigInternal.HasValue)
			{
				return 0;
			}
			TrialRoleInfo valueOrDefault = activatedRoleConfigInternal.GetValueOrDefault();
			return valueOrDefault.Id;
		}
	}

	public int TrialRoleGroupId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable activatedRoleConfigInternal = ref ActivatedRoleConfigInternal;
			if (!activatedRoleConfigInternal.HasValue)
			{
				return 0;
			}
			TrialRoleInfo valueOrDefault = activatedRoleConfigInternal.GetValueOrDefault();
			return valueOrDefault.GroupId;
		}
	}

	public ETrialRoleStatus Status => StatusInternal;

	public TrialRoleInfo TrialRoleConfig
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActivatedRoleConfigInternal.Value;
		}
	}

	public RoleSpecialRobotData? TrialRoleData => ActivatedRoleDataInternal;

	public ETrialRoleType TrialRoleType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			TrialRoleInfo value = ActivatedRoleConfigInternal.Value;
			return (ETrialRoleType)value.Type;
		}
	}

	public TrialRoleGroupData(int trialRoleId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ActivatedRoleConfigInternal = CSharpScript.Game.Module.RoleUi.TrialRoleConfig.Instance?.GetTrialRoleConfig(trialRoleId);
		if (ActivatedRoleConfigInternal.HasValue)
		{
			TrialRoleConfig instance = CSharpScript.Game.Module.RoleUi.TrialRoleConfig.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				TrialRoleInfo value = ActivatedRoleConfigInternal.Value;
				obj = instance.GetTrialRoleConfigsByGroupId(value.GroupId);
			}
			IReadOnlyList<TrialRoleInfo> readOnlyList = (IReadOnlyList<TrialRoleInfo>)obj;
			TrialRoleGroupConfigs = ConfigCommon.ToList<TrialRoleInfo>(readOnlyList);
			TrialRoleGroupConfigs?.Sort((TrialRoleInfo a, TrialRoleInfo b) => a.WorldLevel - b.WorldLevel);
		}
	}

	public void SetIsUnlocked(bool isUnlocked)
	{
		StatusInternal = (isUnlocked ? ETrialRoleStatus.Unlocked : ETrialRoleStatus.Locked);
		if (isUnlocked && ActivatedRoleDataInternal == null)
		{
			ActivatedRoleDataInternal = RoleModel.Instance?.GetRoleDataById(TrialRoleId) as RoleSpecialRobotData;
			if (ActivatedRoleDataInternal != null)
			{
				ActivatedRoleDataInternal.SetIsVisibleInFormation(value: false);
				ActivatedRoleDataInternal.SetIsVisibleInRoleSystem(value: false);
			}
		}
		ActivatedRoleDataInternal?.SetIsUnlock(isUnlocked);
		if (VisibleInFormationHandle.HasValue)
		{
			ActivatedRoleDataInternal?.SetIsVisibleInFormation(VisibleInFormationHandle.Value);
			VisibleInFormationHandle = null;
		}
	}

	public void SetIsVisibleInFormation(bool isVisible)
	{
		if (ActivatedRoleDataInternal == null)
		{
			VisibleInFormationHandle = isVisible;
		}
		else
		{
			ActivatedRoleDataInternal.SetIsVisibleInFormation(isVisible);
		}
	}

	public void SetIsVisibleInRoleSystem(bool isVisible)
	{
		ActivatedRoleDataInternal?.SetIsVisibleInRoleSystem(isVisible);
	}

	public void SetActivatedTrialRoleId(int trialRoleId)
	{
		RoleSpecialRobotData activatedRoleDataInternal = ActivatedRoleDataInternal;
		ActivatedRoleConfigInternal = CSharpScript.Game.Module.RoleUi.TrialRoleConfig.Instance?.GetTrialRoleConfig(trialRoleId);
		ActivatedRoleDataInternal = RoleModel.Instance?.GetRoleDataById(trialRoleId) as RoleSpecialRobotData;
		if (activatedRoleDataInternal != null && activatedRoleDataInternal != ActivatedRoleDataInternal)
		{
			activatedRoleDataInternal.SetIsVisibleInFormation(value: false);
			activatedRoleDataInternal.SetIsVisibleInRoleSystem(value: false);
		}
	}

	public bool IsLocked()
	{
		return StatusInternal == ETrialRoleStatus.Locked;
	}

	public bool IsUnlocked()
	{
		return StatusInternal == ETrialRoleStatus.Unlocked;
	}

	public bool CanUpgrade()
	{
		if (!IsUnlocked())
		{
			return false;
		}
		return IsReachUpgradeCondition();
	}

	public int GetCurWorldLevel()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable activatedRoleConfigInternal = ref ActivatedRoleConfigInternal;
		if (!activatedRoleConfigInternal.HasValue)
		{
			return 0;
		}
		TrialRoleInfo valueOrDefault = activatedRoleConfigInternal.GetValueOrDefault();
		return valueOrDefault.WorldLevel;
	}

	public int GetNextWorldLevel()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (TrialRoleGroupConfigs == null)
		{
			return -1;
		}
		int num = -1;
		TrialRoleInfo val;
		for (int i = 0; i < TrialRoleGroupConfigs.Count; i++)
		{
			val = TrialRoleGroupConfigs[i];
			if (val.Id == TrialRoleId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && num + 1 < TrialRoleGroupConfigs.Count)
		{
			val = TrialRoleGroupConfigs[num + 1];
			return val.WorldLevel;
		}
		return -1;
	}

	public bool IsMaxLevel()
	{
		return GetNextWorldLevel() < 0;
	}

	public bool IsReachUpgradeCondition()
	{
		if (IsMaxLevel())
		{
			return false;
		}
		int nextWorldLevel = GetNextWorldLevel();
		if (nextWorldLevel < 0)
		{
			return false;
		}
		return WorldLevelModel.Instance.OriginWorldLevel >= nextWorldLevel;
	}

	public int GetPreviewTrialRoleId()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (IsUnlocked())
		{
			return TrialRoleId;
		}
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		int result = TrialRoleId;
		if (TrialRoleGroupConfigs != null)
		{
			foreach (TrialRoleInfo trialRoleGroupConfig in TrialRoleGroupConfigs)
			{
				TrialRoleInfo current = trialRoleGroupConfig;
				if (current.WorldLevel > originWorldLevel)
				{
					break;
				}
				result = current.Id;
			}
		}
		return result;
	}

	public void SetActivatedRoleAttr(RepeatedField<ArrayIntInt> baseAttr, RepeatedField<ArrayIntInt> addAttr)
	{
		if (ActivatedRoleDataInternal == null)
		{
			return;
		}
		RoleAttributeData attributeData = ActivatedRoleDataInternal.GetAttributeData();
		attributeData.ClearRoleBaseAttr();
		foreach (ArrayIntInt item in baseAttr)
		{
			attributeData.SetRoleBaseAttr(item.Key, item.Value);
		}
		attributeData.ClearRoleAddAttr();
		foreach (ArrayIntInt item2 in addAttr)
		{
			attributeData.SetRoleAddAttr(item2.Key, item2.Value);
		}
	}
}
