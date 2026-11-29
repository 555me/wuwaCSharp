using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGrid : UiPanelBase
{
	private MapGridData Data;

	private int PerspectiveModeCount;

	private bool IsInPerspectiveMode;

	public Action<EToggleState, MapGridData>? OnExtendTogglePointerDown;

	public Action<EToggleState, MapGridData>? OnExtendToggleStateChanged;

	public Func<EToggleState, MapGridData, bool>? OnCanExecuteChangeFunc;

	public Action<MapGridData>? OnHoverFunc;

	public Action<MapGridData>? OnUnHoverFunc;

	public List<(MapRogueGridSelectBase, MapRogueGridSelectBase)> SelectPanel = new List<(MapRogueGridSelectBase, MapRogueGridSelectBase)>();

	private bool WalkEnable = true;

	private bool HasDecoration;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((FScriptDelegate)extendToggle.OnPointDownCallBack).Unbind();
		extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnPointerDown);
		((FScriptDelegate)extendToggle.OnPointUpCallBack).Unbind();
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointerUp);
		((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		extendToggle.OnStateChange.Add((Action<EToggleState>)ExtendToggleStateChanged);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		((FMulticastScriptDelegate)extendToggle.OnHover).Clear();
		extendToggle.OnHover.Add((Action)OnHover);
		((FMulticastScriptDelegate)extendToggle.OnUnHover).Clear();
		extendToggle.OnUnHover.Add((Action)OnUnHover);
	}

	protected override void OnBeforeDestroy()
	{
	}

	private void OnPointerDown(EToggleState state)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		foreach (var item in SelectPanel)
		{
			item.Item1.PlaySequence("Pre");
			item.Item2.PlaySequence("Pre");
		}
		OnExtendTogglePointerDown?.Invoke(state, Data);
	}

	private void OnPointerUp(EToggleState state)
	{
		foreach (var item in SelectPanel)
		{
			item.Item1.PlaySequence("PreUp");
			item.Item2.PlaySequence("PreUp");
		}
	}

	private void ExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		string seqDefine = (((int)state == 1) ? "Sle" : "UnSle");
		foreach (var item in SelectPanel)
		{
			item.Item1.PlaySequence(seqDefine, notDistribute: true);
			item.Item2.PlaySequence(seqDefine, notDistribute: true);
		}
		OnExtendToggleStateChanged?.Invoke(state, Data);
	}

	private bool CanExecuteChange()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanExecuteChangeFunc != null)
		{
			return OnCanExecuteChangeFunc(GetExtendToggle(0).GetToggleState(), Data);
		}
		return true;
	}

	private void OnHover()
	{
		OnHoverFunc?.Invoke(Data);
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		foreach (var item in SelectPanel)
		{
			item.Item1.PlaySequence("Float");
			item.Item2.PlaySequence("Float");
		}
	}

	private void OnUnHover()
	{
		foreach (var item in SelectPanel)
		{
			item.Item1.PlaySequence("Move");
			item.Item2.PlaySequence("Move");
		}
		OnUnHoverFunc?.Invoke(Data);
	}

	public void SetGridToggleState(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!Data.Walkable)
		{
			return;
		}
		bool flag = (int)GetExtendToggle(0).GetToggleState() == 1;
		EToggleState val = (EToggleState)(bSelectOn ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, bFireEvent, false, false);
		if (flag == bSelectOn)
		{
			return;
		}
		string seqDefine = (bSelectOn ? "Sle" : "UnSle");
		foreach (var item in SelectPanel)
		{
			item.Item1.PlaySequence(seqDefine, notDistribute: true);
			item.Item2.PlaySequence(seqDefine, notDistribute: true);
		}
	}

	public void SetToggleMoveEnable(bool bEnable)
	{
		if (!Data.Walkable)
		{
			return;
		}
		WalkEnable = bEnable;
		foreach (var item in SelectPanel)
		{
			item.Item1.SetState(bEnable);
			item.Item2.SetState(bEnable);
		}
	}

	public void SetSelectPanel(MapRogueGridSelectBase back, MapRogueGridSelectBase front)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		back.GetRootItem().SetUIParent(GetPanelSelectBack(), false);
		front.GetRootItem().SetUIParent(GetPanelSelectFront(), false);
		back.ResetAllSequence();
		front.ResetAllSequence();
		SelectPanel.Add((back, front));
		bool selected = (int)GetExtendToggle(0).GetToggleState() == 1;
		foreach (var item in SelectPanel)
		{
			item.Item1.SetSelected(selected);
			item.Item2.SetSelected(selected);
			item.Item1.SetState(WalkEnable);
			item.Item2.SetState(WalkEnable);
		}
		back.SetUiActive(visibility: true);
		front.SetUiActive(visibility: true);
	}

	public void ClearSelectPanel()
	{
		SelectPanel.Clear();
	}

	public UUIItem GetPanelEvent()
	{
		return GetItem(3);
	}

	public UUIItem GetPanelSelectFront()
	{
		return GetItem(5);
	}

	public UUIItem GetPanelSelectBack()
	{
		return GetItem(4);
	}

	public void Refresh(MapGridData data)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Invalid comparison between Unknown and I4
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable gridMapTypeConfigById = MapRogueConfig.Instance.GetGridMapTypeConfigById(Data.GridTypeId);
		if (!gridMapTypeConfigById.HasValue)
		{
			return;
		}
		RogueResGridMapType value = gridMapTypeConfigById.Value;
		List<string> list = new List<string>(value.GroundPath().Keys);
		UUISprite sprite = GetSprite(1);
		((UUIItem)sprite).SetUIActive(false);
		SetSpriteByPath(list[data.GroundPathIndex], sprite, setSize: true, null, (bool _) =>
		{
			((UUIItem)sprite).SetUIActive(true);
		});
		value = gridMapTypeConfigById.Value;
		bool flag = value.ExtraPathListLength > 0;
		bool flag2 = Data.ExtraPathIndex >= 0;
		HasDecoration = flag | flag2;
		UUIItem item = GetItem(6);
		UUISprite spriteExtra = GetSprite(2);
		item.SetAlpha(1f);
		item.SetUIActive(HasDecoration && Data.HasVision);
		float anchorOffsetY = ((UUIItem)spriteExtra).GetAnchorOffsetY();
		((UUIItem)spriteExtra).SetUIActive(false);
		if (flag2)
		{
			value = gridMapTypeConfigById.Value;
			List<string> list2 = new List<string>(value.DecorationPath().Keys);
			SetSpriteByPath(list2[data.ExtraPathIndex], spriteExtra, setSize: true, null, (bool _) =>
			{
				((UUIItem)spriteExtra).SetUIActive(true);
			});
		}
		TArray<UUIItem> attachUIChildren = item.GetAttachUIChildren();
		attachUIChildren.RemoveAt(0);
		int num = attachUIChildren.Num();
		value = gridMapTypeConfigById.Value;
		int num2 = Math.Max(num, value.ExtraPathListLength);
		for (int num3 = 0; num3 < num2; num3++)
		{
			int num4 = num3;
			value = gridMapTypeConfigById.Value;
			if (num4 >= value.ExtraPathListLength)
			{
				attachUIChildren.Get(num3).SetUIActive(false);
				continue;
			}
			UUISprite val = null;
			if (num3 < num)
			{
				UUIItem val2 = attachUIChildren.Get(num3);
				val = (UUISprite)(object)((val2 is UUISprite) ? val2 : null);
			}
			else
			{
				UUIItem val3 = LguiUtil.Instance.CopyItem((UUIItem)(object)spriteExtra, (USceneComponent?)(object)item);
				val = (UUISprite)(object)((val3 is UUISprite) ? val3 : null);
			}
			int num5 = num3;
			value = gridMapTypeConfigById.Value;
			int num6;
			if (num5 >= value.ExtraOffsetListLength)
			{
				num6 = 0;
			}
			else
			{
				value = gridMapTypeConfigById.Value;
				num6 = value.ExtraOffsetList(num3);
			}
			int num7 = num6;
			((UUIItem)val).SetAnchorOffsetY(anchorOffsetY + (float)num7);
			((UUIItem)val).SetUIActive(false);
			UUISprite capturedCopyDecoration = val;
			value = gridMapTypeConfigById.Value;
			SetSpriteByPath(value.ExtraPathList(num3), capturedCopyDecoration, setSize: true, null, (bool _) =>
			{
				((UUIItem)capturedCopyDecoration).SetUIActive(true);
			});
		}
		WalkEnable = Data.Walkable;
		bool selected = (int)GetExtendToggle(0).GetToggleState() == 1;
		foreach (var item2 in SelectPanel)
		{
			item2.Item1.SetSelected(selected);
			item2.Item2.SetSelected(selected);
			item2.Item1.SetState(WalkEnable);
			item2.Item2.SetState(WalkEnable);
		}
		SetActive(visibility: true);
	}

	public void SetVision(bool bHasVision)
	{
		if (HasDecoration)
		{
			GetItem(6).SetUIActive(bHasVision);
		}
	}

	public void SetPerspectiveMode(bool bOn)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!HasDecoration)
		{
			return;
		}
		PerspectiveModeCount = Math.Max(0, PerspectiveModeCount + (bOn ? 1 : (-1)));
		bool flag = PerspectiveModeCount > 0;
		if (IsInPerspectiveMode == flag)
		{
			return;
		}
		IsInPerspectiveMode = bOn;
		int num = ((!bOn) ? 1 : 0);
		TArray<UActorComponent> val = ((UActorComponent)GetItem(6)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num2 = val.Num();
		for (int i = 0; i < num2; i++)
		{
			UActorComponent val2 = val.Get(i);
			ULGUIPlayTweenComponent val3 = (ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null);
			val3.Stop();
			if (i == num)
			{
				val3.Play();
			}
		}
	}
}
