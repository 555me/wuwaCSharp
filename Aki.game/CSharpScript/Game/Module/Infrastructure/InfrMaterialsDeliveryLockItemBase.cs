using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrMaterialsDeliveryLockItemBase : UiPanelBase
{
	private class EChildType
	{
		public const int LockSprite = 0;

		public const int LockDescriptionText = 1;

		public const int FunctionButton = 2;
	}

	public void Refresh(InfrastructureDefine.IInfrMaterialsDeliveryLockData data)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, data.LockDescriptionTextId, data.LockDescriptionTextArgs ?? Array.Empty<string>());
	}
}
