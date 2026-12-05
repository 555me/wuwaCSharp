using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplore;

public class ExploreInteractPointContext : ExploreSkillInteractPointContextBase
{
	private Vector? TempRaycastOffset;

	public ExploreInteractPointContext(IExploreSkillInteract config, EntityHandle entityHandle)
		: base(config, entityHandle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IExploreSkillInteractType option = config.Option;
		if ((int)option.Type != 11 || (int)((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig.Type != 0)
		{
			return;
		}
		IFoxJumpInteractPointRelationType positionConfig = ((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig;
		if (((IFoxJumpPositionOnThisEntity)((positionConfig is IFoxJumpPositionOnThisEntity) ? positionConfig : null)).SplineEntityId.HasValue)
		{
			IFoxJumpInteractPointRelationType positionConfig2 = ((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig;
			if (((IFoxJumpPositionOnThisEntity)((positionConfig2 is IFoxJumpPositionOnThisEntity) ? positionConfig2 : null)).SplineEntityId != 0)
			{
				IFoxJumpInteractPointRelationType positionConfig3 = ((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig;
				SplineLandingBindingSlot = new SplineLandingBinding(((IFoxJumpPositionOnThisEntity)((positionConfig3 is IFoxJumpPositionOnThisEntity) ? positionConfig3 : null)).SplineEntityId.Value, entityHandle.PbDataId);
			}
		}
	}

	public override ESceneInteractPointType GetInteractPointType()
	{
		return ESceneInteractPointType.ExploreInteractPoint;
	}

	public IIgnoresCollisionCfg? GetIgnoresCollisionCfg()
	{
		return Config.IgnoresCollisionCfg;
	}

	public Vector? GetRaycastDestOffset()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		IExploreSkillInteractType option = Config.Option;
		if ((int)option.Type != 11)
		{
			return null;
		}
		if (((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig.RaycastDestOffset == null)
		{
			return null;
		}
		if (TempRaycastOffset == null)
		{
			TempRaycastOffset = Vector.Create();
		}
		TempRaycastOffset.FromConfigVector(((IFoxJumpInteractPoint)((option is IFoxJumpInteractPoint) ? option : null)).PositionConfig.RaycastDestOffset);
		return TempRaycastOffset;
	}
}
