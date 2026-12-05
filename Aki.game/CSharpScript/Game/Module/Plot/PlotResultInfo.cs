namespace CSharpScript.Game.Module.Plot;

public class PlotResultInfo
{
	public string? FlowListName;

	public int? FlowId;

	public int? StateId;

	public long? FlowIncId;

	public EPlotResultCode ResultCode;

	private string? FormatIdInner;

	public string FormatId
	{
		get
		{
			if (FormatIdInner == null)
			{
				FormatIdInner = $"{FlowListName},{FlowId},{StateId}";
			}
			return FormatIdInner;
		}
	}

	public PlotResultInfo()
	{
		FlowListName = "";
		FlowId = 0;
		StateId = 0;
		FlowIncId = 0L;
		ResultCode = EPlotResultCode.Success;
	}

	public void Reset()
	{
		ResultCode = EPlotResultCode.Success;
	}
}
