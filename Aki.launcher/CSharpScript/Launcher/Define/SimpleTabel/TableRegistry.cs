using System;
using System.Collections.Generic;

namespace CSharpScript.Launcher.Define.SimpleTabel;

public class TableRegistry : IStaticVariableResetter
{
	private static Dictionary<string, object> TableMap;

	static TableRegistry()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void Register<TRow>(string name, Func<TableReader<TRow>> tableClass) where TRow : TableBaseRow
	{
		if (TableMap.ContainsKey(name))
		{
			LauncherLog.Instance.Warn("TableRegistry: 表 " + name + " 已经注册过了", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TableReader<TRow> value = tableClass();
		TableMap[name] = value;
	}

	public static void CreateStaticDefaultValue()
	{
		TableMap = new Dictionary<string, object>();
	}

	public static void ResetStaticDefaultValue()
	{
		TableMap = null;
	}
}
