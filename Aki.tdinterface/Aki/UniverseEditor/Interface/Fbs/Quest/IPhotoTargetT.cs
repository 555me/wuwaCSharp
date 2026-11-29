using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotoTargetT
{
	public int EntityId { get; set; }

	public string TidDescription { get; set; }

	public bool IsOptionalTarget { get; set; }

	public ISetVarT SetVar { get; set; }

	public byte NullMask { get; set; }

	public IPhotoTargetT()
	{
		EntityId = 0;
		TidDescription = null;
		IsOptionalTarget = false;
		SetVar = null;
		NullMask = 0;
	}
}
