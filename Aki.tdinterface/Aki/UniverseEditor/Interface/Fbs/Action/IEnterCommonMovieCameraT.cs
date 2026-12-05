namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterCommonMovieCameraT
{
	public EMovieCameraType Type { get; set; }

	public string RowName { get; set; }

	public int SpecElementIndex { get; set; }

	public byte NullMask { get; set; }

	public IEnterCommonMovieCameraT()
	{
		Type = EMovieCameraType.Common;
		RowName = null;
		SpecElementIndex = 0;
		NullMask = 0;
	}
}
