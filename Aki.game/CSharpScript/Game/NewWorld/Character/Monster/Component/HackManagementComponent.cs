using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.GenericPrompt;

namespace CSharpScript.Game.NewWorld.Character.Monster.Component;

public class HackManagementComponent : EntityComponent
{
	private HackManagementComponent? Config;

	private CreatureDataComponent? CreatureDataComp;

	private BaseTagComponent? TagComp;

	private int MaxHackCount;

	private readonly List<Entity> CurrentHackEntity = new List<Entity>();

	private bool HackNumIsEmpty;

	private double LastShowTipTime;

	public override bool NeedStartInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object param = args.GetP1<CreateEntityData>().GetParam<HackManagementComponent>();
		Config = (HackManagementComponent?)((param is HackManagementComponent) ? param : null);
		MaxHackCount = Config.MaxHackingCount;
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CreatureDataComp?.PbHackingEntities != null)
		{
			long[] pbHackingEntities = CreatureDataComp.PbHackingEntities;
			foreach (long creatureDataId in pbHackingEntities)
			{
				EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
				if (entity != null)
				{
					WorldEntity? entity2 = entity.Entity;
					if (entity2 != null && ((ObjectBase)entity2).Valid)
					{
						CurrentHackEntity.Add((Entity)(object)entity.Entity);
					}
				}
			}
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		TagComp?.AddTag(HackManagementConstants.NUM_TAG_ID);
		int remainingHackNumber = GetRemainingHackNumber();
		if (remainingHackNumber > 1)
		{
			TagComp?.TagContainer.UpdateExactTag(ETagChannel.Common, HackManagementConstants.NUM_TAG_ID, remainingHackNumber - 1);
		}
		TagComp?.AddTagAddOrRemoveListener(HackManagementConstants.NUM_IS_EMPTY_TAG_ID, (int tag, bool tagExist) =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				HackNumIsEmpty = tagExist;
			}), 100f, (Stat)null, (string)null, true, 1f);
		});
		TagComp?.AddTagAddOrRemoveListener(HackManagementConstants.HACKING_TAG_ID, HackingTagListener);
		return true;
	}

	private void HackingTagListener(int tag, bool tagExist)
	{
		double num = Time.Instance.Now - LastShowTipTime;
		if (tagExist && HackNumIsEmpty && num > 1000.0)
		{
			LastShowTipTime = Time.Instance.Now;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ClientErrorCode_0_Text", (string)null);
			GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.FloatLinePrompt, null, null, new object[1] { localTextNew });
		}
	}

	public bool CanHack()
	{
		return CurrentHackEntity.Count < MaxHackCount;
	}

	public void AddHackEntity(Entity entity)
	{
		CurrentHackEntity.Add(entity);
		TagComp?.TagContainer.UpdateExactTag(ETagChannel.Common, HackManagementConstants.NUM_TAG_ID, -1);
	}

	public void RemoveHackEntity(Entity entity)
	{
		int num = CurrentHackEntity.IndexOf(entity);
		if (num != -1)
		{
			CurrentHackEntity.RemoveAt(num);
			TagComp?.TagContainer.UpdateExactTag(ETagChannel.Common, HackManagementConstants.NUM_TAG_ID, 1);
		}
	}

	public int GetRemainingHackNumber()
	{
		return Math.Max(0, MaxHackCount - CurrentHackEntity.Count);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		HackManagementComponent hackManagementComponent = (HackManagementComponent)(object)componentTemplate;
		if (hackManagementComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (hackManagementComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (hackManagementComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		MaxHackCount = hackManagementComponent.MaxHackCount;
		if (hackManagementComponent.CurrentHackEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentHackEntity), "CurrentHackEntity"))
		{
			return false;
		}
		HackNumIsEmpty = hackManagementComponent.HackNumIsEmpty;
		LastShowTipTime = hackManagementComponent.LastShowTipTime;
		return true;
	}
}
