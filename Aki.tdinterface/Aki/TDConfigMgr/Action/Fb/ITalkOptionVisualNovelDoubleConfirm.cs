using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionVisualNovelDoubleConfirm
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionVisualNovelDoubleConfirm Instance;

	public virtual int ConfirmBoxId => Instance.ConfirmBoxId;

	public static ITalkOptionVisualNovelDoubleConfirm Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionVisualNovelDoubleConfirm? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionVisualNovelDoubleConfirm
		{
			Instance = instance.Value
		};
	}
}
