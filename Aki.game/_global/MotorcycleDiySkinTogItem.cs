using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiySkinTogItem : UiPanelBase
{
	private class EMotorDiySkinTogItemComponent
	{
		public const int TogSkin = 0;

		public const int TexIcon = 1;

		public const int TexDone = 2;

		public const int LockItem = 3;

		public const int RedDotItem = 4;
	}

	private int SkinId;

	public Func<int, bool>? CanExecuteChange;

	public Action<int>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChange == null || CanExecuteChange(SkinId)));
	}

	public void Refresh(int skinId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SkinId = skinId;
		Nullable motorSkinConfig = MotorDiyConfig.Instance.GetMotorSkinConfig(skinId);
		if (motorSkinConfig.HasValue)
		{
			MotorSkin value = motorSkinConfig.Value;
			SetTextureByPath(value.SkinIcon, GetTexture(1));
		}
	}

	public void SetEquippedStatus(bool isEquipped)
	{
		((UUIItem)GetTexture(2)).SetUIActive(isEquipped);
	}

	public void SetRedDotVisible(bool isVisible)
	{
		GetItem(4).SetUIActive(isVisible);
	}

	public void SetLockedStatus(bool isLock)
	{
		GetItem(3).SetUIActive(isLock);
	}

	public void SetToggleStateForce(EToggleState state, bool isFireEvent = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, isFireEvent, false, false);
	}

	public int GetSkinId()
	{
		return SkinId;
	}

	public EToggleState GetToggleState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetExtendToggle(0).ToggleState;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleBack?.Invoke(SkinId);
	}
}
