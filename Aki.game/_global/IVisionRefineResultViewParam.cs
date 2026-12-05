using Aki.Protocol;

public interface IVisionRefineResultViewParam
{
	PhantomPolishResponse? Response { get; set; }

	PhantomBatchPolishResponse? ResponseBatch { get; set; }

	bool ShowTips { get; set; }

	int? PropIndexId { get; set; }
}
