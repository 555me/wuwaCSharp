using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMp4UiReplaceMaterial : IProgramSpecialConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMp4UiReplaceMaterial Instance;

	public override EPlayMovieProgramSpecialConfigType Type => (EPlayMovieProgramSpecialConfigType)Instance.Type;

	public virtual string Mp4UiReplaceMaterial => Instance.Mp4UiReplaceMaterial;

	public static IMp4UiReplaceMaterial Create(Aki.UniverseEditor.Interface.Fbs.Action.IMp4UiReplaceMaterial? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMp4UiReplaceMaterial
		{
			Instance = instance.Value
		};
	}
}
