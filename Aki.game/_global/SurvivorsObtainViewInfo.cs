using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsObtainViewInfo : ISurvivorsObtainViewInfo
{
	public string CaptionId { get; set; } = "";

	public string TitleId { get; set; } = "";

	public string ButtonId { get; set; } = "";

	public ISurvivorsChooseData ChooseData { get; set; }

	public IList<GoodsDetail> GoodsList { get; set; }
}
