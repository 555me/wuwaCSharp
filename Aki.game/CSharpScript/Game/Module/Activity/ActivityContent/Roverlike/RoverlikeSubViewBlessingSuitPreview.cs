using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSubViewBlessingSuitPreview : RoverlikeActionSubViewBase
{
	private class EComponents
	{
		public const int BlessingSuitLayout = 0;

		public const int BlessingSuitItem = 1;
	}

	private GenericLayout<RoverlikeBlessingSuitItem, IRoverlikeBlessingSuitData>? BlessingSuitLayout;

	public override ERoverActionSubViewType SubViewType => ERoverActionSubViewType.BlessingSuitPreview;

	public override string ResourceId => "UiItem_RoverlikeBlessingSetPreview";

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BlessingSuitLayout = new GenericLayout<RoverlikeBlessingSuitItem, IRoverlikeBlessingSuitData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateBlessingSuitItem);
	}

	private RoverlikeBlessingSuitItem CreateBlessingSuitItem()
	{
		RoverlikeBlessingSuitItem roverlikeBlessingSuitItem = new RoverlikeBlessingSuitItem();
		roverlikeBlessingSuitItem.BindOnSuitClick(OnSuitItemClick);
		return roverlikeBlessingSuitItem;
	}

	private void OnSuitItemClick(IRoverlikeBlessingSuitData data)
	{
		if (OpenParam is List<IRoverlikeBlessingSuitData> { Count: not 0 } list)
		{
			int num = list.IndexOf(data);
			RoverlikeBlessingSuitSelectParam openParam = new RoverlikeBlessingSuitSelectParam
			{
				SuitDataList = list,
				SelectedIndex = ((num >= 0) ? num : 0)
			};
			RoverlikeController.Instance.OpenActionSubView(ERoverActionSubViewType.BlessingSuitSelect, openParam);
			RoverlikeController.Instance.FinishActionSubView(IncId);
		}
	}

	private void RefreshBlessingSuitLayout(List<IRoverlikeBlessingSuitData> dataList)
	{
		BlessingSuitLayout.RefreshByData(dataList, OnBlessingSuitLayoutRefreshed, playGridAnim: true);
	}

	private void OnBlessingSuitLayoutRefreshed()
	{
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoverlikeBlessingSuitPreview");
	}

	public override void OnRefreshSubView()
	{
		if (OpenParam is List<IRoverlikeBlessingSuitData> { Count: >0 } list)
		{
			RefreshBlessingSuitLayout(list);
		}
	}
}
