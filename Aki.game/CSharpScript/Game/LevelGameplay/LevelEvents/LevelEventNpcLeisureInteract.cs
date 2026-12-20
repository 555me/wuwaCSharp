using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventNpcLeisureInteract : LevelEventBase
{
	public LevelEventNpcLeisureInteract(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		NpcLeisureInteract val = (NpcLeisureInteract)(object)((inParams is NpcLeisureInteract) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)43, " LevelEventNpcLeisureInteract, 坐下参数为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		INpcLeisureInteractType option = val.Option;
		INpcSitDown val2 = (INpcSitDown)(object)((option is INpcSitDown) ? option : null);
		if (val2 != null)
		{
			_ = ((INpcLeisureInteractType)val2).Type;
			return;
		}
		INpcSwingGetUp val3 = (INpcSwingGetUp)(object)((option is INpcSwingGetUp) ? option : null);
		if (val3 != null)
		{
			if ((int)((INpcLeisureInteractType)val3).Type == 2)
			{
				WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(val3.TargetNpcId)?.Entity;
				if (worldEntity != null)
				{
					((Entity)worldEntity).GetComponent<CharacterSwingComponent>()?.ExitLoopSwing();
				}
			}
			return;
		}
		INpcSwing val4 = (INpcSwing)(object)((option is INpcSwing) ? option : null);
		if (val4 != null && (int)((INpcLeisureInteractType)val4).Type == 1)
		{
			WorldEntity? worldEntity2 = CreatureModel.Instance.GetEntityByPbDataId(val4.TargetNpcId)?.Entity;
			if (worldEntity2 != null)
			{
				((Entity)worldEntity2).GetComponent<CharacterSwingComponent>()?.StartSwing(val4.SwingDa, val4.EntityId, val4.SkipSitDown);
			}
		}
	}
}
