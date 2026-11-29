using System.Collections.Generic;

public interface IPinballBattleCombatInfo
{
	EPinballBattleEntityType EntityType { get; set; }

	int Uid { get; set; }

	int OwnerId { get; set; }

	int TemplateId { get; set; }

	int CombatId { get; set; }

	int SubTypeId { get; set; }

	string? PrefabPath { get; set; }

	string? AssetPath { get; set; }

	int PropertyId { get; set; }

	int? SplineId { get; set; }

	Dictionary<int, int>? BuffIdLayers { get; set; }

	Dictionary<int, int>? AttributeMap { get; set; }

	Vector Position { get; set; }

	Rotator Rotation { get; set; }

	void Update(IPinballBattleCombatInfo other);

	bool IsValid();

	void Reset();

	void Release();

	IPinballBattleCombatInfo Clone();
}
