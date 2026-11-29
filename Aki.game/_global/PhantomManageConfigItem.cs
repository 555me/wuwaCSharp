using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhantomManageConfigItem : GridProxyAbstract<PhantomManageConfigData>, IStaticVariableResetter
{
	private enum EComponent
	{
		TextNumber,
		TextName,
		SpriteOn,
		BtnItem
	}

	private PhantomManageConfigData? Data;

	public static Action<PhantomManageConfigData>? CallbackBtnSelect;

	public static PhantomManageConfigViewModel? ViewModel;

	private ULGUICanvas? Canvas;

	static PhantomManageConfigItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CallbackBtnSelect = null;
		ViewModel = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CallbackBtnSelect = null;
		ViewModel = null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnClickedBtnSelect));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			return (int)GetExtendToggle(3).GetToggleState() != 1 || !GetSelectState();
		}));
		UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		Canvas = (ULGUICanvas?)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
	}

	public override void Refresh(PhantomManageConfigData data, bool isSelected, int gridIndex)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		data.SetDisplayIndex(DisplayIndex);
		Data = data;
		string indexString = data.GetIndexString();
		GetText(0).SetText(indexString, true);
		GetText(1).SetText(data.GetName(), true);
		((UUIItem)GetSprite(2)).SetUIActive(data.GetIsOn());
		bool selectState = GetSelectState();
		EToggleState val = (EToggleState)(selectState ? 1 : 0);
		bool editState = GetEditState();
		GetExtendToggle(3).SetToggleState(val, false, false, false);
		((UUISelectableComponent)GetExtendToggle(3)).SetSelfInteractive(!editState);
		GetRootItem().SetBubbleUpToParent(!editState);
		Canvas.SetSortOrder((selectState & editState) ? 1 : 0, true);
	}

	public override object GetKey(PhantomManageConfigData data, int displayIndex)
	{
		return data.GetIndex();
	}

	private void OnClickedBtnSelect(EToggleState toggleState)
	{
		if (Data != null && CallbackBtnSelect != null)
		{
			CallbackBtnSelect(Data);
		}
	}

	private bool GetSelectState()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && ViewModel != null)
		{
			PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
			if (selectConfig.GetIndex() == Data.GetIndex())
			{
				return Data.GetType() == selectConfig.GetType();
			}
			return false;
		}
		return false;
	}

	private bool GetEditState()
	{
		if (Data != null && ViewModel != null)
		{
			return ViewModel.GetEditState();
		}
		return false;
	}
}
