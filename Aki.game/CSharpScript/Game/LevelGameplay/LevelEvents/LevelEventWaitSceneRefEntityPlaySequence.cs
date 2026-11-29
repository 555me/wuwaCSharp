using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventWaitSceneRefEntityPlaySequence(int id) : LevelEventBase(id)
{
	private int PbDataId;

	private string Mark = "";

	private bool EntityReady;

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		WaitUntilLevelSequenceReachMark val = (WaitUntilLevelSequenceReachMark)(object)((inParams is WaitUntilLevelSequenceReachMark) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventWaitSceneRefEntityPlaySequence失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PbDataId = val.EntityId;
		Mark = val.Mark;
		EntityReady = false;
		CreateWaitEntityTask(val.EntityId);
		if (CheckEntityPlaySequenceFinished(val.EntityId, val.Mark))
		{
			FinishExecute(value: true);
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		EntityReady = true;
	}

	protected override void OnTick(float deltaTime)
	{
		if (CheckEntityPlaySequenceFinished(PbDataId, Mark))
		{
			FinishExecute(value: true);
		}
	}

	private bool CheckEntityPlaySequenceFinished(int pbDataId, string mark)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		if (entityByPbDataId != null)
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true && EntityReady)
			{
				SceneItemReferenceComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemReferenceComponent>();
				if (component == null)
				{
					Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "LevelEventWaitSceneRefEntityPlaySequence:找不到实体身上的SceneItemReferenceComponent组件", new ReadOnlySpan<(string, object)>(("pbDataId", (object)pbDataId)));
					return true;
				}
				return component.IsPlayToMarkFinished(mark);
			}
		}
		return true;
	}
}
