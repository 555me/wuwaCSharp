namespace CSharpScript.Game.Module.Manufacture.Compose;

public class IBaseItemData
{
	public EComposeListType MainType { get; set; }

	public int ConfigId { get; set; }

	public bool IsNew { get; set; }

	public int Quality { get; set; }

	public double ExistStartTime { get; set; }

	public double ExistEndTime { get; set; }

	public int MadeCountInLimitTime { get; set; }

	public int TotalMakeCountInLimitTime { get; set; }

	public bool IsLimitForever { get; set; }

	public int IsUnlock { get; set; }

	public int GroupId { get; set; }

	public int SortId { get; set; }

	public int ExchangeParam { get; set; }
}
