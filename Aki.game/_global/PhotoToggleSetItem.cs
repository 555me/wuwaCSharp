using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class PhotoToggleSetItem : PhotographSetupBase
{
	private enum EComponents
	{
		TextSettingTitle,
		ToggleRoot,
		ItemSelectedBg,
		ItemSubIconBg
	}

	private Action<List<EPhotoSetupValueType>, List<EPhotoSetupValueType>, EPhotoSubOptionBanType>? RefreshSubOptions;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnToggleStateChanged)) };
	}

	protected override void OnStart()
	{
		PhotographController instance = PhotographController.Instance;
		instance.OnPhotographOptionChanged = (Action<EPhotoSetupValueType, float>)Delegate.Combine(instance.OnPhotographOptionChanged, new Action<EPhotoSetupValueType, float>(OnPhotographOptionChanged));
	}

	public override void Refresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!SetupConfig.HasValue)
		{
			return;
		}
		PhotoSetup value = SetupConfig.Value;
		if (value.Type == 0)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			value = SetupConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			bool flag = PhotographModel.Instance.GetPhotographOption(SetupValueType).GetValueOrDefault() == 1f;
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
			}
			RefreshSelectedBg(flag);
		}
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			int num = (((int)state == 1) ? 1 : 0);
			RefreshSelectedBg(num == 1);
			PhotographController instance = PhotographController.Instance;
			PhotoSetup value = SetupConfig.Value;
			instance.SetPhotographOption((EPhotoSetupValueType)value.ValueType, num);
			ApplySubOptions(num);
		}
	}

	private void RefreshSelectedBg(bool isOn)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable setupConfig = ref SetupConfig;
		int num;
		if (!setupConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			PhotoSetup valueOrDefault = setupConfig.GetValueOrDefault();
			num = ((valueOrDefault.SubOptionsLength > 0) ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isOn & flag);
		}
	}

	public override void SetSubItem(bool bSubItem)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(bSubItem);
		}
	}

	public void RefreshSubOption()
	{
		if (SetupConfig.HasValue)
		{
			float valueOrDefault = PhotographModel.Instance.GetPhotographOption(SetupValueType).GetValueOrDefault();
			ApplySubOptions(valueOrDefault);
		}
	}

	private void ApplySubOptions(float currentIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!SetupConfig.HasValue || RefreshSubOptions == null)
		{
			return;
		}
		PhotoSetup value = SetupConfig.Value;
		int subOptionsLength = value.SubOptionsLength;
		List<EPhotoSetupValueType> list = new List<EPhotoSetupValueType>();
		List<EPhotoSetupValueType> list2 = new List<EPhotoSetupValueType>();
		for (int i = 0; i < subOptionsLength; i++)
		{
			value = SetupConfig.Value;
			Nullable val = value.SubOptions(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicIntIntArray value2 = val.Value;
			Nullable value3 = value2.Value;
			object obj;
			if (!value3.HasValue)
			{
				obj = null;
			}
			else
			{
				IntArray valueOrDefault = value3.GetValueOrDefault();
				obj = valueOrDefault.GetArrayIntArray();
			}
			int[] array = (int[])obj;
			if (array == null)
			{
				continue;
			}
			value2 = val.Value;
			bool flag = (float)value2.Key == currentIndex;
			int[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				EPhotoSetupValueType item = (EPhotoSetupValueType)array2[j];
				list.Add(item);
				if (flag)
				{
					list2.Add(item);
				}
			}
		}
		value = SetupConfig.Value;
		EPhotoSubOptionBanType subOptionBanType = (EPhotoSubOptionBanType)value.SubOptionBanType;
		RefreshSubOptions(list, list2, subOptionBanType);
	}

	protected override void OnBeforeDestroy()
	{
		PhotographController instance = PhotographController.Instance;
		instance.OnPhotographOptionChanged = (Action<EPhotoSetupValueType, float>)Delegate.Remove(instance.OnPhotographOptionChanged, new Action<EPhotoSetupValueType, float>(OnPhotographOptionChanged));
	}

	private void OnPhotographOptionChanged(EPhotoSetupValueType valueType, float value)
	{
		if (IsInCurrentMode && valueType == SetupValueType)
		{
			Refresh();
			RefreshSubOption();
		}
	}

	public void BindRefreshSubOptions(Action<List<EPhotoSetupValueType>, List<EPhotoSetupValueType>, EPhotoSubOptionBanType> callback)
	{
		RefreshSubOptions = callback;
	}
}
