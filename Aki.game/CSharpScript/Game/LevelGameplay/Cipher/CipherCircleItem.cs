using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Cipher;

public class CipherCircleItem(AActor uiItem) : AutoAttachExhibitionItemAbstract(uiItem)
{
	private class EComponents
	{
		public const int TextNum = 0;
	}

	private const string WRONG_COLOR = "BB5C58";

	private const string RIGHT_COLOR = "F6D03F";

	private const string NORMAL_COLOR = "FFFFFF";

	private int OwnerId;

	private int? CurrentNumber;

	private int[]? Data;

	private readonly FColor WrongColor = FColor.FromHex("BB5C58");

	private readonly FColor RightColor = FColor.FromHex("F6D03F");

	private readonly FColor NormalColor = FColor.FromHex("FFFFFF");

	private Action<int>? ItemSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void RefreshItem(int showItemIndex)
	{
		CurrentNumber = Data[GetShowItemIndex()];
		if (CurrentNumber.HasValue)
		{
			GetText(0).SetText(CurrentNumber.Value.ToString(), true);
		}
	}

	public override void OnSelect()
	{
		base.OnSelect();
		CipherModel.Instance.SetCurPassword(OwnerId, CurrentNumber.Value);
		((UUIItem)GetText(0)).useChangeColor = false;
		if (ItemSelectedCallback != null)
		{
			ItemSelectedCallback(CurrentNumber.Value);
		}
	}

	public override void OnUnSelect()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		base.OnUnSelect();
		((UUIItem)GetText(0)).SetColor(NormalColor);
		((UUIItem)GetText(0)).useChangeColor = true;
	}

	public override void SetData(object param)
	{
		Data = param as int[];
	}

	public void InitItem(int ownerId, Action<int> cb)
	{
		OwnerId = ownerId;
		ItemSelectedCallback = cb;
	}

	public void HandleConfirm(bool result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		FColor color = WrongColor;
		if (result)
		{
			color = RightColor;
		}
		((UUIItem)GetText(0)).SetColor(color);
	}

	public int? GetNumber()
	{
		return CurrentNumber;
	}
}
