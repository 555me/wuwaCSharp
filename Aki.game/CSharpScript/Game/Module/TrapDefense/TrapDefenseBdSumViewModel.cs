using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdSumViewModel
{
	public TrapDefenseModel Model;

	public ETrapDefenseBdTabType? JumpTabType;

	public int? JumpBdBuffId;

	public int? JumpBdId;

	public bool IsInstance;

	public TrapDefenseBdBuffData? CurSelectBdBuffData;

	public TrapDefenseBdData? CurSelectBdData;

	public static TrapDefenseBdSumViewModel Create(TrapDefenseModel model)
	{
		return new TrapDefenseBdSumViewModel
		{
			Model = model
		};
	}

	private TrapDefenseBdSumViewModel()
	{
	}

	public List<ITrapDefenseTab<ETrapDefenseBdTabType>> GetTabList()
	{
		int num = 2;
		List<ITrapDefenseTab<ETrapDefenseBdTabType>> list = new List<ITrapDefenseTab<ETrapDefenseBdTabType>>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ITrapDefenseTab<ETrapDefenseBdTabType>> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = new TrapDefenseTab<ETrapDefenseBdTabType>
		{
			TabType = ETrapDefenseBdTabType.BdProgress,
			TabNameKey = ETrapDefenseTextKey.BdSumTabBdProgress.ToString()
		};
		num2++;
		span[num2] = new TrapDefenseTab<ETrapDefenseBdTabType>
		{
			TabType = ETrapDefenseBdTabType.BuffSum,
			TabNameKey = ETrapDefenseTextKey.BdSumTabBuffSum.ToString()
		};
		return list;
	}

	public List<TrapDefenseBdData> GetBdListForProgress()
	{
		if (IsInstance)
		{
			TrapDefenseLevelData curInstToLevelData = Model.GetCurInstToLevelData();
			if (curInstToLevelData != null)
			{
				List<TrapDefenseBdData> showBdList = curInstToLevelData.GetShowBdList();
				showBdList.Sort(SortBdProgress);
				return showBdList;
			}
		}
		List<TrapDefenseBdData> bdDataListIgnoreZero = Model.RougeModeData.BdDataListIgnoreZero;
		bdDataListIgnoreZero.Sort(SortBdUnlock);
		return bdDataListIgnoreZero;
	}

	public int SortBdProgress(TrapDefenseBdData a, TrapDefenseBdData b)
	{
		int currentActiveProgressNum = a.GetCurrentActiveProgressNum();
		int currentActiveProgressNum2 = b.GetCurrentActiveProgressNum();
		if (currentActiveProgressNum != currentActiveProgressNum2)
		{
			return currentActiveProgressNum2 - currentActiveProgressNum;
		}
		return SortBdId(a, b);
	}

	public int SortBdUnlock(TrapDefenseBdData a, TrapDefenseBdData b)
	{
		if (a.IsUnlock != b.IsUnlock)
		{
			if (!a.IsUnlock)
			{
				return 1;
			}
			return -1;
		}
		return SortBdId(a, b);
	}

	public int SortBdId(TrapDefenseBdData a, TrapDefenseBdData b)
	{
		return a.Id - b.Id;
	}

	public List<TrapDefenseBdData> GetBdListForBuffSum()
	{
		if (IsInstance)
		{
			List<TrapDefenseBdData> bdDataListIsActive = Model.RougeModeData.GetBdDataListIsActive();
			bdDataListIsActive.Sort(SortBdProgress);
			return bdDataListIsActive;
		}
		List<TrapDefenseBdData> bdDataList = Model.RougeModeData.BdDataList;
		bdDataList.Sort(SortBdUnlock);
		return bdDataList;
	}

	public void SetIsInstance(bool isInstance)
	{
		IsInstance = isInstance;
	}

	public void SetSelectBdBuffData(TrapDefenseBdBuffData data)
	{
		CurSelectBdBuffData = data;
	}

	public void SetSelectBdData(TrapDefenseBdData data)
	{
		CurSelectBdData = data;
	}

	public void SetJumpTabType(ETrapDefenseBdTabType? tab)
	{
		JumpTabType = tab;
	}

	public void SetJumpBdId(int? id)
	{
		JumpBdId = id;
	}

	public bool IsShowBuffLockState(TrapDefenseBdBuffData data)
	{
		if (IsInstance)
		{
			return !data.IsActive;
		}
		return !data.IsUnlock;
	}

	public void OnViewClose()
	{
		CurSelectBdData = null;
		CurSelectBdBuffData = null;
		IsInstance = false;
	}
}
