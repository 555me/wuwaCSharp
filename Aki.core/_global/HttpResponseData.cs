public class HttpResponseData
{
	public readonly bool Success;

	public readonly int Code;

	public readonly string Data;

	public HttpResponseData(bool Success, int Code, string Data)
	{
		this.Success = Success;
		this.Code = Code;
		this.Data = Data;
	}
}
