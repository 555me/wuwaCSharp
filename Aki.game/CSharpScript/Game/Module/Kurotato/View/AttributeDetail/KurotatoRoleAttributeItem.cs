using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttributeDetail;

public class KurotatoRoleAttributeItem : GridProxyAbstract<IKurotatoRoleSkillInfo>
{
	private enum ERoleAttrItemDefine
	{
		SpriteBg,
		AttrIconTexture,
		AttrNameText,
		TextDescription,
		AttrValue
	}

	public new IScrollViewDelegate<IGridProxy<IKurotatoRoleSkillInfo>, IKurotatoRoleSkillInfo>? ScrollViewDelegate { get; set; }

	public override void Refresh(IKurotatoRoleSkillInfo data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Update(IKurotatoRoleSkillInfo data)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(0)).useChangeColor = GridIndex % 2 == 1;
		KurotatoProperty value = KurotatoConfig.Instance.GetPropertyById(data.AttrId).Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		GetText(2).ShowTextNew(value.ShowName);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value.Desc, NoLinq.ToArray<string>(value.DescParamsIter()));
		UUIText? text = GetText(4);
		bool valueOrDefault = data.IsLocked == true;
		text.SetText(KurotatoUtil.GetPropertyShowValue(value: valueOrDefault ? data.LockedValue.GetValueOrDefault() : data.Value, propertyId: data.AttrId), true);
		KurotatoUtil.ApplyAttrColor(text, data.Value, data.BaseValue, valueOrDefault);
	}
}
