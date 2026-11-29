using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreePopupTileInfoItem : GridProxyAbstract<MatchThreeInfoItemData>
{
	private const string TipSequenceName = "Tip";

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(ResolveSequenceBindItem());
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private UUIItem? ResolveSequenceBindItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		if (HasSequence(val, "Tip") || HasSequence(val, "Start"))
		{
			return val;
		}
		UUIItem rootItem = GetRootItem();
		if (HasSequence(rootItem, "Tip") || HasSequence(rootItem, "Start"))
		{
			return rootItem;
		}
		return val ?? rootItem;
	}

	private static bool HasSequence(UUIItem? item, string sequenceName)
	{
		if (item != null && ((UnrealObject)item).IsValid() && item.LevelSequences != null)
		{
			return item.LevelSequences.Contains(sequenceName);
		}
		return false;
	}

	public override void Refresh(MatchThreeInfoItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.Name);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), data.Desc);
		RefreshIcon(data.IconPath);
		ResetHighlight();
	}

	public void PlayStartSequence()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Start");
	}

	public void PlayHighlight()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Tip");
	}

	public void ResetHighlight()
	{
		SequencePlayer?.StopSequenceByKey("Tip", needEvent: false, toLastFrame: true);
	}

	public UUIItem? GetNavigationItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		return ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null) ?? GetRootItem();
	}

	private void RefreshIcon(string iconPath)
	{
		UUISprite sprite = GetSprite(3);
		if (sprite != null)
		{
			TrySetSpriteByPath(string.IsNullOrEmpty(iconPath) ? null : iconPath, sprite, setSize: false);
		}
	}
}
