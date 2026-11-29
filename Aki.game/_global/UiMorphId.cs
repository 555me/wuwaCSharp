using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;

public class UiMorphId : IUiMorphId
{
	public string? MainMeshPath { get; set; }

	public string? AnimPath { get; set; }

	public List<string>? ChildMeshPathList { get; set; }

	public TArray<SModelDecorationConfig> DecorationMeshConfigArray { get; set; } = new TArray<SModelDecorationConfig>();

	public string? RoleBody { get; set; }
}
