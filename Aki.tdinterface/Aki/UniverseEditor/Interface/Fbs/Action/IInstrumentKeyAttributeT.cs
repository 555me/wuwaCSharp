namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInstrumentKeyAttributeT
{
	public string FundamentalToneAssetPath { get; set; }

	public string OverToneAssetPath { get; set; }

	public string TextureAssetPath { get; set; }

	public IInstrumentKeyAttributeT()
	{
		FundamentalToneAssetPath = null;
		OverToneAssetPath = null;
		TextureAssetPath = null;
	}
}
