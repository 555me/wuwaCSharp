using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelCgLoadPrefab : IVisualNovelCgBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgLoadPrefab Instance;

	public override EVisualNovelCgType Type => (EVisualNovelCgType)Instance.Type;

	public virtual int PrefabId => Instance.PrefabId;

	public virtual string AnimationName => Instance.AnimationName;

	public static IVisualNovelCgLoadPrefab Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgLoadPrefab? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelCgLoadPrefab
		{
			Instance = instance.Value
		};
	}
}
