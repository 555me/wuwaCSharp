using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.World.Define;
using UnrealEngine;

public class PreCreateEffect : IGameBudgetManagedObject, IStaticVariableResetter
{
	private const int HIT_EFFECT_COUNT = 3;

	private const int FIGHT_EFFECT_LRU_SIZE = 600;

	private const int NORMAL_EFFECT_LRU_SIZE = 100;

	private const int CHANGE_COUNT_EVERY_TICK = 3;

	private const int LOW_MEMORY_HIT_EFFECT_COUNT = 2;

	private const int LOW_MEMORY_FIGHT_EFFECT_LRU_SIZE = 300;

	private const int LOW_MEMORY_NORMAL_EFFECT_LRU_SIZE = 60;

	private const int PLAYER_CREATE_MAX = 150;

	private readonly string[] commonFightEffect = new string[5] { "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ChangeRole.DA_Fx_Group_ChangeRole", "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ChangeRoleStart.DA_Fx_Group_ChangeRoleStart", "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ChangeRole_Play.DA_Fx_Group_ChangeRole_Play", "/Game/Aki/Effect/EffectAudio/RoleCommon/DA_Au_Role_Common_Char_Change.DA_Au_Role_Common_Char_Change", "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_WeaponEnd.DA_Fx_Group_WeaponEnd" };

	private readonly FTransformDouble DefaultTransform = new FTransformDouble();

	private readonly Dictionary<int, Queue<PreCreateEffectData>> PreCreateEffectMap = new Dictionary<int, Queue<PreCreateEffectData>>();

	private readonly Queue<PreCreateEffectData> CurPreCreateEffect = new Queue<PreCreateEffectData>(4);

	private readonly Dictionary<int, int> PlayerPreCreateNumberMap = new Dictionary<int, int>();

	private readonly Dictionary<string, int> PreCreateEffectCountMap = new Dictionary<string, int>();

	private static HashSet<string>? _preCreateEffectSet;

	private readonly Stat PreCreateEffectStat = Stat.Create("PreCreateEffect", "", "");

	private uint? GameBudgetManagedTokenInternal;

	private int CurLruCapacity = 100;

	public int? ForceLruCapacity;

	private readonly HashSet<int> ListenEntitySet = new HashSet<int>();

	private readonly bool IsDebug = true;

	public static bool IsOpenPool;

	private GCHandle GameBudgetGCHandle;

	public static HashSet<string> PreCreateEffectSet => _preCreateEffectSet;

	public bool HasScheduledAfterTick => false;

	public bool HasOnEnabledChange => false;

	public bool HasOnWasRecentlyRenderedOnScreenChange => false;

