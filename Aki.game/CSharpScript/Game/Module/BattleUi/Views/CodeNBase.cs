using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CodeNBase
{
	public virtual Dictionary<string, int[]> GetCodeTable()
	{
		return new Dictionary<string, int[]>();
	}

	public virtual int SingleCodeLength()
	{
		return 0;
	}

	public virtual int SupportCharCount()
	{
		return GetCodeTable().Count;
	}
}
