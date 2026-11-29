using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class LevelQteComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private IQteType? QteConfig;

	private CommonQteContextBase? ActiveQteContext;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<LevelQteComponent>();
		LevelQteComponent val = (LevelQteComponent)((param is LevelQteComponent) ? param : null);
		QteConfig = (IQteType?)(object)val.QteConfig;
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		CommonQteContextBase? activeQteContext = ActiveQteContext;
		if (activeQteContext != null && activeQteContext.IsActive())
		{
			CommonQteController.Instance.StopQte(ActiveQteContext.HandleId);
		}
		return true;
	}

	public bool StartQte(bool restartIfSameQteExist = false)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if ((ActiveQteContext?.IsActive() ?? false) & restartIfSameQteExist)
		{
			CommonQteController.Instance.StopQte(ActiveQteContext.HandleId);
		}
		IQteType? qteConfig = QteConfig;
		Nullable val = ((qteConfig != null) ? new Nullable(qteConfig.Type) : ((Nullable)null));
		if (val.HasValue && (int)val.GetValueOrDefault() == 0)
		{
			ActiveQteContext = CommonQteController.Instance.StartQte(QteConfig.QteId, OnQteSuccess, OnQteFailed, EQteSource.Level);
			if (ActiveQteContext != null)
			{
				return true;
			}
		}
		return false;
	}

	public void StopQte()
	{
		CommonQteContextBase? activeQteContext = ActiveQteContext;
		if (activeQteContext != null && activeQteContext.IsActive())
		{
			CommonQteController.Instance.StopQte(ActiveQteContext.HandleId);
		}
	}

	public bool IsQteActive()
	{
		return ActiveQteContext?.IsActive() ?? false;
	}

	private void OnQteSuccess(CommonQteContextBase? context)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ActiveQteContext = null;
		List<ActionInfo> list = null;
		string text = null;
		IQteType? qteConfig = QteConfig;
		Nullable val = ((qteConfig != null) ? new Nullable(qteConfig.Type) : ((Nullable)null));
		if (val.HasValue && (int)val.GetValueOrDefault() == 0)
		{
			ISingleBtnQte val2 = (ISingleBtnQte)QteConfig;
			list = val2.SuccessCallback.Actions;
			text = val2.SuccessCallback.SendSelfEvent;
			if (list != null)
			{
				LevelGeneralController.Instance.ExecuteActionsNew(list, CreateEntityContext());
			}
			if (text != null)
			{
				LevelGeneralNetworks.RequestEntitySendEvent(CreatureDataComp.GetCreatureDataId(), text);
			}
		}
	}

	private void OnQteFailed(CommonQteContextBase? context)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ActiveQteContext = null;
		List<ActionInfo> list = null;
		string text = null;
		IQteType? qteConfig = QteConfig;
		Nullable val = ((qteConfig != null) ? new Nullable(qteConfig.Type) : ((Nullable)null));
		if (val.HasValue && (int)val.GetValueOrDefault() == 0)
		{
			ISingleBtnQte val2 = (ISingleBtnQte)QteConfig;
			list = val2.FailureCallback.Actions;
			text = val2.FailureCallback.SendSelfEvent;
			if (list != null)
			{
				LevelGeneralController.Instance.ExecuteActionsNew(list, CreateEntityContext());
			}
			if (text != null)
			{
				LevelGeneralNetworks.RequestEntitySendEvent(CreatureDataComp.GetCreatureDataId(), text);
			}
		}
	}

	private EntityContext CreateEntityContext()
	{
		EntityContext entityContext = EntityContext.Create(((ObjectBase)((EntityComponent)this).Entity).Id);
		entityContext.ClientExecuteActions = true;
		return entityContext;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		LevelQteComponent levelQteComponent = (LevelQteComponent)(object)componentTemplate;
		if (levelQteComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (levelQteComponent.QteConfig == null)
		{
			QteConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QteConfig), "QteConfig"))
		{
			return false;
		}
		if (levelQteComponent.ActiveQteContext == null)
		{
			ActiveQteContext = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActiveQteContext), "ActiveQteContext"))
		{
			return false;
		}
		return true;
	}
}