	static PreCreateEffect()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Init()
	{
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Add<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity);
		int curLruCapacity = (UKuroStaticLibrary.IsLowMemoryDevice() ? 60 : 100);
		CurLruCapacity = curLruCapacity;
	}

	public void Clear()
	{
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.CreateEntity, (Delegate)new Action<CreatureDataComponent, EntityHandle>(OnCreateEntity));
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		PlayerPreCreateNumberMap.Clear();
	}

	public static bool IsNeedPreCreateEffect()
	{
		if (GlobalData.IsPlayInEditor)
		{
			if ((GameModeModel.Instance.MapId > 3000 && GameModeModel.Instance.MapId < 4000) || GameModeModel.Instance.MapId == 2)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void OnCreateEntity(CreatureDataComponent creatureData, EntityHandle handle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)creatureData.GetEntityType() == 0)
		{
			ListenEntitySet.Add(handle.Id);
			EventSystem.Instance.AddWithTarget((object)handle.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(AiHateAddOrRemove));
		}
		EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, OnRemoveEntity);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (ListenEntitySet.Contains(handle.Id))
		{
			ListenEntitySet.Remove(handle.Id);
			EventSystem.Instance.RemoveWithTarget((object)handle.Entity, EEventName.AiHateAddOrRemove, (Delegate)new Action<bool, AiController>(AiHateAddOrRemove));
		}
		EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		if (PreCreateEffectMap.ContainsKey(handle.Id))
		{
			PreCreateEffectMap.Remove(handle.Id);
		}
		PlayerPreCreateNumberMap.Remove(handle.Id);
	}

	public void AiHateAddOrRemove(bool addOrRemove, AiController from)
	{
		if (!addOrRemove)
		{
			return;
		}
		int id = ((ObjectBase)((EntityComponent)from.CharActorComp).Entity).Id;
		if (PreCreateEffectMap.TryGetValue(id, out Queue<PreCreateEffectData> value))
		{
			while (!value.Empty)
			{
				CurPreCreateEffect.Push(value.Pop());
			}
			PreCreateEffectMap.Remove(id);
		}
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		if (isInBattleState)
		{
			InitCommonEffect();
			int curLruCapacity = (UKuroStaticLibrary.IsLowMemoryDevice() ? 300 : 600);
			CurLruCapacity = curLruCapacity;
		}
		else
		{
			int curLruCapacity2 = (UKuroStaticLibrary.IsLowMemoryDevice() ? 60 : 100);
			CurLruCapacity = curLruCapacity2;
		}
	}

	public void Tick(double delta)
	{
		if (IsOpenPool)
		{
			if (!CurPreCreateEffect.Empty && IsNeedPreCreateEffect())
			{
				PreCreateEffectInternal();
			}
			UpdateLruCapacity();
		}
	}

	private void UpdateLruCapacity()
	{
		int effectLruCapacity = EffectSystem.Instance.GetEffectLruCapacity();
		int num = ForceLruCapacity ?? CurLruCapacity;
		if (effectLruCapacity != num)
		{
			if (effectLruCapacity > CurLruCapacity)
			{
				int num2 = EffectSystem.Instance.GetEffectLruSize() - 3;
				EffectSystem.Instance.SetEffectLruCapacity((num2 > num) ? num2 : num);
			}
			else
			{
				EffectSystem.Instance.SetEffectLruCapacity(600);
			}
		}
	}

	public void SetForceLruCapacity(int? lruCapacity)
	{
		ForceLruCapacity = lruCapacity;
	}

	private void InitCommonEffect()
	{
		string[] array = commonFightEffect;
		foreach (string path in array)
		{
			if (EffectSystem.Instance.GetEffectLruCount(path) == 0)
			{
				CurPreCreateEffect.Push(new PreCreateEffectData(-1, path));
			}
		}
	}

	private void AddEffect(PreCreateEffectData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(data.EntityId);
		if (val != null && val.GetComponent<CreatureDataComponent>()?.GetEntityType() == (Nullable)0)
		{
			int valueOrDefault = PlayerPreCreateNumberMap.GetValueOrDefault(data.EntityId, 0);
			if (valueOrDefault < 150)
			{
				PlayerPreCreateNumberMap[data.EntityId] = valueOrDefault + 1;
				CurPreCreateEffect.Push(data);
			}
		}
		else
		{
			if (!PreCreateEffectMap.ContainsKey(data.EntityId))
			{
				PreCreateEffectMap[data.EntityId] = new Queue<PreCreateEffectData>(4);
			}
			PreCreateEffectMap[data.EntityId].Push(data);
			PreCreateEffectCountMap[data.Path] = PreCreateEffectCountMap.GetValueOrDefault(data.Path, 0) + 1;
		}
	}

	public void AddPreCreateEffect(int entityId, string? effectPath)
	{
		if (!EffectSystem.Instance.IsEffectSpawnBlocked(entityId, effectPath) && !string.IsNullOrEmpty(effectPath) && !effectPath.Contains("/Niagara") && !effectPath.Contains("/MaterialController/") && !effectPath.Contains("/UIResources/") && !effectPath.Contains("/Aki/Character"))
		{
			PreCreateEffectData data = new PreCreateEffectData(entityId, effectPath);
			if (PreCreateEffectCountMap.GetValueOrDefault(effectPath, 0) == 0)
			{
				AddEffect(data);
			}
			if (IsDebug)
			{
				PreCreateEffectSet.Add(effectPath);
			}
		}
	}

	public void AddPreCreateHitEffect(int entityId, string hitEffectPath)
	{
		if (!EffectSystem.Instance.IsEffectSpawnBlocked(entityId, hitEffectPath) && !string.IsNullOrEmpty(hitEffectPath))
		{
			PreCreateEffectData data = new PreCreateEffectData(entityId, hitEffectPath);
			int num = (UKuroStaticLibrary.IsLowMemoryDevice() ? 2 : 3) - EffectSystem.Instance.GetEffectLruCount(hitEffectPath) - PreCreateEffectCountMap.GetValueOrDefault(hitEffectPath, 0);
			for (int i = 0; i < num; i++)
			{
				AddEffect(data);
			}
			if (IsDebug)
			{
				PreCreateEffectSet.Add(hitEffectPath);
			}
		}
	}

	private void PreCreateEffectInternal()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		PreCreateEffectData preCreateEffectData = CurPreCreateEffect.Pop();
		int valueOrDefault = PreCreateEffectCountMap.GetValueOrDefault(preCreateEffectData.Path, 0);
		if (valueOrDefault - 1 <= 0)
		{
			PreCreateEffectCountMap.Remove(preCreateEffectData.Path);
		}
		else
		{
			PreCreateEffectCountMap[preCreateEffectData.Path] = valueOrDefault - 1;
		}
		if (!EffectSystem.Instance.IsEffectSpawnBlocked(preCreateEffectData.EntityId, preCreateEffectData.Path))
		{
			int handle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.GameInstance, new Nullable(DefaultTransform), preCreateEffectData.Path, "PreCreateEffect", new EffectContext(preCreateEffectData.EntityId), EEffectType.Scene, null, null, null, prepare: true);
			EffectSystem.Instance.StopEffectById(handle, "PreCreateEffect", immediately: true);
			_ = IsDebug;
		}
	}

	public void RegisterTick()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (GameBudgetManagedTokenInternal.HasValue)
		{
			Log.Instance.Warn((ELogModule)25, (ELogAuthor)4, "EffectHandle RegisterTick: 重复注册Tick", new ReadOnlySpan<(string, object)>(("EffectHandle", (object)GetType().Name)));
			UnregisterTick();
		}
		if (!GameBudgetGCHandle.IsAllocated)
		{
			GameBudgetGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		TsGameBudgetGroupConfigCache tsIdleExecConfig = GameBudgetAllocatorConfigCreator.Instance.TsIdleExecConfig;
		GameBudgetManagedTokenInternal = GameBudgetInterfaceController.Instance.RegisterTick(((TsGameBudgetGroupConfig)tsIdleExecConfig).GroupName, ((TsGameBudgetGroupConfig)tsIdleExecConfig).SignificanceGroup, (IGameBudgetManagedObject)(object)this, (AActor)null, true, true, true, true);
	}

	public void UnregisterTick()
	{
		if (GameBudgetManagedTokenInternal.HasValue)
		{
			GameBudgetInterfaceController.Instance.UnregisterTick((IGameBudgetManagedObject)(object)this);
			GameBudgetManagedTokenInternal = null;
		}
		if (GameBudgetGCHandle.IsAllocated)
		{
			GameBudgetGCHandle.Free();
		}
	}

	public void ScheduledTick(float deltaSeconds, int deltaFrames, float distance)
	{
		Tick(deltaSeconds);
	}

	public GCHandle GetGCHandle()
	{
		return GameBudgetGCHandle;
	}

	public static void CreateStaticDefaultValue()
	{
		IsOpenPool = true;
		_preCreateEffectSet = new HashSet<string>();
	}

	public static void ResetStaticDefaultValue()
	{
		IsOpenPool = true;
		_preCreateEffectSet = null;
	}

	public PreCreateEffect()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
	}
}
