using System.Collections.Generic;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class IQueryProductResult
{
	public string FailReason;

	public bool NeedReLogin;

	public List<DisplayProductInfo>? DataList;
}
