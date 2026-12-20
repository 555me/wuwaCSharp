using CSharpScript.Game.Ui;

namespace Aki.Game.Module.MainLineProgress.View;

public abstract class MainLineProgressMengZhouChapterItem : UiPanelBase
{
	protected int ChapterId { get; private set; }

	protected bool HasRedDot => MainLineProgressModel.Instance.HasChapterRedDot(ChapterId);

	public void Refresh(MainLineProgressChapterItemData data)
	{
		ChapterId = data.ChapterId;
		OnRefresh(data);
	}

	protected abstract void OnRefresh(MainLineProgressChapterItemData data);

	protected void RefreshText(int titleIndex, int progressIndex, MainLineProgressChapterItemData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(titleIndex), data.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(progressIndex), "TraveLogue_10004_text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Finished, data.Total }));
	}

	protected void OnClickChapter()
	{
		MainLineProgressController.Instance.LogReportChapterEnter(ChapterId);
		MainLineProgressController.Instance.OpenChapterView(ChapterId);
	}
}
