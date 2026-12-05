using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class AcquireData : UiPopViewData
{
	private EAcquireViewType AcquireViewType;

	private int Amount;

	private int MaxAmount;

	private Func<UniTask>? LeftButtonFunction;

	private Func<UniTask>? RightButtonFunction;

	private Func<UniTask>? MidButtonFunction;

	private string? LeftButtonTextTableId;

	private string? RightButtonTextTableId;

	private List<TItem>? ItemDataList;

	private int RemainItemCount;

	private string? NameText;

	private int ConfigId;

	public void SetAcquireViewType(EAcquireViewType acquireViewType)
	{
		AcquireViewType = acquireViewType;
	}

	public EAcquireViewType GetAcquireViewType()
	{
		return AcquireViewType;
	}

	public void SetAmount(int amount)
	{
		Amount = amount;
	}

	public int GetAmount()
	{
		return Amount;
	}

	public void SetMaxAmount(int maxAmount)
	{
		MaxAmount = maxAmount;
	}

	public void SetConfigId(int id)
	{
		ConfigId = id;
	}

	public int GetMaxAmount()
	{
		return MaxAmount;
	}

	public void SetLeftButtonFunction(Func<UniTask> leftButtonFunction)
	{
		LeftButtonFunction = leftButtonFunction;
	}

	public void SetRightButtonFunction(Func<UniTask> rightButtonFunction)
	{
		RightButtonFunction = rightButtonFunction;
	}

	public void SetMidButtonFunction(Func<UniTask> midButtonFunction)
	{
		MidButtonFunction = midButtonFunction;
	}

	public Func<UniTask>? GetLeftButtonFunction()
	{
		return LeftButtonFunction;
	}

	public Func<UniTask>? GetRightButtonFunction()
	{
		return RightButtonFunction;
	}

	public Func<UniTask>? GetMidButtonFunction()
	{
		return MidButtonFunction;
	}

	public void SetItemData(List<TItem> itemDataList)
	{
		ItemDataList = itemDataList;
	}

	public List<TItem>? GetItemData()
	{
		return ItemDataList;
	}

	public void SetLeftButtonTextTableId(string id)
	{
		LeftButtonTextTableId = id;
	}

	public string GetLeftButtonTextTableId()
	{
		return LeftButtonTextTableId;
	}

	public void SetRightButtonTextTableId(string id)
	{
		RightButtonTextTableId = id;
	}

	public string GetRightButtonTextTableId()
	{
		return RightButtonTextTableId;
	}

	public void SetRemainItemCount(int count)
	{
		RemainItemCount = count;
	}

	public int GetRemainItemCount()
	{
		return RemainItemCount;
	}

	public void SetNameText(string name)
	{
		NameText = name;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public string GetNameText()
	{
		return NameText;
	}
}
