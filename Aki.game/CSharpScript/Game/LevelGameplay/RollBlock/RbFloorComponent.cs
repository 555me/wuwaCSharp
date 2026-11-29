using System;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RbFloorComponent : RbBaseComponent
{
	private CreatureDataComponent? CreatureDataComp;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CreatureDataComp == null)
		{
			Log.Instance.Error((ELogModule)307, (ELogAuthor)32, "[RbItemComp] CreatureDataComp is null", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		object obj;
		if (creatureDataComp == null)
		{
			obj = null;
		}
		else
		{
			RbFloorComponentPb? rbFloorInfo = creatureDataComp.RbFloorInfo;
			obj = ((rbFloorInfo != null) ? rbFloorInfo.OccupiedCellPositions : null);
		}
		RepeatedField<RbGridPosition> val = (RepeatedField<RbGridPosition>)obj;
		if (val != null)
		{
			foreach (RbGridPosition item in val)
			{
				OccupiedCellIndex.Add(new JigsawIndex(item.X, item.Y));
			}
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((RbFloorComponent)(object)componentTemplate).CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		return true;
	}
}
