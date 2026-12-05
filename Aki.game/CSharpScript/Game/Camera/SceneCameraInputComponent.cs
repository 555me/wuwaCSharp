using CSharpScript.Game.Camera.SceneCameraRotator;

namespace CSharpScript.Game.Camera;

public class SceneCameraInputComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private SceneCameraDisplayComponent? DisplayComponent;

	private SceneCameraRotatorBase? ConfigRotator;

	private SceneCameraRotatorBase? OverrideRotator;

	private SceneSubCamera? LastBuiltSubCamera;

	private SceneFixInputData? LastBuiltFixInputData;

	private SceneCameraFollowConfig? LastBuiltFollowConfig;

	public CameraModelInstance? CameraModel => CameraModelInstanceInternal;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstanceInternal = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		return ((EntityComponent)this).OnCreate(args);
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((EntityComponent)this).Entity.GetComponent<SceneCameraDisplayComponent>();
		if (DisplayComponent != null)
		{
			return ((EntityComponent)DisplayComponent).Valid;
		}
		return false;
	}

	protected override bool OnEnd()
	{
		ClearAllRotator();
		LastBuiltSubCamera = null;
		LastBuiltFixInputData = null;
		LastBuiltFollowConfig = null;
		DisplayComponent = null;
		return true;
	}

	protected override void OnTick(float deltaTime)
	{
		if (DisplayComponent != null)
		{
			SceneSubCamera curSceneSubCamera = DisplayComponent.CurSceneSubCamera;
			FightCameraLogicComponent fightLogic = GetFightLogic();
			if (ShouldRebuildConfig(curSceneSubCamera))
			{
				RebuildConfigRotator(curSceneSubCamera);
			}
			if (curSceneSubCamera != null && fightLogic != null)
			{
				GetActiveRotator()?.OnTick(curSceneSubCamera, fightLogic, deltaTime);
			}
		}
	}

	public void SetLookAtTarget(Vector targetPosition, float blendInMs)
	{
		SceneSubCamera sceneSubCamera = DisplayComponent?.CurSceneSubCamera;
		FightCameraLogicComponent fightLogic = GetFightLogic();
		if (sceneSubCamera != null && fightLogic != null)
		{
			if (ShouldRebuildConfig(sceneSubCamera))
			{
				RebuildConfigRotator(sceneSubCamera);
			}
			SceneCameraBlendToTargetRotator sceneCameraBlendToTargetRotator = new SceneCameraBlendToTargetRotator();
			if (sceneCameraBlendToTargetRotator.InitFromLookAtTarget(sceneSubCamera, fightLogic, targetPosition, blendInMs))
			{
				SetOverrideRotator(sceneCameraBlendToTargetRotator);
			}
		}
	}

	private SceneCameraRotatorBase? GetActiveRotator()
	{
		if (OverrideRotator != null)
		{
			if (OverrideRotator.IsValid())
			{
				return OverrideRotator;
			}
			OverrideRotator.OnDeactivate();
			OverrideRotator = null;
		}
		if (ConfigRotator != null)
		{
			if (ConfigRotator.IsValid())
			{
				return ConfigRotator;
			}
			ConfigRotator.OnDeactivate();
			ConfigRotator = null;
		}
		return null;
	}

	private bool ShouldRebuildConfig(SceneSubCamera? subCamera)
	{
		if (subCamera == LastBuiltSubCamera && subCamera?.FixInputData == LastBuiltFixInputData)
		{
			return subCamera?.FollowConfig != LastBuiltFollowConfig;
		}
		return true;
	}

	private void RebuildConfigRotator(SceneSubCamera? subCamera)
	{
		ClearAllRotator();
		if (subCamera != null)
		{
			if (subCamera.CanAcceptInput && subCamera.FixInputData != null)
			{
				ConfigRotator = new SceneCameraInputRotator(subCamera.FixInputData);
				ConfigRotator.OnActivate();
			}
			else if (subCamera.FollowConfig != null)
			{
				ConfigRotator = new SceneCameraFollowTargetRotator(subCamera.FollowConfig);
				ConfigRotator.OnActivate();
			}
		}
		LastBuiltSubCamera = subCamera;
		LastBuiltFixInputData = subCamera?.FixInputData;
		LastBuiltFollowConfig = subCamera?.FollowConfig;
	}

	private void SetOverrideRotator(SceneCameraRotatorBase rotator)
	{
		if (OverrideRotator != null)
		{
			OverrideRotator.OnDeactivate();
		}
		OverrideRotator = rotator;
		OverrideRotator.OnActivate();
	}

	private void ClearAllRotator()
	{
		if (OverrideRotator != null)
		{
			OverrideRotator.OnDeactivate();
			OverrideRotator = null;
		}
		if (ConfigRotator != null)
		{
			ConfigRotator.OnDeactivate();
			ConfigRotator = null;
		}
	}

	private FightCameraLogicComponent? GetFightLogic()
	{
		return CameraModel?.FightCamera?.LogicComponent;
	}

	protected override bool OnClear()
	{
		CameraModelInstanceInternal = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneCameraInputComponent sceneCameraInputComponent = (SceneCameraInputComponent)(object)componentTemplate;
		if (sceneCameraInputComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (sceneCameraInputComponent.DisplayComponent == null)
		{
			DisplayComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisplayComponent), "DisplayComponent"))
		{
			return false;
		}
		if (sceneCameraInputComponent.ConfigRotator == null)
		{
			ConfigRotator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConfigRotator), "ConfigRotator"))
		{
			return false;
		}
		if (sceneCameraInputComponent.OverrideRotator == null)
		{
			OverrideRotator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OverrideRotator), "OverrideRotator"))
		{
			return false;
		}
		if (sceneCameraInputComponent.LastBuiltSubCamera == null)
		{
			LastBuiltSubCamera = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastBuiltSubCamera), "LastBuiltSubCamera"))
		{
			return false;
		}
		if (sceneCameraInputComponent.LastBuiltFixInputData == null)
		{
			LastBuiltFixInputData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastBuiltFixInputData), "LastBuiltFixInputData"))
		{
			return false;
		}
		if (sceneCameraInputComponent.LastBuiltFollowConfig == null)
		{
			LastBuiltFollowConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastBuiltFollowConfig), "LastBuiltFollowConfig"))
		{
			return false;
		}
		return true;
	}
}
