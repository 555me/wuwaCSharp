using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class GenericPromptFloatTipsBase : UiTickViewBase
{
	private class EGenericPromptFloatTipsBase
	{
		public const int MainTextItem = 0;

		public const int ExtraTextItem = 1;
	}

	protected double TickDuration;

	protected double TickTime;

	protected IPromptParamHub? Data;

	protected Nullable TypeConfig;

	protected UUIText? MainText => GetText(0);

	protected UUIText? ExtraText => GetText(1);

	public GenericPromptFloatTipsBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		Data = OpenParam as IPromptParamHub;
		TypeConfig = GenericPromptConfig.Instance.GetPromptTypeInfo(Data.TypeId);
	}

	protected override void OnStart()
	{
		IReadOnlyList<object> mainText = Data.MainTextParams ?? Array.Empty<object>();
		SetMainText(mainText);
		IReadOnlyList<object> extraText = Data.ExtraTextParams ?? Array.Empty<object>();
		SetExtraText(extraText);
		SetTickDuration();
		SetVerticalOffset();
	}

	protected virtual void SetMainText(params IReadOnlyList<object?> param)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (Data.MainTextObj == null && !Data.PromptId.HasValue && param.Count > 0 && !string.IsNullOrEmpty(param[0] as string))
		{
			string text2 = param[0] as string;
			if (!string.IsNullOrEmpty(text2))
			{
				text.SetText(text2, true);
				((UUIItem)text).SetUIActive(true);
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		if (Data.MainTextObj != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, Data.MainTextObj.TextKey, param);
			((UUIItem)text).SetUIActive(true);
			return;
		}
		GenericPromptTypes value = TypeConfig.Value;
		if (!StringUtils.IsBlank(value.GeneralText))
		{
			LguiUtil instance = LguiUtil.Instance;
			value = TypeConfig.Value;
			instance.SetLocalTextNew(text, value.GeneralText, param);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected virtual void SetExtraText(params IReadOnlyList<object?> param)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		if (Data.ExtraTextObj == null && !Data.PromptId.HasValue && param.Count > 0 && !string.IsNullOrEmpty(param[0] as string))
		{
			string text2 = param[0] as string;
			text.SetText(text2, true);
			((UUIItem)text).SetUIActive(true);
			return;
		}
		if (Data.ExtraTextObj != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, Data.ExtraTextObj.TextKey, param);
			((UUIItem)text).SetUIActive(true);
			return;
		}
		GenericPromptTypes value = TypeConfig.Value;
		if (!StringUtils.IsBlank(value.GeneralExtraText))
		{
			LguiUtil instance = LguiUtil.Instance;
			value = TypeConfig.Value;
			instance.SetLocalTextNew(text, value.GeneralExtraText, param);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void SetTickDuration()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (Data.Duration > 0f)
		{
			TickDuration = Data.Duration.Value;
			return;
		}
		if (Data.PromptId.HasValue && Data.PromptId != 0)
		{
			Nullable promptInfo = GenericPromptConfig.Instance.GetPromptInfo(Data.PromptId.GetValueOrDefault());
			int num;
			if (!promptInfo.HasValue)
			{
				num = 0;
			}
			else
			{
				GenericPrompt valueOrDefault = promptInfo.GetValueOrDefault();
				num = valueOrDefault.Duration;
			}
			TickDuration = num;
		}
		if (TickDuration == 0.0)
		{
			ref Nullable typeConfig = ref TypeConfig;
			int num2;
			if (!typeConfig.HasValue)
			{
				num2 = 0;
			}
			else
			{
				GenericPromptTypes valueOrDefault2 = typeConfig.GetValueOrDefault();
				num2 = valueOrDefault2.Duration;
			}
			TickDuration = num2;
		}
		if (TickDuration == 0.0)
		{
			TickTime = -1.0;
		}
	}

	private void SetVerticalOffset()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (Data.TypeId != 0)
		{
			Nullable promptTypeInfo = GenericPromptConfig.Instance.GetPromptTypeInfo(Data.TypeId);
			GenericPromptTypes value = promptTypeInfo.Value;
			if (value.OffsetY != 0f)
			{
				UUIItem? rootItem = RootItem;
				value = promptTypeInfo.Value;
				rootItem.SetAnchorOffsetY(value.OffsetY);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (ClosePromise != null)
		{
			TickTime = -1.0;
		}
		else
		{
			if (TickTime < 0.0)
			{
				return;
			}
			TickTime += delta;
			if (!(TickTime > TickDuration * 1000.0))
			{
				return;
			}
			CloseMe((bool success) =>
			{
				if (success)
				{
					Data.CloseCallback?.Invoke();
				}
			});
		}
	}
}
