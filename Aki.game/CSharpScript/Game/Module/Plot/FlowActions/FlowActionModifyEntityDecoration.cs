using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Npc.Component;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionModifyEntityDecoration : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		ModifyEntityDecoration val2 = (ModifyEntityDecoration)(object)((val is ModifyEntityDecoration) ? val : null);
		if (((val2 != null) ? val2.Config : null) == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[FlowActionModifyEntityDecoration] 饰品配置为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val2.EntityId);
		if (entityByPbDataId == null || !entityByPbDataId.IsInit)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[FlowActionModifyEntityDecoration] 找不到对应的Entity", new ReadOnlySpan<(string, object)>(("pbDataId", (object)val2.EntityId)));
			return;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		NpcOutlookComponent npcOutlookComponent = ((entity != null) ? ((Entity)entity).GetComponent<NpcOutlookComponent>() : null);
		if (npcOutlookComponent == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[FlowActionModifyEntityDecoration] 找不到对应的NpcOutlookComponent", new ReadOnlySpan<(string, object)>(("pbDataId", (object)val2.EntityId)));
			return;
		}
		IEntityDecorationConfig config = val2.Config;
		IAddEntityDecoration val3 = (IAddEntityDecoration)(object)((config is IAddEntityDecoration) ? config : null);
		if (val3 == null)
		{
			if (config is IRemoveEntityDecoration)
			{
				npcOutlookComponent.RemoveAllDecorations();
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("pbDataId", val2.EntityId);
			buffer[1] = ("Type", val2.Config.Type);
			instance.Warn((ELogModule)115, (ELogAuthor)27, "[FlowActionModifyEntityDecoration] 不支持的饰品操作类型", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			npcOutlookComponent.AddDecoration(val3.DecorationId);
		}
	}
}
