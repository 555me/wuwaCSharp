using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.LevelplayCapability;

public class LevelEventToggleDragActorPlay : LevelEventBase
{
	public LevelEventToggleDragActorPlay(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		ToggleDragActorPlay val = (ToggleDragActorPlay)(object)((inParams is ToggleDragActorPlay) ? inParams : null);
		EToggleDragActorPlayType type = val.Config.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				SplineConstrainedDragController.Instance.DisableDragActorPlay();
			}
		}
		else
		{
			SplineConstrainedDragController instance = SplineConstrainedDragController.Instance;
			IToggleDragActorPlayType config = val.Config;
			instance.EnableDragActorPlay((IToggleDragActorPlayEnable)(object)((config is IToggleDragActorPlayEnable) ? config : null));
		}
	}
}
