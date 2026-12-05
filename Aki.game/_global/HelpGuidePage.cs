using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HelpGuidePage : UiPanelBase
{
	private static class ETutorialsPageComponents
	{
		public const int PnlOffset = 0;

		public const int TxtSubTitle = 1;

		public const int TxtTutorials = 2;

		public const int TexPicture = 3;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		((UUIItem)GetTexture(3)).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		GetItem(0).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	public void RefreshPage(Nullable pageConfig)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (!pageConfig.HasValue)
		{
			return;
		}
		HelpText value = pageConfig.Value;
		bool flag = !StringUtils.IsEmpty(value.Picture);
		((UUIItem)GetTexture(3)).SetUIActive(flag);
		if (flag)
		{
			value = pageConfig.Value;
			SetTextureByPath(value.Picture, GetTexture(3), null, (bool _) =>
			{
				((UUIItem)GetTexture(3)).SetUIActive(true);
			});
		}
		value = pageConfig.Value;
		bool flag2 = !StringUtils.IsEmpty(value.Content);
		((UUIItem)GetText(2)).SetUIActive(flag2);
		if (flag2)
		{
			UUIText? text = GetText(2);
			value = pageConfig.Value;
			text.ShowTextNew(value.Content);
		}
	}

	public void PlayAnime(bool isShow)
	{
		LevelSequencePlayer.PlayLevelSequenceByName(isShow ? "Show" : "Hide");
	}
}
