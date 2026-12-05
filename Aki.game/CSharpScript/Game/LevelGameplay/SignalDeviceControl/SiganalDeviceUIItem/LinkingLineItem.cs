using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SiganalDeviceUIItem;

public class LinkingLineItem : UiPanelBase
{
	public ELineType LineType = ELineType.LinkingLineStraight;

	protected UUISprite? SprBg;

	protected UUISprite? SprLine;

	protected UUISprite? SprLineHalf;

	protected UUISprite? SprSpot;

	protected UUISprite? SprRay;

	protected UUISprite? SprRayHalf;

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> ColorSpotIconMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_SpotBlue"
		},
		{
			(EPieceColorType)4,
			"SP_SpotGreen"
		},
		{
			(EPieceColorType)1,
			"SP_SpotRed"
		},
		{
			(EPieceColorType)2,
			"SP_SpotYellow"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> ColorRayIconMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_LineBlue"
		},
		{
			(EPieceColorType)4,
			"SP_LineGreen"
		},
		{
			(EPieceColorType)1,
			"SP_LineRed"
		},
		{
			(EPieceColorType)2,
			"SP_LineYellow"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> ColorSprBgMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"SP_GridBgCMBlue"
		},
		{
			(EPieceColorType)4,
			"SP_GridBgCMGreen"
		},
		{
			(EPieceColorType)1,
			"SP_GridBgCMRed"
		},
		{
			(EPieceColorType)2,
			"SP_GridBgCMYellow"
		}
	};

	[StaticVariableRuleIgnore]
	protected static readonly Dictionary<EPieceColorType, string> ColorMap = new Dictionary<EPieceColorType, string>
	{
		{
			(EPieceColorType)3,
			"3B82B9FF"
		},
		{
			(EPieceColorType)4,
			"64945FFF"
		},
		{
			(EPieceColorType)1,
			"B93B3CFF"
		},
		{
			(EPieceColorType)2,
			"B9823BFF"
		}
	};

	protected LinkingLineItem(ELineType lineType)
	{
		LineType = lineType;
	}

	public static LinkingLineItem Create(ELineType lineType)
	{
		return new LinkingLineItem(lineType);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		SprBg = GetSprite(0);
		SprLine = GetSprite(1);
		SprLineHalf = GetSprite(2);
		SprSpot = GetSprite(3);
		SprRay = GetSprite(4);
		SprRayHalf = GetSprite(5);
		((UUIItem)SprBg).SetUIActive(false);
		((UUIItem)SprLine).SetUIActive(false);
		((UUIItem)SprLineHalf).SetUIActive(false);
		((UUIItem)SprSpot).SetUIActive(false);
		((UUIItem)SprRay).SetUIActive(false);
		((UUIItem)SprRayHalf).SetUIActive(false);
	}

	public void InitIcon(ENeighborType neighborType, bool isHalf = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon;
		EPieceColorType currentColor = SignalDeviceModel.Instance.CurrentColor;
		ColorSpotIconMap.TryGetValue(currentColor, out string value);
		if (flag)
		{
			value += "CM";
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
		SetSpriteByPath(resourcePath, SprSpot, setSize: false);
		ColorRayIconMap.TryGetValue(currentColor, out string value2);
		if (flag)
		{
			value2 += "CM";
		}
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(value2);
		SetSpriteByPath(resourcePath2, SprRay, setSize: false);
		SetSpriteByPath(resourcePath2, SprRayHalf, setSize: false);
		ColorMap.TryGetValue(currentColor, out string value3);
		if (SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon)
		{
			ColorSprBgMap.TryGetValue(currentColor, out string value4);
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath(value4);
			SetSpriteByPath(resourcePath3, SprBg, setSize: false);
		}
		else
		{
			((UUIItem)SprBg).SetColor(FColor.FromHex(value3));
		}
		((UUIItem)SprLine).SetColor(FColor.FromHex(value3));
		((UUIItem)SprLineHalf).SetColor(FColor.FromHex(value3));
		RotateLine(neighborType);
		bool flag2 = LineType == ELineType.LinkingLineStraight || LineType == ELineType.LinkingLineWithDotStraight;
		((UUIItem)SprBg).SetUIActive(true);
		((UUIItem)SprLine).SetUIActive(!isHalf);
		((UUIItem)SprLineHalf).SetUIActive(isHalf);
		((UUIItem)SprRay).SetUIActive(!isHalf);
		((UUIItem)SprRayHalf).SetUIActive(isHalf || !flag2);
		((UUIItem)SprSpot).SetUIActive(true);
	}

	protected void RotateLine(ENeighborType neighborType)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SignalDeviceModel.Instance.RotateMap.TryGetValue(neighborType, out var value);
		Rotator cacheRotator = SignalDeviceModel.Instance.CacheRotator;
		cacheRotator.Yaw = value;
		UUIItem? rootItem = GetRootItem();
		FRotator val = cacheRotator.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}

	public void SetLineHalf(ENeighborType neighborType)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)SprLine).SetUIActive(false);
		((UUIItem)SprLineHalf).SetUIActive(true);
		((UUIItem)SprRay).SetUIActive(false);
		((UUIItem)SprRayHalf).SetUIActive(true);
		Rotator cacheRotator = SignalDeviceModel.Instance.CacheRotator;
		SignalDeviceModel.Instance.RotateMap.TryGetValue(neighborType, out var value);
		cacheRotator.Yaw = value;
		UUIItem? rootItem = GetRootItem();
		FRotator val = cacheRotator.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}
}
