using Aki.Protocol;

public class VisionRefineResultViewParam : IVisionRefineResultViewParam
{
	public PhantomPolishResponse? Response { get; set; }

	public PhantomBatchPolishResponse? ResponseBatch { get; set; }

	public bool ShowTips { get; set; }

	public int? PropIndexId { get; set; }
}
