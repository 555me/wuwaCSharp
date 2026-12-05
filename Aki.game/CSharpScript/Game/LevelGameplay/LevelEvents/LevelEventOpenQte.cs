using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventOpenQte : LevelEventBase
{
	public LevelEventOpenQte(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		OpenQteAction val = (OpenQteAction)(object)((inParams is OpenQteAction) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		bool flag = false;
		EOpenQteType type = val.Config.Type;
		flag = (((int)type == 0) ? ExecutePanelQte(val, context) : ((int)type == 1 && ExecuteLevelQte(val, context)));
		FinishExecute(flag);
	}

	private bool ExecutePanelQte(OpenQteAction param, GeneralContext context)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		IOpenQteConfig config = param.Config;
		IOpenPanelQteQte val = (IOpenPanelQteQte)(object)((config is IOpenPanelQteQte) ? config : null);
		if (val == null || (int)((IOpenQteConfig)val).Type != 0)
		{
			return false;
		}
		PanelQteController.Instance.StartLevelEventQte(val.Id);
		return true;
	}

	private bool ExecuteLevelQte(OpenQteAction param, GeneralContext context)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		IOpenQteConfig config = param.Config;
		IOpenLevelQte val = (IOpenLevelQte)(object)((config is IOpenLevelQte) ? config : null);
		if (val == null || (int)((IOpenQteConfig)val).Type != 1)
		{
			return false;
		}
		Entity targetEntityByContext = GetTargetEntityByContext(val.LevelQteEntity, context);
		if (targetEntityByContext == null || !((ObjectBase)targetEntityByContext).Valid)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[LevelEventOpenQte] 找不到对应的QTE实体", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		LevelQteComponent component = targetEntityByContext.GetComponent<LevelQteComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[LevelEventOpenQte] 实体缺少LevelQte组件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return component.StartQte();
	}

	private Entity? GetTargetEntityByContext(ITargetEntityType targetEntityConfig, GeneralContext context)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		Entity result = null;
		ETargetEntityType type = targetEntityConfig.Type;
		switch ((int)type)
		{
		case 3:
			result = Global.BaseCharacter?.GetEntityNoBlueprint();
			break;
		case 2:
			if (!(context is TriggerContext triggerContext2) || !triggerContext2.OtherEntityId.HasValue)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)40, "[LevelEventOpenQte] context数据异常", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				result = (Entity)(object)CreatureModel.Instance?.GetEntityById(triggerContext2.OtherEntityId.Value)?.Entity;
			}
			break;
		case 1:
			if (context is TriggerContext triggerContext && triggerContext.TriggerEntityId.HasValue)
			{
				result = (Entity)(object)CreatureModel.Instance?.GetEntityById(triggerContext.TriggerEntityId.Value)?.Entity;
			}
			else if (context is EntityContext entityContext && entityContext.EntityId.HasValue)
			{
				result = (Entity)(object)CreatureModel.Instance?.GetEntityById(entityContext.EntityId.Value)?.Entity;
			}
			break;
		case 0:
			result = (Entity)(object)CreatureModel.Instance?.GetEntityByPbDataId(((ITargetEntity)targetEntityConfig).EntityId)?.Entity;
			break;
		}
		return result;
	}
}
