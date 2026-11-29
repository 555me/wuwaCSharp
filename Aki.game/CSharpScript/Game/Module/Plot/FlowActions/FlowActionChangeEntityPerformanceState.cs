using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeEntityPerformanceState : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		ChangeEntityPrefabPerformance val2 = (ChangeEntityPrefabPerformance)(object)((val is ChangeEntityPrefabPerformance) ? val : null);
		if (val2 == null)
		{
			return;
		}
		int? num = null;
		EntityHandle entityHandle = null;
		string text = "";
		EChangeEntityPrefabPerformanceType type = val2.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				num = GetSelfEntityId();
				entityHandle = CreatureModel.Instance.GetEntityById(num.Value);
				text = ((IChangeSelfEntityPrefabPerformance)val2).PerformanceTag;
			}
		}
		else
		{
			num = ((IChangeTargetEntityPrefabPerformance)val2).EntityId;
			entityHandle = CreatureModel.Instance.GetEntityByPbDataId(num.Value);
			text = ((IChangeTargetEntityPrefabPerformance)val2).PerformanceTag;
		}
		if (entityHandle == null || !entityHandle.IsInit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("pbDataId", num);
			buffer[1] = ("Type", val2.Type);
			instance.Warn((ELogModule)115, (ELogAuthor)7, "[ FlowActionChangeEntityPerformanceState] 找不到对应的Entity", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemStateComponent>() : null);
		}
		SceneItemStateComponent sceneItemStateComponent = (SceneItemStateComponent)obj;
		if (sceneItemStateComponent == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)7, "[FlowActionChangeEntityPerformanceState] 找不到对应的SceneItemStateComponent", new ReadOnlySpan<(string, object)>(("pbDataId", (object)num)));
			return;
		}
		int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
		if (tagIdByName == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("pbDataId", num);
			buffer2[1] = ("Type", val2.Type);
			instance2.Warn((ELogModule)115, (ELogAuthor)7, "[FlowActionChangeEntityPerformanceState] 找不到对应的StateTag", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			sceneItemStateComponent.ChangePerformanceState(tagIdByName);
		}
	}

	private int GetSelfEntityId()
	{
		int? num = null;
		switch (Context.Context.Type)
		{
		case EGeneralContextType.Entity:
			num = (Context.Context as EntityContext).EntityId;
			break;
		case EGeneralContextType.Trigger:
			num = (Context.Context as TriggerContext).TriggerEntityId;
			break;
		}
		return num.GetValueOrDefault();
	}
}
