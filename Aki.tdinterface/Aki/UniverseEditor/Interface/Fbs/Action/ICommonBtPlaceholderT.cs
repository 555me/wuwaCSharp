using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtPlaceholderT
{
	public int Id { get; set; }

	public string Name { get; set; }

	public TCommonBtPlaceholderValueUnion Value { get; set; }

	public List<int> RefTaskIds { get; set; }

	public ICommonBtPlaceholderT()
	{
		Id = 0;
		Name = null;
		Value = null;
		RefTaskIds = null;
	}
}
