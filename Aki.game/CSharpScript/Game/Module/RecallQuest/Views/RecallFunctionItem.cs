using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RecallQuest.Views;

public class RecallFunctionItem : GridProxyAbstract<int>
{
	private class EFunctionItemDefine
	{
		public const int FunctionName = 0;

		public const int Button = 1;

		public const int IconSpriteTransition = 2;

		public const int RedDotItem = 3;
	}

	protected int FunctionId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		if (FunctionId != 0)
		{
			FunctionController.Instance.OpenFunctionRelateView((EFunctionType)FunctionId);
		}
	}

	public override void Refresh(int recallFunctionId, bool isSelected, int gridIndex)
	{
		UpdateItem(recallFunctionId);
	}

	public void UpdateItem(int recallFunctionId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable recallFunctionConfig = RecallQuestConfig.Instance.GetRecallFunctionConfig(recallFunctionId);
		RecallFunction value = recallFunctionConfig.Value;
		FunctionId = value.FunctionId;
		Nullable recallFunctionConfig2 = RecallQuestConfig.Instance.GetRecallFunctionConfig(recallFunctionId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		value = recallFunctionConfig2.Value;
		instance.SetLocalTextNew(text, value.FunctionName);
		UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(2);
		if (FunctionId == 10001)
		{
			string roleFunctionIconPath = FunctionConfig.Instance.GetRoleFunctionIconPath();
			SetSpriteTransitionByPath(roleFunctionIconPath, uiSpriteTransition, (EUISelectableSelectionState)5);
		}
		else
		{
			value = recallFunctionConfig2.Value;
			SetSpriteTransitionByPath(value.FunctionIcon, uiSpriteTransition, (EUISelectableSelectionState)5);
		}
		GetItem(3).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = GetButton(1);
		((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		((FScriptDelegate)button.OnPointExitCallBack).Unbind();
	}
}
