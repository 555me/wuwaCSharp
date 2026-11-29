using System.Collections.Generic;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class IQueryGoodsResponse
{
	public List<IQueryGoodsResponseData> data;

	public int code;

	public string msg;

	public long timestamp;
}
