using System;
using System.Collections.Generic;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class RoleInhalationComponent : EntityComponent
{
	private int? DisableHandle;

	private CharacterActorComponent? ActorComp;

	private int InhalationStrength = -1;

	private bool PowerfulMode;

	private float InhalationDistance;

	private int[]? TagIds;

	private readonly List<EntityHandle> QueryEntityResultCache = new List<EntityHandle>();

	private readonly HashSet<SceneItemInhaledItemComponent> InhalingEntity = new HashSet<SceneItemInhaledItemComponent>();

	private float CheckAngle = -1f;

	private readonly Vector TempCameraDir = Vector.Create();

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override void OnActivate()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		DisableHandle = ((EntityComponent)this).Disable("RoleInhalationComponent 默认关闭Tick");
	}

	protected override void OnTick(float delta)
	{
		CreatureModel.Instance.GetEntitiesInRange(InhalationDistance, (EEntityTypeQuery)15, QueryEntityResultCache);
		foreach (EntityHandle item in QueryEntityResultCache)
		{
			WorldEntity entity = item.Entity;
			if (entity != null && ((ObjectBase)entity).Valid && CheckCanInhalation((Entity)(object)entity, isInhalation: false))
			{
				SceneItemInhaledItemComponent component = ((Entity)entity).GetComponent<SceneItemInhaledItemComponent>();
				component.StartInhalation(((EntityComponent)this).Entity);
				InhalingEntity.Add(component);
				CreatureDataComponent component2 = ((Entity)entity).GetComponent<CreatureDataComponent>();
				if (component2 != null)
				{
					GlobalData.BpEventManager.开始吸取污染物.Broadcast(component2.GetPbDataId());
				}
			}
		}
		List<SceneItemInhaledItemComponent> list = new List<SceneItemInhaledItemComponent>();
		foreach (SceneItemInhaledItemComponent item2 in InhalingEntity)
		{
			if (item2 != null && ((EntityComponent)item2).Valid)
			{
				Entity entity2 = ((EntityComponent)item2).Entity;
				if (entity2 != null && ((ObjectBase)entity2).Valid)
				{
					if (!CheckCanInhalation(((EntityComponent)item2).Entity, isInhalation: true))
					{
						item2.StopInhalation();
						list.Add(item2);
						CreatureDataComponent component3 = ((EntityComponent)item2).Entity.GetComponent<CreatureDataComponent>();
						if (component3 != null)
						{
							GlobalData.BpEventManager.停止吸取污染物.Broadcast(component3.GetPbDataId());
						}
					}
					continue;
				}
			}
			list.Add(item2);
		}
		foreach (SceneItemInhaledItemComponent item3 in list)
		{
			InhalingEntity.Remove(item3);
		}
	}

	private bool CheckCanInhalation(Entity entity, bool isInhalation)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SceneItemInhaledItemComponent component = entity.GetComponent<SceneItemInhaledItemComponent>();
		SceneItemActorComponent component2 = entity.GetComponent<SceneItemActorComponent>();
		LevelTagComponent component3 = entity.GetComponent<LevelTagComponent>();
		if (component == null || component2 == null || component3 == null)
		{
			return false;
		}
		if (component3.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.出生"]))
		{
			return false;
		}
		if (InhalingEntity.Contains(component) && !isInhalation)
		{
			return false;
		}
		if (component.IsInCooldown)
		{
			return false;
		}
		Vector val = Vector.Create((IVector)(object)ActorComp?.ActorLocationProxy);
		Vector val2 = Vector.Create((IVector)(object)component2.ActorLocation);
		if (Vector.Dist(val, val2) > (double)InhalationDistance)
		{
			return false;
		}
		if (component.IsHaling && !isInhalation)
		{
			return false;
		}
		if (CheckAngle != -1f && !PowerfulMode)
		{
			CameraController.Instance.MainModel.CameraRotator.Vector(TempCameraDir);
			TempCameraDir.Normalize(9.99999993922529E-09);
			Vector val3 = Vector.Create(0.0, 0.0, 0.0);
			val2.Subtraction(CameraController.Instance.MainModel.CameraLocation, val3);
			val3.Normalize(9.99999993922529E-09);
			double num = MathUtils.Instance.DotProduct((IVector)(object)val3, (IVector)(object)TempCameraDir);
			double num2 = Math.Cos((double)CheckAngle * Math.PI / 180.0);
			if (num < num2)
			{
				return false;
			}
		}
		if (TagIds != null && TagIds.Length != 0)
		{
			int[] tagIds = TagIds;
			foreach (int tagId in tagIds)
			{
				if (!component3.HasTag(tagId))
				{
					return false;
				}
			}
		}
		if (component.InhaledStrength > InhalationStrength)
		{
			return false;
		}
		return true;
	}

	public void StartInhalation(float strength, float distance, bool isPowerfulMode, float checkAngle, FGameplayTag[]? tags)
	{
		if (!DisableHandle.HasValue)
		{
			return;
		}
		((EntityComponent)this).Enable((int?)DisableHandle.Value, "RoleInhalationComponent 开始吸取");
		DisableHandle = null;
		InhalationStrength = (int)strength;
		InhalationDistance = distance;
		PowerfulMode = isPowerfulMode;
		CheckAngle = checkAngle;
		TagIds = Array.Empty<int>();
		if (tags != null)
		{
			TagIds = new int[tags.Length];
			for (int i = 0; i < tags.Length; i++)
			{
				TagIds[i] = GameplayTagUtils.GetTagIdByName(((object)tags[i].TagName/*cast due to constrained. prefix*/).ToString());
			}
		}
	}

	public void StopInhalation()
	{
		if (DisableHandle.HasValue)
		{
			return;
		}
		CheckAngle = -1f;
		DisableHandle = ((EntityComponent)this).Disable("RoleInhalationComponent 停止吸取");
		foreach (SceneItemInhaledItemComponent item in InhalingEntity)
		{
			item.StopInhalation();
		}
		InhalingEntity.Clear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleInhalationComponent roleInhalationComponent = (RoleInhalationComponent)(object)componentTemplate;
		DisableHandle = roleInhalationComponent.DisableHandle;
		if (roleInhalationComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		InhalationStrength = roleInhalationComponent.InhalationStrength;
		PowerfulMode = roleInhalationComponent.PowerfulMode;
		InhalationDistance = roleInhalationComponent.InhalationDistance;
		if (roleInhalationComponent.TagIds == null)
		{
			TagIds = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagIds), "TagIds"))
		{
			return false;
		}
		if (roleInhalationComponent.QueryEntityResultCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QueryEntityResultCache), "QueryEntityResultCache"))
		{
			return false;
		}
		if (roleInhalationComponent.InhalingEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<SceneItemInhaledItemComponent>(InhalingEntity), "InhalingEntity"))
		{
			return false;
		}
		CheckAngle = roleInhalationComponent.CheckAngle;
		if (roleInhalationComponent.TempCameraDir != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempCameraDir), "TempCameraDir"))
		{
			return false;
		}
		return true;
	}
}
