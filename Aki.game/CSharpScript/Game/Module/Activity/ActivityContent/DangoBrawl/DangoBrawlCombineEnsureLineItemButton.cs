using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineEnsureLineItemButton : UiPanelBase
{
	private enum EComponents
	{
		BtnCombine,
		PnlNormal,
		PnlLock,
		TxtCombine
	}

	private ActivityDangoBrawlData ActData;

	private DangoBrawlCombineRowData Row;

	private UiSequencePlayer? SequencePlayer;

	protected DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCombine));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is ActivityDangoBrawlData actData)
		{
			ActData = actData;
		}
		InitSequencePlayer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearSequencePlayer();
	}

	public void Refresh(DangoBrawlCombineRowData row)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Row = row;
		bool flag = DangoBrawlViewManager.TryBlockIfCombineUniqueWeapon(row, showTips: false);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			bool flag2 = flag;
			UUIText? text2 = GetText(3);
			Nullable val = ((text2 != null) ? new Nullable(((UUIItem)text2).changeColor) : ((Nullable)null));
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		SequencePlayer?.PlaySequencePurely("Start");
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnStartSequenceEvent(OnStartSequenceEvent);
			SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void OnStartSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnEndSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnClickCombine()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (DangoBrawlViewManager.TryBlockIfThreeChoose() || DangoBrawlViewManager.TryBlockIfCombineUniqueWeapon(Row) || DangoBrawlViewManager.TryBlockIfLayerMode())
		{
			return;
		}
		DangoBrawlTouchController? touch = Touch;
		if (touch == null || !touch.IsFsmBlocking)
		{
			(bool toBench, DangoBrawlBagSlotInfo? slot) tuple = DangoBrawlCombineUtil.ComputeComposeTarget(Row, ActData?.BagpackData);
			bool item = tuple.toBench;
			DangoBrawlBagSlotInfo item2 = tuple.slot;
			int[] itemUids = Array.ConvertAll(Row.SourceItems, (CombineItem x) => x.Uid);
			EDragSourceKind[] sourceKinds = Array.ConvertAll(Row.SourceItems, (CombineItem x) => x.Source);
			int mainUid = DangoBrawlCombineUtil.ResolveMainUid(Row, ActData?.BagpackData);
			UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestShopCompose(mainUid, itemUids, sourceKinds, Row.ComposeId, Row.ResultItemId, item, item2));
		}
	}
}
