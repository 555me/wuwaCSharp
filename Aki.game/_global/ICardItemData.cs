using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public interface ICardItemData
{
	int Id { get; set; }

	List<ITalkOption> Options { get; set; }

	string Tid { get; set; }

	int WhoId { get; set; }

	string BackGroundConfig { get; set; }
}
