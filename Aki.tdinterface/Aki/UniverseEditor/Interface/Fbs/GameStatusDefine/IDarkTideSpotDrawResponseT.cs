namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IDarkTideSpotDrawResponseT
{
	public int Code { get; set; }

	public string Message { get; set; }

	public IDarkTideSpotDrawResultT Result { get; set; }

	public IDarkTideSpotDrawResponseT()
	{
		Code = 0;
		Message = null;
		Result = null;
	}
}
