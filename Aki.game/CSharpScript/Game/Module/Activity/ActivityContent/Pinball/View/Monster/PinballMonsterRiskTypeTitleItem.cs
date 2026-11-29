using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;

public class PinballMonsterRiskTypeTitleItem : SyncGridProxyAbstract<PinballMonsterRiskType>
{
	private enum EComponents
	{
		BgSprite,
		TypeIconSprite,
		NameText
	}

	private Nullable Data;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(PinballMonsterRiskType data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetSpriteByPath(data.Icon2, GetSprite(1), setSize: false);
		FColor color = FColor.FromHex(data.TitleColor);
		FColor fontOutlineColor = FColor.FromHex(data.TitleOutlineColor);
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, data.Name);
		((UUIItem)text).SetColor(color);
		text.SetFontOutlineColor(fontOutlineColor);
		((UUIItem)GetSprite(0)).SetColor(color);
	}
}
