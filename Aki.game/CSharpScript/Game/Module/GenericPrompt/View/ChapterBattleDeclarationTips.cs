using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class ChapterBattleDeclarationTips : GenericPromptFloatTipsBase
{
	private class EChapterBattleDeclarationTips
	{
		public const int ChapterIcon = 2;
	}

	private Nullable CurrentChapterConf;

	public ChapterBattleDeclarationTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUITexture)));
	}

	private void FetchCurrentChapterConf(int chapterId)
	{
		CurrentChapterConf = ConfigQuestChapterById.GetConfig(chapterId, true);
		if (!CurrentChapterConf.HasValue)
		{
			Log.Instance.Error((ELogModule)104, (ELogAuthor)66, "策划的章节Id配错了！！", new ReadOnlySpan<(string, object)>(("错误的章节Id", (object)chapterId)));
		}
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (param.Count > 0)
		{
			if (param[0] is string s)
			{
				int.TryParse(s, out result);
			}
			if (param[0] is int num)
			{
				result = num;
			}
		}
		FetchCurrentChapterConf(result);
		if (CurrentChapterConf.HasValue)
		{
			QuestChapter value = CurrentChapterConf.Value;
			SetTextureByPath(value.ChapterIcon, GetTexture(2));
		}
	}
}
