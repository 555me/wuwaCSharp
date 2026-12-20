using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAttrPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TxtPopularity = 0;

		public const int BtnHelpInfo = 1;

		public const int ScoreScroll = 2;

		public const int ScoreItem = 3;

		public const int SprScratch = 4;
	}

	private const int SortOrderNormal = 0;

	private const int SortOrderAboveMask = 1;

	private GenericScrollViewNew<SolarSchoolAttrItem, ESolarSchoolSecondAttr>? ScoreScroll;

	private readonly HashSet<ESolarSchoolSecondAttr> IncreasedAttrs = new HashSet<ESolarSchoolSecondAttr>();

	private int PreviewBehaviorId;

	private ULGUICanvas? Canvas;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass())) : null);
		Canvas = (ULGUICanvas?)(object)((obj is ULGUICanvas) ? obj : null);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		Func<SolarSchoolAttrItem> gridProxyCreateFunction = CreateScoreItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		ScoreScroll = new GenericScrollViewNew<SolarSchoolAttrItem, ESolarSchoolSecondAttr>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshAttr();
		SetHelpGroupId();
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrImportantChanged, OnAttrChanged);
	}

	private void SetHelpGroupId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendButtonComponent.StaticClass())) : null);
		}
		UUIExtendButtonComponent val = (UUIExtendButtonComponent)((obj is UUIExtendButtonComponent) ? obj : null);
		if (val != null)
		{
			val.HelpGroupId = 702;
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrImportantChanged, OnAttrChanged);
	}

	public void SetBehaviorPreview(int behaviorId)
	{
		PreviewBehaviorId = behaviorId;
		RefreshAttr();
	}

	public void ClearBehaviorPreview()
	{
		PreviewBehaviorId = 0;
		RefreshAttr();
	}

	public void SetAboveMask(bool above)
	{
		if (Canvas == null)
		{
			if (above)
			{
				Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 属性面板没挂 LGUICanvas，无法抬到二次确认遮罩之上", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			Canvas.SetSortOrder(above ? 1 : 0, true);
		}
	}

	public void RefreshAttr()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		IncreasedAttrs.Clear();
		if (PreviewBehaviorId != 0)
		{
			Nullable currentLevelRow = instance.PlayerData.GetCurrentLevelRow(PreviewBehaviorId);
			if (currentLevelRow.HasValue)
			{
				foreach (var behaviorSuccessAttrDelta in instance.GetBehaviorSuccessAttrDeltas(currentLevelRow.Value))
				{
					var (item, _) = behaviorSuccessAttrDelta;
					if (behaviorSuccessAttrDelta.Delta > 0)
					{
						IncreasedAttrs.Add(item);
					}
				}
			}
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Popularity).ToString(), true);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(instance.PlayerData.IsAttrImportant(ESolarSchoolSecondAttr.Popularity));
		}
		ScoreScroll.RefreshByData(SolarSchoolDefine.AttrsShowList);
	}

	private SolarSchoolAttrItem CreateScoreItem()
	{
		return new SolarSchoolAttrItem
		{
			IsAttrIncreased = (ESolarSchoolSecondAttr attr) => IncreasedAttrs.Contains(attr)
		};
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		RefreshAttr();
	}
}
