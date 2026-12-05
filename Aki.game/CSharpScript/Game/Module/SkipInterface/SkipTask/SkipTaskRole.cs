using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskRole : global::SkipTask
{
	private const string DEFAULT_PARAM = "0";

	protected override void OnRun(params object?[] data)
	{
		string text = (string)data[0];
		EUiTabViewName? openTabView = null;
		if (text != "0")
		{
			openTabView = new EUiTabViewName(text);
		}
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, 0, new List<int>(), openTabView);
		Finish();
	}
}
