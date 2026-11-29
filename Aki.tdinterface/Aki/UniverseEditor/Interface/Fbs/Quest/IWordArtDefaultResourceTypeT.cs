namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWordArtDefaultResourceTypeT
{
	public EWordArtResourceType Type { get; set; }

	public float Scale { get; set; }

	public byte NullMask { get; set; }

	public IWordArtDefaultResourceTypeT()
	{
		Type = EWordArtResourceType.Default;
		Scale = 0f;
		NullMask = 0;
	}
}
