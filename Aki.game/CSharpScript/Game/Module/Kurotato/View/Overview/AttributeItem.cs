using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class AttributeItem : GridProxyAbstract<IAttributeListItem>
{
	private enum EAttrChildComp
	{
		TextureIcon,
		TextAttributeName,
		TextNum,
		SpriteIconBgA,
		SpriteIconBgB,
		SpriteBg,
		NiagaraGlow,
		SpriteMainPropertyLight
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IAttributeListItem data, bool isSelected, int gridIndex)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		KurotatoProperty value = KurotatoConfig.Instance.GetPropertyById(data.AttrId).Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		GetText(1).ShowTextNew(value.ShowName);
		UUIText text = GetText(2);
		bool valueOrDefault = data.IsLocked == true;
		IKurotatoAttrPreviewDelta preview = data.Preview;
		bool flag = preview?.LockValue.HasValue ?? false;
		if (valueOrDefault)
		{
			text.SetText(KurotatoUtil.GetPropertyShowValue(data.AttrId, data.LockedValue.GetValueOrDefault()), true);
		}
		else if (flag && preview != null && preview.LockValue.HasValue)
		{
			text.SetText(KurotatoUtil.GetPropertyShowValue(data.AttrId, preview.LockValue.Value), true);
		}
		else
		{
			string text2 = KurotatoUtil.GetPropertyShowValue(data.AttrId, data.Value);
			if (preview != null && !StringUtils.IsEmpty(preview.ValueStr))
			{
				text2 = text2 + " " + preview.ValueStr;
			}
			text.SetText(text2, true);
		}
		KurotatoUtil.ApplyAttrColor(text, data.Value, data.BaseValue.GetValueOrDefault(), valueOrDefault | flag);
		bool flag2 = gridIndex % 2 == 0;
		((UUIItem)GetSprite(3)).SetUIActive(flag2);
		((UUIItem)GetSprite(4)).SetUIActive(!flag2);
		UUISprite sprite = GetSprite(5);
		bool flag3 = flag2;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag3, ref val);
		Nullable characterById = KurotatoConfig.Instance.GetCharacterById(KurotatoModel.Instance.GetRoleId());
		object obj;
		if (!characterById.HasValue)
		{
			obj = null;
		}
		else
		{
			KurotatoCharacter valueOrDefault2 = characterById.GetValueOrDefault();
			obj = valueOrDefault2.GetMainPropertyArray();
		}
		int[] array = (int[])obj;
		((UUIItem)GetSprite(7)).SetUIActive(array != null && Array.IndexOf(array, data.AttrId) >= 0);
		UUINiagara uiNiagara = GetUiNiagara(6);
		if (data.JustChanged == true)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
	}

	public void HideChangeFx()
	{
		UUINiagara? uiNiagara = GetUiNiagara(6);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}
}
