using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityGamePlay.Drinks;

public class DrinksData
{
	[StaticVariableRuleIgnore]
	private static EDrinksPlayStep[] PrevStep;

	[StaticVariableRuleIgnore]
	private static EDrinksPlayStep[] NextStep;

	private const string BUBBLE_DRINK_LIKE = "Dialog_{0}_Like0{1}";

	private const string BUBBLE_DRINK_DISLIKE = "Dialog_{0}_Dislike0{1}";

	public EDrinksPlayStep CurStep;

	public DrinksResultInfo? Data;

	public int RoleId;

	public int RequireId;

	protected int[] FlavorValue = new int[3];

	protected List<int> RandomSort = new List<int>();

	public Dictionary<EDrinksPlayStep, bool> SelectedEndMap = new Dictionary<EDrinksPlayStep, bool>
	{
		{
			EDrinksPlayStep.Drink1,
			false
		},
		{
			EDrinksPlayStep.Drink2,
			false
		},
		{
			EDrinksPlayStep.Batching,
			false
		},
		{
			EDrinksPlayStep.Ornament,
			false
		}
	};

	static DrinksData()
	{
		PrevStep = new EDrinksPlayStep[5]
		{
			EDrinksPlayStep.Drink1,
			EDrinksPlayStep.Drink1,
			EDrinksPlayStep.Drink2,
			EDrinksPlayStep.Drink2,
			EDrinksPlayStep.Batching
		};
		NextStep = new EDrinksPlayStep[4]
		{
			EDrinksPlayStep.Drink2,
			EDrinksPlayStep.Batching,
			EDrinksPlayStep.Ornament,
			EDrinksPlayStep.Ornament
		};
	}

