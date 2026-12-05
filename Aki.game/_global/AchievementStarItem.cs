using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AchievementStarItem : UiPanelBase
{
	private readonly int StarCount;

	private List<UUIItem>? StarArray = new List<UUIItem>();

	private AchievementData? Data;

	public Nullable CreateAndShowTask;

	public AchievementStarItem(int count, AchievementData data, UUIItem uiItem)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		StarCount = count;
		Data = data;
		UniTask val = CreateThenShowByResourceIdAsync(GetStarName(count), uiItem);
		CreateAndShowTask = UniTask<AsyncUnit>.op_Implicit(val.AsAsyncUnitUniTask());
	}

	protected override void OnRegisterComponent()
	{
		List<(int, Type)> list = new List<(int, Type)>();
		for (int i = 0; i < StarCount + 1; i++)
		{
			list.Add((i, typeof(UUIItem)));
		}
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		for (int i = 0; i < StarCount; i++)
		{
			StarArray.Add(GetItem(i));
		}
		RefreshStar(Data);
	}

	protected override void OnBeforeDestroy()
	{
		if (StarArray != null)
		{
			StarArray.Clear();
			StarArray = null;
		}
		if (Data != null)
		{
			Data = null;
		}
	}

	public void RefreshStar(AchievementData data)
	{
		StarArray.ForEach((UUIItem value) =>
		{
			value.SetUIActive(false);
		});
		if (data.IfSingleAchievement())
		{
			if (data.CanShowStarState())
			{
				for (int num = 0; num < StarCount; num++)
				{
					StarArray[num].SetUIActive(true);
				}
			}
		}
		else
		{
			int achievementShowStar = data.GetAchievementShowStar();
			for (int num2 = 0; num2 < achievementShowStar; num2++)
			{
				StarArray[num2].SetUIActive(true);
			}
		}
	}

	private string GetStarName(int count)
	{
		return count switch
		{
			1 => EAchievementStarEnum.SingleStar.ToString(), 
			2 => EAchievementStarEnum.DoubleStar.ToString(), 
			_ => EAchievementStarEnum.TripleStar.ToString(), 
		};
	}
}
