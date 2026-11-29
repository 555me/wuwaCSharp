using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

[TickController(0)]
public class DamageUiController : ControllerBase
{
	private static DamageUiController? _Instance;

	public static DamageUiController Instance => _Instance;

	protected override bool OnInit()
	{
		DamageUiManager.Instance.Initialize();
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		DamageUiManager.Instance.Clear();
		DamageUiManager.Instance.ClearDamageViewData();
		StopUeDamageUiManager();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		DamageUiManager.Instance.OnLeaveLevel();
		StopUeDamageUiManager();
		return true;
	}

	protected override (string, CustomPromise<bool>)? OnPreload()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> promise = new CustomPromise<bool>();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(DamageUiManager.Instance.PreloadAsync(), (Action)(() =>
		{
			promise.SetResult(true);
		})), (Action<Exception>)((Exception error) =>
		{
			if (error != null)
			{
				Log.Instance.ErrorWithStack((ELogModule)147, (ELogAuthor)17, "Preload异常", error, new ReadOnlySpan<(string, object)>(("error", (object)error.Message)));
			}
			else
			{
				Log.Instance.Error((ELogModule)147, (ELogAuthor)17, "Preload异常", new ReadOnlySpan<(string, object)>(("error", (object)error)));
			}
			promise.SetResult(false);
		}), true);
		return ("DamageUiController Preload", promise);
	}

	protected override void OnTick(float delta)
	{
		DamageUiManager.Instance.Tick(delta);
	}

	public void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Add<int>(EEventName.OnRoleGoDown, OnRoleGoDown);
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddUIDamage, OnAddBuffDamageUi);
		if (GlobalData.IsPlayInEditor)
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		}
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.DamageView, OnBattleUiChildVisibleChanged);
	}

	public void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleGoDown, OnRoleGoDown);
		EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddUIDamage, OnAddBuffDamageUi);
		if (GlobalData.IsPlayInEditor)
		{
			EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		}
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.DamageView, OnBattleUiChildVisibleChanged);
	}

	private void OnWorldDone()
	{
		StartUeDamageUiManager();
	}

	private void OnFormationLoadCompleted()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			AddEntityEvents((Entity?)(object)getCurrentEntity.Entity);
		}
	}

	private void OnChangeRoleCompleted(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			AddEntityEvents((Entity?)(object)getCurrentEntity.Entity);
		}
	}

	private void OnRoleGoDown(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			RemoveEntityEvents(val);
		}
	}

	private void OnAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		AddEntityEvents((Entity?)(object)handle.Entity);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		RemoveEntityEvents((Entity?)(object)handle.Entity);
	}

	private void AddEntityEvents(Entity? entity)
	{
		if (entity != null && !EventSystem.Instance.HasWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharBeDamage, OnEntityApplyDamage))
		{
			EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEntityApplyDamage));
		}
	}

	private void RemoveEntityEvents(Entity? entity)
	{
		if (entity != null && EventSystem.Instance.HasWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharBeDamage, OnEntityApplyDamage))
		{
			EventSystem.Instance.RemoveWithTarget((object)entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEntityApplyDamage));
		}
	}

	private void OnEntityApplyDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		float damage = damageResult.Damage;
		Damage damageData = damageResult.DamageData;
		switch ((ECalculationType)damageData.CalculateType)
		{
		case ECalculationType.Hurt:
		{
			BattleUiModel.Instance.ExploreModeData.BeHit(victim);
			bool flag = (int)damageResult.DamageAtkId > 0;
			DamageUiManager.Instance.ApplyDamage(damage, flag ? MapAtkIdToElementId(damageResult.DamageAtkId) : ((int)damageResult.Element), damagePosition, victim, requirements.IsCritical.Value, bCure: false, damageData.DamageTextType, requirements.IsImmune.Value ? "Immune" : "", damageData.DamageTextAreaId);
			if (flag && (int)damageResult.ElementDamageAtkId != 0)
			{
				DamageUiManager.Instance.ApplyDamage(damageResult.ElementDamage, MapAtkIdToElementId(damageResult.ElementDamageAtkId), damagePosition, victim, requirements.IsCritical.Value, bCure: false, damageData.DamageTextType, requirements.IsImmune.Value ? "Immune" : "", damageData.DamageTextAreaId);
			}
			break;
		}
		case ECalculationType.Heal:
		{
			CharacterActorComponent component = victim.GetComponent<CharacterActorComponent>();
			DamageUiManager.Instance.ApplyDamage(0f - damage, 0, component.ActorLocation, victim, bCritical: false, bCure: true, damageData.DamageTextType, "", damageData.DamageTextAreaId);
			break;
		}
		}
	}

	private int MapAtkIdToElementId(EAttributeType atkId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)atkId != 7)
		{
			switch (atkId - 501)
			{
			case 0:
				return 1;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			case 5:
				return 6;
			default:
				Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "未知的攻击力属性Id", new ReadOnlySpan<(string, object)>(("atkId", (object)atkId)));
				return 0;
			}
		}
		return 0;
	}

	private void OnAddBuffDamageUi(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (isAdd)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
			string[] array = cue.Parameters();
			DamageUiManager.Instance.ApplyDamage(-1f, 0, component.ActorLocation, val, bCritical: false, bCure: true, (array.Length != 0) ? int.Parse(array[0]) : 0, (array.Length > 1) ? array[1] : "", (array.Length > 2) ? int.Parse(array[2]) : 0);
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		DamageUiManager.Instance.OnEditorPlatformChanged();
	}

	private void OnBattleUiChildVisibleChanged()
	{
		UUIItem battleViewUnit = UiLayer.Instance.GetBattleViewUnit(0);
		bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.DamageView);
		battleViewUnit.SetUIActive(childVisible);
	}

	public void SetDamageTimeScaleEnable(bool bEnable)
	{
		DamageUiManager.Instance.SetDamageTimeScaleEnable(bEnable);
	}

	public int EnableDamageViewOptimization()
	{
		return DamageUiManager.Instance.EnableDamageViewOptimization();
	}

	public void DisableDamageViewOptimization(int id)
	{
		DamageUiManager.Instance.DisableDamageViewOptimization(id);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void DamageShowNotify(Entity? owner, DamageShowNotify data, CombatCommon? combatCommon = null)
	{
		if (owner != null)
		{
			Instance.ApplyExtraDamage(data.Id, data.Damage, owner);
		}
	}

	public void ApplyExtraDamage(int id, int damage, Entity victim)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (damage != 0)
		{
			Nullable config = ConfigExtraDamageTextById.GetConfig(id, true);
			if (config.HasValue)
			{
				CharacterActorComponent component = victim.GetComponent<CharacterActorComponent>();
				bool flag = damage > 0;
				DamageUiManager instance = DamageUiManager.Instance;
				float damage2 = damage;
				FVectorDouble actorLocation = component.ActorLocation;
				bool bCure = flag;
				ExtraDamageText value = config.Value;
				int damageTextId = value.DamageTextId;
				value = config.Value;
				instance.ApplyDamage(damage2, 0, actorLocation, victim, bCritical: false, bCure, damageTextId, "", value.DamageTextAreaId);
			}
		}
	}

	public void StartUeDamageUiManager()
	{
		DamageUiManager.Instance.StartUeDamageUiManager();
	}

	public void StopUeDamageUiManager()
	{
		DamageUiManager.Instance.StopUeDamageUiManager();
	}

	public void SetUeDamageConfig(FDamageConfig config, bool hideDamageCritEffect = false)
	{
		DamageUiManager.Instance.SetUeDamageConfig(config, hideDamageCritEffect);
	}

	public void UpdateKscWorld()
	{
		DamageUiManager.Instance.UpdateKscWorld();
	}

	public static DamageUiController GetOrCreateInstance()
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
		_Instance = new DamageUiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DamageUiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
