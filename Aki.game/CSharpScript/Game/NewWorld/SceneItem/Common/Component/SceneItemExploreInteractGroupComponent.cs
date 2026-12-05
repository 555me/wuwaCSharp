using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay.SceneInteract;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplore;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemExploreInteractGroupComponent : EntityComponent, ISceneInteractPointSource
{
	private readonly List<ISceneInteractPoint> InteractPoints = new List<ISceneInteractPoint>();

	private readonly List<IExploreInteractPointSource> ExtraSource = new List<IExploreInteractPointSource>();

	private ExploreSkillInteractGroupComponent? Config;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public IReadOnlyList<ISceneInteractPoint> GetInteractPoints()
	{
		return InteractPoints;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? obj = ((args != null) ? args.GetP1<CreateEntityData>() : null)?.GetParam<SceneItemExploreInteractGroupComponent>();
		Config = (ExploreSkillInteractGroupComponent?)((obj is ExploreSkillInteractGroupComponent) ? obj : null);
		return Config != null;
	}

	protected override bool OnStart()
	{
		CreateInteractPoints();
		SceneInteractPointManager.Instance.Register(this);
		return true;
	}

	protected override void OnActivate()
	{
		foreach (IExploreInteractPointSource item in ExtraSource)
		{
			item.Activate();
		}
	}

	protected override bool OnEnd()
	{
		SceneInteractPointManager.Instance.Unregister(this);
		InteractPoints.Clear();
		foreach (IExploreInteractPointSource item in ExtraSource)
		{
			item.Dispose();
		}
		ExtraSource.Clear();
		return true;
	}

	private void CreateInteractPoints()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		ExploreSkillInteractGroupComponent? config = Config;
		List<IExploreSkillInteract> list = ((config != null) ? config.ExploreSkillInteractList : null);
		if (list == null)
		{
			return;
		}
		InteractPoints.Clear();
		ExtraSource.Clear();
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (entityById == null)
		{
			return;
		}
		foreach (IExploreSkillInteract item in list)
		{
			IExploreSkillInteractType option = item.Option;
			if ((int)option.Type == 11 && (int)((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig.Type == 1)
			{
				ExtraSource.Add(new PathDrivenPlaceExploreInteractSource(entityById, item, (IFoxJumpPositionOnPathDrivenSpawnedActor)((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig));
				continue;
			}
			ISceneInteractPoint sceneInteractPoint = SceneInteractPointFactoryRegistry.Instance.Create(new ExploreInteractPointContext(item, entityById));
			if (sceneInteractPoint != null)
			{
				InteractPoints.Add(sceneInteractPoint);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemExploreInteractGroupComponent sceneItemExploreInteractGroupComponent = (SceneItemExploreInteractGroupComponent)(object)componentTemplate;
		if (sceneItemExploreInteractGroupComponent.InteractPoints != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractPoints), "InteractPoints"))
		{
			return false;
		}
		if (sceneItemExploreInteractGroupComponent.ExtraSource != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExtraSource), "ExtraSource"))
		{
			return false;
		}
		if (sceneItemExploreInteractGroupComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		return true;
	}
}
