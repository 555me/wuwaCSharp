using System;
using System.Collections.Generic;
using System.Numerics;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

public class CharacterModel : ModelBase
{
	private const int ENTITY_LRU_CAPACITY = 300;

	[StaticVariableRuleIgnore]
	private static readonly Vector AEntityLocation;

	[StaticVariableRuleIgnore]
	private static readonly Vector BEntityLocation;

	private const int SELF_CENTERED_SKILL_ID = 210027;

	private readonly List<EntityHandle?> Handles = new List<EntityHandle>();

	private readonly bool[] SelfCenteredEnableModeArray = new bool[6];

	private readonly float[] SelfCenteredTimeDilationArray = new float[6];

	private readonly float[] SelfCenteredTimeDurationArray = new float[6];

	private readonly List<int> SelfCenteredSequence = new List<int>();

	private HashSet<EntityHandle>? ExtraEntitiesToEnterSelfCenteredStateInternal;

	public readonly PriorityQueue<(EntityHandle, Func<bool>, Func<bool>)> AwakeQueue = new PriorityQueue<(EntityHandle, Func<bool>, Func<bool>)>((Comparison<(EntityHandle, Func<bool>, Func<bool>)>)(((EntityHandle, Func<bool>, Func<bool>) a, (EntityHandle, Func<bool>, Func<bool>) b) =>
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle item = a.Item1;
		EntityHandle item2 = b.Item1;
		int num = (int)item2.Priority;
		int num2 = (int)item.Priority;
		if (num != num2)
		{
			return num - num2;
		}
		object obj;
		if (!item.Valid)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = item.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		object obj2;
		if (!item2.Valid)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = item2.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent2 = (CreatureDataComponent)obj2;
		if (creatureDataComponent == null || creatureDataComponent2 == null)
		{
			return 0;
		}
		FVectorDouble location = creatureDataComponent.GetLocation();
		AEntityLocation.X = location.X;
		AEntityLocation.Y = location.Y;
		AEntityLocation.Z = location.Z;
		FVectorDouble location2 = creatureDataComponent2.GetLocation();
		BEntityLocation.X = location2.X;
		BEntityLocation.Y = location2.Y;
		BEntityLocation.Z = location2.Z;
		Vector? roleLocation = GameModeModel.Instance.RoleLocation;
		double num3 = Vector.DistSquared(roleLocation, AEntityLocation);
		double value = Vector.DistSquared(roleLocation, BEntityLocation);
		return num3.CompareTo(value);
	}));

	private readonly Dictionary<EntityHandle, (EntityHandle, Func<bool>, Func<bool>)> AwakeMap = new Dictionary<EntityHandle, (EntityHandle, Func<bool>, Func<bool>)>();

	public bool TestSoarOn;

	public readonly Lru<BigInteger, WorldEntity> EntityPool = new Lru<BigInteger, WorldEntity>(300, (Func<BigInteger, WorldEntity>)((BigInteger key) => new WorldEntity(0, 0)), (Action<WorldEntity>)null);

	private ESelfCenteredMode SelfCenteredModeInternal;

	private float SelfCenteredTimeDilationInternal = 1f;

	private float InverseSelfCenteredTimeDilationInternal = 1f;

	private static CharacterModel? _Instance;

	public HashSet<EntityHandle>? ExtraEntitiesToEnterSelfCenteredState => ExtraEntitiesToEnterSelfCenteredStateInternal;

	public bool EnabledSelfCentered
	{
		get
		{
			if (SelfCenteredModeInternal == ESelfCenteredMode.None)
			{
				return SelfCenteredTimeDilationInternal != 1f;
			}
			return true;
		}
	}

	public ESelfCenteredMode SelfCenteredMode => SelfCenteredModeInternal;

	public float SelfCenteredTimeDilation => SelfCenteredTimeDilationInternal;

	public float InverseSelfCenteredTimeDilation => InverseSelfCenteredTimeDilationInternal;

	public static CharacterModel Instance => _Instance;

	public void AddExtraEntityToEnterSelfCenteredState(EntityHandle? entityHandle)
	{
		if (entityHandle != null && entityHandle.Valid)
		{
			if (ExtraEntitiesToEnterSelfCenteredStateInternal == null)
			{
				ExtraEntitiesToEnterSelfCenteredStateInternal = new HashSet<EntityHandle>();
			}
			ExtraEntitiesToEnterSelfCenteredStateInternal.Add(entityHandle);
		}
	}

	public void ClearExtraEntitiesToEnterSelfCenteredState()
	{
		ExtraEntitiesToEnterSelfCenteredStateInternal?.Clear();
	}

	private void OnInitRole(EntityHandle entity)
	{
		if (SelfCenteredTimeDilationInternal != 1f)
		{
			UpdateTeamSelfCenteredState();
		}
	}

	private void OnUpdateSceneTeam()
	{
		if (SelfCenteredTimeDilationInternal != 1f)
		{
			UpdateTeamSelfCenteredState();
		}
	}

	private void OnPlotNetworkStart(PlotInfo plotInfo)
	{
		EPlotLevel plotLevel = plotInfo.PlotLevel;
		if ((uint)(plotLevel - 3) > 1u)
		{
			ExitAllSelfCenteredMode();
		}
	}

	private void OnLeaveLevelEvent()
	{
		ExitAllSelfCenteredMode();
	}

	private void OnBackLoginEvent()
	{
		ExitAllSelfCenteredMode();
	}

	private void OnSetGamePaused(bool paused)
	{
		if (paused && EnabledSelfCentered)
		{
			ExitAllSelfCenteredMode();
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.PhantomExploreView) || !(viewName != EUiViewName.ChatView) || !(viewName != EUiViewName.ShopView))
		{
			ExitAllSelfCenteredMode();
		}
	}

	protected override bool OnInit()
	{
		Handles.Clear();
		SelfCenteredSequence.Add(5);
		SelfCenteredSequence.Add(3);
		SelfCenteredSequence.Add(2);
		SelfCenteredSequence.Add(1);
		SelfCenteredSequence.Add(4);
		EventSystem.Instance.Add<EntityHandle>(EEventName.OnInitRole, OnInitRole);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
		EventSystem.Instance.Add(EEventName.DoLeaveLevel, (Action)OnLeaveLevelEvent);
		EventSystem.Instance.Add(EEventName.BackLoginView, (Action)OnBackLoginEvent);
		EventSystem.Instance.Add<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		return true;
	}

	protected override bool OnClear()
	{
		ClearData();
		EventSystem.Instance.Remove<EntityHandle>(EEventName.OnInitRole, OnInitRole);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Remove<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
		EventSystem.Instance.Remove(EEventName.DoLeaveLevel, (Action)OnLeaveLevelEvent);
		EventSystem.Instance.Remove(EEventName.BackLoginView, (Action)OnBackLoginEvent);
		EventSystem.Instance.Remove<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearData();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ExitAllSelfCenteredMode();
		return true;
	}

	public EntityHandle CreateHandle(WorldEntity entity)
	{
		int index = ((ObjectBase)entity).Index;
		while (Handles.Count <= index)
		{
			Handles.Add(null);
		}
		EntityHandle entityHandle = new EntityHandle(entity);
		Handles[index] = entityHandle;
		return entityHandle;
	}

	public void ClearHandle(EntityHandle handle)
	{
		int index = handle.Index;
		if ((uint)index < (uint)Handles.Count)
		{
			Handles[index] = null;
		}
	}

	public void PushAwakeHandler(EntityHandle handle, Func<bool> onAwake, Func<bool> onSleep)
	{
		(EntityHandle, Func<bool>, Func<bool>) tuple = (handle, onAwake, onSleep);
		AwakeQueue.Push(tuple);
		AwakeMap[handle] = tuple;
	}

	public (EntityHandle, Func<bool>, Func<bool>)? PopAwakeHandler()
	{
		if (AwakeQueue.Empty)
		{
			return null;
		}
		(EntityHandle, Func<bool>, Func<bool>) value = AwakeQueue.Pop();
		AwakeMap.Remove(value.Item1);
		return value;
	}

	public void ClearData()
	{
		AwakeQueue.Clear();
		AwakeMap.Clear();
	}

	public EntityHandle? GetHandle(int id)
	{
		if (id == 0)
		{
			return null;
		}
		int num = id >>> 16;
		if ((uint)num >= (uint)Handles.Count)
		{
			return null;
		}
		EntityHandle entityHandle = Handles[num];
		if (entityHandle != null && entityHandle.Id == id)
		{
			return entityHandle;
		}
		return null;
	}

	public EntityHandle? GetHandleByEntity(Entity? entity)
	{
		if (entity == null)
		{
			return null;
		}
		int index = ((ObjectBase)entity).Index;
		if ((uint)index >= (uint)Handles.Count)
		{
			return null;
		}
		EntityHandle entityHandle = Handles[index];
		if (entityHandle?.Id == ((ObjectBase)entity).Id)
		{
			return entityHandle;
		}
		return null;
	}

	public bool IsValid(int id)
	{
		int num = id >>> 16;
		if ((uint)num >= (uint)Handles.Count)
		{
			return false;
		}
		EntityHandle? entityHandle = Handles[num];
		if (entityHandle == null)
		{
			return false;
		}
		return entityHandle.Id == id;
	}

	public void SortItem(EntityHandle handle)
	{
		if (AwakeMap.TryGetValue(handle, out (EntityHandle, Func<bool>, Func<bool>) value))
		{
			AwakeQueue.Update(value);
		}
	}

	public void EnterSelfCenteredMode(ESelfCenteredMode mode, float timeDilation, float duration = -1f)
	{
		EnableSelfCenteredMode(mode, timeDilation, duration);
		SwitchSelfCenteredMode(GetNextSelfCenteredMode());
	}

	public void ExitSkillSelfCenteredMode()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseSkillComponent>() : null);
		}
		BaseSkillComponent baseSkillComponent = (BaseSkillComponent)obj;
		if (baseSkillComponent != null && ((EntityComponent)baseSkillComponent).Valid)
		{
			baseSkillComponent.BeginSkillAsync(210027);
		}
		CharacterController.Instance.ExitSelfCenteredMode(ESelfCenteredMode.Skill);
	}

	public void ExitSelfCenteredMode(ESelfCenteredMode mode)
	{
		DisableSelfCenteredMode(mode);
		SwitchSelfCenteredMode(GetNextSelfCenteredMode());
	}

	public void ExitAllSelfCenteredMode()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (IsSelfCenteredModeEnabled(ESelfCenteredMode.Skill))
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
				obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseSkillComponent>() : null);
			}
			BaseSkillComponent baseSkillComponent = (BaseSkillComponent)obj;
			if (baseSkillComponent != null && ((EntityComponent)baseSkillComponent).Valid)
			{
				baseSkillComponent.BeginSkillAsync(210027);
			}
		}
		foreach (int item in SelfCenteredSequence)
		{
			SelfCenteredEnableModeArray[item] = false;
			SelfCenteredTimeDilationArray[item] = 1f;
			SelfCenteredTimeDurationArray[item] = 0f;
		}
		SwitchSelfCenteredMode(GetNextSelfCenteredMode());
	}

	public bool IsSelfCenteredModeEnabled(ESelfCenteredMode mode)
	{
		if ((int)mode >= SelfCenteredEnableModeArray.Length)
		{
			return false;
		}
		return SelfCenteredEnableModeArray[(uint)mode];
	}

	public void EnableSelfCenteredMode(ESelfCenteredMode mode, float timeDilation, float duration = -1f)
	{
		if ((double)timeDilation <= 1E-08)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("mode", mode);
			buffer[1] = ("TimeDilation", timeDilation);
			instance.Error((ELogModule)29, (ELogAuthor)58, "Error SelfCentered TimeDilation.", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SelfCenteredEnableModeArray[(uint)mode] = true;
			SelfCenteredTimeDilationArray[(uint)mode] = timeDilation;
			SelfCenteredTimeDurationArray[(uint)mode] = duration;
		}
	}

	public void DisableSelfCenteredMode(ESelfCenteredMode mode)
	{
		SelfCenteredEnableModeArray[(uint)mode] = false;
		SelfCenteredTimeDilationArray[(uint)mode] = 1f;
		SelfCenteredTimeDurationArray[(uint)mode] = 0f;
	}

	public ESelfCenteredMode GetNextSelfCenteredMode()
	{
		foreach (int item in SelfCenteredSequence)
		{
			if (SelfCenteredEnableModeArray[item])
			{
				return (ESelfCenteredMode)item;
			}
		}
		return ESelfCenteredMode.None;
	}

	private float GetSelfCenteredTimeDilationByMode(ESelfCenteredMode mode)
	{
		if (SelfCenteredEnableModeArray[(uint)mode])
		{
			return SelfCenteredTimeDilationArray[(uint)mode];
		}
		return 1f;
	}

	private float GetSelfCenteredTimeDurationByMode(ESelfCenteredMode mode)
	{
		if (SelfCenteredEnableModeArray[(uint)mode])
		{
			return SelfCenteredTimeDurationArray[(uint)mode];
		}
		return 0f;
	}

	public bool SwitchSelfCenteredMode(ESelfCenteredMode mode)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		float selfCenteredTimeDilationByMode = GetSelfCenteredTimeDilationByMode(mode);
		if (SelfCenteredModeInternal == mode && MathUtils.Instance.IsNearlyEqual((double)SelfCenteredTimeDilationInternal, (double)selfCenteredTimeDilationByMode, (double?)null))
		{
			return false;
		}
		ESelfCenteredMode selfCenteredModeInternal = SelfCenteredModeInternal;
		SelfCenteredModeInternal = mode;
		SelfCenteredTimeDilationInternal = selfCenteredTimeDilationByMode;
		InverseSelfCenteredTimeDilationInternal = 1f / selfCenteredTimeDilationByMode;
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.GameInstance, selfCenteredTimeDilationByMode);
		Time.Instance.SetInverseSelfCenteredTimeDilation(InverseSelfCenteredTimeDilationInternal);
		Time.Instance.SetFlowTimeDilation(InverseSelfCenteredTimeDilationInternal);
		FormationDataController.Instance.SetTimeDilation(InverseSelfCenteredTimeDilation);
		USequencerManager sequencerManager = ALGUIManagerActor.GetSequencerManager((UObject)(object)GlobalData.World);
		if (sequencerManager != null)
		{
			sequencerManager.SetGlobalPlayRate(InverseSelfCenteredTimeDilation);
		}
		ALTweenActor lTweenInstance = ALTweenActor.GetLTweenInstance((UObject)(object)GlobalData.World);
		if (lTweenInstance != null)
		{
			lTweenInstance.SetGlobalPlayRate(InverseSelfCenteredTimeDilation);
		}
		if (MathUtils.Instance.IsNearlyEqual((double)SelfCenteredTimeDilationInternal, 1.0, (double?)null))
		{
			AudioSystem.Instance.SetState("level_2_5_time_slow", "none", true);
			AudioSystem.Instance.PostEvent("disable_monster_effect_2_5_time_slow");
			SetEffectSystemScaleEnable(enable: false);
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				TsBaseCharacter? baseCharacter = Global.BaseCharacter;
				object obj;
				if (baseCharacter == null)
				{
					obj = null;
				}
				else
				{
					CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
					obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseTagComponent>() : null);
				}
				BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
				bool flag = baseTagComponent != null && ((EntityComponent)baseTagComponent).Valid && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态.翱翔"]);
				if (MathUtils.Instance.IsNearlyEqual((double)SelfCenteredTimeDilationInternal, 1.0, (double?)null) && !flag)
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.TargetFPS -1", (APlayerController)null);
				}
				else
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.TargetFPS 1200", (APlayerController)null);
				}
			}), (Stat)null, (string)null);
			EffectSystem.Instance.EnableNiagaraDownSampling();
			RenderUtil.UnsetNeedRenderKuroToonDepth();
		}
		else
		{
			AudioSystem.Instance.SetState("level_2_5_time_slow", "enable", true);
			AudioSystem.Instance.PostEvent("enable_monster_effect_2_5_time_slow");
			SetEffectSystemScaleEnable(enable: true);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.TargetFPS 1200", (APlayerController)null);
			EffectSystem.Instance.DisableNiagaraDownSampling();
			RenderUtil.SetNeedRenderKuroToonDepth();
		}
		UpdateTeamSelfCenteredState();
		UpdateExtraEntitySelfCenteredState();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("timeDilation", selfCenteredTimeDilationByMode);
		buffer[1] = ("SelfCenteredMode", SelfCenteredModeInternal);
		instance.Info((ELogModule)29, (ELogAuthor)58, "SelfCentered Change.", (ReadOnlySpan<(string, object)>)buffer);
		if (selfCenteredModeInternal != ESelfCenteredMode.Skill && SelfCenteredModeInternal == ESelfCenteredMode.Skill)
		{
			OnEnterSkillSelfCenteredMode();
		}
		else if (selfCenteredModeInternal == ESelfCenteredMode.Skill)
		{
			OnExitSkillSelfCenteredMode();
		}
		EventSystem.Instance.Emit(EEventName.OnSwitchSelfCenteredMode, SelfCenteredModeInternal, selfCenteredTimeDilationByMode);
		SlowTimePush val = SlowTimePush.Create();
		val.Dilation = selfCenteredTimeDilationByMode;
		val.Flag = selfCenteredTimeDilationByMode != 1f;
		val.Duration = (int)(GetSelfCenteredTimeDurationByMode(mode) * (float)TimeUtil.Instance.InverseMillisecond);
		val.Mode = (ETimeStopMode)SelfCenteredModeInternal;
		Net.Instance.Send((EPushMessageId)24869, (IMessage)(object)val);
		return true;
	}

	private void OnEnterSkillSelfCenteredMode()
	{
		FormationAttributeController.Instance.AddThresholdListener(EFormationAttributeId.TimeScaleStrength, StrengthEmptyCallback, 0f, 0f, "Strength.RoleStrengthComponent");
		FormationDataController.Instance.AddPlayerTag(CreatureModel.Instance.GetPlayerId(), GameplayTagDefine.EGameplayTagId["角色.Common.时间缩放.技能"]);
	}

	private void OnExitSkillSelfCenteredMode()
	{
		FormationAttributeController.Instance.RemoveThresholdListener(EFormationAttributeId.TimeScaleStrength, StrengthEmptyCallback);
		FormationDataController.Instance.RemovePlayerTag(CreatureModel.Instance.GetPlayerId(), GameplayTagDefine.EGameplayTagId["角色.Common.时间缩放.技能"]);
	}

	private void StrengthEmptyCallback(EFormationAttributeId attrId, bool inInterval, float currentRatio)
	{
		if (SelfCenteredModeInternal == ESelfCenteredMode.Skill)
		{
			ExitSkillSelfCenteredMode();
		}
	}

	private void SetEffectSystemScaleEnable(bool enable)
	{
		for (int i = 0; i < 20; i++)
		{
			EffectSystem.Instance.SetAdditionTimeScaleEnable((ETimeScaleSourceType)i, enable);
		}
	}

	private void SetEntitySelfCenterTimeDilation(float timeDilation, EntityHandle entityHandle)
	{
		if (entityHandle.Valid)
		{
			CharacterSelfCenterComponent component = ((Entity)entityHandle.Entity).GetComponent<CharacterSelfCenterComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.SetSelfCenterTimeDilation(timeDilation);
			}
		}
	}

	private void UpdateTeamSelfCenteredState()
	{
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			SetEntitySelfCenterTimeDilation(InverseSelfCenteredTimeDilation, teamEntity);
		}
	}

	private void UpdateExtraEntitySelfCenteredState()
	{
		if (ExtraEntitiesToEnterSelfCenteredStateInternal == null)
		{
			return;
		}
		foreach (EntityHandle item in ExtraEntitiesToEnterSelfCenteredStateInternal)
		{
			SetEntitySelfCenterTimeDilation(InverseSelfCenteredTimeDilation, item);
		}
	}

	public static CharacterModel GetOrCreateInstance()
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
		_Instance = new CharacterModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterModel()
	{
		AEntityLocation = Vector.Create();
		BEntityLocation = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
