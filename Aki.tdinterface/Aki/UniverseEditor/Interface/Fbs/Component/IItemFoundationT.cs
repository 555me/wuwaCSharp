namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IItemFoundationT
{
	public bool Disabled { get; set; }

	public IAdsortTransformT AdsorptionPoint { get; set; }

	public IEntityMatchT AdsorptionMatch { get; set; }

	public IEntityMatchT ActiveMatch { get; set; }

	public bool IsSilent { get; set; }

	public bool IsDestroy { get; set; }

	public IItemChangeAdsorbateStateT ChangeAdsorbateState { get; set; }

	public byte NullMask { get; set; }

	public IItemFoundationT()
	{
		Disabled = false;
		AdsorptionPoint = null;
		AdsorptionMatch = null;
		ActiveMatch = null;
		IsSilent = false;
		IsDestroy = false;
		ChangeAdsorbateState = null;
		NullMask = 0;
	}
}
