namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAiAlertSystemConfigT
{
	public int AreaId { get; set; }

	public float PlayerHatredDeltaValue { get; set; }

	public byte NullMask { get; set; }

	public IAiAlertSystemConfigT()
	{
		AreaId = 0;
		PlayerHatredDeltaValue = 0f;
		NullMask = 0;
	}
}
