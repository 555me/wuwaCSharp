using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardCheckComponent : CardComponentBase<ICardCheckComponentData>
{
	private static class EComponents
	{
		public const int CountText = 0;

		public const int CheckBtn = 1;
	}

	protected ICardCheckComponentData Data;

	private Action OnCheckBtnClickInternal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnCheckBtnClick)) };
	}

	public override void Refresh(ICardCheckComponentData data)
	{
		Data = data;
		RefreshLeftCount();
		OnCheckBtnClickInternal = data.OnCheckBtnClick;
	}

	public void RefreshLeftCount()
	{
		GetText(0).SetText($"{Data.LeftCount}/{Data.MaxCount}", true);
	}

	protected void OnCheckBtnClick()
	{
		OnCheckBtnClickInternal?.Invoke();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		UUIItem[] array = new UUIItem[2];
		Nullable val2 = val;
		array[0] = (val2.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault()) : null);
		val2 = val;
		array[1] = (val2.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault()) : null);
		return array;
	}
}
