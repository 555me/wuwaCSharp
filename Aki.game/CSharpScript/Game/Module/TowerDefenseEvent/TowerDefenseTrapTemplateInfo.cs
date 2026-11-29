using CSharpScript.Game.Module.TowerDefenseEvent.Model;

namespace CSharpScript.Game.Module.TowerDefenseEvent;

public class TowerDefenseTrapTemplateInfo : TowerDefenseEventEntityModel, ITowerDefenseEventTrapBaseInfo, ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	public int ConfigId { get; set; }

	public int PrevConfigId { get; set; }

	public int TrapId { get; set; }

	public int Level { get; set; } = 1;

	public int BranchId { get; set; }

	public int DefaultCost { get; set; }

	public int DeconstructReturn { get; set; }

	public Vector2D GridSize { get; set; } = new Vector2D();

	public ETowerDefenseEventTrapPlacementType PlacementType { get; set; } = ETowerDefenseEventTrapPlacementType.Ground;

	public bool CanRotate { get; set; } = true;

	public int Degree { get; set; }

	public int GlobalDegree { get; set; }

	public override bool IsValid()
	{
		return false;
	}

	public bool IsInPreview()
	{
		return ConfigId > 0;
	}

	public override void Reset()
	{
		base.Reset();
		ConfigId = 0;
		PrevConfigId = 0;
		TrapId = 0;
		Level = 1;
		BranchId = 0;
		DefaultCost = 0;
		DeconstructReturn = 0;
		GridSize.Set(0.0, 0.0);
		PlacementType = ETowerDefenseEventTrapPlacementType.Ground;
		CanRotate = true;
		Degree = 0;
	}

	public void BeginInit(int configId)
	{
		PrevConfigId = ConfigId;
		ConfigId = configId;
	}

	public void EndInit()
	{
		Degree = (CanRotate ? GlobalDegree : 0);
	}

	public bool IsTargetLevel(int configId)
	{
		return ConfigId == configId;
	}

	public void Rotate()
	{
		if (CanRotate)
		{
			GlobalDegree += 90;
			if (GlobalDegree > 180)
			{
				GlobalDegree -= 360;
			}
			Degree = GlobalDegree;
		}
	}

	public bool GetConfigDirtyAndReset()
	{
		bool result = ConfigId != PrevConfigId;
		PrevConfigId = ConfigId;
		return result;
	}

	public TowerDefenseTrapTemplateInfo()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
	}
}
