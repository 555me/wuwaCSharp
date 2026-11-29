using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RolePropertyDetailItem : GridProxyAbstract<int>
{
	private enum EPropertyDetailComponent
	{
		AttrIcon,
		AttrTxt
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int tagId, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTagConfig = RoleConfig.Instance.GetRoleTagConfig(tagId);
		if (!roleTagConfig.HasValue)
		{
			return;
		}
		UUISprite attrIcon = GetSprite(0);
		RoleTag value = roleTagConfig.Value;
		SetSpriteByPath(value.TagIcon, attrIcon, setSize: false, null, (bool success) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (success)
			{
				AActor owner = ((UActorComponent)attrIcon).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass())) : null);
				UActorComponent obj2 = ((obj is UUISpriteTransition) ? obj : null);
				if (obj2 != null)
				{
					((UUISpriteTransition)obj2).SetAllTransitionSprite(((UUISpriteBase)attrIcon).GetSprite());
				}
			}
		});
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = roleTagConfig.Value;
		instance.SetLocalTextNew(text, value.TagName);
	}
}
