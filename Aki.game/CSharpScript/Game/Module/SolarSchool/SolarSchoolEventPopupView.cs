using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventPopupView : UiViewBase
{
	private class EComponents
	{
		public const int TxtSubTitle = 0;

		public const int TxtMainTitle = 1;

		public const int TexBomBg = 2;
	}

	private SolarSchoolEventPopupParam? Param;

	private Nullable Row;

	private Action? CloseCallback;

	public SolarSchoolEventPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Param = OpenParam as SolarSchoolEventPopupParam;
		CloseCallback = Param?.OnCloseCallback;
		if (Param != null)
		{
			Row = SolarSchoolConfig.Instance.GetSolarSchoolPopup((int)Param.PopupId);
			if (!Row.HasValue)
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool] 弹窗样式缺配置", new ReadOnlySpan<(string, object)>(("popupId", (object)(int)Param.PopupId)));
				return;
			}
			UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Start");
			SolarSchoolPopup value = Row.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value.AnimStyle);
			uiViewSequence.StartSequenceName = defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshTitle();
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		Action? closeCallback = CloseCallback;
		CloseCallback = null;
		closeCallback?.Invoke();
	}

	private void RefreshTitle()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable row = ref Row;
		object textKey;
		SolarSchoolPopup valueOrDefault;
		if (!row.HasValue)
		{
			textKey = null;
		}
		else
		{
			valueOrDefault = row.GetValueOrDefault();
			textKey = valueOrDefault.Title;
		}
		SetTitle(1, (string?)textKey, Param?.MainTitleParams);
		ref Nullable row2 = ref Row;
		object textKey2;
		if (!row2.HasValue)
		{
			textKey2 = null;
		}
		else
		{
			valueOrDefault = row2.GetValueOrDefault();
			textKey2 = valueOrDefault.SubTitle;
		}
		SetTitle(0, (string?)textKey2, Param?.SubTitleParams);
	}

	private void SetTitle(int component, string? textKey, IReadOnlyList<string>? textParams)
	{
		bool flag = !string.IsNullOrEmpty(textKey);
		UUIItem? item = GetItem(component);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(component), textKey, textParams ?? Array.Empty<string>());
		}
	}
}
