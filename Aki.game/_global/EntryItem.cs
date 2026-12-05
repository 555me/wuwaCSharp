using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class EntryItem : GridProxyAbstract<IEntryItemData>
{
	private static class EEntry
	{
		public const int SprBg = 0;

		public const int SprPoint = 1;

		public const int TxtContent = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(2),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.SurvivorsRogue
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	public override void Refresh(IEntryItemData data, bool isSelected, int gridIndex)
	{
		SetTextById(data.Text, data.Args);
		SetColorFromHex(data.Color);
	}

	public void SetTextById(string text, string[] args)
	{
		List<object> list = new List<object>();
		foreach (string item in args)
		{
			list.Add(item);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), text, list.ToArray());
	}

	public void SetColorFromHex(string hex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(hex);
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(color);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetColor(color);
		}
	}
}
