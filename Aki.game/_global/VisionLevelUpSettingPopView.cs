using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionLevelUpSettingPopView : UiViewBase
{
	private enum EComponent
	{
		AllInModeToggle,
		StepInModeToggle,
		OnlyLevelUpMaterialToggle,
		BothLevelUpMaterialAndVisionToggle,
		CancelButton,
		ConfirmButton,
		DisableIdentifyToggle,
		EnableIdentifyToggle
	}

	private EVisionLevelUpMaterialPutInMode PutInMode;

	private EVisionLevelUpMaterialUseType UseType;

	private EVisionLevelUpIdentify Identify;

	public VisionLevelUpSettingPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnAllInModeToggleClick)),
			(1, new Action<EToggleState>(OnStepInModeToggleClick)),
			(2, new Action<EToggleState>(OnOnlyLevelUpMaterialToggleClick)),
			(3, new Action<EToggleState>(OnBothLevelUpMaterialAndVisionToggleClick)),
			(4, new Action(OnCancelButtonClick)),
			(5, new Action(OnConfirmButtonClick)),
			(6, new Action<EToggleState>(OnDisableIdentifyToggleClick)),
			(7, new Action<EToggleState>(OnEnableIdentifyToggleClick))
		};
	}

	private void OnDisableIdentifyToggleClick(EToggleState toggleState)
	{
		SetIdentify(EVisionLevelUpIdentify.DisableIdentify);
	}

	private void OnEnableIdentifyToggleClick(EToggleState toggleState)
	{
		SetIdentify(EVisionLevelUpIdentify.EnableIdentify);
	}

	private void OnAllInModeToggleClick(EToggleState toggleState)
	{
		SetPutInMode(EVisionLevelUpMaterialPutInMode.AllIn);
	}

	private void OnStepInModeToggleClick(EToggleState toggleState)
	{
		SetPutInMode(EVisionLevelUpMaterialPutInMode.StepIn);
	}

	private void OnOnlyLevelUpMaterialToggleClick(EToggleState toggleState)
	{
		SetUseType(EVisionLevelUpMaterialUseType.OnlyLevelUpMaterial);
	}

	private void OnBothLevelUpMaterialAndVisionToggleClick(EToggleState toggleState)
	{
		SetUseType(EVisionLevelUpMaterialUseType.BothLevelUpMaterialAndVision);
	}

	private void OnCancelButtonClick()
	{
		CloseMe();
	}

	private void OnConfirmButtonClick()
	{
		SaveSetting();
		CloseMe();
	}

	protected override void OnStart()
	{
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		PutInMode = instance.GetVisionLevelUpMaterialPutInMode();
		UseType = instance.GetVisionLevelUpMaterialUseType();
		Identify = instance.GetVisionLevelUpIdentify();
		Refresh();
	}

	public void Refresh()
	{
		RefreshPutInModeToggle();
		RefreshUseTypeToggle();
		RefreshIdentifyToggle();
	}

	public void RefreshUseTypeToggle()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		Nullable val2 = null;
		if (UseType == EVisionLevelUpMaterialUseType.OnlyLevelUpMaterial)
		{
			val = (EToggleState)1;
			val2 = (EToggleState)0;
		}
		else
		{
			val = (EToggleState)0;
			val2 = (EToggleState)1;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val.Value, false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(3);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(val2.Value, false, false, false);
		}
	}

	public void RefreshPutInModeToggle()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		Nullable val2 = null;
		if (PutInMode == EVisionLevelUpMaterialPutInMode.AllIn)
		{
			val = (EToggleState)1;
			val2 = (EToggleState)0;
		}
		else
		{
			val = (EToggleState)0;
			val2 = (EToggleState)1;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val.Value, false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(val2.Value, false, false, false);
		}
	}

	public void RefreshIdentifyToggle()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		Nullable val2 = null;
		if (Identify == EVisionLevelUpIdentify.DisableIdentify)
		{
			val = (EToggleState)1;
			val2 = (EToggleState)0;
		}
		else
		{
			val = (EToggleState)0;
			val2 = (EToggleState)1;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val.Value, false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(7);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(val2.Value, false, false, false);
		}
	}

	protected void SetPutInMode(EVisionLevelUpMaterialPutInMode mode)
	{
		PutInMode = mode;
		RefreshPutInModeToggle();
	}

	protected void SetUseType(EVisionLevelUpMaterialUseType useType)
	{
		UseType = useType;
		RefreshUseTypeToggle();
	}

	protected void SetIdentify(EVisionLevelUpIdentify identify)
	{
		Identify = identify;
		RefreshIdentifyToggle();
	}

	protected void SaveSetting()
	{
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		instance.SetVisionLevelUpMaterialPutInMode(PutInMode);
		instance.SetVisionLevelUpMaterialUseType(UseType);
		instance.SetVisionLevelUpIdentify(Identify);
	}
}
