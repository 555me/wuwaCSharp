using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu;

public class MenuTool
{
	public static IReadOnlyList<LanguageDefine> GetLanguageDefineData()
	{
		return LanguageSystem.Instance.GetAllLanguageDefines();
	}
}
