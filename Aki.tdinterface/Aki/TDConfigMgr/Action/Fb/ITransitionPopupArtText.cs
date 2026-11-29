using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITransitionPopupArtText : ITransitionPopupStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupArtText Instance;

	private ITransitionPopupYuanChengArtText? _ArtTextTypeCache;

	private bool _ArtTextTypeInited;

	public override ETransitionPopupStyleType Type => (ETransitionPopupStyleType)Instance.Type;

	public virtual ITransitionPopupYuanChengArtText ArtTextType
	{
		get
		{
			if (_ArtTextTypeInited)
			{
				return _ArtTextTypeCache;
			}
			_ArtTextTypeInited = true;
			_ArtTextTypeCache = ITransitionPopupYuanChengArtText.Create(Instance.ArtTextType);
			return _ArtTextTypeCache;
		}
	}

	public static ITransitionPopupArtText Create(Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupArtText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransitionPopupArtText
		{
			Instance = instance.Value
		};
	}
}
