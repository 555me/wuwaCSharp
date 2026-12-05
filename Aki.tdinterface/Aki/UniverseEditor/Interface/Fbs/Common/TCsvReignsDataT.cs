using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TCsvReignsDataT
{
	public int Id { get; set; }

	public List<IReignsPropertyConfigT> BaseProperty { get; set; }

	public List<IReignsEndingT> EndingList { get; set; }

	public TCsvReignsDataT()
	{
		Id = 0;
		BaseProperty = null;
		EndingList = null;
	}
}
