using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlotConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlotConfig Instance;

	public virtual string EdPlotNode => null;

	public virtual bool EdPlotHandleJump => false;

	public virtual string EdPlotFileId => null;

	public virtual EVisualNovelLayout? EdPlotLayout => null;

	public static IPlotConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlotConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotConfig
		{
			Instance = instance.Value
		};
	}
}
