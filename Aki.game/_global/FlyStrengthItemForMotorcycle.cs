public class FlyStrengthItemForMotorcycle : FlyStrengthItem
{
	private bool IsDriving;

	protected override string GetResourceId()
	{
		return "UiItem_EnergyMoto";
	}

	protected override void OnStart()
	{
		StrengthAttributeId = EFormationAttributeId.MotorcycleSoarStrength;
		base.OnStart();
	}

	protected override void OnAddEntityEvents()
	{
		if (RoleData == null)
		{
			return;
		}
		BaseTagComponent gameplayTagComponent = RoleData.GameplayTagComponent;
		if (gameplayTagComponent != null)
		{
			ListenForTagAddOrRemove(gameplayTagComponent, GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"], OnDrivingTagChanged);
			IsDriving = gameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"]);
			EntityHandle? entityHandle = RoleData.EntityHandle;
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>() : null);
			}
			object obj2;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				Entity? vehicleEntity = ((CharacterDriveVehicleComponent)obj).VehicleEntity;
				obj2 = ((vehicleEntity != null) ? vehicleEntity.GetComponent<BaseTagComponent>() : null);
			}
			BaseTagComponent baseTagComponent = (BaseTagComponent)obj2;
			if (baseTagComponent != null)
			{
				ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], OnFlyTagChanged);
				ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"], OnSpeedUpTagChanged);
				ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.滑翔体力锁定"], OnLockTagChanged);
				ListenForTagAddOrRemove(baseTagComponent, GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.滑翔体力隐藏"], OnHideTagChanged);
				IsFlying = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]);
				IsSpeedUp = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"]);
				IsLock = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.滑翔体力锁定"]);
				IsHideTag = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.滑翔体力隐藏"]);
			}
		}
	}

	protected override void OnRefreshRoleData()
	{
		RefreshSpeedUp();
		RefreshLockState();
		RefreshVisible();
	}

	private void OnDrivingTagChanged(int tagId, bool tagExists)
	{
		IsDriving = tagExists;
		RefreshVisible();
	}

	protected override void RefreshVisible()
	{
		bool active = !IsHideTag && (IsFlying || !IsFullState) && IsDriving && EnableByHighPriority;
		SetActive(active);
	}
}
