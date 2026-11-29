using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffUnit : UiPanelBase
{
	private class EComponent
	{
		public const int StarSprite = 0;

		public const int ActiveItem = 1;

		public const int InactiveItem = 2;

		public const int IconTexture = 3;

		public const int NameText = 4;

		public const int CountText = 5;

		public const int BuffToggle = 6;

		public const int UnlockAnimItem = 7;
	}

	private const float GRAY_ALPHA = 0.85f;

	private IMowingBuffUnitData PassData;

	private UiSequencePlayer Player;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(HandleOnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Player = new UiSequencePlayer(RootItem);
		GetExtendToggle(6).CanExecuteChange.Bind((Func<bool>)HandleCanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(6).CanExecuteChange).Unbind();
	}

	public void RefreshByCustomData(IMowingBuffUnitData data)
	{
		PassData = data;
		UUITexture texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.IconPath != null);
		}
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, texture);
		}
		UpdateUnlockState(data.IsActive);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.NameTextId);
		GetText(5).SetText(data.ThresholdCount.ToString(), true);
		GetExtendToggle(6).SetToggleStateForce((EToggleState)(data.IsChosen ? 1 : 0), false, false, false);
		GetItem(7).SetUIActive(false);
	}

	public void UpdateUnlockState(bool isUnlock)
	{
		((UUIItem)GetSprite(0)).SetUIActive(isUnlock);
		GetItem(1).SetUIActive(isUnlock);
		GetItem(2).SetUIActive(!isUnlock);
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(!isUnlock);
		}
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha(isUnlock ? 1f : 0.85f);
		}
	}

	public void PlayUnlockSequence()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(true);
		UpdateUnlockState(isUnlock: true);
		UniTaskExtensions.Forget<bool>(Player.LitePlayAsync("Unlock", blockClick: true));
	}

	private void HandleOnClick(EToggleState toggleState)
	{
		MowingRiskModel.Instance.CurrentChosenProgressIndex = PassData.Index;
		EventSystem.Instance.Emit(EEventName.MowingSuperBuffGridItemClick);
	}

	private bool HandleCanExecuteChange()
	{
		return !PassData.IsChosen;
	}
}
