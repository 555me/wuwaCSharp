using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class VisionRefineRefineTab : UiPanelBase, IGridProxy<VisionRefineRefineTabData>
{
	private enum EComponent
	{
		Toggle,
		Text
	}

	private VisionRefineRefineTabData? DataCache;

	public IScrollViewDelegate<IGridProxy<VisionRefineRefineTabData>, VisionRefineRefineTabData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(VisionRefineRefineTabData data, bool isSelected, int gridIndex)
	{
		DataCache = data;
		if (data.TabTextId != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabTextId);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			if (!((FScriptDelegate)extendToggle.CanExecuteChange).IsBound())
			{
				extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanChangeExecute);
			}
			extendToggle.SetToggleStateForce((EToggleState)(data.IsChosen ? 1 : 0), false, false, false);
		}
	}

	public UniTask RefreshAsync(VisionRefineRefineTabData data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	public void Clear()
	{
		DataCache = null;
		DisplayIndex = 0;
		GridIndex = 0;
	}

	public void OnSelected(bool fireEvent)
	{
		if (DataCache != null)
		{
			DataCache.IsChosen = true;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, fireEvent, false, false);
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		if (DataCache != null)
		{
			DataCache.IsChosen = false;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, fireEvent, false, false);
		}
	}

	public object? GetKey(VisionRefineRefineTabData data, int gridIndex)
	{
		return data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	private void OnClick(EToggleState toggleState)
	{
		DataCache?.OnClick?.Invoke();
	}

	private bool OnCanChangeExecute()
	{
		if (DataCache?.CanChangeExecute != null)
		{
			return DataCache.CanChangeExecute(DataCache.RefineType);
		}
		return true;
	}

	public bool CheckChosen(EVisionRefineRefineType currentChosen)
	{
		return currentChosen == DataCache?.RefineType;
	}
}
