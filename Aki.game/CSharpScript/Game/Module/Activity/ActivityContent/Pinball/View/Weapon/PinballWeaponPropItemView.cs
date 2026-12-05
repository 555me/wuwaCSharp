using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponPropItemView : GridProxyAbstract<int>
{
	private enum EPropItemComponent
	{
		PropName,
		PropValue,
		PropIcon,
		PropBg
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballWeaponAttrConfigById = PinballConfig.Instance.GetPinballWeaponAttrConfigById(data);
		if (!pinballWeaponAttrConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "武器属性配置不存在", new ReadOnlySpan<(string, object)>(("Id", (object)data)));
			return;
		}
		PinballConfig instance = PinballConfig.Instance;
		PinballWeaponAttr value = pinballWeaponAttrConfigById.Value;
		Nullable pinballPropertyIndexConfigById = instance.GetPinballPropertyIndexConfigById(value.ProperKey);
		if (!pinballPropertyIndexConfigById.HasValue)
		{
			Log instance2 = Log.Instance;
			value = pinballWeaponAttrConfigById.Value;
			(string, object) reference = ("Id", value.ProperKey);
			instance2.Error((ELogModule)332, (ELogAuthor)88, "属性索引配置不存在", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text = GetText(0);
		PinballPropertyIndex value2 = pinballPropertyIndexConfigById.Value;
		instance3.TrySetLocalTextNew(text, value2.Name);
		value2 = pinballPropertyIndexConfigById.Value;
		string text2;
		if (!value2.IsPercent)
		{
			value = pinballWeaponAttrConfigById.Value;
			text2 = value.ProperVal.ToString();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			value = pinballWeaponAttrConfigById.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value.ProperVal);
			defaultInterpolatedStringHandler.AppendLiteral("%");
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text3 = text2;
		UUIText? text4 = GetText(1);
		if (text4 != null)
		{
			text4.SetText(text3, true);
		}
		value2 = pinballPropertyIndexConfigById.Value;
		TrySetTextureByPath(value2.Icon, GetTexture(2));
	}

	public override void Clear()
	{
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}

	public override object GetKey(int data, int gridIndex)
	{
		return gridIndex;
	}
}
