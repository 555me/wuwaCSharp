using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableTakePhotoClip : LevelEventBase
{
	public LevelEventEnableTakePhotoClip(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (context.Type != EGeneralContextType.Entity)
		{
			return;
		}
		EntityContext entityContext = context as EntityContext;
		if (!string.IsNullOrEmpty(entityContext.SequencePath))
		{
			if (((EnableTakePhotoClip)((inParams is EnableTakePhotoClip) ? inParams : null)).Enable)
			{
				PhotographModel.Instance.SequenceInValidSectionSet.Add(entityContext.SequencePath);
			}
			else
			{
				PhotographModel.Instance.SequenceInValidSectionSet.Remove(entityContext.SequencePath);
			}
		}
	}
}
