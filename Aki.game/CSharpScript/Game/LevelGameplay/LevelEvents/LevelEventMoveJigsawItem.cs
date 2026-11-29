using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventMoveJigsawItem : LevelEventBase
{
	private IMoveJigsawItem? Config;

	public LevelEventMoveJigsawItem(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		SetJigsawItem val = (SetJigsawItem)(object)((inParams is SetJigsawItem) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		Config = val.Config;
		List<int> list = new List<int>();
		list.Add(Config.ItemEntityId);
		list.Add(Config.FoundationEntityId);
		CreateWaitEntityTask(list);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(Config.ItemEntityId);
		EntityHandle entityByPbDataId2 = CreatureModel.Instance.GetEntityByPbDataId(Config.FoundationEntityId);
		SceneItemActorComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>();
		if (component == null)
		{
			return;
		}
		if (entityByPbDataId == null || entityByPbDataId2 == null)
		{
			FinishExecute(value: false);
			return;
		}
		SceneItemJigsawItemComponent component2 = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemJigsawItemComponent>();
		SceneItemJigsawBaseComponent component3 = ((Entity)entityByPbDataId2.Entity).GetComponent<SceneItemJigsawBaseComponent>();
		if (component2 == null || component3 == null)
		{
			FinishExecute(value: false);
			return;
		}
		SceneItemJigsawBaseComponent putDownBase = component2.PutDownBase;
		if (putDownBase != null)
		{
			SceneItemOutletComponent component4 = ((EntityComponent)putDownBase).Entity.GetComponent<SceneItemOutletComponent>();
			EItemFoundation type = (EItemFoundation)((component4 == null) ? 1 : ((int)component4.Config.Config.Type));
			putDownBase.PickUpItem(component2, component2.PutDownIndex, type);
		}
		JigsawIndex jigsawIndex = new JigsawIndex(Config.Destination.RowIndex, Config.Destination.ColumnIndex);
		SceneItemOutletComponent component5 = ((Entity)entityByPbDataId2.Entity).GetComponent<SceneItemOutletComponent>();
		EItemFoundation type2 = (EItemFoundation)((component5 == null) ? 1 : ((int)component5.Config.Config.Type));
		component3.PutDownItem(component2, jigsawIndex, type2);
		Vector blockLocationByIndex = component3.GetBlockLocationByIndex(jigsawIndex);
		component.SetActorLocation(blockLocationByIndex.ToUeVector(false), "LevelEventMoveJigsawItem");
		((Entity)entityByPbDataId.Entity).GetComponent<SceneItemMovementSyncComponent>()?.CollectSampleAndSend(immediately: true);
		component3.RequestMoveItem(component2, jigsawIndex);
		component3.CheckFinish();
		FinishExecute(value: true);
	}
}
