using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopBuffItemYouHu : TopBuffItem
{
	private enum EChildType
	{
		IconTexture
	}

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> Tag2IconMap = new Dictionary<int, string>
	{
		[GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.如意"]] = "T_IconYouhuBuff05",
		[GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.编钟"]] = "T_IconYouhuBuff01",
		[GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.面具"]] = "T_IconYouhuBuff04",
		[GameplayTagDefine.EGameplayTagId["角色.R2T1YouHuMd10011.逻辑.底奖.鼎"]] = "T_IconYouhuBuff02"
	};

	private int TagId;

	private int LoadIconId;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshByTag(int tagId)
	{
		if (TagId != tagId)
		{
			TagId = tagId;
			if (Tag2IconMap.TryGetValue(tagId, out string value))
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
				SetIcon(resourcePath);
			}
		}
	}

	public void SetIcon(string? iconPath)
	{
		((UUIItem)GetTexture(0)).SetUIActive(false);
		if (string.IsNullOrEmpty(iconPath))
		{
			return;
		}
		LoadIconId = ResourceSystem.Instance.LoadAsync<UTexture>(iconPath, (Action<UTexture, string>)((UTexture? skillIconTexture, string _) =>
		{
			LoadIconId = -1;
			if (skillIconTexture != null)
			{
				UUITexture texture = GetTexture(0);
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(true);
					((UUITextureBase)texture).SetTexture(skillIconTexture);
				}
			}
		}), 103, "js_undefined");
	}

	protected override void OnBeforeDestroyImplement()
	{
		base.OnBeforeDestroyImplement();
		if (LoadIconId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadIconId);
			LoadIconId = -1;
		}
	}
}
