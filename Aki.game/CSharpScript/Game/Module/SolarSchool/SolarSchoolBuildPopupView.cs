using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBuildPopupView : UiViewBase
{
	private class EComponent
	{
		public const int Mask = 0;

		public const int BtnBack = 1;

		public const int TxtTitle = 2;

		public const int TexIcon = 3;

		public const int BtnConfirm = 4;
	}

	private SolarSchoolBuildPopupParam? Param;

	public SolarSchoolBuildPopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(CloseSelf));
		num++;
		span2[num] = (4, new Action(OnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (!(OpenParam is SolarSchoolBuildPopupParam solarSchoolBuildPopupParam))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 建筑弹窗打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Param = solarSchoolBuildPopupParam;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), solarSchoolBuildPopupParam.TipsKey, solarSchoolBuildPopupParam.TipsArgs);
		if (!string.IsNullOrEmpty(solarSchoolBuildPopupParam.IconPath))
		{
			SetTextureByPath(solarSchoolBuildPopupParam.IconPath, GetTexture(3));
		}
	}

	protected override void OnBeforeDestroy()
	{
		Param = null;
		(OpenParam as SolarSchoolBuildPopupParam)?.CloseCallback?.Invoke();
	}

	private void OnConfirmClick()
	{
		Param?.OnConfirm?.Invoke();
		CloseSelf();
	}
}
