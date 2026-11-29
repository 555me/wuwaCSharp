using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentKeyAttribute
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentKeyAttribute Instance;

	public virtual string? FundamentalToneAssetPath => Instance.FundamentalToneAssetPath;

	public virtual string? OverToneAssetPath => Instance.OverToneAssetPath;

	public virtual string? TextureAssetPath => Instance.TextureAssetPath;

	public static IInstrumentKeyAttribute Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentKeyAttribute? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentKeyAttribute
		{
			Instance = instance.Value
		};
	}
}
