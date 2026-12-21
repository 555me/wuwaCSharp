using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Model(0)]
public class SceneTeamModel : ModelBase
{
	private Stat? OnChangeRoleStat;

	private readonly Dictionary<int, SceneTeamPlayer> TeamPlayerMap = new Dictionary<int, SceneTeamPlayer>();

	private readonly List<SceneTeamItem> TeamItems = new List<SceneTeamItem>();

	private int TeamLength = -1;

	private readonly HashSet<int> PlayerIdSet = new HashSet<int>();

	private readonly HashSet<long> PreloadEntitySet = new HashSet<long>();

	public ETeamGroupType? CurrentGroupType;

	private WaitEntityTask? WaitTask;

	private int[]? LastRoleIdList;

	private long TeamGoBattleStartTime;

	private SceneTeamItem? CurrentItem;

	public bool IsTeamReady;

	public bool IsPhantomTeam;

	public int PanelQteHandleId;

	public readonly HashSet<int> PanelQteRoleIdSet = new HashSet<int>();

	public bool PanelQteShowTrialRoleTips;

	private double ChangeRoleCooldown;

	private double DefaultChangeRoleCooldown;

	private Nullable LastTransform;

	public bool LastEntityIsOnGround = true;

	public GameModePromise? LoadTeamPromise;

	private UPhysicalMaterial? PhysMaterial;

	private long ChangingRoleTime;

	private bool RequestingChangeRole;

	public bool IsSeamlessUpdateTeam;

	public long SeamlessUpdateTeamStartTime;

	public bool IsSeamlessUpdateTeamBlockInput;

	public EntityHandle? SeamlessDelayRemoveEntityHandle;

	public TimerHandle? SeamlessWaitUpdateTeamTimer;

	public readonly HashSet<long> ForceGoDownByOnlineCreatureDataIds = new HashSet<long>();

	public readonly HashSet<int> OutOfRangeDisabledEntityIds = new HashSet<int>();

	public readonly List<int> OutOfRangeReleaseBuffer = new List<int>();

	private static SceneTeamModel? _Instance;

	public double AiRoleRangeDisableDistSquared { get; private set; }

	public double AiRoleRangeEnableDistSquared { get; private set; }

	public bool ChangingRole
	{
		get
		{
			if (ChangingRoleTime <= 0)
			{
				return false;
			}
			if (DateTimeOffset.Now.ToUnixTimeMilliseconds() - ChangingRoleTime > 2000)
			{
				ChangingRoleTime = 0L;
				return false;
			}
			return true;
		}
		set
		{
			RequestingChangeRole = value;
			ChangingRoleTime = (value ? DateTimeOffset.Now.ToUnixTimeMilliseconds() : 0);
		}
	}

	public SceneTeamItem? GetCurrentTeamItem => CurrentItem;

	public EntityHandle? GetCurrentEntity => CurrentItem?.EntityHandle;

	public UPhysicalMaterial? GetPhysMaterial => PhysMaterial;

	public static SceneTeamModel Instance => _Instance;

