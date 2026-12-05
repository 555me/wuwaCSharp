using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Cipher;

public class CipherKey : UiPanelBase
{
	private class ECipherKey
	{
		public const int DragCipherList = 0;

		public const int CipherCircleItem = 1;
	}

	private const int INITGP = 0;

	private const int LEN = 10;

	public int KeyIndex;

	private Action<int, int>? KeySelectedCallback;

	private CircleAttachView<int, CipherCircleAttachItem>? CircleExhibitionView;

	private int[]? AllNumber;

	private List<CipherCircleAttachItem>? CircleItemList;

	private Action<int>? OnKeyItemSelectedHandle;

	private int SelectedItemValue;

	public CipherKey(UUIItem uiItem, int index)
	{
		KeyIndex = index;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		AllNumber = new int[10];
		for (int i = 0; i < 10; i++)
		{
			AllNumber[i] = i;
		}
		CircleItemList = new List<CipherCircleAttachItem>();
		OnKeyItemSelectedHandle = KeyItemSelectedHandle;
		CircleExhibitionView?.Clear();
		CircleExhibitionView = null;
		AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
		CircleExhibitionView = new CircleAttachView<int, CipherCircleAttachItem>((owner is AUIBaseActor) ? owner : null);
		CircleExhibitionView.SetAudioEvent("ui_cipher_picker_tick");
		CircleAttachView<int, CipherCircleAttachItem>? circleExhibitionView = CircleExhibitionView;
		AActor owner2 = ((UActorComponent)GetItem(1)).GetOwner();
		circleExhibitionView.CreateItems((owner2 is AUIBaseActor) ? owner2 : null, 0f, CreateCircleItem, EAttachDirection.Vertical);
		GetItem(1).SetUIActive(false);
		CircleExhibitionView.ReloadView(10, AllNumber);
		CircleExhibitionView.AttachToIndex(0);
		AddEvent();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvent();
		CircleExhibitionView.Clear();
	}

	public void AddEvent()
	{
	}

	public void RemoveEvent()
	{
	}

	public void InitKey(Action<int, int>? cb)
	{
		KeySelectedCallback = cb;
	}

	private CipherCircleAttachItem CreateCircleItem(AActor actor, int index, int showNum)
	{
		CipherCircleAttachItem cipherCircleAttachItem = new CipherCircleAttachItem(actor);
		cipherCircleAttachItem.InitData(KeyIndex, OnKeyItemSelectedHandle);
		CircleItemList.Add(cipherCircleAttachItem);
		return cipherCircleAttachItem;
	}

	private void KeyItemSelectedHandle(int value)
	{
		SelectedItemValue = value;
		if (KeySelectedCallback != null)
		{
			KeySelectedCallback(KeyIndex, value);
		}
	}

	public void HandleConfirm(bool result)
	{
		foreach (CipherCircleAttachItem circleItem in CircleItemList)
		{
			if (circleItem.GetNumber() == SelectedItemValue)
			{
				circleItem.HandleConfirm(result);
				break;
			}
		}
	}

	public void HandleRest()
	{
		CircleExhibitionView.ReloadView(10, AllNumber);
		CircleExhibitionView.AttachToIndex(0);
	}
}
