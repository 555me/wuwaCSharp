using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleFavorHintItem : UiPanelBase
{
	private enum ERoleFavorHintItemCom
	{
		ItemIcon,
		ItemNameText,
		ItemCountText,
		ItemXText
	}

	private TOnSequenceFinishCallBack? OnSequenceFinishCallBack;

	private RoleFavorHintData? RoleFavorHintData;

	private LevelSequencePlayer? LevelSequencePlayer;

	public RoleFavorHintItem(RoleFavorHintData roleFavorHintData, UUIItem uiItem)
	{
		RoleFavorHintData = roleFavorHintData;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(3, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		if (RoleFavorHintData != null)
		{
			int exp = RoleFavorHintData.Exp;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconA80_hgd_UI");
			SetTextureByPath(resourcePath, GetTexture(0));
			UUIText text = GetText(1);
			LguiUtil.Instance.SetLocalText(text, "FavorExp");
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(exp.ToString(), true);
			}
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
			LevelSequencePlayer.BindSequenceCloseEvent(SequenceFinish);
			PlayStart();
		}
	}

	private void SequenceFinish(string name)
	{
		switch (name)
		{
		case "Start":
			PlayHalfway();
			break;
		case "Move":
			PlayEnd();
			break;
		case "Close":
			OnSequenceFinish();
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		OnSequenceFinishCallBack = null;
		RoleFavorHintData = null;
	}

	protected void PlayStart()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	protected void PlayHalfway()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Move");
	}

	public void PlayEnd()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
	}

	public void OnSequenceFinish()
	{
		OnSequenceFinishCallBack?.Invoke();
	}

	public void SetSequenceFinishCallBack(TOnSequenceFinishCallBack onSequenceFinishCallBack)
	{
		OnSequenceFinishCallBack = onSequenceFinishCallBack;
	}
}
