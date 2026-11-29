namespace CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;

public class SortData : ISortData
{
	public int RuleId { get; set; }

	public ESortDataType DataType { get; set; }

	public int SelectedRule { get; set; }
}
