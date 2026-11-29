namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcPerformOnInteractT
{
	public string Montage { get; set; }

	public bool NotInterruptMontageWhenFinishedInteract { get; set; }

	public byte NullMask { get; set; }

	public INpcPerformOnInteractT()
	{
		Montage = null;
		NotInterruptMontageWhenFinishedInteract = false;
		NullMask = 0;
	}
}
