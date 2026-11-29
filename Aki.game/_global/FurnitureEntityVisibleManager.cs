using System.Collections.Generic;
using Aki.Config;

public class FurnitureEntityVisibleManager
{
	private readonly List<EntityHandle> DisabledEntityList = new List<EntityHandle>();

	private EntityHandle? SpareShopNpcEntityHandle;

	private bool FurnitureEntityLock;

	public void LockFurnitureEntity()
	{
		FurnitureEntityLock = true;
	}

	public void UnlockFurnitureEntity()
	{
		FurnitureEntityLock = false;
	}

	public void DisabledAllEntities()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (DisabledEntityList.Count > 0)
		{
			return;
		}
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		int handleId = FurnitureModel.Instance.HandleId;
		SpringFestival value = FurnitureConfig.Instance.GetGameplayConfigById(handleId).Value;
		int[] entityWhiteListArray = value.GetEntityWhiteListArray();
		int shopNpcEntityId = value.ShopNpcEntityId;
		foreach (EntityHandle item in allEntities)
		{
			WorldEntity entity = item.Entity;
			if (entity == null || !((Entity)entity).Active)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
			if (component == null || !EntityTypeFilter(component))
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < entityWhiteListArray.Length; i++)
			{
				if (entityWhiteListArray[i] == item.PbDataId)
				{
					flag = true;
					break;
				}
			}
			if (!flag && item.PbDataId != shopNpcEntityId)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entity, enable: false, "进入家具装修状态");
				DisabledEntityList.Add(item);
			}
		}
	}

	public void EnabledAllEntities()
	{
		EnableAllFurnitureEntity();
		if (DisabledEntityList.Count == 0)
		{
			return;
		}
		foreach (EntityHandle disabledEntity in DisabledEntityList)
		{
			WorldEntity entity = disabledEntity.Entity;
			if (entity != null)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entity, enable: true, "离开家具装修状态");
			}
		}
		DisabledEntityList.Clear();
	}

	public void EnableAllFurnitureEntity()
	{
		if (FurnitureEntityLock)
		{
			return;
		}
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		foreach (EntityHandle item in allEntities)
		{
			WorldEntity entity = item.Entity;
			if (entity == null || ((Entity)entity).Active)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
			if (component != null)
			{
				int furnitureSlotId = component.FurnitureSlotId;
				int furnitureId = component.FurnitureId;
				if (furnitureSlotId > 0 && furnitureId > 0)
				{
					CreatureController.Instance.SetEntityEnable((Entity?)(object)entity, enable: true, "进入家具装修状态");
				}
			}
		}
	}

	public bool TryEnableFurnitureEntity(EntityHandle entityHandle)
	{
		if (FurnitureEntityLock)
		{
			return false;
		}
		WorldEntity entity = entityHandle.Entity;
		if (entity == null)
		{
			return false;
		}
		if (((Entity)entity).Active)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		int furnitureSlotId = component.FurnitureSlotId;
		int furnitureId = component.FurnitureId;
		if (furnitureSlotId <= 0 || furnitureId <= 0)
		{
			return false;
		}
		CreatureController.Instance.SetEntityEnable((Entity?)(object)entity, enable: true, "FurnitureAddByAoi");
		return true;
	}

	public void EnableSpareShopNpcEntity()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int handleId = FurnitureModel.Instance.HandleId;
		SpringFestival value = FurnitureConfig.Instance.GetGameplayConfigById(handleId).Value;
		int spareShopNpcEntityId = value.SpareShopNpcEntityId;
		SpareShopNpcEntityHandle = CreatureModel.Instance.GetEntityByPbDataId(spareShopNpcEntityId);
		WorldEntity worldEntity = SpareShopNpcEntityHandle?.Entity;
		if (worldEntity != null)
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: true, "进入家具装修状态");
		}
	}

	public void DisableSpareShopNpcEntity()
	{
		WorldEntity worldEntity = SpareShopNpcEntityHandle?.Entity;
		if (worldEntity != null)
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: false, "退出家具装修状态");
			SpareShopNpcEntityHandle = null;
		}
	}

	private bool EntityTypeFilter(CreatureDataComponent creatureComponent)
	{
		if (!creatureComponent.IsRole() && !creatureComponent.IsPlayer() && !creatureComponent.IsNpc() && !creatureComponent.IsSceneItem())
		{
			return creatureComponent.IsAnimal();
		}
		return true;
	}
}
