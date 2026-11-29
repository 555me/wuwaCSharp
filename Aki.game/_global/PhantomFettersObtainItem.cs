using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomFettersObtainItem : UiPanelBase
{
	private int MonsterId;

	private Action<int>? OnItemButtonClickedCallback;

	private readonly UUIItem? SourceItem;

	public PhantomFettersObtainItem(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	public void Init()
	{
		CreateThenShowByActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnTrack)) };
	}

	public void Update(IFettersObtainData data)
	{
		MonsterId = data.Id;
		if (data.IsGet)
		{
			SetTextureByPath(data.Icon, GetTexture(0));
			GetText(1).ShowTextNew(data.Name);
		}
		else
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconMonsterHead00_UI");
			SetTextureByPath(resourcePath, GetTexture(0));
			GetText(1).SetText("???", true);
		}
		((UUIItem)GetText(2)).SetUIActive(false);
	}

	public void BindOnItemButtonClickedCallback(Action<int> onItemButtonClicked)
	{
		OnItemButtonClickedCallback = onItemButtonClicked;
	}

	private void OnTrack()
	{
		if (OnItemButtonClickedCallback != null)
		{
			UiManager.Instance.CloseView(EUiViewName.PhantomBattleFettersObtainView);
			OnItemButtonClickedCallback(MonsterId);
		}
	}
}
