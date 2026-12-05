using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceAllViewShowContent : UiPanelBase
{
	private static class EComponents
	{
		public const int ContentItem = 0;

		public const int EmojiTexture = 1;

		public const int NameText = 2;

		public const int TextLayout = 3;

		public const int ContentText = 4;

		public const int LikeNumText = 5;

		public const int DislikeToggle = 6;

		public const int LikeToggle = 7;

		public const int ContentText2 = 8;
	}

	public AdviceAllViewShowContent(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIExtendToggle)),
			(8, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(6)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(7)).RootUIComp.Get().SetUIActive(false);
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		EventSystem.Instance.Add(EEventName.OnSelectAdviceExpression, (Action)RefreshExpression);
		EventSystem.Instance.Add(EEventName.OnSelectAdviceWord, (Action)RefreshText);
		EventSystem.Instance.Add(EEventName.OnChangeAdviceWord, (Action)RefreshText);
		RefreshPlayerName();
		RefreshExpression();
		RefreshText();
	}

	private void RefreshText()
	{
		if (AdviceModel.Instance.CurrentLineModel == ELineMode.MutiLine)
		{
			UUIText? text = GetText(8);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(AdviceModel.Instance.GetSecondLineText(), true);
			}
		}
		else
		{
			UUIText? text3 = GetText(8);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
		}
		string firstLineText = AdviceModel.Instance.GetFirstLineText();
		UUIText? text4 = GetText(4);
		if (text4 != null)
		{
			text4.SetText(firstLineText, true);
		}
	}

	private void RefreshPlayerName()
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(playerName ?? "", true);
		}
	}

	private void RefreshExpression()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int currentExpressionId = AdviceModel.Instance.CurrentExpressionId;
		if (currentExpressionId > 0)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(currentExpressionId);
			if (expressionConfig.HasValue)
			{
				ChatExpression value = expressionConfig.Value;
				SetTextureByPath(value.ExpressionTexturePath, GetTexture(1));
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(1);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
	}

	public void RefreshView()
	{
		RefreshText();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectAdviceExpression, (Action)RefreshExpression);
		EventSystem.Instance.Remove(EEventName.OnSelectAdviceWord, (Action)RefreshText);
		EventSystem.Instance.Remove(EEventName.OnChangeAdviceWord, (Action)RefreshText);
	}
}
