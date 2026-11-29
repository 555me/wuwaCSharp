namespace CSharpScript.Game.Module.Audio;

internal class GondolaPlotAudioHandle : IGondolaPlotAudioHandle
{
	public int RoleId { get; set; }

	public int PassengerId { get; set; }

	public BaseActorComponent? PassengerActor { get; set; }

	public AudioHandleInfo? AudioHandle { get; set; }

	public PlotHandleInfo? PlotHandle { get; set; }
}