	protected override bool OnInit()
	{
		DefaultChangeRoleCooldown = ConfigCommonParamById.GetFloatConfig("change_role_cooldown").Value;
		ResetChangeRoleCooldown();
		OnChangeRoleStat = Stat.Create("SceneTeamModel.OnChangeRoleStat", "", "STATGROUP_KuroBattle");
		MarkTeamNotReady();
		InitAiRoleRangeDistSquared();
		EventSystem.Instance.Add(EEventName.OnGlobalFootstepMaterialChange, (Delegate)new Action<UPhysicalMaterial>(OnPhysicalMaterialChange));
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnGlobalFootstepMaterialChange, (Delegate)new Action<UPhysicalMaterial>(OnPhysicalMaterialChange));
		ClearAiRoleRangeData();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		FinishSeamlessUpdateTeam();
		ResetChangeRoleCooldown();
		if (SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			return true;
		}
		ClearTeam();
		return true;
	}

	protected override bool OnChangeMode()
	{
		FinishSeamlessUpdateTeam();
		ResetChangeRoleCooldown();
		ClearTeam();
		return true;
	}

	private void ClearTeam()
	{
		LastTransform = null;
		foreach (SceneTeamPlayer value in TeamPlayerMap.Values)
		{
			value.Clear();
		}
		TeamPlayerMap.Clear();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			teamItem.Reset();
		}
		TeamItems.Clear();
		TeamLength = -1;
		PlayerIdSet.Clear();
		PreloadEntitySet.Clear();
		PanelQteHandleId = 0;
		PanelQteRoleIdSet.Clear();
		WaitTask = null;
		CurrentItem = null;
		IsPhantomTeam = false;
		LastRoleIdList = null;
		LoadTeamPromise?.SetResult(value: false);
		LoadTeamPromise = null;
		MarkTeamNotReady();
	}

	public void FinishSeamlessUpdateTeam()
	{
		IsSeamlessUpdateTeam = false;
		SeamlessUpdateTeamStartTime = 0L;
		if (IsSeamlessUpdateTeamBlockInput)
		{
			IsSeamlessUpdateTeamBlockInput = false;
			InputDistributeController.Instance.RefreshInputTag();
		}
		EntityHandle seamlessDelayRemoveEntityHandle = SeamlessDelayRemoveEntityHandle;
		if (seamlessDelayRemoveEntityHandle != null)
		{
			CreatureController.Instance.DelayRemoveEntityFinished(seamlessDelayRemoveEntityHandle);
			SeamlessDelayRemoveEntityHandle = null;
		}
	}

	private void OnPhysicalMaterialChange(UPhysicalMaterial? material)
	{
		if (PhysMaterial != material)
		{
			PhysMaterial = material;
		}
	}

	public void SwitchGroup(int playerId, ETeamGroupType groupType, bool useGoBattleSkill = false, bool forceInheritState = false)
	{
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (sceneTeamPlayer == null)
		{
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "切换编队组玩家不存在", new ReadOnlySpan<(string, object)>(("PlayerId", (object)playerId)));
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("PlayerId", playerId);
		buffer[1] = ("GroupType", groupType);
		instance.Info((ELogModule)43, (ELogAuthor)49, "切换编队组", (ReadOnlySpan<(string, object)>)buffer);
		if (groupType != sceneTeamPlayer.GetCurrentGroupType())
		{
			SwitchGroupInternal(playerId, sceneTeamPlayer, groupType);
			bool flag = forceInheritState;
			if (!flag)
			{
				ETeamGroupType? currentGroupType = CurrentGroupType;
				flag = IsNeedInherit(currentGroupType.GetValueOrDefault(), groupType);
			}
			TeamGoBattle(flag, useGoBattleSkill);
		}
	}

	private void SwitchGroupInternal(int playerId, SceneTeamPlayer player, ETeamGroupType groupType)
	{
		player.SwitchGroup(groupType);
		if (playerId == PlayerInfoModel.Instance.GetId())
		{
			CurrentGroupType = groupType;
			IsPhantomTeam = groupType == ETeamGroupType.Phantom;
			EventSystem.Instance.Emit(EEventName.OnUpdateTeamGroupType);
		}
	}

	public void UpdateGroupData(int playerId, IUpdateGroupParams @params)
	{
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (sceneTeamPlayer == null)
		{
			sceneTeamPlayer = SceneTeamPlayer.Create(playerId);
			TeamPlayerMap[playerId] = sceneTeamPlayer;
		}
		sceneTeamPlayer.UpdateGroup(@params.GroupType, @params.GroupRoleList, @params.CurrentRoleId, @params.LivingState ?? ETeamLivingState.Alive, @params.IsFixedLocation == true);
		sceneTeamPlayer.RefreshEntityEnable();
		ETeamGroupType? eTeamGroupType = TeamPlayerMap.GetValueOrDefault(playerId)?.GetCurrentGroupType();
		if (@params.GroupType == eTeamGroupType)
		{
			TeamGoBattle(needInheritState: true);
		}
	}

	public void UpdateGroupDataAndSwitchGroup(int playerId, IUpdateGroupParams @params)
	{
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (sceneTeamPlayer == null)
		{
			sceneTeamPlayer = SceneTeamPlayer.Create(playerId);
			TeamPlayerMap[playerId] = sceneTeamPlayer;
		}
		ETeamGroupType groupType = @params.GroupType;
		sceneTeamPlayer.UpdateGroup(groupType, @params.GroupRoleList, @params.CurrentRoleId, @params.LivingState ?? ETeamLivingState.Alive, @params.IsFixedLocation == true);
		SwitchGroupInternal(playerId, sceneTeamPlayer, groupType);
		sceneTeamPlayer.RefreshEntityEnable();
		TeamGoBattle(needInheritState: true);
	}

	public void AddRoleAndSwitchGroup(int playerId, ETeamGroupType groupType, SceneTeamRole[] roleList)
	{
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (sceneTeamPlayer != null)
		{
			SceneTeamGroup sceneTeamGroup = sceneTeamPlayer.GetGroup(groupType);
			if (sceneTeamGroup != null && sceneTeamGroup.GetLivingState() != ETeamLivingState.Dead)
			{
				sceneTeamGroup.AddRoleList(roleList);
				SwitchGroupInternal(playerId, sceneTeamPlayer, groupType);
				sceneTeamPlayer.RefreshEntityEnable();
				TeamGoBattle(needInheritState: true);
			}
		}
	}

	public void UpdateAllPlayerData(IList<IUpdatePlayerParams> paramsList)
	{
		List<int> list = new List<int>();
		foreach (int key in TeamPlayerMap.Keys)
		{
			bool flag = false;
			foreach (IUpdatePlayerParams @params in paramsList)
			{
				if (@params.PlayerId == key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			if (TeamPlayerMap.ContainsKey(item))
			{
				TeamPlayerMap[item].Clear();
			}
			TeamPlayerMap.Remove(item);
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		ETeamGroupType? currentGroupType = CurrentGroupType;
		foreach (IUpdatePlayerParams params2 in paramsList)
		{
			int playerId2 = params2.PlayerId;
			ETeamGroupType currentGroupType2 = params2.CurrentGroupType;
			SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId2) ? TeamPlayerMap[playerId2] : null);
			if (sceneTeamPlayer == null)
			{
				sceneTeamPlayer = SceneTeamPlayer.Create(playerId2);
				TeamPlayerMap[playerId2] = sceneTeamPlayer;
			}
			int? num = sceneTeamPlayer.GetCurrentGroup()?.GetCurrentRole()?.RoleId;
			bool flag2 = playerId == playerId2 && RequestingChangeRole;
			SwitchGroupInternal(playerId2, sceneTeamPlayer, currentGroupType2);
			foreach (IUpdateGroupParams group in params2.Groups)
			{
				int num2 = group.CurrentRoleId;
				if (flag2 && group.GroupType == currentGroupType2)
				{
					foreach (SceneTeamRole groupRole in group.GroupRoleList)
					{
						if (groupRole.RoleId == num)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("ServerRoleId", num2);
							buffer[1] = ("ClientRoleId", num);
							instance.Info((ELogModule)43, (ELogAuthor)49, "更新编队组数据时，覆盖服务端当前角色", (ReadOnlySpan<(string, object)>)buffer);
							num2 = num.Value;
							break;
						}
					}
				}
				sceneTeamPlayer.UpdateGroup(group.GroupType, group.GroupRoleList, num2, group.LivingState ?? ETeamLivingState.Alive, group.IsFixedLocation == true);
			}
			sceneTeamPlayer.RefreshEntityEnable();
		}
		ETeamGroupType? currentGroupType3 = CurrentGroupType;
		bool needInheritState = IsNeedInherit(currentGroupType.GetValueOrDefault(), currentGroupType3.GetValueOrDefault());
		TeamGoBattle(needInheritState);
	}

	private bool IsNeedInherit(ETeamGroupType lastType = ETeamGroupType.Default, ETeamGroupType newType = ETeamGroupType.Default)
	{
		if (newType != lastType && !SceneTeamDefine.needInheritTypeSet.Contains(lastType))
		{
			return SceneTeamDefine.needInheritTypeSet.Contains(newType);
		}
		return true;
	}

	public void UpdateGroupLivingStates(int playerId, Dictionary<ETeamGroupType, ETeamLivingState> teamLivingStateMap)
	{
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (sceneTeamPlayer == null)
		{
			return;
		}
		foreach (KeyValuePair<ETeamGroupType, ETeamLivingState> item in teamLivingStateMap)
		{
			sceneTeamPlayer.GetGroup(item.Key)?.UpdateLivingState(item.Value);
		}
	}

	private void TeamGoBattle(bool needInheritState, bool useGoBattleSkill = false)
	{
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "刷新出战编队，开始", default(ReadOnlySpan<(string, object)>));
		MarkTeamNotReady();
		RefreshLastTransform();
		TeamItems.Clear();
		TeamLength = -1;
		PlayerIdSet.Clear();
		if (SeamlessWaitUpdateTeamTimer != null)
		{
			SeamlessWaitUpdateTeamTimer.Remove();
			SeamlessWaitUpdateTeamTimer = null;
		}
		if (WaitTask != null)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "刷新出战编队，中断等待", default(ReadOnlySpan<(string, object)>));
			WaitTask.Cancel();
		}
		TeamGoBattleStartTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		SceneTeamItem goBattleItem = null;
		bool allowRefreshTransform = false;
		List<long> list = new List<long>();
		int selfPlayerId = CreatureModel.Instance.GetPlayerId();
		int[] array = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.GetAllWorldTeamPlayer() : new int[1] { selfPlayerId });
		foreach (int num in array)
		{
			SceneTeamGroup sceneTeamGroup = ((!TeamPlayerMap.TryGetValue(num, out SceneTeamPlayer value)) ? null : value?.GetCurrentGroup());
			List<SceneTeamRole> list2 = sceneTeamGroup?.GetRoleList();
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			if (num == selfPlayerId)
			{
				allowRefreshTransform = !sceneTeamGroup.IsFixedLocation;
			}
			ETeamGroupType groupType = sceneTeamGroup.GetGroupType();
			SceneTeamRole currentRole = sceneTeamGroup.GetCurrentRole();
			foreach (SceneTeamRole item in list2)
			{
				long creatureDataId = item.CreatureDataId;
				if (creatureDataId > 0)
				{
					int roleId = item.RoleId;
					bool flag = item == currentRole;
					SceneTeamItem sceneTeamItem = SceneTeamItem.Create(groupType, num, roleId, creatureDataId);
					TeamItems.Add(sceneTeamItem);
					PlayerIdSet.Add(num);
					list.Add(creatureDataId);
					if (!sceneTeamItem.IsMyRole())
					{
						sceneTeamItem.SetRemoteIsControl(flag);
					}
					else if (flag)
					{
						goBattleItem = sceneTeamItem;
					}
				}
			}
		}
		if (GetTeamNormalRoleItems(onlyMyRole: true).Count <= 0)
		{
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "刷新出战编队，当前玩家无角色实体", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "刷新出战编队，等待加载开始", default(ReadOnlySpan<(string, object)>));
		WaitTask = WaitEntityTask.Create("SceneTeamModel.TeamGoBattle", list, (bool? result) =>
		{
			if (!result.HasValue || !result.Value)
			{
				Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "刷新出战编队，加载角色失败", default(ReadOnlySpan<(string, object)>));
			}
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "刷新出战编队，等待加载结束", default(ReadOnlySpan<(string, object)>));
			RefreshLastTransform();
			ResetCurrentItem(needInheritState);
			EntityHandle entityHandle = goBattleItem?.EntityHandle;
			EntityHandle entityHandle2 = CurrentItem?.EntityHandle;
			EventSystem.Instance.Emit(EEventName.OnBeforeUpdateSceneTeam, entityHandle, entityHandle2);
			WorldEntity worldEntity = entityHandle?.Entity;
			if (worldEntity != null && ((ObjectBase)worldEntity).Valid && ((Entity)worldEntity).Active)
			{
				BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
				if (component != null && component.HasAnyTag((IEnumerable<int>)new int[2]
				{
					GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"],
					GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]
				}))
				{
					allowRefreshTransform = false;
				}
			}
			if (goBattleItem != null && goBattleItem.CanControl() && entityHandle != null)
			{
				WorldEntity? entity = entityHandle.Entity;
				if (((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetRemoveState()) == false)
				{
					if (entityHandle != null && entityHandle.Id == entityHandle2?.Id)
					{
						CurrentItem = goBattleItem;
					}
					else
					{
						if (goBattleItem.GetGroupType() > ETeamGroupType.Default)
						{
							SceneTeamController.Instance.SendSwitchRole(goBattleItem);
						}
						ChangeRoleParams changeRoleParams = new ChangeRoleParams
						{
							UseGoBattleSkill = useGoBattleSkill,
							AllowRefreshTransform = allowRefreshTransform
						};
						ChangeRole(goBattleItem.GetCreatureDataId(), changeRoleParams);
					}
					TeamGoBattleFinish();
					return;
				}
			}
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "刷新出战编队，当前角色不可上阵", default(ReadOnlySpan<(string, object)>));
			foreach (SceneTeamItem teamItem in TeamItems)
			{
				if (teamItem.IsMyRole() && teamItem.CanControl())
				{
					EntityHandle? entityHandle3 = teamItem.EntityHandle;
					if (entityHandle3 != null)
					{
						WorldEntity? entity2 = entityHandle3.Entity;
						if (((entity2 == null) ? ((bool?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetRemoveState()) == false)
						{
							if (goBattleItem != null && goBattleItem.IsDead())
							{
								WorldEntity worldEntity2 = goBattleItem.EntityHandle?.Entity;
								if (worldEntity2 != null)
								{
									((Entity)worldEntity2).DisableByKey((EEntityDisableKey)1, true);
									((Entity)worldEntity2).GetComponent<RoleTeamComponent>()?.SetTeamTag(ETeamState.UnderStage);
								}
							}
							RequestChangeRoleParams requestChangeRoleParams = new RequestChangeRoleParams
							{
								FilterSameRole = false
							};
							SceneTeamController.Instance.RequestChangeRole(teamItem.GetCreatureDataId(), requestChangeRoleParams);
							TeamGoBattleFinish();
							return;
						}
					}
				}
			}
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "刷新出战编队，未找到存活角色", default(ReadOnlySpan<(string, object)>));
			if (goBattleItem != null)
			{
				EntityHandle? entityHandle4 = goBattleItem.EntityHandle;
				if (entityHandle4 != null)
				{
					WorldEntity? entity3 = entityHandle4.Entity;
					if (((entity3 == null) ? ((bool?)null) : ((Entity)entity3).GetComponent<CreatureDataComponent>()?.GetRemoveState()) == false)
					{
						ChangeRoleParams changeRoleParams2 = new ChangeRoleParams
						{
							ForceChangeRole = true,
							AllowRefreshTransform = true
						};
						ChangeRole(goBattleItem.GetCreatureDataId(), changeRoleParams2);
						WorldEntity? worldEntity3 = goBattleItem.EntityHandle?.Entity;
						if (worldEntity3 != null)
						{
							((Entity)worldEntity3).DisableByKey((EEntityDisableKey)1, true);
						}
						TeamGoBattleFinish();
						return;
					}
				}
			}
			Log instance = Log.Instance;
			(string, object) reference = ("CurrentRole", (!TeamPlayerMap.ContainsKey(selfPlayerId)) ? null : TeamPlayerMap[selfPlayerId]?.GetCurrentGroup()?.GetCurrentRole());
			instance.Warn((ELogModule)43, (ELogAuthor)49, "刷新出战编队，数据错误，当前玩家找不到可上阵角色", new ReadOnlySpan<(string, object)>(in reference));
			TeamGoBattleFinish();
		}, -1);
	}

	private void ResetCurrentItem(bool needInheritState)
	{
		if (CurrentItem == null)
		{
			return;
		}
		WorldEntity worldEntity = CurrentItem.EntityHandle?.Entity;
		if (worldEntity != null)
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
			{
				if (!needInheritState)
				{
					if (GetTeamPlayerData(CreatureModel.Instance.GetPlayerId())?.IsRoleOnStageWithoutControl(CurrentItem.GetCreatureDataId()) != true)
					{
						((Entity)worldEntity).DisableByKey((EEntityDisableKey)1, true);
						((Entity)worldEntity).GetComponent<RoleTeamComponent>()?.SetTeamTag(ETeamState.UnderStage);
					}
					CurrentItem = null;
				}
				return;
			}
		}
		CurrentItem = null;
	}

	private void TeamGoBattleFinish()
	{
		if (SeamlessUpdateTeamStartTime > 0 && TeamGoBattleStartTime > SeamlessUpdateTeamStartTime)
		{
			FinishSeamlessUpdateTeam();
		}
		WaitTask = null;
		IsTeamReady = true;
		LoadTeamPromise?.SetResult(value: true);
		LoadTeamPromise = null;
		NotifyTeamChange();
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "刷新出战编队，结束", default(ReadOnlySpan<(string, object)>));
	}

	private void NotifyTeamChange()
	{
		ETeamGroupType? currentGroupType = CurrentGroupType;
		if (!currentGroupType.HasValue || Array.IndexOf(SceneTeamDefine.innerGroupType, currentGroupType.Value) >= 0)
		{
			return;
		}
		if (!GameModeModel.Instance.IsMulti && currentGroupType == ETeamGroupType.Battle)
		{
			int[] array = LastRoleIdList ?? new int[0];
			List<int> list = new List<int>();
			foreach (SceneTeamItem teamNormalRoleItem in GetTeamNormalRoleItems())
			{
				list.Add(teamNormalRoleItem.GetConfigId);
			}
			for (int i = 0; i < 4; i++)
			{
				int num = ((i < array.Length) ? array[i] : 0);
				int num2 = ((i < list.Count) ? list[i] : 0);
				if (num != num2)
				{
					if (num > 0)
					{
						EventSystem.Instance.Emit(EEventName.RedDotRoleChange, num);
					}
					if (num2 > 0)
					{
						EventSystem.Instance.Emit(EEventName.RedDotRoleChange, num2);
					}
				}
			}
			LastRoleIdList = list.ToArray();
		}
		EventSystem.Instance.Emit(EEventName.OnUpdateSceneTeam);
		if (GlobalData.GameInstance != null)
		{
			GlobalData.BpEventManager.当编队更新时.Broadcast();
		}
	}

	public void OnAddEntity(EntityHandle handle)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.IsMulti)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if ((int)component.GetEntityType() != 0)
		{
			return;
		}
		long creatureDataId = component.GetCreatureDataId();
		CreatureModel instance = CreatureModel.Instance;
		foreach (SceneTeamItem teamItem in GetTeamItems())
		{
			if (creatureDataId == teamItem.GetCreatureDataId())
			{
				WorldEntity worldEntity = instance.GetEntity(creatureDataId)?.Entity;
				bool? flag = instance.GetScenePlayerData(teamItem.GetPlayerId())?.IsRemoteSceneLoading();
				if (worldEntity != null && flag == true)
				{
					((Entity)worldEntity).DisableByKey((EEntityDisableKey)1, true);
				}
			}
		}
		if (!Instance.IsTeamReady)
		{
			return;
		}
		foreach (SceneTeamItem teamItem2 in TeamItems)
		{
			if (teamItem2.GetCreatureDataId() == creatureDataId)
			{
				Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "更新联机场景队伍", default(ReadOnlySpan<(string, object)>));
				teamItem2.UpdateEntityHandle();
				NotifyTeamChange();
				break;
			}
		}
	}

	public void OnRemoveEntity(EntityHandle handle)
	{
		WorldEntity entity = handle.Entity;
		long creatureDataId = ((Entity)entity).GetComponent<CreatureDataComponent>().GetCreatureDataId();
		PreloadEntitySet.Remove(creatureDataId);
		if (handle.Id == GetCurrentEntity?.Id)
		{
			LastEntityIsOnGround = ((Entity)entity).GetComponent<BaseUnifiedStateComponent>().PositionState == ECharPositionState.Ground;
			if (!GameModeModel.Instance.IsMulti)
			{
				RefreshLastTransform();
			}
			MarkTeamNotReady();
		}
	}

	private void MarkTeamNotReady()
	{
		IsTeamReady = false;
		if (LoadTeamPromise == null)
		{
			LoadTeamPromise = new GameModePromise();
		}
	}

	public void AddPreloadEntity(long creatureDataId)
	{
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "添加预加载角色实体", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
		PreloadEntitySet.Add(creatureDataId);
	}

	public (long, EntityHandle)? GetPreloadEntityData(int roleId)
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		foreach (long item in PreloadEntitySet)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item);
			WorldEntity worldEntity = entity?.Entity;
			if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
			if (component != null && component.GetPlayerId() == playerId)
			{
				int roleId2 = component.GetRoleId();
				if (IsRoleMatch(roleId2, roleId))
				{
					return (item, entity);
				}
			}
		}
		return null;
	}

	private bool IsRoleMatch(int realRoleId, int targetRoleId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (realRoleId == targetRoleId)
		{
			return true;
		}
		if (realRoleId > 100000)
		{
			Nullable config = ConfigTrialRoleInfoById.GetConfig(realRoleId, true);
			if (config.HasValue)
			{
				TrialRoleInfo valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.GroupId == targetRoleId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int GetTeamPlayerSize()
	{
		return PlayerIdSet.Count;
	}

	public SceneTeamItem? GetTeamItem(long param, IGetTeamItemOptions options)
	{
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (IsItemMatch(teamItem, param, options))
			{
				return teamItem;
			}
		}
		return null;
	}

	private bool IsItemMatch(SceneTeamItem item, long param, IGetTeamItemOptions options)
	{
		if (options.OnlyMyRole == true && !item.IsMyRole())
		{
			return false;
		}
		if (options.IsControl == true && !item.IsControl())
		{
			return false;
		}
		if (options.IncludeMecha == false && item.IsMecha())
		{
			return false;
		}
		if (options.OwnerPlayerId.HasValue && options.OwnerPlayerId != item.GetPlayerId())
		{
			return false;
		}
		return options.ParamType switch
		{
			ETeamParamType.ConfigId => item.GetConfigId == param, 
			ETeamParamType.EntityId => item.EntityHandle?.Id == param, 
			ETeamParamType.PlayerId => item.GetPlayerId() == param, 
			ETeamParamType.CreatureDataId => item.GetCreatureDataId() == param, 
			_ => false, 
		};
	}

	public List<EntityHandle> GetAllGroupEntities(int playerId)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (sceneTeamPlayer == null)
		{
			return list;
		}
		CreatureModel instance = CreatureModel.Instance;
		foreach (SceneTeamGroup group in sceneTeamPlayer.GetGroupList())
		{
			foreach (SceneTeamRole role in group.GetRoleList())
			{
				EntityHandle entity = instance.GetEntity(role.CreatureDataId);
				if (entity != null && entity.IsInit)
				{
					list.Add(entity);
				}
			}
		}
		return list;
	}

	public EntityHandle? GetTrialRoleByGroupId(int groupId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (groupId == 0)
		{
			return null;
		}
		foreach (SceneTeamItem teamNormalRoleItem in GetTeamNormalRoleItems(onlyMyRole: true))
		{
			Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(teamNormalRoleItem.GetConfigId);
			if (trialRoleConfig.HasValue)
			{
				TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
				if (valueOrDefault.GroupId == groupId)
				{
					return teamNormalRoleItem.EntityHandle;
				}
			}
		}
		return null;
	}

	public SceneTeamPlayer? GetTeamPlayerData(int playerId)
	{
		if (!TeamPlayerMap.ContainsKey(playerId))
		{
			return null;
		}
		return TeamPlayerMap[playerId];
	}

	public bool HasPhantomRole()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		foreach (SceneTeamItem teamItem in GetTeamItems(onlyMyRole: true))
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(teamItem.GetConfigId);
			if (roleConfig.HasValue)
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				if (valueOrDefault.RoleType == 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ChangeRole(long creatureDataId, IChangeRoleParams? @params = null)
	{
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "开始切换角色", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
		SceneTeamItem teamItem = GetTeamItem(creatureDataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId,
			IncludeMecha = true
		});
		if (teamItem == null || !teamItem.IsMyRole())
		{
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "队伍实例不存在或非本机角色", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		bool valueOrDefault = @params?.ForceChangeRole == true;
		if (!teamItem.CanControl(valueOrDefault))
		{
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "角色不允许操控", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		EntityHandle entityHandle = GetCurrentTeamItem?.EntityHandle;
		EntityHandle entityHandle2 = teamItem.EntityHandle;
		if (entityHandle2 == null)
		{
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "角色实体无效", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		WorldEntity? entity = entityHandle2.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null || creatureDataComponent.GetRemoveState())
		{
			Log.Instance.Warn((ELogModule)43, (ELogAuthor)114, "角色实体删除中", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		EventSystem.Instance.Emit(EEventName.OnBeforeUpdateCurrentItem, entityHandle2, entityHandle);
		int? id = PlayerInfoModel.Instance.GetId();
		if (TeamPlayerMap.ContainsKey(id.Value))
		{
			TeamPlayerMap[id.Value].GetCurrentGroup()?.SetCurrentRole(teamItem.GetCreatureDataId());
		}
		CurrentItem = teamItem;
		EventSystem.Instance.Emit(EEventName.OnBeforeChangeRole, entityHandle2, entityHandle);
		WorldEntity? entity2 = entityHandle2.Entity;
		RoleTagComponent roleTagComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<RoleTagComponent>() : null);
		WorldEntity? entity3 = entityHandle2.Entity;
		bool flag = (entity3 == null || !((Entity)entity3).Active) && (roleTagComponent == null || !roleTagComponent.HasAnyTag((IEnumerable<int>)new int[2]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]
		}));
		if (creatureDataComponent != null && creatureDataComponent.IsMecha())
		{
			flag = flag || ShouldRefreshMechaPosition(entityHandle, entityHandle2);
		}
		bool valueOrDefault2 = @params?.UseGoBattleSkill == true;
		double valueOrDefault3 = (@params?.CoolDown).GetValueOrDefault();
		bool valueOrDefault4 = @params?.GoDownWaitSkillEnd == true;
		bool allowRefreshTransform = @params?.AllowRefreshTransform ?? flag;
		bool forceInheritTransform = @params?.ForceInheritTransform ?? true;
		bool valueOrDefault5 = @params?.AiPossessWhenGoDown == true;
		RoleTeamComponent.OnChangeRole(entityHandle, entityHandle2, valueOrDefault2, valueOrDefault3, valueOrDefault4, allowRefreshTransform, forceInheritTransform, valueOrDefault5);
		SwitchMechaDriver(entityHandle2, entityHandle, (@params?.MechaDriverPoly).GetValueOrDefault());
		if (entityHandle != null)
		{
			EventSystem.Instance.Emit(EEventName.OnRoleGoDown, entityHandle.Id);
		}
		EventSystem.Instance.Emit(EEventName.OnChangeRole, entityHandle2, entityHandle);
	}

	private bool ShouldRefreshMechaPosition(EntityHandle? lastEntity, EntityHandle? newEntity)
	{
		if (lastEntity == null || !lastEntity.Valid || newEntity == null || !newEntity.Valid)
		{
			return true;
		}
		CharacterActorComponent component = ((Entity)lastEntity.Entity).GetComponent<CharacterActorComponent>();
		CharacterActorComponent component2 = ((Entity)newEntity.Entity).GetComponent<CharacterActorComponent>();
		double num = MathUtils.Instance.VectorDistanceSquared((IVector)(object)component.ActorLocationProxy, (IVector)(object)component2.ActorLocationProxy);
		float num2 = ConfigCommonParamById.GetFloatConfig("MechaRefreshPosDistance") ?? 2500f;
		if (num > (double)(num2 * num2))
		{
			return true;
		}
		return false;
	}

	public void SwitchMechaDriver(EntityHandle goBattle, EntityHandle? goDown, EMechaDriverUpdatePoly method)
	{
		switch (method)
		{
		case EMechaDriverUpdatePoly.UseGoBattle:
			CharacterUtils.SetMechaDriver(goBattle.CreatureDataId);
			break;
		case EMechaDriverUpdatePoly.UseGoDown:
			if (goDown != null)
			{
				CharacterUtils.SetMechaDriver(goDown.CreatureDataId);
			}
			break;
		case EMechaDriverUpdatePoly.Restore:
			CharacterUtils.RestoreMechaDriver();
			break;
		case EMechaDriverUpdatePoly.Clear:
			CharacterUtils.ClearMechaDriver();
			break;
		case EMechaDriverUpdatePoly.Keep:
			break;
		}
	}

	public void OtherPlayerChangeRole(int playerId, long newCreatureDataId)
	{
		if (TeamPlayerMap.ContainsKey(playerId))
		{
			TeamPlayerMap[playerId].GetCurrentGroup()?.SetCurrentRole(newCreatureDataId);
		}
	}

	public bool SetGroupCurrentRole(int playerId, ETeamGroupType groupType, int roleId)
	{
		SceneTeamPlayer sceneTeamPlayer = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		SceneTeamGroup sceneTeamGroup = sceneTeamPlayer?.GetGroup(groupType);
		if (sceneTeamPlayer == null || sceneTeamGroup == null)
		{
			return false;
		}
		SceneTeamRole currentRole = sceneTeamGroup.GetCurrentRole();
		if (!sceneTeamGroup.SetCurrentRoleByRoleId(roleId))
		{
			return false;
		}
		if (currentRole != sceneTeamGroup.GetCurrentRole())
		{
			sceneTeamPlayer.RefreshEntityEnable();
		}
		return true;
	}

	public bool IsCurrentGroup(int playerId, ETeamGroupType groupType)
	{
		SceneTeamPlayer obj = (TeamPlayerMap.ContainsKey(playerId) ? TeamPlayerMap[playerId] : null);
		if (obj == null)
		{
			return false;
		}
		return obj.GetCurrentGroupType() == groupType;
	}

	public void RefreshLastTransform()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			AActor actor = CharacterController.Instance.GetActor(getCurrentEntity);
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				FTransformDouble value = actor.D_GetTransform();
				LastTransform = value;
			}
		}
	}

	public void SetLastTransform(Nullable transform)
	{
		LastTransform = transform;
	}

	public Nullable GetSpawnTransform()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		Nullable lastTransform = LastTransform;
		if (lastTransform.HasValue)
		{
			return lastTransform;
		}
		EntityHandle getCurrentEntity = GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			return ((AActor)((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>().Actor).D_GetTransform();
		}
		UWorld world = GlobalData.World;
		if (world != null)
		{
			Nullable val = null;
			Nullable val2 = null;
			switch (UiBlueprintFunctionLibrary.TestSceneLoadBornMode())
			{
			case EBornMode.PlayLocationCurrentCameraLocation:
			{
				val = UiBlueprintFunctionLibrary.TempLocation.ToUeVector(false);
				FRotator value = UiBlueprintFunctionLibrary.TempRotator.ToUeRotator();
				value.Roll = 0f;
				value.Pitch = 0f;
				val2 = value;
				break;
			}
			case EBornMode.PlayLocationDefaultPlayerStart:
			{
				TArray<AActor> val3 = new TArray<AActor>();
				UGameplayStatics.GetAllActorsOfClass((UObject)(object)world, TSubclassOf<AActor>.op_Implicit(APlayerStart.StaticClass()), ref val3);
				FTransformDouble val4 = val3.Get(0).D_GetTransform();
				val = val4.GetLocation();
				val2 = val4.Rotator();
				break;
			}
			}
			return UKismetMathLibrary.MakeTransformDouble(val.Value, val2.Value, new FVector(1f, 1f, 1f));
		}
		return null;
	}

	public double GetChangeRoleCooldown()
	{
		return ChangeRoleCooldown;
	}

	public void ResetChangeRoleCooldown()
	{
		ChangeRoleCooldown = DefaultChangeRoleCooldown;
	}

	public void UpdateChangeRoleCooldown(float time)
	{
		ChangeRoleCooldown = time;
	}

	public void RoleDeathEnded(int entityId)
	{
		Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "开始执行队伍角色死亡逻辑", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
		SceneTeamItem teamItem = GetTeamItem(entityId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.EntityId,
			IncludeMecha = true
		});
		WorldEntity worldEntity = teamItem?.EntityHandle?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "无法获取死亡角色Entity", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ETeamGroupType groupType = teamItem.GetGroupType();
		int playerId = teamItem.GetPlayerId();
		SceneTeamGroup sceneTeamGroup = ((!TeamPlayerMap.ContainsKey(playerId)) ? null : TeamPlayerMap[playerId]?.GetCurrentGroup());
		if (sceneTeamGroup == null || groupType != sceneTeamGroup.GetGroupType())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DeadGroupType", groupType);
			buffer[1] = ("CurrentGroupType", sceneTeamGroup?.GetGroupType());
			instance.Info((ELogModule)43, (ELogAuthor)49, "死亡角色非玩家当前编队", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (sceneTeamGroup.GetLivingState() == ETeamLivingState.Dead || teamItem.IsAutoRole())
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "隐藏死亡角色", default(ReadOnlySpan<(string, object)>));
			((Entity)worldEntity).DisableByKey((EEntityDisableKey)1, true);
			return;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component == null || !component.IsAutonomousProxy)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "非逻辑主控死亡不进行切人", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoleTeamComponent component2 = ((Entity)worldEntity).GetComponent<RoleTeamComponent>();
		if (component2 != null && component2.GetTeamState() == ETeamState.OnStageWithAi)
		{
			((Entity)worldEntity).GetComponent<CharacterAiComponent>()?.SetAiEnableByPlayerControl(enable: false);
			component2?.OnGoDownAction();
			return;
		}
		SceneTeamItem getCurrentTeamItem = GetCurrentTeamItem;
		if (getCurrentTeamItem == null)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "死亡时编队无当前角色", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!getCurrentTeamItem.IsDead())
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "当前角色未死亡", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long? num = FindDeadReplaceRole(teamItem);
		if (num.HasValue && num.Value != 0L)
		{
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "前台角色死亡进行切人", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)num)));
			RequestChangeRoleParams requestChangeRoleParams = new RequestChangeRoleParams
			{
				GoBattleInvincible = true
			};
			SceneTeamController.Instance.RequestChangeRole(num.Value, requestChangeRoleParams);
		}
	}

	protected long? FindDeadReplaceRole(SceneTeamItem deadItem)
	{
		if (deadItem.IsMecha())
		{
			long mechaDriver = CharacterUtils.GetMechaDriver();
			SceneTeamItem teamItem = GetTeamItem(mechaDriver, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.CreatureDataId
			});
			if (teamItem != null && teamItem.CanControl())
			{
				return mechaDriver;
			}
		}
		return FindFirstItemCanGoBattle();
	}

	public long? FindFirstItemCanGoBattle()
	{
		foreach (SceneTeamItem teamNormalRoleItem in GetTeamNormalRoleItems(onlyMyRole: true))
		{
			if (teamNormalRoleItem.CanControl())
			{
				return teamNormalRoleItem.GetCreatureDataId();
			}
		}
		return null;
	}

	public ETeamLivingState GetCurrentGroupLivingState(int playerId)
	{
		return ((!TeamPlayerMap.ContainsKey(playerId)) ? null : TeamPlayerMap[playerId]?.GetCurrentGroup())?.GetLivingState() ?? ETeamLivingState.Unknown;
	}

	public ETeamLivingState GetGroupLivingState(int playerId, ETeamGroupType groupType)
	{
		return ((!TeamPlayerMap.ContainsKey(playerId)) ? null : TeamPlayerMap[playerId]?.GetGroup(groupType))?.GetLivingState() ?? ETeamLivingState.Unknown;
	}

	public void InitializeOfflineSceneTeam(int aConfigId, int bConfigId, int cConfigId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		if ((int)TEnumAsByte<EKuroNetMode>.op_Implicit(AActor.GetKuroNetMode()) == 1)
		{
			return;
		}
		long[] array = new long[3]
		{
			CreatureController.Instance.GenUniqueId(),
			CreatureController.Instance.GenUniqueId(),
			CreatureController.Instance.GenUniqueId()
		};
		int num = 100003;
		int[] array2 = new int[3]
		{
			(aConfigId > 0) ? aConfigId : num,
			(bConfigId > 0) ? bConfigId : num,
			(cConfigId > 0) ? cConfigId : num
		};
		Nullable spawnTransform = GetSpawnTransform();
		if (!spawnTransform.HasValue)
		{
			Log.Instance.Error((ELogModule)43, (ELogAuthor)49, "初始化失败队伍失败，GetSpawnTransform为空\ufffd\ufffd\ufffd", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<SceneTeamRole> groupRoleList = new List<SceneTeamRole>();
		int loadCount;
		int num2 = (loadCount = array2.Length);
		for (int i = 1; i <= num2; i++)
		{
			long num3 = array[i - 1];
			int playerId = CreatureModel.Instance.GetPlayerId();
			int roleId = array2[i - 1];
			EntityPb val = EntityPb.Create();
			val.Id = MathUtils.Instance.NumberToLong(num3);
			FTransformDouble value = spawnTransform.Value;
			val.Pos = WorldGlobal.ToTsVector(value.GetLocation());
			value = spawnTransform.Value;
			FQuat rotation = value.GetRotation();
			val.Rot = WorldGlobal.ToTsRotator(rotation.Rotator());
			val.IsVisible = true;
			val.PlayerId = CreatureModel.Instance.GetPlayerId();
			val.EntityType = 0;
			val.ConfigType = (EntityConfigType)3;
			val.ConfigId = array2[i - 1];
			EntityHandle entityHandle = CreatureController.Instance.CreateEntity(val, "InitializeOfflineSceneTeam");
			SceneTeamRole sceneTeamRole = new SceneTeamRole();
			sceneTeamRole.CreatureDataId = num3;
			sceneTeamRole.RoleId = roleId;
			groupRoleList.Add(sceneTeamRole);
			CreatureController.Instance.LoadEntityAsync(entityHandle, (ELoadResultType result) =>
			{
				if (result != ELoadResultType.None)
				{
					int num4 = loadCount;
					loadCount = num4 - 1;
					WorldEntity worldEntity = entityHandle?.Entity;
					if (worldEntity != null)
					{
						((Entity)worldEntity).CheckGetComponent<RoleTeamComponent>()?.SetTeamTag(ETeamState.UnderStage);
						((Entity)worldEntity).DisableByKey((EEntityDisableKey)1, true);
					}
					if (loadCount == 0)
					{
						UpdateGroupParams updateGroupParams = new UpdateGroupParams
						{
							GroupType = ETeamGroupType.Battle,
							GroupRoleList = groupRoleList,
							CurrentRoleId = groupRoleList[0].RoleId
						};
						UpdateGroupData(playerId, updateGroupParams);
						SwitchGroup(playerId, ETeamGroupType.Battle);
					}
				}
			});
		}
	}

	private void InitAiRoleRangeDistSquared()
	{
		float num = ConfigCommonParamById.GetFloatConfig("AiRoleOutOfRangeDisableDistance") ?? 35f;
		float num2 = Math.Min(ConfigCommonParamById.GetFloatConfig("AiRoleOutOfRangeEnableDistance") ?? 30f, num);
		double num3 = num * 100f;
		double num4 = num2 * 100f;
		AiRoleRangeDisableDistSquared = num3 * num3;
		AiRoleRangeEnableDistSquared = num4 * num4;
	}

	private void ClearAiRoleRangeData()
	{
		ForceGoDownByOnlineCreatureDataIds.Clear();
		OutOfRangeDisabledEntityIds.Clear();
		OutOfRangeReleaseBuffer.Clear();
	}

	public int GetTeamNormalRoleLength()
	{
		if (TeamLength >= 0)
		{
			return TeamLength;
		}
		int num = 0;
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (teamItem.IsNormalRole())
			{
				num++;
			}
		}
		TeamLength = num;
		return TeamLength;
	}

	public List<SceneTeamItem> GetTeamNormalRoleItems(bool onlyMyRole = false)
	{
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if ((!onlyMyRole || teamItem.IsMyRole()) && teamItem.IsNormalRole())
			{
				list.Add(teamItem);
			}
		}
		return list;
	}

	public List<SceneTeamItem> GetTeamNormalRoleItemsByPlayer(int playerId)
	{
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (teamItem.IsNormalRole() && teamItem.GetPlayerId() == playerId)
			{
				list.Add(teamItem);
			}
		}
		return list;
	}

	public List<int> GetTeamNormalRoleConfigIdList(bool onlyMyRole = false, bool getBaseRoleId = false)
	{
		List<int> list = new List<int>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if ((!onlyMyRole || teamItem.IsMyRole()) && teamItem.IsNormalRole())
			{
				if (!getBaseRoleId)
				{
					list.Add(teamItem.GetConfigId);
				}
				else
				{
					list.Add(RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId));
				}
			}
		}
		return list;
	}

	public List<EntityHandle> GetTeamNormalRoleEntities(bool onlyMyRole = false)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if ((!onlyMyRole || teamItem.IsMyRole()) && teamItem.IsNormalRole())
			{
				EntityHandle entityHandle = teamItem.EntityHandle;
				if (entityHandle != null)
				{
					list.Add(entityHandle);
				}
			}
		}
		return list;
	}

	public bool IsAllNormalRoleDid()
	{
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (teamItem.IsNormalRole() && !teamItem.IsDead())
			{
				return false;
			}
		}
		return true;
	}

	public List<SceneTeamItem> GetTeamNormalRoleItemsInRange(Vector location, float distance)
	{
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		float num = distance * distance;
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (teamItem.EntityHandle?.Entity != null && teamItem.IsNormalRole())
			{
				Vector val = CreatureModel.Instance.GetScenePlayerData(teamItem.GetPlayerId())?.GetLocation();
				if (val != null && Vector.DistSquared(location, val) <= (double)num)
				{
					list.Add(teamItem);
				}
			}
		}
		return list;
	}

	public int GetTeamLength()
	{
		return TeamItems.Count;
	}

	public List<SceneTeamItem> GetTeamItems(bool onlyMyRole = false)
	{
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (!onlyMyRole || teamItem.IsMyRole())
			{
				list.Add(teamItem);
			}
		}
		return list;
	}

	public List<SceneTeamItem> GetTeamItemsByPlayer(int playerId)
	{
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (teamItem.GetPlayerId() == playerId)
			{
				list.Add(teamItem);
			}
		}
		return list;
	}

	public List<int> GetTeamRoleConfigIdList(bool onlyMyRole = false, bool getBaseRoleId = false)
	{
		List<int> list = new List<int>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (!onlyMyRole || teamItem.IsMyRole())
			{
				if (!getBaseRoleId)
				{
					list.Add(teamItem.GetConfigId);
				}
				else
				{
					list.Add(RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId));
				}
			}
		}
		return list;
	}

	public List<EntityHandle> GetTeamEntities(bool onlyMyRole = false)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (!onlyMyRole || teamItem.IsMyRole())
			{
				EntityHandle entityHandle = teamItem.EntityHandle;
				if (entityHandle != null)
				{
					list.Add(entityHandle);
				}
			}
		}
		return list;
	}

	public List<SceneTeamItem> GetTeamItemsInRange(Vector location, float distance)
	{
		List<SceneTeamItem> list = new List<SceneTeamItem>();
		float num = distance * distance;
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (teamItem.EntityHandle?.Entity != null)
			{
				Vector val = CreatureModel.Instance.GetScenePlayerData(teamItem.GetPlayerId())?.GetLocation();
				if (val != null && Vector.DistSquared(location, val) <= (double)num)
				{
					list.Add(teamItem);
				}
			}
		}
		return list;
	}

	public bool IsAllDid()
	{
		foreach (SceneTeamItem teamItem in TeamItems)
		{
			if (!teamItem.IsDead())
			{
				return false;
			}
		}
		return true;
	}

	public static SceneTeamModel GetOrCreateInstance()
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
		_Instance = new SceneTeamModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneTeamModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
