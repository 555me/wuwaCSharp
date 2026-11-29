using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceWordSelectItem : UiPanelBase
{
	private static class EChildType
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int SelectItem = 2;
	}

	private int WordId;

	private EChangeWordType Type;

	public AdviceWordSelectItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceWord, (Action)OnClickAdviceWord);
	}

	private void OnClickAdviceWord()
	{
		RefreshView();
	}

	private void OnClickItem(EToggleState state)
	{
		AdviceModel.Instance.CurrentPreSelectWordId = WordId;
		EventSystem.Instance.Emit(EEventName.OnClickAdviceWord);
	}

	public void Update(int wordId, EChangeWordType type)
	{
		WordId = wordId;
		Type = type;
		RefreshView();
		RefreshText();
	}

	private void RefreshToggleView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		if (WordId == AdviceModel.Instance.CurrentPreSelectWordId)
		{
			if ((int)toggleState != 1)
			{
				GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
			}
		}
		else if ((int)toggleState != 0)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void RefreshText()
	{
		if (Type == EChangeWordType.Sentence)
		{
			string text = AdviceConfig.Instance.GetAdviceSentenceText(WordId)?.Replace("{}", "_") ?? "";
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
		else
		{
			string adviceConjunctionText = AdviceConfig.Instance.GetAdviceConjunctionText(WordId);
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(adviceConjunctionText ?? "", true);
			}
		}
	}

	private void RefreshView()
	{
		bool uIActive = WordId == AdviceModel.Instance.CurrentSelectWordId;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		RefreshToggleView();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceWord, (Action)OnClickAdviceWord);
	}
}
