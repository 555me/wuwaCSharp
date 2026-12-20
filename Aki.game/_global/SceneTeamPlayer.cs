using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Plot;

public class SceneTeamPlayer
{
	private int PlayerId;

	private ETeamGroupType? CurrentGroupType;

	private readonly Dictionary<ETeamGroupType, SceneTeamGroup> GroupMap = new Dictionary<ETeamGroupType, SceneTeamGroup>();

	public static SceneTeamPlayer Create(int playerId)
	{
		return new SceneTeamPlayer
		{
			PlayerId = playerId
		};
	}

	public void Clear()
	{
		CurrentGroupType = null;
		foreach (SceneTeamGroup value in GroupMap.Values)
		{
			value.Clear();
		}
		GroupMap.Clear();
	}

	public ETeamGroupType? GetCurrentGroupType()
	{
		return CurrentGroupType;
	}

	public SceneTeamGroup? GetCurrentGroup()
	{
		if (CurrentGroupType.HasValue)
		{
			if (!GroupMap.ContainsKey(CurrentGroupType.Value))
			{
				return null;
			}
			return GroupMap[CurrentGroupType.Value];
		}
		return null;
	}

	public SceneTeamGroup? GetGroup(ETeamGroupType groupType)
	{
		if (!GroupMap.ContainsKey(groupType))
		{
			return null;
		}
		return GroupMap[groupType];
	}

	public List<SceneTeamGroup> GetGroupList()
	{
		List<SceneTeamGroup> list = new List<SceneTeamGroup>();
		foreach (SceneTeamGroup value in GroupMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public void SwitchGroup(ETeamGroupType groupType)
	{
		CurrentGroupType = groupType;
	}

	public void UpdateGroup(ETeamGroupType groupType, IList<SceneTeamRole> groupRoleList, int currentRoleId, ETeamLivingState livingState, bool isFixedLocation)
	{
		SceneTeamGroup sceneTeamGroup = (GroupMap.ContainsKey(groupType) ? GroupMap[groupType] : null);
		if (sceneTeamGroup == null)
		{
			sceneTeamGroup = SceneTeamGroup.Create(PlayerId, groupType);
			GroupMap[groupType] = sceneTeamGroup;
		}
		sceneTeamGroup.Update(groupRoleList, currentRoleId, livingState, isFixedLocation);
	}

	public void RefreshEntityEnable()
	{
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Invalid comparison between Unknown and I4
		HashSet<long> hashSet = new HashSet<long>();
		HashSet<long> hashSet2 = new HashSet<long>();
		foreach (SceneTeamGroup value in GroupMap.Values)
		{
			foreach (SceneTeamRole role in value.GetRoleList())
			{
				long creatureDataId = role.CreatureDataId;
				if (creatureDataId > 0)
				{
					hashSet2.Add(creatureDataId);
				}
			}
			SceneTeamRole currentRole = value.GetCurrentRole();
			if (value.GetGroupType() != CurrentGroupType && currentRole != null && currentRole.OnStageWithoutControl)
			{
				hashSet.Add(currentRole.CreatureDataId);
			}
		}
		if (hashSet2.Count <= 0)
		{
			return;
		}
		bool inSeamlessFormation = PlotModel.Instance.InSeamlessFormation;
		bool flag = PlayerId == PlayerInfoModel.Instance.GetId();
		bool flag2 = CreatureModel.Instance.GetScenePlayerData(PlayerId)?.IsRemoteSceneLoading() ?? true;
		SceneTeamModel instance = SceneTeamModel.Instance;
		bool isSeamlessUpdateTeam = instance.IsSeamlessUpdateTeam;
		long num = instance.GetCurrentTeamItem?.GetCreatureDataId() ?? 0;
		SceneTeamGroup currentGroup = GetCurrentGroup();
		long valueOrDefault = (currentGroup?.GetCurrentRole()?.CreatureDataId).GetValueOrDefault();
		foreach (long item in hashSet2)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item);
			if (entity == null || !entity.Valid)
			{
				Log.Instance.Warn((ELogModule)45, (ELogAuthor)49, "更新编队实体时无法获取", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)item)));
				continue;
			}
			WorldEntity entity2 = entity.Entity;
			if (inSeamlessFormation)
			{
				SetEntityEnable((Entity)(object)entity2, enable: false);
				continue;
			}
			CreatureDataComponent component = ((Entity)entity2).GetComponent<CreatureDataComponent>();
			BaseDeathComponent component2 = ((Entity)entity2).GetComponent<BaseDeathComponent>();
			if (((Entity)entity2).IsInit ? component2.IsDead() : ((int)component.GetLivingStatus().GetValueOrDefault() == 1))
			{
				SetEntityEnable((Entity)(object)entity2, enable: false);
				continue;
			}
			if (!flag)
			{
				bool enable = item == valueOrDefault && !flag2;
				SetEntityEnable((Entity)(object)entity2, enable);
				continue;
			}
			if (component.IsAutoRole())
			{
				bool enable2 = currentGroup?.HasRole(item) ?? false;
				SetEntityEnable((Entity)(object)entity2, enable2);
				continue;
			}
			if (((Entity)entity2).GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]))
			{
				bool enable3 = currentGroup?.HasRole(item) ?? false;
				SetEntityEnable((Entity)(object)entity2, enable3);
				continue;
			}
			bool flag3 = hashSet.Contains(item);
			bool enable4 = (item == num || (item == valueOrDefault && !isSeamlessUpdateTeam)) | flag3;
			SetEntityEnable((Entity)(object)entity2, enable4);
			if (flag3)
			{
				((Entity)entity2).GetComponent<RoleTeamComponent>()?.OutOfControl();
			}
		}
	}

	public bool IsRoleOnStageWithoutControl(long creatureDataId)
	{
		foreach (SceneTeamGroup value in GroupMap.Values)
		{
			SceneTeamRole currentRole = value.GetCurrentRole();
			if (currentRole != null && currentRole.CreatureDataId == creatureDataId && currentRole.OnStageWithoutControl)
			{
				return true;
			}
		}
		return false;
	}

	private void SetEntityEnable(Entity entity, bool enable)
	{
		if (enable)
		{
			entity.GetComponent<CreatureDataComponent>().SetVisible(visible: true);
			entity.EnableByKey((EEntityDisableKey)1, true);
		}
		else
		{
			entity.DisableByKey((EEntityDisableKey)1, true);
			entity.GetComponent<RoleTeamComponent>()?.SetTeamTag(ETeamState.UnderStage);
		}
	}
}
