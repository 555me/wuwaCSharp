using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class ExploreProgressView : UiViewBase
{
	public static class EExploreProgressDefine
	{
		public const int ConfirmButton = 0;

		public const int AreaText = 1;

		public const int ProgressText = 2;

		public const int ExploreProgressScrollView = 3;
	}

	public class ExploreProgressItem : UiPanelBase
	{
		public static class EExploreProgressItemDefine
		{
			public const int NameText = 0;

			public const int PercentText = 1;

			public const int ExpSprite = 2;
		}

		private const int ONEHUNDRED = 100;

		public ExploreProgressItem(UUIItem uiItem)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			ComponentRegisterInfos = list;
		}

		public void Update(params object[] param)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			if (param.Length == 0 || !(param[0] is IOneExploreItemData oneExploreItemData))
			{
				return;
			}
			Nullable exploreProgressInfoById = WorldMapConfig.Instance.GetExploreProgressInfoById(oneExploreItemData.ExploreProgressId);
			if (!exploreProgressInfoById.HasValue)
			{
				return;
			}
			ExploreProgressConfig instance = ExploreProgressConfig.Instance;
			ExploreProgress value = exploreProgressInfoById.Value;
			Nullable exploreTypeByType = instance.GetExploreTypeByType(value.ExploreType);
			if (exploreTypeByType.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(0);
				ExploreType value2 = exploreTypeByType.Value;
				instance2.SetLocalTextNew(text, value2.Name);
				float num = 0f;
				if (oneExploreItemData.ExplorePercent > 0f)
				{
					num = oneExploreItemData.ExplorePercent;
				}
				LguiUtil.Instance.SetLocalText(GetText(1), "ExplorationDegree", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
				double floatPointFloor = MathUtils.Instance.GetFloatPointFloor(MathUtils.Instance.SafeDivide((double)num, 100.0), 2);
				UUISprite? sprite = GetSprite(2);
				if (sprite != null)
				{
					sprite.SetFillAmount((float)floatPointFloor);
				}
			}
		}
	}

	private GenericScrollView<ExploreProgressItem>? ExploreProgressItemScrollView;

	public ExploreProgressView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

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
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ExploreProgressItemScrollView = new GenericScrollView<ExploreProgressItem>(GetScrollViewWithScrollbar(3), InitExploreProgressItem);
	}

	private ILayoutItem<ExploreProgressItem> InitExploreProgressItem(object rawData, UUIItem item, int index)
	{
		IOneExploreItemData oneExploreItemData = rawData as IOneExploreItemData;
		ExploreProgressItem exploreProgressItem = new ExploreProgressItem(item);
		exploreProgressItem.Update(oneExploreItemData);
		return new LayoutItem<ExploreProgressItem>
		{
			Key = index,
			Value = exploreProgressItem
		};
	}

	protected override void OnBeforeDestroy()
	{
		ExploreProgressItemScrollView?.ClearChildren();
		ExploreProgressItemScrollView = null;
	}

	protected override void OnAfterShow()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		IAreaExploreInfoData areaExploreInfo = WorldMapModel.Instance.GetAreaExploreInfo();
		if (areaExploreInfo == null)
		{
			return;
		}
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaExploreInfo.AreaId);
		if (areaInfo.HasValue)
		{
			AreaConfig instance = AreaConfig.Instance;
			Area value = areaInfo.Value;
			string areaLocalName = instance.GetAreaLocalName(value.Title);
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(areaLocalName, true);
			}
			LguiUtil.Instance.SetLocalText(GetText(2), "ExplorationDegree", new _003C_003Ez__ReadOnlySingleElementList<object>(areaExploreInfo.ExplorePercent));
			IAreaExploreInfoData areaExploreInfo2 = WorldMapModel.Instance.GetAreaExploreInfo();
			if (areaExploreInfo2?.ExploreProgress != null)
			{
				ExploreProgressItemScrollView?.RefreshByData(areaExploreInfo2.ExploreProgress);
			}
		}
	}

	private void OnClose()
	{
		UiManager.Instance.CloseView(EUiViewName.ExploreProgressView);
	}
}
