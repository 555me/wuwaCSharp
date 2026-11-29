using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.Cipher;
using CSharpScript.Game.Ui;

public class UiPlayItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemInfoById.GetConfig(itemId, true);
		if (config.HasValue)
		{
			ItemInfo value = config.Value;
			if (value.UiPlayItem)
			{
				if (!ConfigUiPlayItemById.GetConfig(itemId, true).HasValue)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public override void OnUse(int itemId, int num)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigUiPlayItemById.GetConfig(itemId, true);
		UiPlayItem value = config.Value;
		ESimpleGameplayType val = ESimpleGameplayTypeExtensions.FromString(value.Type);
		if ((int)val != 0)
		{
			if ((int)val == 1)
			{
				UiManager instance = UiManager.Instance;
				EUiViewName signalDecodeView = EUiViewName.SignalDecodeView;
				value = config.Value;
				instance.OpenView(signalDecodeView, value.UiPlayKey);
			}
		}
		else
		{
			CipherController instance2 = CipherController.Instance;
			value = config.Value;
			instance2.OpenCipherView(value.UiPlayKey);
		}
	}
}
