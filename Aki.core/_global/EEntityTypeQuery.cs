using System;

[Flags]
public enum EEntityTypeQuery
{
	NormalEntity = 1,
	NormalEntityAlwaysTick = 2,
	NormalEntityAlwaysTickWhitoutNotRenderedGroup = 4,
	MoveSceneItem = 8,
	SimpleNPC = 0x10,
	NormalNPC = 0x20,
	PasserbyNPC = 0x40,
	Monster = PasserbyNPC,
	Animal = PasserbyNPC,
	Boss = 0x80,
	Team = 0x100,
	MasterRole = Team,
	MasterRoleDerivedMonster = Team,
	Vision = Team,
	SceneItem = NormalEntity | NormalEntityAlwaysTick | NormalEntityAlwaysTickWhitoutNotRenderedGroup | MoveSceneItem,
	Player = Team,
	Character = SimpleNPC | NormalNPC | PasserbyNPC | Boss | Team,
	SceneItemOrCharacter = Character | SceneItem,
	All = SceneItemOrCharacter,
	Custom = 0x200,
	MaxIndex = 9
}
