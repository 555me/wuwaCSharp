namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IWoodenBoxProliferateParamsT
{
	public EParamsPreset Type { get; set; }

	public TWoodenBoxProliferateSpawnConfigUnion SpawnConfig { get; set; }

	public EWoodenBoxProliferateVisualType ProliferateVisualType { get; set; }

	public string ProliferateReadyState { get; set; }

	public string ProliferatedState { get; set; }

	public float ProliferateDuration { get; set; }

	public byte NullMask { get; set; }

	public IWoodenBoxProliferateParamsT()
	{
		Type = EParamsPreset.Decal;
		SpawnConfig = null;
		ProliferateVisualType = EWoodenBoxProliferateVisualType.SlenderJadeBamboo;
		ProliferateReadyState = null;
		ProliferatedState = null;
		ProliferateDuration = 0f;
		NullMask = 0;
	}
}
