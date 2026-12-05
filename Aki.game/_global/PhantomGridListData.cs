using System.Collections.Generic;

public class PhantomGridListData : IPhantomGridListData
{
	public EGridTitleType TitleType { get; set; }

	public List<int> MonsterIds { get; set; } = new List<int>();
}
