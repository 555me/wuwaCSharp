using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkBackgroundImageByMcGender : ITalkBackground
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundImageByMcGender Instance;

	public override ETalkBackgroundType Type => (ETalkBackgroundType)Instance.Type;

	public virtual string ImageAssetMale => Instance.ImageAssetMale;

	public virtual string ImageAssetFemale => Instance.ImageAssetFemale;

	public static ITalkBackgroundImageByMcGender Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkBackgroundImageByMcGender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkBackgroundImageByMcGender
		{
			Instance = instance.Value
		};
	}
}
