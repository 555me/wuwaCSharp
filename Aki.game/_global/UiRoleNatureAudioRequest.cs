public sealed class UiRoleNatureAudioRequest
{
	private readonly UiRoleNatureAudioComponent Component;

	private readonly int Version;

	internal UiRoleNatureAudioRequest(UiRoleNatureAudioComponent component, int version)
	{
		Component = component;
		Version = version;
	}

	public void Cancel(string reason)
	{
		Component.Cancel(Version, reason);
	}
}
