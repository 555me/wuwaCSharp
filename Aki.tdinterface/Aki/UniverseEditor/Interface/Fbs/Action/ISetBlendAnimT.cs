namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBlendAnimT
{
	public IPlayerBlendAnimTargetT Target { get; set; }

	public TBlendAnimTypeUnion BlendType { get; set; }

	public ISetBlendAnimT()
	{
		Target = null;
		BlendType = null;
	}
}
