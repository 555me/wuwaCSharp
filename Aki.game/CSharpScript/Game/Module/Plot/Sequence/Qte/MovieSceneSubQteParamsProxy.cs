namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class MovieSceneSubQteParamsProxy
{
	public readonly int SubQteId;

	public readonly QteSpineInfoProxy? SpineInfo;

	public MovieSceneSubQteParamsProxy(int subQteId, QteSpineInfoProxy? spineInfo)
	{
		SubQteId = subQteId;
		SpineInfo = spineInfo;
	}
}
