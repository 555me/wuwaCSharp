using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetExploreState : LevelEventBase
{
	public LevelEventSetExploreState(int Id)
		: base(Id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (inParams == null)
		{
			return;
		}
		ITeleControlConfig config = ((SetExploreState)((inParams is SetExploreState) ? inParams : null)).Config;
		if (config != null)
		{
			ETeleControlType teleControlType = config.TeleControlType;
			if ((int)teleControlType == 0)
			{
				ManipulaterModel.Instance.SetManipulateMode(ManipulaterModel.EManipulaterMode.BigWorld);
			}
			else if ((int)teleControlType == 1)
			{
				ManipulaterModel.Instance.SetManipulateMode(ManipulaterModel.EManipulaterMode.Boss);
			}
		}
	}
}
