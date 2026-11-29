using System.Collections.Generic;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RbBaseComponent : EntityComponent
{
	public int? IncId;

	public Vector? OriginForward;

	public Vector? OriginRight;

	public bool IsMainController;

	public List<JigsawIndex> OccupiedCellIndex = new List<JigsawIndex>();

	public virtual void RegisterToGameplay(int incId)
	{
		IncId = incId;
		OriginForward = RollBlockController.Instance.GetForwardVector(IncId.Value);
		OriginRight = RollBlockController.Instance.GetRightVector(IncId.Value);
	}

	public virtual bool IsMoving()
	{
		return false;
	}

	public virtual void OnActualShow()
	{
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RbBaseComponent rbBaseComponent = (RbBaseComponent)(object)componentTemplate;
		IncId = rbBaseComponent.IncId;
		if (rbBaseComponent.OriginForward == null)
		{
			OriginForward = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OriginForward), "OriginForward"))
		{
			return false;
		}
		if (rbBaseComponent.OriginRight == null)
		{
			OriginRight = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OriginRight), "OriginRight"))
		{
			return false;
		}
		IsMainController = rbBaseComponent.IsMainController;
		if (rbBaseComponent.OccupiedCellIndex == null)
		{
			OccupiedCellIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OccupiedCellIndex), "OccupiedCellIndex"))
		{
			return false;
		}
		return true;
	}
}
