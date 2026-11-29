using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirWallSpawnerComponentT
{
	public bool Disabled { get; set; }

	public int SplineEntity { get; set; }

	public string WallName { get; set; }

	public float Thickness { get; set; }

	public float Height { get; set; }

	public EBiasDirection BiasDirection { get; set; }

	public bool IsExtend { get; set; }

	public bool HasCover { get; set; }

	public List<IActorRefT> WallActorsRef { get; set; }

	public IAirWallWholeSpawnModeT SpawnMode { get; set; }

	public byte NullMask { get; set; }

	public IAirWallSpawnerComponentT()
	{
		Disabled = false;
		SplineEntity = 0;
		WallName = null;
		Thickness = 0f;
		Height = 0f;
		BiasDirection = EBiasDirection.Inner;
		IsExtend = false;
		HasCover = false;
		WallActorsRef = null;
		SpawnMode = null;
		NullMask = 0;
	}
}