	public void Init(int roleId, int? requireId = null)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		CurStep = EDrinksPlayStep.Drink1;
		RoleId = roleId;
		DrinksResultInfo drinksResultInfo = new DrinksResultInfo
		{
			RequireId = 0
		};
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 0;
		num2++;
		span[num2] = 0;
		drinksResultInfo.DrinkBase = list;
		drinksResultInfo.Ornament = 0;
		Data = drinksResultInfo;
		List<EDrinksPlayStep> list2 = new List<EDrinksPlayStep>(SelectedEndMap.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			SelectedEndMap[list2[i]] = false;
		}
		FlavorValue = new int[3];
		if (!requireId.HasValue)
		{
			IReadOnlyList<DrinksRequireList> requireListByRole = DrinksConfig.Instance.GetRequireListByRole(roleId);
			DrinksRequireList randomItem = MathUtils.Instance.GetRandomItem<DrinksRequireList>(requireListByRole);
			RequireId = randomItem.Id;
		}
		else
		{
			RequireId = requireId.Value;
		}
		Data.RequireId = RequireId;
		GetRandomSort();
	}

	public DrinksResultInfo GetCurData()
	{
		return Data;
	}

	public int[] UpdateFlavorValue()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[3];
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		if (curStep > EDrinksPlayStep.Drink1)
		{
			DrinksDrinkBase value = DrinksConfig.Instance.GetDrinkBase(Data.DrinkBase[0]).Value;
			foreach (KeyValuePair<int, int> item in value.Flavor())
			{
				array[item.Key] += item.Value;
			}
		}
		if (curStep > EDrinksPlayStep.Drink2)
		{
			DrinksDrinkBase value2 = DrinksConfig.Instance.GetDrinkBase(Data.DrinkBase[1]).Value;
			foreach (KeyValuePair<int, int> item2 in value2.Flavor())
			{
				array[item2.Key] += item2.Value;
			}
		}
		if (Data.Batching != null && curStep > EDrinksPlayStep.Batching)
		{
			foreach (int item3 in Data.Batching)
			{
				DrinksBatching value3 = DrinksConfig.Instance.GetBatching(item3).Value;
				foreach (KeyValuePair<int, int> item4 in value3.Flavor())
				{
					array[item4.Key] += item4.Value;
				}
			}
		}
		for (int i = 0; i < 3; i++)
		{
			FlavorValue[i] = array[i];
		}
		return FlavorValue;
	}

	public int[] GetFlavorValue()
	{
		return FlavorValue;
	}

	public int GetRequireId()
	{
		return RequireId;
	}

	public DrinksRequireList GetRequireConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return DrinksConfig.Instance.GetRequireList(RequireId).Value;
	}

	public int[] GetCurFlavor(bool force = false)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[3];
		if ((SelectedEndMap[EDrinksPlayStep.Drink1] | force) && Data.DrinkBase[0] != 0)
		{
			DrinksDrinkBase value = DrinksConfig.Instance.GetDrinkBase(Data.DrinkBase[0]).Value;
			foreach (KeyValuePair<int, int> item in value.Flavor())
			{
				array[item.Key] = array[item.Key] + item.Value;
			}
		}
		if ((SelectedEndMap[EDrinksPlayStep.Drink2] | force) && Data.DrinkBase[1] != 0)
		{
			DrinksDrinkBase value2 = DrinksConfig.Instance.GetDrinkBase(Data.DrinkBase[1]).Value;
			foreach (KeyValuePair<int, int> item2 in value2.Flavor())
			{
				array[item2.Key] = array[item2.Key] + item2.Value;
			}
		}
		if ((SelectedEndMap[EDrinksPlayStep.Batching] | force) && Data.Batching != null)
		{
			foreach (int item3 in Data.Batching)
			{
				DrinksBatching value3 = DrinksConfig.Instance.GetBatching(item3).Value;
				foreach (KeyValuePair<int, int> item4 in value3.Flavor())
				{
					array[item4.Key] = array[item4.Key] + item4.Value;
				}
			}
		}
		return array;
	}

	public void UpdateBase(int step, int id)
	{
		if (Data != null)
		{
			Data.DrinkBase[step] = id;
			for (int i = step + 1; i < Data.DrinkBase.Count; i++)
			{
				Data.DrinkBase[i] = 0;
			}
		}
	}

	public void UpdateBatching(HashSet<int> set)
	{
		if (Data != null && set.Count <= 2)
		{
			Data.Batching = new List<int>(set);
		}
	}

	public void UpdateOrnament(int id)
	{
		if (Data != null)
		{
			Data.Ornament = id;
			DrinksSceneController sceneController = DrinksModel.Instance.GetSceneController();
			int roleId = DrinksModel.Instance.GetRoleId();
			sceneController.OnSetOrnament(id, roleId);
		}
	}

	public EDrinksPlayStep GetCurStep()
	{
		return CurStep;
	}

	public void EnterNextStep()
	{
		CurStep = NextStep[(int)CurStep];
	}

	public void BackToPrevStep()
	{
		if (CurStep == EDrinksPlayStep.Drink2)
		{
			SelectedEndMap[EDrinksPlayStep.Drink1] = false;
			UpdateBase(0, GetDrinkBaseShowId(Data.DrinkBase[0]));
		}
		else if (CurStep == EDrinksPlayStep.Batching)
		{
			SelectedEndMap[EDrinksPlayStep.Drink2] = false;
			UpdateBatching(new HashSet<int>());
			UpdateBase(1, GetDrinkBaseShowId(Data.DrinkBase[1]));
		}
		else if (CurStep == EDrinksPlayStep.Ornament)
		{
			UpdateOrnament(0);
			SelectedEndMap[EDrinksPlayStep.Batching] = false;
		}
		DrinksModel.Instance.GetSceneController().OnBackToBeforeOrnament();
		CurStep = PrevStep[(int)CurStep];
		UpdateFlavorValue();
	}

	public void RestartGame()
	{
		DrinksResultInfo? data = Data;
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 0;
		num2++;
		span[num2] = 0;
		data.DrinkBase = list;
		Data.Ornament = 0;
		Data.Batching = null;
		CurStep = EDrinksPlayStep.Drink1;
		DrinksModel.Instance.GetSceneController().OnBackToBeforeOrnament();
		List<EDrinksPlayStep> list2 = new List<EDrinksPlayStep>(SelectedEndMap.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			SelectedEndMap[list2[i]] = false;
		}
		UpdateFlavorValue();
	}

	public int GetDrinkBaseShowId(int id)
	{
		return DrinksModel.Instance.GetDrinksByBaseId(id).GetMenuBaseId();
	}

	public DrinksDialogBubbleInfo? GetDialogBubbleInfo(int inId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (CurStep == EDrinksPlayStep.Ornament && inId == 0)
		{
			return null;
		}
		DrinksRequireList requireConfig = GetRequireConfig();
		DrinksDialogBubbleInfo drinksDialogBubbleInfo = new DrinksDialogBubbleInfo
		{
			ConfigId = "",
			IsLike = false
		};
		int[] array = requireConfig.GetRoleLikeSettingArray() ?? Array.Empty<int>();
		foreach (int id in array)
		{
			DrinksRoleLikeDrink value = DrinksConfig.Instance.GetRoleLikeDrink(id).Value;
			int[] array2;
			if (CurStep <= EDrinksPlayStep.Drink2)
			{
				int id2 = DrinksModel.Instance.GetDrinksByBaseId(inId).Id;
				array2 = value.GetLinkDrinkBaseArray() ?? Array.Empty<int>();
				foreach (int num in array2)
				{
					if (id2 == num)
					{
						string format = (value.LikeStatus ? "Dialog_{0}_Like0{1}" : "Dialog_{0}_Dislike0{1}");
						string randomId = GetRandomId();
						drinksDialogBubbleInfo.ConfigId = string.Format(format, RoleId.ToString(), randomId);
						drinksDialogBubbleInfo.IsLike = value.LikeStatus;
						return drinksDialogBubbleInfo;
					}
				}
				continue;
			}
			if (CurStep == EDrinksPlayStep.Batching)
			{
				array2 = value.GetLinkBatchingArray() ?? Array.Empty<int>();
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] == inId)
					{
						string format2 = (value.LikeStatus ? "Dialog_{0}_Like0{1}" : "Dialog_{0}_Dislike0{1}");
						string randomId2 = GetRandomId();
						drinksDialogBubbleInfo.ConfigId = string.Format(format2, RoleId.ToString(), randomId2);
						drinksDialogBubbleInfo.IsLike = value.LikeStatus;
						return drinksDialogBubbleInfo;
					}
				}
				continue;
			}
			array2 = value.GetLinkOrnamentArray() ?? Array.Empty<int>();
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j] == inId)
				{
					string format3 = (value.LikeStatus ? "Dialog_{0}_Like0{1}" : "Dialog_{0}_Dislike0{1}");
					string randomId3 = GetRandomId();
					drinksDialogBubbleInfo.ConfigId = string.Format(format3, RoleId.ToString(), randomId3);
					drinksDialogBubbleInfo.IsLike = value.LikeStatus;
					return drinksDialogBubbleInfo;
				}
			}
		}
		return null;
	}

	public DrinksDialogBubbleInfo? GetDialogHintBubbleInfo()
	{
		if (CurStep != EDrinksPlayStep.Ornament)
		{
			return null;
		}
		return GetDialogBubbleInfoOrnament();
	}

	private DrinksDialogBubbleInfo? GetDialogBubbleInfoOrnament()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		DrinksRequireList value = DrinksConfig.Instance.GetRequireList(RequireId).Value;
		string text = "";
		int[] array = value.GetRoleLikeSettingArray() ?? Array.Empty<int>();
		foreach (int id in array)
		{
			DrinksRoleLikeDrink value2 = DrinksConfig.Instance.GetRoleLikeDrink(id).Value;
			if (value2.OrnamentHintId != "")
			{
				text = value2.OrnamentHintId;
			}
		}
		if (text == "")
		{
			return null;
		}
		return new DrinksDialogBubbleInfo
		{
			ConfigId = text,
			IsLike = true
		};
	}

	public void UpdateStepEnd(EDrinksPlayStep step, bool value)
	{
		SelectedEndMap[step] = value;
	}

	private void GetRandomSort()
	{
		RandomSort.Clear();
		RandomSort = new List<int>(MathUtils.Instance.Shuffle<int>(new int[3] { 1, 2, 3 }));
	}

	private string GetRandomId()
	{
		if (RandomSort.Count == 0)
		{
			GetRandomSort();
		}
		int num = RandomSort[0];
		RandomSort.RemoveAt(0);
		return num.ToString();
	}
}
