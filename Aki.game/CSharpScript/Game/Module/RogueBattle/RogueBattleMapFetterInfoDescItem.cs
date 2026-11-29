using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapFetterInfoDescItem : GridProxyAbstract<IRogueBattleMapFetterDescInfo>
{
	public readonly Dictionary<bool, string> IconColor = new Dictionary<bool, string>
	{
		{ true, "#FDF6C6" },
		{ false, "#C4C4C4" }
	};

	public readonly Dictionary<bool, string> DescColor = new Dictionary<bool, string>
	{
		{ true, "#ECE5D8" },
		{ false, "#ADADAD" }
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IRogueBattleMapFetterDescInfo data, bool isSelected, int gridIndex)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (data.Param != null)
		{
			string[] args = data.Param.Split('#');
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TextId, args);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TextId);
		}
		string resourceId = RogueBattleDefine.FetterTypeIconMap[data.EffectType];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(0), null, (bool _) =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			((UUIItem)GetTexture(0)).SetColor(FColor.FromHex(IconColor[data.IsReached]));
		});
		((UUIItem)GetText(1)).SetColor(FColor.FromHex(DescColor[data.IsReached]));
	}
}
