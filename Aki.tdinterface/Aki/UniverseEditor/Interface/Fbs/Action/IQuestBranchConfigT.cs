namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IQuestBranchConfigT
{
	public bool EnableAnimation { get; set; }

	public byte NullMask { get; set; }

	public IQuestBranchConfigT()
	{
		EnableAnimation = false;
		NullMask = 0;
	}
}
