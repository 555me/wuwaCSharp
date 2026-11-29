using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelActionCenter : VisualNovelActionCenter
{
	private SolarSchoolRootView? RootView;

	public SolarSchoolVisualNovelActionCenter()
	{
		InitPerformance((EVisualNovelPerformanceType)15, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new SolarSchoolVisualNovelActivityAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)13, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new SolarSchoolVisualNovelTransitionAction(context, performance, RootView));
	}

	public void BindRootView(SolarSchoolRootView rootView)
	{
		RootView = rootView;
	}

	public void ClearRootView()
	{
		RootView = null;
	}
}
