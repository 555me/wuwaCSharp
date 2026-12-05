using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingCodeIconItem : GridProxyAbstract<EGolemHackingBarState>
{
	private enum EDefine
	{
		Sprite
	}

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> ResourceIdMap = new Dictionary<int, string>
	{
		{ 0, "SP_GolemHackingArrowLevel1" },
		{ 1, "SP_GolemHackingArrowLevel2" },
		{ 2, "SP_GolemHackingArrowLevel3" },
		{ 3, "SP_GolemHackingArrowLevel4" }
	};

	private readonly FColor DefaultColor = FColor.FromHex("DFFF5E");

	private readonly FColor SuccessColor = FColor.FromHex("0B4F2E");

	private readonly FColor FailColor = FColor.FromHex("9C1414");

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(EGolemHackingBarState data, bool isSelected, int gridIndex)
	{
		string resourceId = (ResourceIdMap.TryGetValue(gridIndex, out string value) ? value : "");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
		UpdateState(data);
	}

	public void UpdateState(EGolemHackingBarState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		switch (state)
		{
		case EGolemHackingBarState.Default:
		{
			UUISprite? sprite2 = GetSprite(0);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetColor(DefaultColor);
			}
			break;
		}
		case EGolemHackingBarState.Success:
		{
			UUISprite? sprite3 = GetSprite(0);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetColor(SuccessColor);
			}
			break;
		}
		default:
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(FailColor);
			}
			break;
		}
		}
	}

	public GolemHackingCodeIconItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
	}
}
