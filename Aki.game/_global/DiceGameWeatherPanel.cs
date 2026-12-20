using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameWeatherPanel : UiPanelBase
{
	private enum EComponents
	{
		WeatherScrollView,
		WeatherTitleTemplate,
		WeatherDescriptionTemplate
	}

	private MultiTemplateScrollView? Scroll;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Scroll = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		UUIMultiTemplateScrollViewComponent? multiTemplateScrollViewComponent = GetMultiTemplateScrollViewComponent(0);
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnItemCreate).Unbind();
		}
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnItemRefresh).Unbind();
		}
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnItemClear).Unbind();
		}
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnCheckItemNavigable).Unbind();
		}
	}

	internal void Refresh(int weatherId, bool keepPosition = false)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		HashSet<int> hashSet = new HashSet<int>();
		if (weatherId > 0)
		{
			hashSet.Add(weatherId);
		}
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch != null)
		{
			foreach (DiceGameEntityDataComponent value in currentMatch.EntitiesByIncId.Values)
			{
				if (value.IsWeather() && value.ConfId > 0)
				{
					hashSet.Add(value.ConfId);
				}
			}
		}
		foreach (int id in hashSet)
		{
			Nullable weather = DiceGameConfig.Instance.GetWeather(id);
			object obj;
			DiceGameWeather valueOrDefault;
			if (!weather.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = weather.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string nameTextKey = (string)obj;
			List<string> list2 = new List<string>();
			if (weather.HasValue)
			{
				DiceGameWeather valueOrDefault2 = weather.GetValueOrDefault();
				for (int i = 0; i < valueOrDefault2.ProperValLength; i++)
				{
					list2.Add(valueOrDefault2.ProperVal(i));
				}
			}
			object obj2;
			if (!weather.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = weather.GetValueOrDefault();
				obj2 = valueOrDefault.RuleDesc;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew((string)obj2, (string)null) ?? string.Empty, list2.ToArray());
			DiceGameEntityDataComponent diceGameEntityDataComponent = null;
			if (currentMatch != null)
			{
				diceGameEntityDataComponent = NoLinq.FirstOrDefault<DiceGameEntityDataComponent>(currentMatch.EntitiesByIncId.Values, (Func<DiceGameEntityDataComponent, bool>)((DiceGameEntityDataComponent candidate) => candidate.IsWeather() && candidate.ConfId == id));
			}
			string text2 = DiceGameTipEffects.Build(diceGameEntityDataComponent);
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "\n" + text2;
			}
			object obj3;
			if (!weather.HasValue)
			{
				obj3 = null;
			}
			else
			{
				valueOrDefault = weather.GetValueOrDefault();
				obj3 = valueOrDefault.Icon;
			}
			if (obj3 == null)
			{
				obj3 = string.Empty;
			}
			list.Add(new DiceGameWeatherTitleData(new DiceGameWeatherText(nameTextKey, (string)obj3, text, (diceGameEntityDataComponent as DiceGameWeatherDataComponent)?.Current)));
			list.Add(new DiceGameWeatherDescriptionData(text));
		}
		if (list.Count == 0)
		{
			list.Add(new DiceGameWeatherDescriptionData(string.Empty));
		}
		Scroll?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list)
		{
			KeepContentPosition = keepPosition
		});
	}
}
