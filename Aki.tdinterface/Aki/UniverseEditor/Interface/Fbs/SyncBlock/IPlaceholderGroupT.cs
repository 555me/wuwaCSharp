using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public class IPlaceholderGroupT
{
	public int FragmentId { get; set; }

	public List<IPlaceholderT> Placeholders { get; set; }

	public IPlaceholderGroupT()
	{
		FragmentId = 0;
		Placeholders = null;
	}
}
