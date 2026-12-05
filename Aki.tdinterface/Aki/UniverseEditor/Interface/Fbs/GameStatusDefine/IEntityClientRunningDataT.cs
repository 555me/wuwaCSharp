namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IEntityClientRunningDataT
{
	public int ConfigId { get; set; }

	public EEntityClientCreateState CreateState { get; set; }

	public string Reason { get; set; }

	public bool IsClientVisible { get; set; }

	public bool IsInRange { get; set; }

	public string Tags { get; set; }

	public byte NullMask { get; set; }

	public IEntityClientRunningDataT()
	{
		ConfigId = 0;
		CreateState = EEntityClientCreateState.None;
		Reason = null;
		IsClientVisible = false;
		IsInRange = false;
		Tags = null;
		NullMask = 0;
	}
}
