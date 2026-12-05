using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemPickInteractComponent : EntityComponent
{
	private SceneItemJigsawItemComponent? ItemComponent;

	private readonly List<int> SelectNieghtborEffects = new List<int>();

	private string? SelectEffectPathName;

	public JigsawIndex? Index => ItemComponent?.PutDownIndex;

	public SceneItemJigsawItemComponent? Item => ItemComponent;

	public override bool NeedStartInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemPickInteractComponent>();
		PickInteractComponent val = (PickInteractComponent)((param is PickInteractComponent) ? param : null);
		if (val != null)
		{
			IChessmanPickInteraction pickInteractType = val.PickInteractType;
			if (pickInteractType != null)
			{
				SelectEffectPathName = pickInteractType.AvailablePosEffect;
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		ItemComponent = ((EntityComponent)this).Entity.GetComponent<SceneItemJigsawItemComponent>();
		return true;
	}

	public void OnSelect()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (ItemComponent == null)
		{
			return;
		}
		List<Vector> list = ItemComponent.PutDownBase?.OnItemTicTacToeSelect(this);
		if (list == null || string.IsNullOrEmpty(SelectEffectPathName))
		{
			return;
		}
		foreach (Vector item in list)
		{
			int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), SelectEffectPathName, "PickInteractComponent.OnSelect", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
			if (EffectSystem.Instance.IsValid(num))
			{
				EffectSystem.Instance.GetEffectActor(num).D_K2_SetActorLocation(item.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				SelectNieghtborEffects.Add(num);
			}
		}
	}

	public void OnSelectEnd()
	{
		foreach (int selectNieghtborEffect in SelectNieghtborEffects)
		{
			EffectSystem.Instance.StopEffectById(selectNieghtborEffect, "PickInteractComponent.OnSelectEnd", immediately: false);
		}
		SelectNieghtborEffects.Clear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemPickInteractComponent sceneItemPickInteractComponent = (SceneItemPickInteractComponent)(object)componentTemplate;
		if (sceneItemPickInteractComponent.ItemComponent == null)
		{
			ItemComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ItemComponent), "ItemComponent"))
		{
			return false;
		}
		if (sceneItemPickInteractComponent.SelectNieghtborEffects != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelectNieghtborEffects), "SelectNieghtborEffects"))
		{
			return false;
		}
		SelectEffectPathName = sceneItemPickInteractComponent.SelectEffectPathName;
		return true;
	}
}
