using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPortraitPosPreset
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPortraitPosPreset Instance;

	public virtual string Name => Instance.Name;

	public virtual int PosX => Instance.PosX;

	public virtual int PosY => Instance.PosY;

	public static IVisualNovelPortraitPosPreset Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPortraitPosPreset? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPortraitPosPreset
		{
			Instance = instance.Value
		};
	}
}
