using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;

public interface IUiMorphId
{
	string? MainMeshPath { get; set; }

	string? AnimPath { get; set; }

	List<string>? ChildMeshPathList { get; set; }

	TArray<SModelDecorationConfig> DecorationMeshConfigArray { get; set; }

	string? RoleBody { get; set; }
}
