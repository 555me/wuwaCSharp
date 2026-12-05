using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiySkinObtainItem : UiPanelBase
{
	private class EMotorDiySkinObtainItemComponent
	{
		public const int BtnObtain = 0;

		public const int HasAccessItem = 1;

		public const int LockItem = 2;

		public const int TxtAccess = 3;

		public const int TxtLock = 4;
	}

	private int JumpId;

	public Action? OnClickObtainBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickObtain)) };
	}

	public void Refresh(IList<int> accessIdList)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (accessIdList.Count > 0)
		{
			int num = accessIdList[0];
			Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(num);
			if (accessPathConfig.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(3);
				AccessPath value = accessPathConfig.Value;
				instance.SetLocalTextNew(text, value.Description);
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(4);
				value = accessPathConfig.Value;
				instance2.SetLocalTextNew(text2, value.Description);
				value = accessPathConfig.Value;
				ESkipName skipName = (ESkipName)value.SkipName;
				GetItem(1).SetUIActive(skipName != ESkipName.NoSkip);
				GetItem(2).SetUIActive(skipName == ESkipName.NoSkip);
			}
			JumpId = num;
		}
	}

	private void OnClickObtain()
	{
		if (JumpId > 0)
		{
			OnClickObtainBack?.Invoke();
			SkipTaskManager.RunByConfigId(JumpId);
		}
	}
}
