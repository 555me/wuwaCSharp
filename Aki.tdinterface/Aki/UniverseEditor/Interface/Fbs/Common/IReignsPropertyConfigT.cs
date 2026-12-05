namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IReignsPropertyConfigT
{
	public int Id { get; set; }

	public int BaseValue { get; set; }

	public int MaxValue { get; set; }

	public bool IsDefaultEnable { get; set; }

	public IReignsPropertyConfigT()
	{
		Id = 0;
		BaseValue = 0;
		MaxValue = 0;
		IsDefaultEnable = false;
	}
}
