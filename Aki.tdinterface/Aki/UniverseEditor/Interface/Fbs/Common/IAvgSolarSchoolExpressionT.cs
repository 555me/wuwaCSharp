namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IAvgSolarSchoolExpressionT
{
	public int Id { get; set; }

	public string Name { get; set; }

	public string BodyAnimation { get; set; }

	public string MouthAnimation { get; set; }

	public string MouthOpenSmallAnimation { get; set; }

	public string MouthOpenLargeAnimation { get; set; }

	public string EyeAnimation { get; set; }

	public string BlinkAnimation { get; set; }

	public IAvgSolarSchoolExpressionT()
	{
		Id = 0;
		Name = null;
		BodyAnimation = null;
		MouthAnimation = null;
		MouthOpenSmallAnimation = null;
		MouthOpenLargeAnimation = null;
		EyeAnimation = null;
		BlinkAnimation = null;
	}
}
