using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Functional;

public class FunctionItem : UiPanelBase
{
	private class EFunctionItemDefine
	{
		public const int LockIcon = 0;

		public const int FunctionName = 1;

		public const int Button = 2;

		public const int IconSpriteTransition = 3;

		public const int RedDotItem = 4;
	}

	protected int FunctionId;

	private ERedDotName? RedDotName;

	public FunctionItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	public UUIItem? GetButtonItem()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		if (FunctionId != 0)
		{
			FunctionController.Instance.OpenFunctionRelateView((EFunctionType)FunctionId);
			OnClickFunctionItemLogEvent onClickFunctionItemLogEvent = new OnClickFunctionItemLogEvent();
			onClickFunctionItemLogEvent.i_id = FunctionId;
			onClickFunctionItemLogEvent.i_type = 1;
			LogReportController.Instance.LogReport(onClickFunctionItemLogEvent);
			if (FunctionId == 10010 || FunctionId == 10040)
			{
				OnClickFunctionViewButtonLogEvent onClickFunctionViewButtonLogEvent = new OnClickFunctionViewButtonLogEvent();
				onClickFunctionViewButtonLogEvent.i_id = FunctionId;
				LogReportController.Instance.LogReport(onClickFunctionViewButtonLogEvent);
			}
		}
	}

	public void UpdateItem(int functionId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		FunctionId = functionId;
		Nullable functionConfig = FunctionConfig.Instance.GetFunctionConfig(functionId);
		if (functionConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			FunctionMenu value = functionConfig.Value;
			instance.SetLocalTextNew(text, value.FunctionName);
			bool flag = FunctionModel.Instance.IsOpen(functionId);
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(3);
			if (functionId == 10001)
			{
				string roleFunctionIconPath = FunctionConfig.Instance.GetRoleFunctionIconPath();
				SetSpriteTransitionByPath(roleFunctionIconPath, uiSpriteTransition, (EUISelectableSelectionState)5);
			}
			else
			{
				value = functionConfig.Value;
				SetSpriteTransitionByPath(value.FunctionIcon, uiSpriteTransition, (EUISelectableSelectionState)5);
			}
			BindRedDot();
		}
	}

	private void BindRedDot()
	{
		if (FunctionId != 0)
		{
			RedDotName = FunctionModel.Instance.GetFunctionItemRedDotName(FunctionId);
			UUIItem item = GetItem(4);
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(RedDotName.Value, item);
			}
			else if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(4);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item);
			RedDotName = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		}
	}
}
