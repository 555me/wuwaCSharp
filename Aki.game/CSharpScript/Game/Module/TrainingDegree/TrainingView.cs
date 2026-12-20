using System.Collections;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrainingDegree;

public class TrainingView
{
	private GenericLayoutNew<TrainingItem>? GenericLayout;

	public void Show(UUILayoutBase layout, IReadOnlyList<TrainingData>? inDataList = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (layout != null)
		{
			UUIItem val = ((ULGUIBehaviour)layout).RootUIComp.Get();
			IReadOnlyList<TrainingData> readOnlyList = inDataList ?? TrainingDegreeModel.Instance.GetTrainingDataList();
			if (readOnlyList == null && val != null)
			{
				val.SetUIActive(false);
			}
			GenericLayout = new GenericLayoutNew<TrainingItem>(layout, InitTrainingItem);
			GenericLayout.RebuildLayoutByDataNew(readOnlyList as IList);
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
	}

	private ILayoutItem<TrainingItem> InitTrainingItem(object data, UUIItem uiItem, int index)
	{
		TrainingItem trainingItem = new TrainingItem(uiItem);
		trainingItem.SetData((TrainingData)data);
		return new LayoutItem<TrainingItem>
		{
			Key = index,
			Value = trainingItem
		};
	}

	public void Clear()
	{
		if (GenericLayout != null)
		{
			GenericLayout.ClearChildren();
		}
		GenericLayout = null;
	}
}
