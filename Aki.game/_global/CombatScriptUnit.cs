public class CombatScriptUnit
{
	public string Cmd;

	public string Body;

	public string ViewName;

	public string Introduction;

	public CombatScriptUnit(string cmd, string body, string viewName, string introduction)
	{
		Cmd = cmd;
		Body = body;
		ViewName = viewName;
		Introduction = introduction;
	}

	public override string ToString()
	{
		return "-------------------------------------------------------------------------\n        -指令名称： " + ViewName + "\n        -指令介绍： " + Introduction + "\n        -指令详情： " + Cmd + "\n        -指令具体内容： " + Body + "\n";
	}
}
