using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFavorLevelUpPopupView : UiViewBase
{
	private class EComponent
	{
		public const int TexRole = 0;

		public const int TexIcon = 1;

		public const int TxtTitle = 2;

		public const int TxtDetails = 3;

		public const int BtnConfirmBase = 4;
	}

	public SolarSchoolFavorLevelUpPopupView(UiViewInfo info)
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
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(CloseSelf));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is SolarSchoolFavorLevelUpPopupParam solarSchoolFavorLevelUpPopupParam))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 好感等级提升弹窗打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable role = SolarSchoolConfig.Instance.GetRole(solarSchoolFavorLevelUpPopupParam.RoleId);
		Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(solarSchoolFavorLevelUpPopupParam.RoleId, solarSchoolFavorLevelUpPopupParam.FinalLevel);
		if (!role.HasValue || !roleFavorLevel.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("roleId", solarSchoolFavorLevelUpPopupParam.RoleId);
			buffer[1] = ("previousLevel", solarSchoolFavorLevelUpPopupParam.PreviousLevel);
			buffer[2] = ("finalLevel", solarSchoolFavorLevelUpPopupParam.FinalLevel);
			instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 好感等级提升弹窗配置缺失", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SolarSchoolRole value = role.Value;
		SetTextureByPath(value.PopupIcon, GetTexture(0));
		SetTextureByPath(SolarSchoolPopupData.GetFavorLevelIcon(solarSchoolFavorLevelUpPopupParam.FinalLevel, ESolarSchoolFavorIconSize.Large), GetTexture(1));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(3);
		SolarSchoolRoleFavorLevel value2 = roleFavorLevel.Value;
		instance2.SetLocalTextNew(text, value2.SkillDesc);
		if (solarSchoolFavorLevelUpPopupParam.PreviousLevel == 0)
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			object[] array = new object[2];
			value = role.Value;
			array[0] = new TableTextArgNew(value.Name);
			array[1] = new TableTextArgNew(SolarSchoolPopupData.GetFavorLevelTextKey(solarSchoolFavorLevelUpPopupParam.FinalLevel));
			instance3.SetLocalTextNew(text2, "SolarSchool_FondnessGet", new _003C_003Ez__ReadOnlyArray<object>(array));
		}
		else
		{
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text3 = GetText(2);
			object[] array2 = new object[3];
			value = role.Value;
			array2[0] = new TableTextArgNew(value.Name);
			array2[1] = new TableTextArgNew(SolarSchoolPopupData.GetFavorLevelTextKey(solarSchoolFavorLevelUpPopupParam.PreviousLevel));
			array2[2] = new TableTextArgNew(SolarSchoolPopupData.GetFavorLevelTextKey(solarSchoolFavorLevelUpPopupParam.FinalLevel));
			instance4.SetLocalTextNew(text3, "SolarSchool_FondnessChange", new _003C_003Ez__ReadOnlyArray<object>(array2));
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (!(OpenParam is SolarSchoolFavorLevelUpPopupParam solarSchoolFavorLevelUpPopupParam))
		{
			return;
		}
		Action closeCallback = solarSchoolFavorLevelUpPopupParam.CloseCallback;
		solarSchoolFavorLevelUpPopupParam.CloseCallback = null;
		try
		{
			closeCallback?.Invoke();
		}
		catch (Exception item)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 好感等级提升弹窗关闭回调异常", new ReadOnlySpan<(string, object)>(("exception", (object)item)));
		}
	}
}
