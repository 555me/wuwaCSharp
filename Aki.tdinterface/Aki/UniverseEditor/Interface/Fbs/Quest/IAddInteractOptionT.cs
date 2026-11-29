using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAddInteractOptionT
{
	public IInteractOptionT Option { get; set; }

	public int EntityId { get; set; }

	public bool IsManualFinish { get; set; }

	public bool IsManualDelete { get; set; }

	public string InteractToken { get; set; }

	public byte NullMask { get; set; }

	public IAddInteractOptionT()
	{
		Option = null;
		EntityId = 0;
		IsManualFinish = false;
		IsManualDelete = false;
		InteractToken = null;
		NullMask = 0;
	}
}
