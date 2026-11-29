using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityTurntableToggleItem : UiPanelBase
{
	internal class EToggleComponents
	{
		public const int Toggle = 0;

		public const int SpriteNormal = 1;

		public const int SpriteSelect = 2;
	}

	public int RoundId;

	protected UUIExtendToggle? Toggle;

	public Func<int, bool>? CanToggleExecuteChange;

	public Action<int, bool>? ToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleCallBackInternal));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		if (Toggle != null)
		{
			((FScriptDelegate)Toggle.CanExecuteChange).Unbind();
			Toggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChangeInternal);
		}
	}

	public void Refresh(int roundId)
	{
		RoundId = roundId;
		RefreshIndex();
	}

	private void RefreshIndex()
	{
		int value = RoundId + 1;
		string resourceId = $"SP_TurntableSelect_Index0{value}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
		string resourceId2 = $"SP_TurntableNormal_Index0{value}";
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
		SetSpriteByPath(resourcePath2, GetSprite(1), setSize: false);
	}

	public EToggleState GetToggleState()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Toggle.GetToggleState();
	}

	public void SetToggleState(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Toggle.SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
	}

	private bool CanToggleExecuteChangeInternal()
	{
		if (CanToggleExecuteChange == null)
		{
			return true;
		}
		return CanToggleExecuteChange(RoundId);
	}

	private void ToggleCallBackInternal(EToggleState toggleState)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		ToggleCallBack?.Invoke(RoundId, (int)Toggle.GetToggleState() == 1);
	}
}
