using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;

public abstract class FightPhotoSetupBase : UiPanelBase
{
	protected Nullable SetupConfig;

	public void Initialize(int configId)
	{
		SetupConfig = PhotographConfig.Instance.GetFightPhotoSetupConfigById(configId);
		Refresh();
	}

	public abstract void Refresh();

	protected void OnSetupValueChange(int value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		FightPhotoSetup value2 = SetupConfig.Value;
		PhotographController.SetFightPhotographSetupOption((EFightPhotoSetupOptionType)value2.Id, value);
		value2 = SetupConfig.Value;
		if (value2.IsLocalStorage)
		{
			Dictionary<int, int> dictionary = LocalStorage.GetGlobal<Dictionary<int, int>>(ELocalStorageGlobalKey.FightPhotographSetupOption) ?? new Dictionary<int, int>();
			value2 = SetupConfig.Value;
			dictionary[value2.Id] = value;
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.FightPhotographSetupOption, dictionary);
		}
	}
}
