using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainViewModel
{
	private PinballChapterData? ChapterData;

	private List<PinballLevelRecordData> LevelDataList;

	private PinballLevelRecordData? SelectLevelData;

	public Action<string>? ChangePlanetTexture;

	public Action<string>? ChangePlanetMaskTexture;

	public Action<string>? ChangePlanetSwitchTexture;

	public Action<string>? SetViewTitle;

	public Action<string>? SetViewIcon;

	public Action<int>? SetViewHelpId;

	public Action<bool>? SetViewHelpBtnActive;

	private Action? OverrideCloseFunc;

	public PinballMainViewModel()
	{
		LevelDataList = new List<PinballLevelRecordData>();
	}

	public void SetChapterData(PinballChapterData chapterData)
	{
		ChapterData = chapterData;
	}

	public PinballChapterData? GetChapterData()
	{
		return ChapterData;
	}

	public void SetLevelDataList(List<PinballLevelRecordData> levelDataList)
	{
		LevelDataList = levelDataList;
	}

	public List<PinballLevelRecordData> GetLevelDataList()
	{
		return LevelDataList;
	}

	public void SetSelectLevelData(PinballLevelRecordData levelData)
	{
		SelectLevelData = levelData;
	}

	public void ClearSelectLevelData()
	{
		SelectLevelData = null;
	}

	public PinballLevelRecordData? GetSelectLevelData()
	{
		return SelectLevelData;
	}

	public void SetOverrideCloseFunc(Action func)
	{
		OverrideCloseFunc = func;
	}

	public void ResetOverrideCloseFunc()
	{
		OverrideCloseFunc = null;
	}

	public Action? GetOverrideCloseFunc()
	{
		return OverrideCloseFunc;
	}
}
