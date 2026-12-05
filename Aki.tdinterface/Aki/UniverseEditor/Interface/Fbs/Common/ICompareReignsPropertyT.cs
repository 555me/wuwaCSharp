namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class ICompareReignsPropertyT
{
	public int PropertyId { get; set; }

	public EReignsPropertyCompare Compare { get; set; }

	public int Target { get; set; }

	public ICompareReignsPropertyT()
	{
		PropertyId = 0;
		Compare = EReignsPropertyCompare.Eq;
		Target = 0;
	}
}
