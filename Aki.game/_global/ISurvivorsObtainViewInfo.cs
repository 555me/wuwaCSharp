using System.Collections.Generic;
using Aki.Protocol;

public interface ISurvivorsObtainViewInfo
{
	string CaptionId { get; }

	string TitleId { get; }

	string ButtonId { get; }

	ISurvivorsChooseData ChooseData { get; }

	IList<GoodsDetail> GoodsList { get; }
}
