namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBaseCurveT
{
	public EBaseCurveType Type { get; set; }

	public float N { get; set; }

	public string CurveAsset { get; set; }

	public IBaseCurveT()
	{
		Type = EBaseCurveType.None;
		N = 0f;
		CurveAsset = null;
	}
}
