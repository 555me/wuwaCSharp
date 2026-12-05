using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem.Controller;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class TemplateEntitySpawnerComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private WaitEntityTask? WaitEntityTask;

	private List<SpawnerEntityInfo> CacheSpawnedEntityInfos = new List<SpawnerEntityInfo>();

	private bool IsInitHide;

	private readonly HashSet<Entity> AllEntity = new HashSet<Entity>();

	private readonly Dictionary<int, HashSet<Entity>> GroupTypeMap = new Dictionary<int, HashSet<Entity>>();

	private readonly HashSet<Entity> NotLoadCompletedEntity = new HashSet<Entity>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<TemplateEntitySpawnerComponent>();
		TemplateEntitySpawnerComponent val = (TemplateEntitySpawnerComponent)((param is TemplateEntitySpawnerComponent) ? param : null);
		ITemplateMatrix spawnConfig = val.SpawnConfig;
		IsInitHide = ((spawnConfig != null) ? spawnConfig.IsInitHide : ((bool?)null)) == true;
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		List<long> list = new List<long>();
		foreach (SpawnerEntityInfo spawnedEntityInfo in CreatureDataComp.SpawnedEntityInfos)
		{
			list.Add(spawnedEntityInfo.IncId);
		}
		CacheSpawnedEntityInfos = CreatureDataComp.SpawnedEntityInfos;
		AllEntity.Clear();
		if (list.Count > 0)
		{
			WaitEntityTask = global::WaitEntityTask.Create("TemplateEntitySpawnerComponent", list, OnAllEntityCreated, -1, checkExist: false, waitUntil: true);
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (WaitEntityTask != null)
		{
			WaitEntityTask.Cancel();
		}
		foreach (KeyValuePair<int, HashSet<Entity>> item in GroupTypeMap)
		{
			HashSet<Entity> value = item.Value;
			SlashGameplayController.Instance.RemoveGroupEntities(value);
		}
		return true;
	}

	public void OnNotifyUpdateContent(List<SpawnerEntityInfo> infos)
	{
		List<long> list = new List<long>();
		foreach (SpawnerEntityInfo info in infos)
		{
			list.Add(info.IncId);
		}
		CacheSpawnedEntityInfos = infos;
		if (list.Count > 0)
		{
			WaitEntityTask = global::WaitEntityTask.Create("TemplateEntitySpawnerComponent", list, OnAllEntityCreated, -1, checkExist: false, waitUntil: true);
		}
	}

	private void OnAllEntityCreated(bool? result)
	{
		WaitEntityTask = null;
		if (result != true)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)32, "[TemplateEntitySpawner] 生成实体失败或者等待超时", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (SpawnerEntityInfo cacheSpawnedEntityInfo in CacheSpawnedEntityInfos)
		{
			List<int> list = new List<int>();
			GroupTypesWrapper groupTypes = cacheSpawnedEntityInfo.GroupTypes;
			RepeatedField<int> val = ((groupTypes != null) ? groupTypes.GroupTypes : null);
			if (val != null)
			{
				foreach (int item in val)
				{
					list.Add(item);
				}
			}
			EntityHandle entity = CreatureModel.Instance.GetEntity(cacheSpawnedEntityInfo.IncId);
			if (entity?.Entity != null)
			{
				AllEntity.Add((Entity)(object)entity.Entity);
				foreach (int item2 in list)
				{
					if (!GroupTypeMap.ContainsKey(item2))
					{
						GroupTypeMap.Add(item2, new HashSet<Entity>());
					}
					GroupTypeMap[item2].Add((Entity)(object)entity.Entity);
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)272, (ELogAuthor)32, "[TemplateEntitySpawner] 未找到实体", new ReadOnlySpan<(string, object)>(("id", (object)cacheSpawnedEntityInfo.IncId)));
			}
		}
		foreach (KeyValuePair<int, HashSet<Entity>> item3 in GroupTypeMap)
		{
			HashSet<Entity> value = item3.Value;
			SlashGameplayController.Instance.AddGroupEntities(value);
		}
		if (IsInitHide)
		{
			WaitAllSceneItemLoadCompleted();
		}
	}

	private void WaitAllSceneItemLoadCompleted()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		foreach (Entity entity in AllEntity)
		{
			SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
			if (component == null)
			{
				continue;
			}
			BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
			if (component2 == null)
			{
				continue;
			}
			component2.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.隐藏"]);
			if (!component.GetIsSceneInteractionLoadCompleted())
			{
				NotLoadCompletedEntity.Add(entity);
				Action handle = null;
				handle = () =>
				{
					EventSystem.Instance.RemoveWithTarget(entity, EEventName.OnSceneInteractionShowCompleted, handle);
					NotLoadCompletedEntity.Remove(entity);
					if (NotLoadCompletedEntity.Count == 0)
					{
						OnAllSceneItemLoadCompleted();
					}
				};
				EventSystem.Instance.AddWithTarget(entity, EEventName.OnSceneInteractionShowCompleted, handle);
			}
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				CreatureController.Instance.SetEntityEnable(entity, enable: true, "TemplateEntitySpawnerComponent");
			}), (Stat)null, (string)null);
		}
	}

	private void OnAllSceneItemLoadCompleted()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		foreach (Entity item in AllEntity)
		{
			BaseTagComponent tagComp = item.GetComponent<BaseTagComponent>();
			if (tagComp != null)
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					tagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.隐藏"]);
				}), (Stat)null, (string)null);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		TemplateEntitySpawnerComponent templateEntitySpawnerComponent = (TemplateEntitySpawnerComponent)(object)componentTemplate;
		if (templateEntitySpawnerComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (templateEntitySpawnerComponent.WaitEntityTask == null)
		{
			WaitEntityTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaitEntityTask), "WaitEntityTask"))
		{
			return false;
		}
		if (templateEntitySpawnerComponent.CacheSpawnedEntityInfos == null)
		{
			CacheSpawnedEntityInfos = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheSpawnedEntityInfos), "CacheSpawnedEntityInfos"))
		{
			return false;
		}
		IsInitHide = templateEntitySpawnerComponent.IsInitHide;
		if (templateEntitySpawnerComponent.AllEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<Entity>(AllEntity), "AllEntity"))
		{
			return false;
		}
		if (templateEntitySpawnerComponent.GroupTypeMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GroupTypeMap), "GroupTypeMap"))
		{
			return false;
		}
		if (templateEntitySpawnerComponent.NotLoadCompletedEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<Entity>(NotLoadCompletedEntity), "NotLoadCompletedEntity"))
		{
			return false;
		}
		return true;
	}
}
