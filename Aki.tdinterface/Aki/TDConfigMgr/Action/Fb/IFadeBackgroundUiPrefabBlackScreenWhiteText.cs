using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundUiPrefabBlackScreenWhiteText : IFadeBackgroundUiPrefabType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundUiPrefabBlackScreenWhiteText Instance;

	public override EFadeBackgroundUiPrefabType Type => (EFadeBackgroundUiPrefabType)Instance.Type;

	public virtual EBlackScreenWhiteTextStartAnimName StartAnimName => (EBlackScreenWhiteTextStartAnimName)Instance.StartAnimName;

	public virtual string? Text => Instance.Text;

	public virtual string? AudioEvent => Instance.AudioEvent;

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundUiPrefabBlackScreenWhiteText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefabBlackScreenWhiteText
		{
			Instance = instance.Value
		};
	}
}
