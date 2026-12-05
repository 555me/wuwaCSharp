using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AdviceExpressionItem : GridProxyAbstract<ChatExpression>
{
	private static class EChildType
	{
		public const int ExpressionToggle = 0;

		public const int ExpressionNameText = 1;

		public const int ExpressionTexture = 2;

		public const int SelectItem = 3;
	}

	private int ExpressionId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickedExpressionButton)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceExpression, (Action)OnClickedExpression);
	}

	private void OnClickedExpression()
	{
		RefreshSelectState();
		RefreshToggleView();
	}

	private void OnClickedExpressionButton(EToggleState state)
	{
		AdviceModel.Instance.PreSelectExpressionId = ExpressionId;
		EventSystem.Instance.Emit(EEventName.OnClickAdviceExpression);
	}

	public override void Refresh(ChatExpression expressionConfig, bool isSelected, int gridIndex)
	{
		ExpressionId = expressionConfig.Id;
		string expressionTexturePath = expressionConfig.ExpressionTexturePath;
		SetTextureByPath(expressionTexturePath, GetTexture(2));
		string name = expressionConfig.Name;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(name);
		}
		RefreshSelectState();
		RefreshToggleView();
	}

	private void RefreshToggleView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		EToggleState val = (EToggleState)((AdviceModel.Instance.PreSelectExpressionId == ExpressionId) ? 1 : 0);
		if (toggleState != val)
		{
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		}
	}

	private void RefreshSelectState()
	{
		int currentExpressionId = AdviceModel.Instance.CurrentExpressionId;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(currentExpressionId == ExpressionId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceExpression, (Action)OnClickedExpression);
	}
}
