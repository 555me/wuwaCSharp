using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Character.Custom.Components.Range;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.NewWorld.Character.Custom.Components;

public class TriggerComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private RangeComponent? RangeComp;

	private TriggerComponent? Config;

	private int EntityConfigId;

	public List<ActionInfo>? Actions
	{
		get
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Invalid comparison between Unknown and I4
			TriggerComponent? config = Config;
			if (config != null && config.ClientPrePerformance == true)
			{
				TriggerComponent? config2 = Config;
				if (((config2 != null) ? config2.Actions : null) != null)
				{
					List<ActionInfo> list = new List<ActionInfo>();
					{
						foreach (ActionInfo action in Config.Actions)
						{
							if ((int)action.Name != 57)
							{
								list.Add(action);
							}
						}
						return list;
					}
				}
				return null;
			}
			TriggerComponent? config3 = Config;
			if (config3 == null)
			{
				return null;
			}
			return config3.Actions;
		}
	}

	public List<ActionInfo>? ExitActions
	{
		get
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Invalid comparison between Unknown and I4
			TriggerComponent? config = Config;
			if (config != null && config.ClientPrePerformance == true)
			{
				TriggerComponent? config2 = Config;
				object obj;
				if (config2 == null)
				{
					obj = null;
				}
				else
				{
					ITriggerExitConfig exitConfig = config2.ExitConfig;
					obj = ((exitConfig != null) ? exitConfig.Actions : null);
				}
				if (obj != null)
				{
					List<ActionInfo> list = new List<ActionInfo>();
					{
						foreach (ActionInfo action in Config.ExitConfig.Actions)
						{
							if ((int)action.Name != 57)
							{
								list.Add(action);
							}
						}
						return list;
					}
				}
				return null;
			}
			TriggerComponent? config3 = Config;
			if (config3 == null)
			{
				return null;
			}
			ITriggerExitConfig exitConfig2 = config3.ExitConfig;
			if (exitConfig2 == null)
			{
				return null;
			}
			return exitConfig2.Actions;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? obj = ((args == null) ? null : args.GetP1<CreateEntityData>()?.GetParam<TriggerComponent>());
		TriggerComponent config = (TriggerComponent)((obj is TriggerComponent) ? obj : null);
		PawnSensoryInfoComponent component = ((EntityComponent)this).Entity.GetComponent<PawnSensoryInfoComponent>();
		if (component != null && component.LogicRange == 0f)
		{
			component.SetLogicRange(300f);
		}
		Config = config;
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		EntityConfigId = CreatureDataComp.GetPbDataId();
		return true;
	}

	protected override bool OnStart()
	{
		RangeComp = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		if (RangeComp == null)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "[TriggerComponent] RangeComp缺失", new ReadOnlySpan<(string, object)>(("ConfigId", (object)EntityConfigId)));
			return false;
		}
		TriggerComponent? config = Config;
		if (config != null && config.OnlineDisableTip == true && !RangeComponentMessageManager.Instance.HasMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)0, OnServerMessageEmit))
		{
			RangeComponentMessageManager.Instance.RegisterMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)0, OnServerMessageEmit);
		}
		return true;
	}

	protected override bool OnEnd()
	{
		Config = null;
		if (RangeComponentMessageManager.Instance.HasMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)0, OnServerMessageEmit))
		{
			RangeComponentMessageManager.Instance.UnRegisterMessage(((EntityComponent)this).Entity, (AccessRangeType)0, (AccessRangeResultType)0, OnServerMessageEmit);
		}
		return true;
	}

	public TriggerContext CreateTriggerContext(int targetId)
	{
		return TriggerContext.Create(((ObjectBase)((EntityComponent)this).Entity).Id, targetId);
	}

	private void OnServerMessageEmit(AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, Entity otherEntity, ErrorCode errorCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if ((int)errorCode == 700205 || (int)errorCode == 700204 || (int)errorCode == 600064)
		{
			LevelGamePlayController.Instance.ShowFakeErrorCodeTips();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		TriggerComponent triggerComponent = (TriggerComponent)(object)componentTemplate;
		if (triggerComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (triggerComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		if (triggerComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		EntityConfigId = triggerComponent.EntityConfigId;
		return true;
	}
}
