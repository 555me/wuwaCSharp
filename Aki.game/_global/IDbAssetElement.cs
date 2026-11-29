using System.Collections.Generic;

public interface IDbAssetElement
{
	List<string> ActorClass { get; set; }

	List<string> Animations { get; set; }

	List<string> Effects { get; set; }

	List<string> Audios { get; set; }

	List<string> Meshes { get; set; }

	List<string> Materials { get; set; }

	List<string> AnimationBlueprints { get; set; }

	List<string> Others { get; set; }
}
