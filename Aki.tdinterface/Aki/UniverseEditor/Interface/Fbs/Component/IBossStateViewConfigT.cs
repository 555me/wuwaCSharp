using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBossStateViewConfigT
{
	public EBossStateViewType BossStateViewType { get; set; }

	public IDoubleViewBossStateViewStyleT BossStateViewStyle { get; set; }

	public string TidBossSubTitle { get; set; }

	public EBossStateInfoShowType BossStateInfoShowType { get; set; }

	public string TidLevelText { get; set; }

	public bool OnlyShowInBattleState { get; set; }

	public int ShowDistance { get; set; }

	public byte NullMask { get; set; }

	public IBossStateViewConfigT()
	{
		BossStateViewType = EBossStateViewType.None;
		BossStateViewStyle = null;
		TidBossSubTitle = null;
		BossStateInfoShowType = EBossStateInfoShowType.Common;
		TidLevelText = null;
		OnlyShowInBattleState = false;
		ShowDistance = 0;
		NullMask = 0;
	}
}
