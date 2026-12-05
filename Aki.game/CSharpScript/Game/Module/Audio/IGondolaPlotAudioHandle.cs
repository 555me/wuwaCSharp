namespace CSharpScript.Game.Module.Audio;

internal interface IGondolaPlotAudioHandle
{
	int RoleId { get; set; }

	int PassengerId { get; set; }

	BaseActorComponent? PassengerActor { get; set; }

	AudioHandleInfo? AudioHandle { get; set; }

	PlotHandleInfo? PlotHandle { get; set; }
}
