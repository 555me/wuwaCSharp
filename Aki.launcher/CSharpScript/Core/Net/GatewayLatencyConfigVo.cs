namespace CSharpScript.Core.Net;

public class GatewayLatencyConfigVo
{
	public bool enabled = true;

	public int count;

	public int timeoutMs;

	public override string ToString()
	{
		return $"GatewayLatencyConfigVo(Enabled={enabled}, Count={count}, TimeoutMs={timeoutMs}ms)";
	}
}
