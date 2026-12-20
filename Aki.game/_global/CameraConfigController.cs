using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraConfigController : CameraControllerBase
{
	private const int DEFAULT_MAX_FADE_TIME = 10;

	private static readonly int NoAimGameplayTag = GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.禁止瞄准模式"];

	private TArray<SCameraConfig>? ConfigsCache;

	private CameraConfig? DefaultConfig;

	private CameraConfig? FightConfig;

	private readonly Dictionary<int, CameraConfig> SubConfigs = new Dictionary<int, CameraConfig>();

	private readonly Dictionary<int, CameraConfig> FocusConfigs = new Dictionary<int, CameraConfig>();

	private readonly Dictionary<int, CameraConfig> AccompanyConfigs = new Dictionary<int, CameraConfig>();

	private readonly HashSet<int> CurrentSubTagSet = new HashSet<int>();

	private readonly HashSet<int> CurrentFocusTagSet = new HashSet<int>();

	private readonly HashSet<int> CurrentAccompanyTagSet = new HashSet<int>();

	private readonly Comparison<CameraConfig> CameraConfigCompare = (CameraConfig a, CameraConfig b) => a.Priority - b.Priority;

	private readonly RbTree<CameraConfig> CurrentConfigList;

	private readonly Dictionary<UDataTable, DtCameraConfig> CharacterCameraConfigs = new Dictionary<UDataTable, DtCameraConfig>();

	public readonly Dictionary<EAdjustPlayerCamera, int?> AdjustCameraTagMap = new Dictionary<EAdjustPlayerCamera, int?>();

	public readonly HashSet<EntityHandle> AdjustCameraEntityHandleSet = new HashSet<EntityHandle>();

	private bool IsFighting;

	private EntityHandle? SelfCharacterEntityInternal;

	private EntityHandle? FloatCharacterEntityInternal;

	private Entity? FocusTarget;

	private string FocusTargetSocketName = "";

	private bool IsUniqueFade;

	private bool FadeInTriggered;

	private float ConfigFadeInDuration = 10f;

	private CurveBase? ConfigFadeInCurve;

	private bool FadeOutTriggered;

	private float ConfigFadeOutDuration = 10f;

	private CurveBase? ConfigFadeOutCurve;

	public bool AutoCamera = true;

	public bool AdjustCamera = true;

	public bool ModifyCamera = true;

	public bool FocusCamera = true;

	public bool SidestepCamera = true;

	public bool ClimbCamera = true;

	public bool DiveCamera = true;

	private bool HasChangedConfig = true;

	public Dictionary<CameraConfig, Dictionary<string, (float Value, bool IsEffect)>>? DebugSubCameraModifications;

	protected EntityHandle? SelfCharacterEntity
	{
		get
		{
			return SelfCharacterEntityInternal;
		}
		set
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			if (SelfCharacterEntityInternal == value)
			{
				return;
			}
			Log.Instance.CheckDebug();
			EntityHandle? selfCharacterEntityInternal = SelfCharacterEntityInternal;
			if (selfCharacterEntityInternal != null && selfCharacterEntityInternal.Valid)
			{
				BaseTagComponent component = ((Entity)SelfCharacterEntityInternal.Entity).GetComponent<BaseTagComponent>();
				if (component != null && ((EntityComponent)component).Valid)
				{
					foreach (CameraConfig value2 in SubConfigs.Values)
					{
						component.RemoveTagAddOrRemoveListener(GameplayTagExtensions.TagId(value2.Tag.Value), OnSubTagChanged);
					}
				}
			}
			if (value != null && value.Valid)
			{
				BaseTagComponent component2 = ((Entity)value.Entity).GetComponent<BaseTagComponent>();
				if (component2 != null && ((EntityComponent)component2).Valid)
				{
					foreach (CameraConfig value3 in SubConfigs.Values)
					{
						component2.AddTagAddOrRemoveListener(GameplayTagExtensions.TagId(value3.Tag.Value), OnSubTagChanged);
					}
				}
			}
			SelfCharacterEntityInternal = value;
			UpdateTargetConfig();
		}
	}

	protected EntityHandle? FloatCharacterEntity
	{
		get
		{
			return FloatCharacterEntityInternal;
		}
		set
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			if (FloatCharacterEntityInternal == value)
			{
				return;
			}
			Log.Instance.CheckDebug();
			EntityHandle? floatCharacterEntityInternal = FloatCharacterEntityInternal;
			if (floatCharacterEntityInternal != null && floatCharacterEntityInternal.Valid)
			{
				BaseTagComponent component = ((Entity)FloatCharacterEntityInternal.Entity).GetComponent<BaseTagComponent>();
				if (component != null && ((EntityComponent)component).Valid)
				{
					foreach (CameraConfig value2 in AccompanyConfigs.Values)
					{
						component.RemoveTagAddOrRemoveListener(GameplayTagExtensions.TagId(value2.Tag.Value), OnAccompanyTagChanged);
					}
				}
			}
			if (value != null && value.Valid)
			{
				BaseTagComponent component2 = ((Entity)value.Entity).GetComponent<BaseTagComponent>();
				if (component2 != null && ((EntityComponent)component2).Valid)
				{
					foreach (CameraConfig value3 in AccompanyConfigs.Values)
					{
						component2.AddTagAddOrRemoveListener(GameplayTagExtensions.TagId(value3.Tag.Value), OnAccompanyTagChanged);
					}
				}
			}
			FloatCharacterEntityInternal = value;
			UpdateAccompanyTargetConfig();
		}
	}

	private static Dictionary<int, float> ToIntConfig(Dictionary<EFightCameraDefault, float> source)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>(source.Count);
		foreach (var (eFightCameraDefault2, value) in source)
		{
			dictionary[Convert.ToInt32(eFightCameraDefault2)] = value;
		}
		return dictionary;
	}

	public CameraConfig GetDefaultConfig()
	{
		return DefaultConfig;
	}

	private void OnSubTagChanged(int gameplayTagId, bool tagExist)
	{
		CameraConfig value2;
		if (tagExist)
		{
			if (!CurrentSubTagSet.Contains(gameplayTagId) && SubConfigs.TryGetValue(gameplayTagId, out CameraConfig value))
			{
				CurrentConfigList.Insert(value);
				CurrentSubTagSet.Add(gameplayTagId);
				UpdateFadeInConfig(value);
				Log.Instance.CheckDebug();
			}
		}
		else if (SubConfigs.TryGetValue(gameplayTagId, out value2) && CurrentSubTagSet.Contains(gameplayTagId) && !Camera.ContainsTag(gameplayTagId))
		{
			CurrentConfigList.Remove(value2);
			CurrentSubTagSet.Remove(gameplayTagId);
			UpdateFadeOutConfig(value2);
			Log.Instance.CheckDebug();
		}
	}

	private void OnAccompanyTagChanged(int gameplayTagId, bool tagExist)
	{
		CameraConfig value2;
		if (tagExist)
		{
			if (!CurrentAccompanyTagSet.Contains(gameplayTagId) && AccompanyConfigs.TryGetValue(gameplayTagId, out CameraConfig value))
			{
				CurrentConfigList.Insert(value);
				CurrentAccompanyTagSet.Add(gameplayTagId);
				UpdateFadeInConfig(value);
				Log.Instance.CheckDebug();
			}
		}
		else if (AccompanyConfigs.TryGetValue(gameplayTagId, out value2) && CurrentAccompanyTagSet.Contains(gameplayTagId) && !Camera.AccompanyContainsTag(gameplayTagId))
		{
			CurrentConfigList.Remove(value2);
			CurrentAccompanyTagSet.Remove(gameplayTagId);
			UpdateFadeOutConfig(value2);
			Log.Instance.CheckDebug();
		}
	}

	protected void UpdateFocusTargetAndSocket(Entity? newTarget, string newSocket)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (FocusTarget == newTarget)
		{
			if (FocusTargetSocketName != newSocket)
			{
				flag = true;
			}
		}
		else
		{
			Entity? focusTarget = FocusTarget;
			if (focusTarget != null && ((ObjectBase)focusTarget).Valid)
			{
				BaseTagComponent component = FocusTarget.GetComponent<BaseTagComponent>();
				if (component != null && ((EntityComponent)component).Valid)
				{
					foreach (CameraConfig value in FocusConfigs.Values)
					{
						component.RemoveTagAddOrRemoveListener(GameplayTagExtensions.TagId(value.Tag.Value), OnFocusTagChanged);
					}
				}
			}
			if (newTarget != null && ((ObjectBase)newTarget).Valid)
			{
				BaseTagComponent component2 = newTarget.GetComponent<BaseTagComponent>();
				if (component2 != null && ((EntityComponent)component2).Valid)
				{
					foreach (CameraConfig value2 in FocusConfigs.Values)
					{
						component2.AddTagAddOrRemoveListener(GameplayTagExtensions.TagId(value2.Tag.Value), OnFocusTagChanged);
					}
				}
			}
			flag = true;
		}
		FocusTarget = newTarget;
		FocusTargetSocketName = newSocket;
		if (flag)
		{
			UpdateFocusTargetConfig();
		}
	}

	private void OnFocusTagChanged(int gameplayTagId, bool tagExist)
	{
		CameraConfig value2;
		if (tagExist)
		{
			CameraConfig value;
			if (CurrentFocusTagSet.Contains(gameplayTagId))
			{
				Log.Instance.Warn((ELogModule)28, (ELogAuthor)58, "Got config before Tag", new ReadOnlySpan<(string, object)>(("Tag", (object)GameplayTagUtils.GetNameByTagId(gameplayTagId))));
			}
			else if (FocusConfigs.TryGetValue(gameplayTagId, out value) && value.LockOnParts.Length == 0)
			{
				CurrentConfigList.Insert(value);
				CurrentFocusTagSet.Add(gameplayTagId);
				UpdateFadeInConfig(value);
			}
		}
		else if (CurrentFocusTagSet.Contains(gameplayTagId) && FocusConfigs.TryGetValue(gameplayTagId, out value2))
		{
			CurrentConfigList.Remove(value2);
			UpdateFadeOutConfig(value2);
			CurrentFocusTagSet.Remove(gameplayTagId);
		}
	}

	protected override void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (AdjustCameraTagMap.Count <= 0)
		{
			return;
		}
		foreach (var (adjustPlayerCamera, extraTagId) in AdjustCameraTagMap)
		{
			EnableHookConfig(adjustPlayerCamera, extraTagId);
		}
	}

	private void OnCameraCharacterChanged(EntityHandle? newEntity, string cameraName)
	{
		if (!(cameraName != CameraModel?.CameraName))
		{
			SelfCharacterEntity = newEntity;
		}
	}

	private void OnFollowShooterPossessed(EntityHandle follower)
	{
		FloatCharacterEntity = follower;
	}

	private void OnFollowShooterUnPossessed()
	{
		FloatCharacterEntity = null;
	}

	public CameraConfigController(FightCameraLogicComponent camera)
		: base(camera)
	{
		CurrentConfigList = new RbTree<CameraConfig>(CameraConfigCompare);
		LoadConfig();
	}

	public override string Name()
	{
		return "ConfigController";
	}

	public override void OnStart()
	{
		base.OnStart();
		EventSystem.Instance.Add<EntityHandle, string>(EEventName.CameraCharacterChanged, OnCameraCharacterChanged);
		EventSystem.Instance.Add<EntityHandle>(EEventName.OnPlayerFollowerPossessed, OnFollowShooterPossessed);
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerUnPossessed, (Action)OnFollowShooterUnPossessed);
	}

	protected override void UpdateInternal(float deltaTime)
	{
		UpdateConfig();
	}

	public void EnableHookConfig(EAdjustPlayerCamera adjustPlayerCamera, int? extraTagId = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		int tagIdByName = GameplayTagUtils.GetTagIdByName(EAdjustPlayerCameraExtensions.ToEnumString(adjustPlayerCamera));
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			if (!teamEntity.Valid)
			{
				continue;
			}
			BaseTagComponent component = ((Entity)teamEntity.Entity).GetComponent<BaseTagComponent>();
			if (component != null)
			{
				if (extraTagId.HasValue && !component.HasTag(extraTagId.Value))
				{
					component.AddTag(extraTagId.Value);
				}
				if (component.HasTag(tagIdByName))
				{
					component.RemoveTag(tagIdByName);
				}
				component.AddTag(tagIdByName);
				AdjustCameraEntityHandleSet.Add(teamEntity);
			}
		}
		AdjustCameraTagMap[adjustPlayerCamera] = extraTagId;
	}

	public void DisableHookConfig(float? fadeOutTime = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (fadeOutTime.HasValue)
		{
			EAdjustPlayerCamera[] values = EAdjustPlayerCameraExtensions.GetValues();
			foreach (EAdjustPlayerCamera adjustPlayerCamera in values)
			{
				SetHookConfigFadeOutTime(adjustPlayerCamera, fadeOutTime.Value);
			}
		}
		foreach (EntityHandle item in AdjustCameraEntityHandleSet)
		{
			WorldEntity? entity = item.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null)
			{
				EAdjustPlayerCamera[] values = EAdjustPlayerCameraExtensions.GetValues();
				foreach (EAdjustPlayerCamera val in values)
				{
					baseTagComponent.RemoveTag(GameplayTagUtils.GetTagIdByName(EAdjustPlayerCameraExtensions.ToEnumString(val)));
				}
				baseTagComponent.RemoveTag(NoAimGameplayTag);
			}
		}
		AdjustCameraEntityHandleSet.Clear();
		AdjustCameraTagMap.Clear();
	}

	public void DisableHookConfigByType(EAdjustPlayerCamera adjustPlayerCamera)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		foreach (EntityHandle item in AdjustCameraEntityHandleSet)
		{
			WorldEntity? entity = item.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null)
			{
				baseTagComponent.RemoveTag(GameplayTagUtils.GetTagIdByName(EAdjustPlayerCameraExtensions.ToEnumString(adjustPlayerCamera)));
				baseTagComponent.RemoveTag(NoAimGameplayTag);
			}
		}
		AdjustCameraTagMap.Remove(adjustPlayerCamera);
	}

	public CameraConfig? GetCameraConfigByTag(int hookTagId)
	{
		return SubConfigs.GetValueOrDefault(hookTagId);
	}

	public void LoadConfig()
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		ConfigsCache = CameraController.Instance.GetCameraConfigList();
		SubConfigs.Clear();
		FocusConfigs.Clear();
		AccompanyConfigs.Clear();
		CurrentSubTagSet.Clear();
		CurrentAccompanyTagSet.Clear();
		foreach (DtCameraConfig value in CharacterCameraConfigs.Values)
		{
			value.SubValidKeys.Clear();
			value.FocusValidKeys.Clear();
			value.AccompanyValidKeys.Clear();
		}
		int num = ConfigsCache.Num();
		for (int i = 0; i < num; i++)
		{
			CameraConfig cameraConfig = new CameraConfig(ConfigsCache.Get(i));
			if (!(Info.Instance.IsMobilePlatform() ? cameraConfig.MobileValid : cameraConfig.PcValid))
			{
				continue;
			}
			if (cameraConfig.Type == EFightCameraType.基础镜头)
			{
				DefaultConfig = cameraConfig;
			}
			else if (cameraConfig.Type == EFightCameraType.战斗镜头)
			{
				FightConfig = cameraConfig;
			}
			else if (cameraConfig.Type == EFightCameraType.子镜头)
			{
				if (!cameraConfig.Tag.HasValue || cameraConfig.Tag.Value.TagName == FName.NAME_None)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "初始化镜头配置[DT_CameraConfigs]失败，子镜头没有正确配置Tag", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					SubConfigs[GameplayTagExtensions.TagId(cameraConfig.Tag.Value)] = cameraConfig;
				}
			}
			else if (cameraConfig.Type == EFightCameraType.锁定目标镜头)
			{
				if (cameraConfig.Tag.Value.TagName == FName.NAME_None)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "初始化镜头配置[DT_CameraConfigs]失败，锁定目标镜头没有正确配置Tag", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					FocusConfigs[GameplayTagExtensions.TagId(cameraConfig.Tag.Value)] = cameraConfig;
				}
			}
			else if (cameraConfig.Type == EFightCameraType.伴随目标镜头)
			{
				if (cameraConfig.Tag.Value.TagName == FName.NAME_None)
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "初始化镜头配置[DT_CameraConfigs]失败，伴随目标镜头没有正确配置Tag", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					AccompanyConfigs[GameplayTagExtensions.TagId(cameraConfig.Tag.Value)] = cameraConfig;
				}
			}
		}
		if (DefaultConfig == null || FightConfig == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "初始化镜头配置[DT_CameraConfigs]失败，基础镜头/战斗镜头未配置", default(ReadOnlySpan<(string, object)>));
		}
		foreach (DtCameraConfig value2 in CharacterCameraConfigs.Values)
		{
			value2.SetToConfigs(SubConfigs, FocusConfigs, AccompanyConfigs);
		}
		IsFighting = false;
		CurrentConfigList.Clear();
		CurrentConfigList.Insert(DefaultConfig);
		HasChangedConfig = true;
		UpdateFadeInConfig(DefaultConfig);
		UpdateConfig();
	}

	public void LoadCharacterConfig(UDataTable? dataTable)
	{
		if (dataTable == null)
		{
			return;
		}
		if (!CharacterCameraConfigs.TryGetValue(dataTable, out DtCameraConfig value))
		{
			value = new DtCameraConfig(dataTable);
			value.SetToConfigs(SubConfigs, FocusConfigs, AccompanyConfigs);
			CharacterCameraConfigs[dataTable] = value;
			EntityHandle? selfCharacterEntityInternal = SelfCharacterEntityInternal;
			if (selfCharacterEntityInternal != null && selfCharacterEntityInternal.Valid)
			{
				BaseTagComponent component = ((Entity)SelfCharacterEntityInternal.Entity).GetComponent<BaseTagComponent>();
				if (component != null && ((EntityComponent)component).Valid)
				{
					foreach (int subValidKey in value.SubValidKeys)
					{
						component.AddTagAddOrRemoveListener(subValidKey, OnSubTagChanged);
					}
				}
			}
			Entity? focusTarget = FocusTarget;
			if (focusTarget != null && ((ObjectBase)focusTarget).Valid)
			{
				BaseTagComponent component2 = FocusTarget.GetComponent<BaseTagComponent>();
				if (component2 != null && ((EntityComponent)component2).Valid)
				{
					foreach (int focusValidKey in value.FocusValidKeys)
					{
						component2.AddTagAddOrRemoveListener(focusValidKey, OnFocusTagChanged);
					}
				}
			}
			EntityHandle? floatCharacterEntity = FloatCharacterEntity;
			if (floatCharacterEntity != null && floatCharacterEntity.Valid)
			{
				BaseTagComponent component3 = ((Entity)FloatCharacterEntityInternal.Entity).GetComponent<BaseTagComponent>();
				if (component3 != null && ((EntityComponent)component3).Valid)
				{
					foreach (int accompanyValidKey in value.AccompanyValidKeys)
					{
						component3.AddTagAddOrRemoveListener(accompanyValidKey, OnAccompanyTagChanged);
					}
				}
			}
			if (SelfCharacterEntity != null)
			{
				foreach (int subValidKey2 in value.SubValidKeys)
				{
					if (Camera.ContainsTag(subValidKey2))
					{
						CameraConfig cameraConfig = SubConfigs[subValidKey2];
						CurrentConfigList.Insert(cameraConfig);
						CurrentSubTagSet.Add(subValidKey2);
						UpdateFadeInConfig(cameraConfig);
					}
				}
			}
			if (FocusTarget != null)
			{
				foreach (int focusValidKey2 in value.FocusValidKeys)
				{
					if (Camera.TargetContainsTag(focusValidKey2))
					{
						CameraConfig cameraConfig2 = FocusConfigs[focusValidKey2];
						CurrentConfigList.Insert(cameraConfig2);
						CurrentFocusTagSet.Add(focusValidKey2);
						UpdateFadeInConfig(cameraConfig2);
					}
				}
			}
			if (FloatCharacterEntity != null)
			{
				foreach (int accompanyValidKey2 in value.AccompanyValidKeys)
				{
					if (Camera.AccompanyContainsTag(accompanyValidKey2))
					{
						CameraConfig cameraConfig3 = AccompanyConfigs[accompanyValidKey2];
						CurrentConfigList.Insert(cameraConfig3);
						CurrentAccompanyTagSet.Add(accompanyValidKey2);
						UpdateFadeInConfig(cameraConfig3);
					}
				}
			}
		}
		value.ReferenceCount++;
	}

	public void UnloadCharacterConfig(UDataTable? dataTable)
	{
		if (dataTable == null || !CharacterCameraConfigs.TryGetValue(dataTable, out DtCameraConfig value))
		{
			return;
		}
		value.ReferenceCount--;
		if (value.ReferenceCount != 0)
		{
			return;
		}
		EntityHandle? selfCharacterEntityInternal = SelfCharacterEntityInternal;
		if (selfCharacterEntityInternal != null && selfCharacterEntityInternal.Valid)
		{
			BaseTagComponent component = ((Entity)SelfCharacterEntityInternal.Entity).GetComponent<BaseTagComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				foreach (int subValidKey in value.SubValidKeys)
				{
					component.RemoveTagAddOrRemoveListener(subValidKey, OnSubTagChanged);
				}
			}
		}
		Entity? focusTarget = FocusTarget;
		if (focusTarget != null && ((ObjectBase)focusTarget).Valid)
		{
			BaseTagComponent component2 = FocusTarget.GetComponent<BaseTagComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid)
			{
				foreach (int focusValidKey in value.FocusValidKeys)
				{
					component2.RemoveTagAddOrRemoveListener(focusValidKey, OnFocusTagChanged);
				}
			}
		}
		EntityHandle? floatCharacterEntityInternal = FloatCharacterEntityInternal;
		if (floatCharacterEntityInternal != null && floatCharacterEntityInternal.Valid)
		{
			BaseTagComponent component3 = ((Entity)FloatCharacterEntityInternal.Entity).GetComponent<BaseTagComponent>();
			if (component3 != null && ((EntityComponent)component3).Valid)
			{
				foreach (int accompanyValidKey in value.AccompanyValidKeys)
				{
					component3.RemoveTagAddOrRemoveListener(accompanyValidKey, OnAccompanyTagChanged);
				}
			}
		}
		if (SelfCharacterEntity != null)
		{
			foreach (int subValidKey2 in value.SubValidKeys)
			{
				if (CurrentSubTagSet.Remove(subValidKey2))
				{
					CameraConfig cameraConfig = SubConfigs[subValidKey2];
					CurrentConfigList.Remove(cameraConfig);
					UpdateFadeOutConfig(cameraConfig);
				}
			}
		}
		if (FocusTarget != null)
		{
			foreach (int focusValidKey2 in value.FocusValidKeys)
			{
				if (CurrentFocusTagSet.Remove(focusValidKey2))
				{
					CameraConfig cameraConfig2 = FocusConfigs[focusValidKey2];
					CurrentConfigList.Remove(cameraConfig2);
					UpdateFadeOutConfig(cameraConfig2);
				}
			}
		}
		if (FloatCharacterEntity != null)
		{
			foreach (int accompanyValidKey2 in value.AccompanyValidKeys)
			{
				if (CurrentAccompanyTagSet.Remove(accompanyValidKey2))
				{
					CameraConfig cameraConfig3 = AccompanyConfigs[accompanyValidKey2];
					CurrentConfigList.Remove(cameraConfig3);
					UpdateFadeOutConfig(cameraConfig3);
				}
			}
		}
		value.RemoveFromConfigs(SubConfigs, FocusConfigs, AccompanyConfigs);
		CharacterCameraConfigs.Remove(dataTable);
	}

	public void UpdateConfig()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Camera.Character != null)
		{
			bool flag = UpdateMainFightConfig();
			SelfCharacterEntity = Camera.CharacterEntityHandle;
			object obj;
			if (Camera.TargetEntity == null)
			{
				obj = "";
			}
			else
			{
				ref Nullable targetSocketName = ref Camera.TargetSocketName;
				obj = (targetSocketName.HasValue ? ((object)targetSocketName.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null) ?? "";
			}
			string newSocket = (string)obj;
			UpdateFocusTargetAndSocket((Entity?)(object)Camera.TargetEntity?.Entity, newSocket);
			if (flag | HasChangedConfig)
			{
				ApplyAllConfigs();
			}
			HasChangedConfig = false;
		}
	}

	private bool UpdateMainFightConfig()
	{
		bool flag = Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
		if (flag == IsFighting)
		{
			return false;
		}
		CameraConfig cameraConfig = (IsFighting ? FightConfig : DefaultConfig);
		CameraConfig cameraConfig2 = (flag ? FightConfig : DefaultConfig);
		CurrentConfigList.Remove(cameraConfig);
		CurrentConfigList.Insert(cameraConfig2);
		UpdateFadeOutConfig(cameraConfig);
		UpdateFadeInConfig(cameraConfig2);
		IsFighting = flag;
		return true;
	}

	private void UpdateFocusTargetConfig()
	{
		int[] array = new int[CurrentFocusTagSet.Count];
		CurrentFocusTagSet.CopyTo(array);
		int[] array2 = array;
		int i;
		for (i = 0; i < array2.Length; i++)
		{
			int num = array2[i];
			CameraConfig cameraConfig = FocusConfigs[num];
			if (!Camera.TargetContainsTag(num) || Array.IndexOf(cameraConfig.LockOnParts, FocusTargetSocketName) < 0)
			{
				CurrentConfigList.Remove(cameraConfig);
				CurrentFocusTagSet.Remove(num);
				UpdateFadeOutConfig(cameraConfig);
			}
		}
		foreach (KeyValuePair<int, CameraConfig> focusConfig in FocusConfigs)
		{
			focusConfig.Deconstruct(out i, out var value);
			int num2 = i;
			CameraConfig cameraConfig2 = value;
			if (Camera.TargetContainsTag(num2) && (cameraConfig2.LockOnParts.Length == 0 || Array.IndexOf(cameraConfig2.LockOnParts, FocusTargetSocketName) >= 0) && !CurrentFocusTagSet.Contains(num2))
			{
				CurrentConfigList.Insert(cameraConfig2);
				CurrentFocusTagSet.Add(num2);
				UpdateFadeInConfig(cameraConfig2);
			}
		}
	}

	private void UpdateTargetConfig()
	{
		int[] array = new int[CurrentSubTagSet.Count];
		CurrentSubTagSet.CopyTo(array);
		int[] array2 = array;
		int i;
		for (i = 0; i < array2.Length; i++)
		{
			int num = array2[i];
			CameraConfig cameraConfig = SubConfigs[num];
			if (!Camera.ContainsTag(num))
			{
				CurrentConfigList.Remove(cameraConfig);
				CurrentSubTagSet.Remove(num);
				UpdateFadeOutConfig(cameraConfig);
				Log.Instance.CheckDebug();
			}
		}
		foreach (KeyValuePair<int, CameraConfig> subConfig in SubConfigs)
		{
			subConfig.Deconstruct(out i, out var value);
			int num2 = i;
			CameraConfig cameraConfig2 = value;
			if (!CurrentSubTagSet.Contains(num2) && Camera.ContainsTag(num2))
			{
				CurrentConfigList.Insert(cameraConfig2);
				CurrentSubTagSet.Add(num2);
				UpdateFadeInConfig(cameraConfig2);
				Log.Instance.CheckDebug();
			}
		}
	}

	private void UpdateAccompanyTargetConfig()
	{
		int[] array = new int[CurrentAccompanyTagSet.Count];
		CurrentAccompanyTagSet.CopyTo(array);
		int[] array2 = array;
		int i;
		for (i = 0; i < array2.Length; i++)
		{
			int num = array2[i];
			CameraConfig cameraConfig = AccompanyConfigs[num];
			if (!Camera.AccompanyContainsTag(num))
			{
				CurrentConfigList.Remove(cameraConfig);
				CurrentAccompanyTagSet.Remove(num);
				UpdateFadeOutConfig(cameraConfig);
				Log.Instance.CheckDebug();
			}
		}
		foreach (KeyValuePair<int, CameraConfig> accompanyConfig in AccompanyConfigs)
		{
			accompanyConfig.Deconstruct(out i, out var value);
			int num2 = i;
			CameraConfig cameraConfig2 = value;
			if (!CurrentAccompanyTagSet.Contains(num2) && Camera.AccompanyContainsTag(num2))
			{
				CurrentConfigList.Insert(cameraConfig2);
				CurrentAccompanyTagSet.Add(num2);
				UpdateFadeInConfig(cameraConfig2);
				Log.Instance.CheckDebug();
			}
		}
	}

	private void UpdateFadeInConfig(CameraConfig cameraConfig)
	{
		float num = Math.Min(cameraConfig.FadeInTime, 10f);
		if (num > ConfigFadeInDuration)
		{
			return;
		}
		if (!IsUniqueFade)
		{
			FightCameraLogicComponent camera = Camera;
			if (camera == null || !camera.Fading || !camera.IsUniqueFade)
			{
				goto IL_0046;
			}
		}
		if (!cameraConfig.IsUniqueFade)
		{
			return;
		}
		goto IL_0046;
		IL_0046:
		FadeInTriggered = true;
		HasChangedConfig = true;
		IsUniqueFade = cameraConfig.IsUniqueFade;
		ConfigFadeInDuration = num;
		ConfigFadeInCurve = cameraConfig.FadeInCurve;
	}

	private void UpdateFadeOutConfig(CameraConfig cameraConfig)
	{
		float num = Math.Min(cameraConfig.FadeOutTime, 10f);
		if (num > ConfigFadeOutDuration)
		{
			return;
		}
		if (!IsUniqueFade)
		{
			FightCameraLogicComponent camera = Camera;
			if (camera == null || !camera.Fading || !camera.IsUniqueFade)
			{
				goto IL_0046;
			}
		}
		if (!cameraConfig.IsUniqueFade)
		{
			return;
		}
		goto IL_0046;
		IL_0046:
		FadeOutTriggered = true;
		HasChangedConfig = true;
		IsUniqueFade = cameraConfig.IsUniqueFade;
		ConfigFadeOutDuration = num;
		ConfigFadeOutCurve = cameraConfig.FadeOutCurve;
	}

	private bool IsFadeIn()
	{
		if (FadeInTriggered && FadeOutTriggered)
		{
			return ConfigFadeInDuration <= ConfigFadeOutDuration;
		}
		return FadeInTriggered;
	}

	[Conditional("DEBUG")]
	private void UpdateSubCameraModification()
	{
	}

	private void ApplyAllConfigs()
	{
		ResetLockController();
		ResetAllControllersDefaultConfig();
		CameraConfig resetDefaultConfig = CurrentConfigList.ExtremelyLeft;
		bool hasResetDefaultConfig = false;
		CameraConfig resetDefaultLockConfig = CurrentConfigList.ExtremelyLeft;
		bool hasResetDefaultLockConfig = false;
		bool isLockConfigLeft = false;
		CurrentConfigList.ForEachReverse((Func<CameraConfig, bool>)((CameraConfig config) =>
		{
			if (config.IsResetDefaultConfig && !hasResetDefaultConfig)
			{
				resetDefaultConfig = config;
				hasResetDefaultConfig = true;
			}
			if (config.IsResetCameraLock && !hasResetDefaultLockConfig)
			{
				resetDefaultLockConfig = config;
				hasResetDefaultLockConfig = true;
			}
			if (!hasResetDefaultLockConfig & hasResetDefaultConfig)
			{
				isLockConfigLeft = true;
			}
			return !(hasResetDefaultLockConfig & hasResetDefaultConfig);
		}));
		CameraConfig cameraConfig = (isLockConfigLeft ? resetDefaultLockConfig : resetDefaultConfig);
		bool appliedDefaultConfig = false;
		bool appliedLockConfig = false;
		CurrentConfigList.ForEachFrom(cameraConfig, (Func<CameraConfig, bool>)((CameraConfig config) =>
		{
			if (config == resetDefaultConfig && !appliedDefaultConfig)
			{
				appliedDefaultConfig = true;
			}
			if (config == resetDefaultLockConfig && !appliedLockConfig)
			{
				appliedLockConfig = true;
			}
			if (appliedDefaultConfig)
			{
				UpdateControllersConfig(config);
			}
			if (appliedLockConfig)
			{
				UpdateControllersLockStateByConfig(config);
			}
			return true;
		}));
		Camera.ApplyConfig();
		if (Camera.Initialized)
		{
			bool flag = IsFadeIn();
			Camera.StartFade(flag ? ConfigFadeInDuration : ConfigFadeOutDuration, flag ? ConfigFadeInCurve : ConfigFadeOutCurve, fadeArmLength: true, fadeArmOffset: true, fadeCameraOffset: true, fadeFov: true, IsUniqueFade);
		}
		IsUniqueFade = false;
		FadeInTriggered = false;
		FadeOutTriggered = false;
		ConfigFadeInDuration = 10f;
		ConfigFadeOutDuration = 10f;
	}

	private void SetHookConfigFadeOutTime(EAdjustPlayerCamera adjustPlayerCamera, float fadeOutTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CameraConfig cameraConfigByTag = GetCameraConfigByTag(GameplayTagUtils.GetTagIdByName(EAdjustPlayerCameraExtensions.ToEnumString(adjustPlayerCamera)));
		if (cameraConfigByTag != null)
		{
			cameraConfigByTag.FadeOutTime = fadeOutTime;
		}
	}

	public string GetCameraConfigTagsContent()
	{
		string content = "";
		CurrentConfigList.ForEach((Func<CameraConfig, bool>)((CameraConfig config) =>
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			content += $"|{config.Tag?.TagName ?? FName.op_Implicit("None")}";
			return true;
		}));
		return content;
	}

	private void ResetLockController()
	{
		if (!AutoCamera)
		{
			Camera.CameraAutoController.Unlock(this);
		}
		if (!ModifyCamera)
		{
			Camera.CameraModifyController.Unlock(this);
		}
		if (!AdjustCamera)
		{
			Camera.CameraAdjustController.Unlock(this);
		}
		if (!FocusCamera)
		{
			Camera.CameraFocusController.Unlock(this);
		}
		if (!SidestepCamera)
		{
			Camera.CameraSidestepController.Unlock(this);
		}
		if (!ClimbCamera)
		{
			Camera.CameraClimbController.Unlock(this);
		}
		if (!DiveCamera)
		{
			Camera.CameraDiveController.Unlock(this);
		}
		AutoCamera = true;
		ModifyCamera = true;
		AdjustCamera = true;
		FocusCamera = true;
		SidestepCamera = true;
		ClimbCamera = true;
		DiveCamera = true;
		Camera.CameraCollision.IsOpenBlend = true;
	}

	private void UpdateControllersConfig(CameraConfig config)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Camera.SetConfigs(config.DefaultConfig, config.DefaultCurveConfig, config.VehicleConfig, config.VehicleCurveConfig, config.Tag?.TagName ?? FName.NAME_None, config.CameraArmLocationSocketName, config.CameraArmLocationSocketOverrideType, reset: false);
		Camera.CameraFocusController.SetConfigsCore(config.FocusConfig, config.CurveFocusConfig);
		Camera.CameraInputController.SetConfigsCore(config.InputConfig, config.CurveInputConfig);
		Camera.CameraModifyController.SetConfigsCore(config.ModifyConfig, config.CurveModifyConfig);
		Camera.CameraAdjustController.SetConfigsCore(config.AdjustConfig, config.CurveAdjustConfig);
		Camera.CameraSidestepController.SetConfigsCore(config.SidestepConfig, config.CurveSidestepConfig);
		Camera.CameraAutoController.SetConfigsCore(config.AutoConfig, config.CurveAutoConfig);
		Camera.CameraGuideController.SetConfigsCore(config.GuideConfig, config.CurveGuideConfig);
		Camera.CameraRunningController.SetConfigsCore(config.ExploreConfig, config.CurveExploreConfig);
		Camera.CameraDialogueController.SetConfigsCore(config.DialogueConfig, config.CurveDialogueConfig);
		Camera.CameraClimbController.SetConfigsCore(config.ClimbConfig, config.CurveClimbConfig);
		Camera.CameraDiveController.SetConfigsCore(config.DiveConfig, config.CurveDiveConfig);
		Camera.CameraGravityController.SetConfigsCore(config.GravityConfig, config.GravityCurveConfig);
	}

	private void UpdateControllersLockStateByConfig(CameraConfig config)
	{
		if (!config.EnableAutoCamera)
		{
			Camera.CameraAutoController.Lock(this);
			AutoCamera = false;
		}
		if (!config.EnableModifyCamera)
		{
			Camera.CameraModifyController.Lock(this);
			ModifyCamera = false;
		}
		if (!config.EnableAdjustCamera)
		{
			Camera.CameraAdjustController.Lock(this);
			AdjustCamera = false;
		}
		if (!config.EnableFocusCamera)
		{
			Camera.CameraFocusController.Lock(this);
			FocusCamera = false;
		}
		if (!config.EnableSidestepCamera)
		{
			Camera.CameraSidestepController.Lock(this);
			SidestepCamera = false;
		}
		if (!config.EnableClimbCamera)
		{
			Camera.CameraClimbController.Lock(this);
			ClimbCamera = false;
		}
		if (!config.EnableDiveCamera)
		{
			Camera.CameraDiveController.Lock(this);
			DiveCamera = false;
		}
		Camera.CameraCollision.IsOpenBlend = config.IsOpenMainLoop;
	}

	private void ResetAllControllersDefaultConfig()
	{
		Camera.ResetDefaultConfig();
		Camera.CameraFocusController.ResetDefaultConfig();
		Camera.CameraInputController.ResetDefaultConfig();
		Camera.CameraModifyController.ResetDefaultConfig();
		Camera.CameraAdjustController.ResetDefaultConfig();
		Camera.CameraSidestepController.ResetDefaultConfig();
		Camera.CameraAutoController.ResetDefaultConfig();
		Camera.CameraGuideController.ResetDefaultConfig();
		Camera.CameraRunningController.ResetDefaultConfig();
		Camera.CameraDialogueController.ResetDefaultConfig();
		Camera.CameraClimbController.ResetDefaultConfig();
		Camera.CameraDiveController.ResetDefaultConfig();
		Camera.CameraGravityController.ResetDefaultConfig();
	}

	public bool CheckIfInAdjustCamera()
	{
		if (AdjustCameraTagMap.Count <= 0)
		{
			return false;
		}
		return AdjustCameraTagMap.ContainsKey((EAdjustPlayerCamera)3);
	}

	public override void OnEnd()
	{
		base.OnEnd();
		EventSystem.Instance.Remove<EntityHandle, string>(EEventName.CameraCharacterChanged, OnCameraCharacterChanged);
		EventSystem.Instance.Remove<EntityHandle>(EEventName.OnPlayerFollowerPossessed, OnFollowShooterPossessed);
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerUnPossessed, (Action)OnFollowShooterUnPossessed);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "ConfigsCache":
			value = ConfigsCache;
			return true;
		case "DefaultConfig":
			value = DefaultConfig;
			return true;
		case "FightConfig":
			value = FightConfig;
			return true;
		case "SubConfigs":
			value = SubConfigs;
			return true;
		case "FocusConfigs":
			value = FocusConfigs;
			return true;
		case "AccompanyConfigs":
			value = AccompanyConfigs;
			return true;
		case "CurrentSubTagSet":
			value = CurrentSubTagSet;
			return true;
		case "CurrentFocusTagSet":
			value = CurrentFocusTagSet;
			return true;
		case "CurrentAccompanyTagSet":
			value = CurrentAccompanyTagSet;
			return true;
		case "CameraConfigCompare":
			value = CameraConfigCompare;
			return true;
		case "CurrentConfigList":
			value = CurrentConfigList;
			return true;
		case "CharacterCameraConfigs":
			value = CharacterCameraConfigs;
			return true;
		case "AdjustCameraTagMap":
			value = AdjustCameraTagMap;
			return true;
		case "AdjustCameraEntityHandleSet":
			value = AdjustCameraEntityHandleSet;
			return true;
		case "IsFighting":
			value = IsFighting;
			return true;
		case "SelfCharacterEntityInternal":
			value = SelfCharacterEntityInternal;
			return true;
		case "SelfCharacterEntity":
			value = SelfCharacterEntity;
			return true;
		case "FloatCharacterEntityInternal":
			value = FloatCharacterEntityInternal;
			return true;
		case "FloatCharacterEntity":
			value = FloatCharacterEntity;
			return true;
		case "FocusTarget":
			value = FocusTarget;
			return true;
		case "FocusTargetSocketName":
			value = FocusTargetSocketName;
			return true;
		case "IsUniqueFade":
			value = IsUniqueFade;
			return true;
		case "FadeInTriggered":
			value = FadeInTriggered;
			return true;
		case "ConfigFadeInDuration":
			value = ConfigFadeInDuration;
			return true;
		case "ConfigFadeInCurve":
			value = ConfigFadeInCurve;
			return true;
		case "FadeOutTriggered":
			value = FadeOutTriggered;
			return true;
		case "ConfigFadeOutDuration":
			value = ConfigFadeOutDuration;
			return true;
		case "ConfigFadeOutCurve":
			value = ConfigFadeOutCurve;
			return true;
		case "AutoCamera":
			value = AutoCamera;
			return true;
		case "AdjustCamera":
			value = AdjustCamera;
			return true;
		case "ModifyCamera":
			value = ModifyCamera;
			return true;
		case "FocusCamera":
			value = FocusCamera;
			return true;
		case "SidestepCamera":
			value = SidestepCamera;
			return true;
		case "ClimbCamera":
			value = ClimbCamera;
			return true;
		case "DiveCamera":
			value = DiveCamera;
			return true;
		case "HasChangedConfig":
			value = HasChangedConfig;
			return true;
		case "DebugSubCameraModifications":
			value = DebugSubCameraModifications;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Expected Obj, but got Unknown
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected Obj, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected Obj, but got Unknown
		switch (key)
		{
		case "ConfigsCache":
			ConfigsCache = (TArray<SCameraConfig>)value;
			break;
		case "DefaultConfig":
			DefaultConfig = (CameraConfig)value;
			break;
		case "FightConfig":
			FightConfig = (CameraConfig)value;
			break;
		case "IsFighting":
			IsFighting = (bool)value;
			break;
		case "SelfCharacterEntityInternal":
			SelfCharacterEntityInternal = (EntityHandle)value;
			break;
		case "SelfCharacterEntity":
			SelfCharacterEntity = (EntityHandle)value;
			break;
		case "FloatCharacterEntityInternal":
			FloatCharacterEntityInternal = (EntityHandle)value;
			break;
		case "FloatCharacterEntity":
			FloatCharacterEntity = (EntityHandle)value;
			break;
		case "FocusTarget":
			FocusTarget = (Entity)value;
			break;
		case "FocusTargetSocketName":
			FocusTargetSocketName = (string)value;
			break;
		case "IsUniqueFade":
			IsUniqueFade = (bool)value;
			break;
		case "FadeInTriggered":
			FadeInTriggered = (bool)value;
			break;
		case "ConfigFadeInDuration":
		{
			float configFadeOutDuration;
			if (value is double num5)
			{
				configFadeOutDuration = (float)num5;
			}
			else if (value is float num6)
			{
				configFadeOutDuration = num6;
			}
			else if (value is int num7)
			{
				configFadeOutDuration = num7;
			}
			else
			{
				configFadeOutDuration = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			ConfigFadeInDuration = configFadeOutDuration;
			break;
		}
		case "ConfigFadeInCurve":
			ConfigFadeInCurve = (CurveBase)value;
			break;
		case "FadeOutTriggered":
			FadeOutTriggered = (bool)value;
			break;
		case "ConfigFadeOutDuration":
		{
			float configFadeOutDuration;
			if (value is double num)
			{
				configFadeOutDuration = (float)num;
			}
			else if (value is float num2)
			{
				configFadeOutDuration = num2;
			}
			else if (value is int num3)
			{
				configFadeOutDuration = num3;
			}
			else
			{
				configFadeOutDuration = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			ConfigFadeOutDuration = configFadeOutDuration;
			break;
		}
		case "ConfigFadeOutCurve":
			ConfigFadeOutCurve = (CurveBase)value;
			break;
		case "AutoCamera":
			AutoCamera = (bool)value;
			break;
		case "AdjustCamera":
			AdjustCamera = (bool)value;
			break;
		case "ModifyCamera":
			ModifyCamera = (bool)value;
			break;
		case "FocusCamera":
			FocusCamera = (bool)value;
			break;
		case "SidestepCamera":
			SidestepCamera = (bool)value;
			break;
		case "ClimbCamera":
			ClimbCamera = (bool)value;
			break;
		case "DiveCamera":
			DiveCamera = (bool)value;
			break;
		case "HasChangedConfig":
			HasChangedConfig = (bool)value;
			break;
		case "DebugSubCameraModifications":
			DebugSubCameraModifications = (Dictionary<CameraConfig, Dictionary<string, (float, bool)>>)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("ConfigsCache", ConfigsCache);
		yield return ("DefaultConfig", DefaultConfig);
		yield return ("FightConfig", FightConfig);
		yield return ("SubConfigs", SubConfigs);
		yield return ("FocusConfigs", FocusConfigs);
		yield return ("AccompanyConfigs", AccompanyConfigs);
		yield return ("CurrentSubTagSet", CurrentSubTagSet);
		yield return ("CurrentFocusTagSet", CurrentFocusTagSet);
		yield return ("CurrentAccompanyTagSet", CurrentAccompanyTagSet);
		yield return ("CameraConfigCompare", CameraConfigCompare);
		yield return ("CurrentConfigList", CurrentConfigList);
		yield return ("CharacterCameraConfigs", CharacterCameraConfigs);
		yield return ("AdjustCameraTagMap", AdjustCameraTagMap);
		yield return ("AdjustCameraEntityHandleSet", AdjustCameraEntityHandleSet);
		yield return ("IsFighting", IsFighting);
		yield return ("SelfCharacterEntityInternal", SelfCharacterEntityInternal);
		yield return ("SelfCharacterEntity", SelfCharacterEntity);
		yield return ("FloatCharacterEntityInternal", FloatCharacterEntityInternal);
		yield return ("FloatCharacterEntity", FloatCharacterEntity);
		yield return ("FocusTarget", FocusTarget);
		yield return ("FocusTargetSocketName", FocusTargetSocketName);
		yield return ("IsUniqueFade", IsUniqueFade);
		yield return ("FadeInTriggered", FadeInTriggered);
		yield return ("ConfigFadeInDuration", ConfigFadeInDuration);
		yield return ("ConfigFadeInCurve", ConfigFadeInCurve);
		yield return ("FadeOutTriggered", FadeOutTriggered);
		yield return ("ConfigFadeOutDuration", ConfigFadeOutDuration);
		yield return ("ConfigFadeOutCurve", ConfigFadeOutCurve);
		yield return ("AutoCamera", AutoCamera);
		yield return ("AdjustCamera", AdjustCamera);
		yield return ("ModifyCamera", ModifyCamera);
		yield return ("FocusCamera", FocusCamera);
		yield return ("SidestepCamera", SidestepCamera);
		yield return ("ClimbCamera", ClimbCamera);
		yield return ("DiveCamera", DiveCamera);
		yield return ("HasChangedConfig", HasChangedConfig);
		yield return ("DebugSubCameraModifications", DebugSubCameraModifications);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
