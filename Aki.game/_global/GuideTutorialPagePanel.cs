using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuideTutorialPagePanel : UiPanelBase
{
	private enum ETutorialsPageComponents
	{
		PnlOffset,
		TxtSubTitle,
		TxtTutorials,
		TexPicture
	}

	private GuideDescribeNew? GuideDescribeNew;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GuideDescribeNew = new GuideDescribeNew(GetText(2));
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		((UUIItem)GetTexture(3)).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	public void Init(UUIItem uiItem)
	{
		SetRootActor(((UActorComponent)uiItem).GetOwner());
		GuideDescribeNew = new GuideDescribeNew(GetText(2));
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		((UUIItem)GetTexture(3)).SetUIActive(false);
	}

	public void RefreshPage(Nullable pageConfig)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!pageConfig.HasValue)
		{
			return;
		}
		GuideTutorialPage value = pageConfig.Value;
		if (StringUtils.IsEmpty(value.SubTitle))
		{
			GetItem(0).SetUIActive(false);
		}
		else
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = pageConfig.Value;
			instance.SetLocalTextNew(text, value.SubTitle);
			GetItem(0).SetUIActive(true);
		}
		value = pageConfig.Value;
		if (!StringUtils.IsEmpty(value.Pic))
		{
			value = pageConfig.Value;
			SetTextureByPath(value.Pic, GetTexture(3), null, (bool _) =>
			{
				((UUIItem)GetTexture(3)).SetUIActive(true);
			});
		}
		((UUIItem)GetText(2)).SetUIActive(true);
		GuideDescribeNew? guideDescribeNew = GuideDescribeNew;
		value = pageConfig.Value;
		string content = value.Content;
		value = pageConfig.Value;
		guideDescribeNew.SetUpText(content, value.Button());
	}

	public void PlayAnime(bool isShow)
	{
		LevelSequencePlayer.PlayLevelSequenceByName(isShow ? "Show" : "Hide");
	}
}
