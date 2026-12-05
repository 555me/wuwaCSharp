using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class CardItemData : ICardItemData
{
	public int Id { get; set; }

	public List<ITalkOption> Options { get; set; }

	public string Tid { get; set; }

	public int WhoId { get; set; }

	public string BackGroundConfig { get; set; }
}
