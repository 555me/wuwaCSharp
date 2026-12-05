namespace CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;

public interface ISortData
{
	int RuleId { get; set; }

	ESortDataType DataType { get; set; }

	int SelectedRule { get; set; }
}
