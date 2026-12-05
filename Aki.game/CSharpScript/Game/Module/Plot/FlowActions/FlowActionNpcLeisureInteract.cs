using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionNpcLeisureInteract : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected I4, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		NpcLeisureInteract val2 = (NpcLeisureInteract)(object)((val is NpcLeisureInteract) ? val : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)43, " LevelEventNpcLeisureInteract, 坐下参数为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ENpcLeisureInteract type = val2.Option.Type;
		switch ((int)type)
		{
		case 2:
		{
			WorldEntity? worldEntity2 = CreatureModel.Instance.GetEntityByPbDataId(((INpcSwingGetUp)val2.Option).TargetNpcId)?.Entity;
			if (worldEntity2 != null)
			{
				((Entity)worldEntity2).GetComponent<CharacterSwingComponent>()?.ExitLoopSwing();
			}
			break;
		}
		case 1:
		{
			WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(((INpcSwing)val2.Option).TargetNpcId)?.Entity;
			if (worldEntity != null)
			{
				((Entity)worldEntity).GetComponent<CharacterSwingComponent>()?.StartSwing(((INpcSwing)val2.Option).SwingDa, ((INpcSwing)val2.Option).EntityId, ((INpcSwing)val2.Option).SkipSitDown == true);
			}
			break;
		}
		case 0:
			break;
		}
	}
}
