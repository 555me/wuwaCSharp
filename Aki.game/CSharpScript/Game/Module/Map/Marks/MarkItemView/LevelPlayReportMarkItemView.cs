using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class LevelPlayReportMarkItemView : ConfigMarkItemView
{
	public LevelPlayReportMarkItemView(LevelPlayReportMarkItem holder)
		: base(holder)
	{
	}

	public override void RefreshGamePlayStateView()
	{
		MarkItemTopRightIconHandle.Update();
		MarkItemTopRightIconHandle.ApplyModified();
	}

	protected override void OnViewRefresh()
	{
		UpdateIcon();
	}

	public override void UpdateIcon()
	{
		OnIconPathChanged(Holder.IconPath);
		MarkItemTopRightIconHandle.Update();
	}
}
