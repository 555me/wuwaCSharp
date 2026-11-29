using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractEavesdrop;
using Aki.Game.LevelGamePlay.SceneInteractGraffitiPuzzle;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;
using CSharpScript.Game.LevelGamePlay.SceneInteractThrowFollowShooter;

namespace Aki.Game.LevelGamePlay.SceneInteractExplore;

public class ExploreInteractPointFactory : SceneInteractPointFactory<ExploreInteractPointContext>
{
	protected override ISceneInteractPoint CreateTyped(ExploreInteractPointContext context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		EExploreSkillInteractType type = context.Config.Option.Type;
		if ((int)type == 10)
		{
			return new ThrowFollowShooterInteractPoint(context);
		}
		if ((int)type == 7)
		{
			return new CustomExploreInteractPoint(context);
		}
		if ((int)type == 13)
		{
			return new EavesdropInteractPoint(context);
		}
		if ((int)type == 14)
		{
			return new GraffitiPuzzleInteractPoint(context);
		}
		if (context.GetInteractType() == ESceneInteractType.MonsterSummon)
		{
			return new MonsterSummonInteractPoint(context);
		}
		return new ExploreInteractPoint(context);
	}
}
