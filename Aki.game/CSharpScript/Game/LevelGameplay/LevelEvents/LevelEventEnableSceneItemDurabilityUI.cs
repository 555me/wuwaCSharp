using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableSceneItemDurabilityUI : LevelEventBase
{
	private int PbDataId;

	private bool IsVisible;

	public LevelEventEnableSceneItemDurabilityUI(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		IHealthBarDisplayClientFunction val = (IHealthBarDisplayClientFunction)(object)((inParams is IHealthBarDisplayClientFunction) ? inParams : null);
		PbDataId = val.EntityId;
		IsVisible = val.IsVisible;
		if (IsVisible)
		{
			CreateWaitEntityTask(PbDataId);
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PbDataId);
		if (entityByPbDataId != null && entityByPbDataId.Valid)
		{
			EventSystem.Instance.Emit<int, bool, int?, int?, string>(EEventName.OnEnableSceneItemDurabilityUI, entityByPbDataId.Id, p2: false, null, null, null);
		}
		else
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)80, "[可破坏物耐久度UI]隐藏时实体不存在", new ReadOnlySpan<(string, object)>(("PbDataId", (object)PbDataId)));
		}
		FinishExecute(value: true);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PbDataId);
		if (entityByPbDataId == null || !entityByPbDataId.Valid)
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)80, "[可破坏物耐久度UI]显示时实体不存在", new ReadOnlySpan<(string, object)>(("PbDataId", (object)PbDataId)));
			FinishExecute(value: false);
			return;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		SceneItemDamageComponent component2 = ((Entity)entity).GetComponent<SceneItemDamageComponent>();
		EventSystem.Instance.Emit(EEventName.OnEnableSceneItemDurabilityUI, entityByPbDataId.Id, true, (int?)component.GetDurabilityValue(), (int?)(((int?)component2?.GetMaxDurablePoint()) ?? 100), component.GetEntityTidName() ?? "");
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		PbDataId = 0;
		IsVisible = false;
	}
}
