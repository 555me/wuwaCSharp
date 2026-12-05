using System;

namespace CSharpScript.Game.Module.Common.NumberSelect;

public class INumberSelectData
{
	public int MaxNumber { get; set; }

	public Func<int, TableTextArgNew>? GetExchangeTableText { get; set; }

	public Action<int> ValueChangeFunction { get; set; }
}
