using System.Collections.Generic;

public interface IPhantomGridListData
{
	EGridTitleType TitleType { get; set; }

	List<int> MonsterIds { get; set; }
}
