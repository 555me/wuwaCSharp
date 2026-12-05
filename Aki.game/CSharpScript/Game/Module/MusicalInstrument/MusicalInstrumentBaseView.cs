using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.MusicalInstrument;

public abstract class MusicalInstrumentBaseView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	protected int QteCurrentIndex;

	protected readonly List<List<MusicalInstrumentKeyItem>> KeyItems = new List<List<MusicalInstrumentKeyItem>>();

	protected abstract EInstrumentType GetMusicalInstrumentType();

	protected virtual void OnQtePerformance(int rowIndex, int columnIndex, bool success)
	{
	}

	protected MusicalInstrumentKeyItem? GetKeyItem(int rowIndex, int columnIndex)
	{
		if (rowIndex < 0 || rowIndex >= KeyItems.Count)
		{
			return null;
		}
		List<MusicalInstrumentKeyItem> list = KeyItems[rowIndex];
		if (columnIndex < 0 || columnIndex >= list.Count)
		{
			return null;
		}
		return list[columnIndex];
	}

	protected void FocusCurrentQte()
	{
		List<MusicalInstrumentQteItemData> list = GetSubModel()?.GetQteData()?.ItemDataList;
		if (list != null && QteCurrentIndex >= 0 && QteCurrentIndex < list.Count)
		{
			MusicalInstrumentQteItemData musicalInstrumentQteItemData = list[QteCurrentIndex];
			GetKeyItem(musicalInstrumentQteItemData.RowIndex, musicalInstrumentQteItemData.ColumnIndex)?.OnQteFocus(isFocus: true);
		}
	}

	protected virtual MusicalInstrumentSubModel? GetSubModel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return MusicalInstrumentModel.Instance.GetSubModel(GetMusicalInstrumentType());
	}

	protected MusicalInstrumentSubController? GetSubController()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return MusicalInstrumentController.Instance.GetSubController(GetMusicalInstrumentType());
	}

	protected void OnKeyItemPointerDown(int rowIndex, int columnIndex)
	{
		if (GetSubModel()?.GetQteData() != null)
		{
			CheckQteSuccess(rowIndex, columnIndex);
		}
		else
		{
			PostAudioEventByIndex(rowIndex, columnIndex);
		}
	}

	protected abstract void PostAudioEventByIndex(int rowIndex, int columnIndex);

	protected void CheckQteSuccess(int rowIndex, int columnIndex)
	{
		MusicalInstrumentQteData musicalInstrumentQteData = GetSubModel()?.GetQteData();
		if (musicalInstrumentQteData == null)
		{
			return;
		}
		List<MusicalInstrumentQteItemData> itemDataList = musicalInstrumentQteData.ItemDataList;
		if (QteCurrentIndex >= itemDataList.Count)
		{
			return;
		}
		MusicalInstrumentQteItemData musicalInstrumentQteItemData = musicalInstrumentQteData.ItemDataList[QteCurrentIndex];
		if (rowIndex == musicalInstrumentQteItemData.RowIndex && columnIndex == musicalInstrumentQteItemData.ColumnIndex)
		{
			musicalInstrumentQteItemData.Finished = true;
			musicalInstrumentQteItemData.IsFocus = false;
			GetKeyItem(rowIndex, columnIndex)?.OnQteFocus(isFocus: false);
			GetKeyItem(rowIndex, columnIndex)?.OnQtePerformance(success: true);
			OnQtePerformance(rowIndex, columnIndex, success: true);
			QteCurrentIndex++;
			if (QteCurrentIndex >= itemDataList.Count)
			{
				GetSubController()?.OnQteCompleted();
				return;
			}
			MusicalInstrumentQteItemData musicalInstrumentQteItemData2 = itemDataList[QteCurrentIndex];
			musicalInstrumentQteItemData2.IsFocus = true;
			GetKeyItem(musicalInstrumentQteItemData2.RowIndex, musicalInstrumentQteItemData2.ColumnIndex)?.OnQteFocus(isFocus: true);
		}
		else
		{
			GetKeyItem(rowIndex, columnIndex)?.OnQtePerformance(success: false);
			OnQtePerformance(rowIndex, columnIndex, success: false);
		}
	}

	protected void Exit()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
		{
			Type = GetMusicalInstrumentType()
		}));
	}
}
