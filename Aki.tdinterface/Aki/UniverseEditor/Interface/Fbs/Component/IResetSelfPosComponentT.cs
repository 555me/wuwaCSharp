namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IResetSelfPosComponentT
{
	public bool Disabled { get; set; }

	public float ResetRadius { get; set; }

	public bool IsDisableResetPosAfterThrow { get; set; }

	public bool IsResetPosAfterThrow { get; set; }

	public float ResetPosDelayTime { get; set; }

	public byte NullMask { get; set; }

	public IResetSelfPosComponentT()
	{
		Disabled = false;
		ResetRadius = 0f;
		IsDisableResetPosAfterThrow = false;
		IsResetPosAfterThrow = false;
		ResetPosDelayTime = 0f;
		NullMask = 0;
	}
}
