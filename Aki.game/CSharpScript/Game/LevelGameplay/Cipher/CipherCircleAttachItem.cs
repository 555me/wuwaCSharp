using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Cipher;

public class CipherCircleAttachItem(AActor? uiItem = null) : AutoAttachItem<int>(uiItem)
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

	private readonly FColor WrongColor = FColor.FromHex("BB5C58");

	private readonly FColor RightColor = FColor.FromHex("F6D03F");

	private readonly FColor NormalColor = FColor.FromHex("FFFFFF");

	private Action<int>? ItemSelectedCallback;

	protected override void OnMoveItem()
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnRefreshItem(int data)
	{
		CurrentNumber = data;
		if (CurrentNumber.HasValue)
		{
			GetText(0).SetText(CurrentNumber.Value.ToString(), true);
		}
	}

	public override void OnSelect()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CipherModel.Instance.SetCurPassword(OwnerId, CurrentNumber.Value);
		UUIText text = GetText(0);
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(false, ref val);
		if (ItemSelectedCallback != null)
		{
			ItemSelectedCallback(CurrentNumber.Value);
		}
	}

	protected override void OnUnSelect()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		((UUIItem)text).SetColor(NormalColor);
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(true, ref val);
	}

	public void InitData(int ownerId, Action<int>? cb)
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
