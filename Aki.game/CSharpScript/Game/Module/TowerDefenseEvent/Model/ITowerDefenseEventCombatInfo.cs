using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventCombatInfo
{
	long Uid { get; set; }

	long OwnerId { get; set; }

	int TemplateId { get; set; }

	int CombatId { get; set; }

	int SubTypeId { get; set; }

	string? PrefabPath { get; set; }

	string? AssetPath { get; set; }

	int PropertyId { get; set; }

	int? SplineId { get; set; }

	Dictionary<int, int>? BuffIdLayers { get; set; }

	Vector Position { get; set; }

	Rotator Rotation { get; set; }

	Dictionary<ETowerDefenseEventCombatExtraInfoType, CombatExtraInfoBase>? ExtraInfo { get; set; }

	void Update(ITowerDefenseEventCombatInfo other);

	bool IsValid();

	void Reset();

	void Release();

	ITowerDefenseEventCombatInfo Clone();
}
