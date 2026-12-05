using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Common.Component;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterOutlookComponent : BaseOutlookComponent
{
	protected CharacterActorComponent? ActorComp;

	protected CharRenderingComponent? CharRenderComp;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (ActorComp != null)
		{
			SkelMeshComp = ((ACharacter)ActorComp.Actor).Mesh;
			CharRenderComp = ActorComp.Actor.CharRenderingComponent;
		}
		return true;
	}

	protected override void OnActivate()
	{
		((EntityComponent)this).OnActivate();
		RefreshOrnaments();
	}

	public void RefreshOrnaments()
	{
		if (ActorComp != null)
		{
			int skinId = ActorComp.CreatureData.GetSkinId();
			List<int> decorationIds = RoleUtils.MergeDefaultOrnaments(ActorComp.CreatureData.GetOrnamentIds(), skinId);
			EquipDecoration(decorationIds);
		}
	}

	public void OnEntityDressOrnamentChangeNotify(EntityDressOrnamentChangeNotify notify)
	{
		if (ActorComp == null)
		{
			return;
		}
		List<int> list = new List<int>();
		OrnamentComponentPb ornamentComponentPb = notify.OrnamentComponentPb;
		if (((ornamentComponentPb != null) ? ornamentComponentPb.OrnamentIds : null) != null)
		{
			RepeatedField<int> ornamentIds = notify.OrnamentComponentPb.OrnamentIds;
			list = new List<int>(ornamentIds.Count);
			for (int i = 0; i < ornamentIds.Count; i++)
			{
				list.Add(ornamentIds[i]);
			}
		}
		ActorComp.CreatureData.SetOrnamentIds(list);
		int skinId = ActorComp.CreatureData.GetSkinId();
		List<int> decorationIds = RoleUtils.MergeDefaultOrnaments(list, skinId);
		EquipDecoration(decorationIds);
	}

	protected override void AddRenderMesh(DecorationItem item)
	{
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (component != null && item.MeshComp != null)
		{
			component.Actor.CharRenderingComponent.AddComponent(((UnrealUObject)item.MeshComp).GetName(), (UMeshComponent)(object)item.MeshComp);
		}
	}

	protected override int? GetDecorationModelId(int decorationId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigOrnamentById.GetConfig(decorationId, true);
		if (!config.HasValue)
		{
			return null;
		}
		Ornament value = config.Value;
		if (value.ModelIdLength <= 0)
		{
			return null;
		}
		if (IsFemaleMainRole())
		{
			value = config.Value;
			if (value.ModelIdLength > 1)
			{
				value = config.Value;
				return value.ModelId(1);
			}
		}
		value = config.Value;
		if (value.ModelIdLength > 0)
		{
			value = config.Value;
			return value.ModelId(0);
		}
		return null;
	}

	public override int GetSkinId()
	{
		return ActorComp?.CreatureData.GetSkinId() ?? 0;
	}

	private bool IsFemaleMainRole()
	{
		if (ActorComp == null)
		{
			return false;
		}
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(ActorComp.CreatureData.GetPbDataId());
		if (RoleModel.Instance.IsMainRole(baseRoleId))
		{
			return PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterOutlookComponent characterOutlookComponent = (CharacterOutlookComponent)(object)componentTemplate;
		if (characterOutlookComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterOutlookComponent.CharRenderComp == null)
		{
			CharRenderComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharRenderComp), "CharRenderComp"))
		{
			return false;
		}
		return true;
	}
}
