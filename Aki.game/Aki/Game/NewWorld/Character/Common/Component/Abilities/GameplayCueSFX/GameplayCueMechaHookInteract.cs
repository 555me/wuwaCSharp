using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.GameplayCueSFX;

public class GameplayCueMechaHookInteract : GameplayCueBase
{
	private GameplayCueHookCommonItem? HookItem;

	private IFixedHookService? Service;

	private long SessionToken;

	private int TargetEntityId;

	protected override void OnInit()
	{
	}

	protected override void OnCreate()
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (!TryResolveSession(out IFixedHookService service, out FixedHookTargetSnapshot snapshot))
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMechaHookInteract播放失败, 当前机甲钩锁会话已失效", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityHandle.Id)));
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(CueConfig.Socket);
		if (!dynamicFName.HasValue || ((ACharacter)ActorInternal).Mesh == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HasMesh", ((ACharacter)ActorInternal).Mesh != null);
			buffer[1] = ("Socket", CueConfig.Socket);
			instance.Error((ELogModule)76, (ELogAuthor)80, "GameplayCueMechaHookInteract播放失败, 机甲Mesh或Socket无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Service = service;
			SessionToken = snapshot.SessionToken;
			TargetEntityId = snapshot.EntityId;
			HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, dynamicFName.Value, snapshot.HookLocation, GetResourcePaths());
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (HookItem != null)
		{
			IFixedHookService? service = Service;
			if (service != null && service.TryGetTargetSnapshot(out var snapshot) && snapshot.SessionToken == SessionToken && snapshot.EntityId == TargetEntityId)
			{
				HookItem.Tick(snapshot.HookLocation);
			}
		}
	}

	protected override void OnDestroy()
	{
		HookItem?.Destroy();
		HookItem = null;
		Service = null;
	}

	public override void OnChangeRole(EntityHandle newEntityHandle)
	{
	}

	private bool TryResolveSession(out IFixedHookService service, out FixedHookTargetSnapshot snapshot)
	{
		service = null;
		snapshot = default;
		WorldEntity entity = EntityHandle.Entity;
		SceneInteractSessionHostComponent sceneInteractSessionHostComponent = SceneInteractSessionHostResolver.ResolveForOwner((Entity?)(object)entity);
		if (sceneInteractSessionHostComponent == null)
		{
			return false;
		}
		int valueOrDefault = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<BaseSkillComponent>()?.CurrentSkill?.SkillId).GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return false;
		}
		if (!TryResolveSession(sceneInteractSessionHostComponent, valueOrDefault, ESceneInteractType.MechaFixedHook, out service, out snapshot))
		{
			return TryResolveSession(sceneInteractSessionHostComponent, valueOrDefault, ESceneInteractType.MechaBurrowHook, out service, out snapshot);
		}
		return true;
	}

	private bool TryResolveSession(SceneInteractSessionHostComponent host, int currentSkillId, ESceneInteractType interactType, out IFixedHookService service, out FixedHookTargetSnapshot snapshot)
	{
		service = null;
		snapshot = default;
		IFixedHookService fixedHookService = host.FindFixedHookService(EntityHandle.Id, interactType);
		if (fixedHookService == null || !fixedHookService.TryGetTargetSnapshot(out var snapshot2) || snapshot2.SkillId != currentSkillId)
		{
			return false;
		}
		service = fixedHookService;
		snapshot = snapshot2;
		return true;
	}

	private string[] GetResourcePaths()
	{
		WorldEntity? entity = EntityHandle.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		string[] array = CueConfig.Resources();
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			return array;
		}
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = baseActorComponent.GetReplaceEffect(array[i]) ?? array[i];
		}
		return array2;
	}
}
