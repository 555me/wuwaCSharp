using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceItem : UiPanelBase
{
	private static class EChildType
	{
		public const int DeleteBtn = 0;

		public const int DescText = 1;

		public const int LikeNumText = 2;

		public const int LocationText = 3;

		public const int EmojiTexture = 4;

		public const int DefaultSprite = 5;
	}

	private AdviceData? AdviceDataInstance;

	public AdviceItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickDeleteBtn)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnModifyAdviceSuccess, (Delegate)new Action<long>(OnOnModifyAdviceSuccess));
	}

	private void OnOnModifyAdviceSuccess(long modifyId)
	{
		if (AdviceDataInstance != null && modifyId == AdviceDataInstance.GetAdviceId())
		{
			RefreshView();
		}
	}

	private void OnClickDeleteBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AdviceDeleteTips);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			AdviceController.Instance.RequestDeleteAdvice(AdviceDataInstance.GetAdviceId());
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void Update(AdviceData adviceData)
	{
		AdviceDataInstance = adviceData;
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshText();
		RefreshEmojiTexture();
		RefreshLikeNum();
		RefreshLocationText();
	}

	private void RefreshText()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(AdviceDataInstance.GetAdviceShowText(), true);
		}
	}

	private void RefreshEmojiTexture()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = AdviceDataInstance.GetAdviceExpressionId() > 0;
		if (flag)
		{
			Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(AdviceDataInstance.GetAdviceExpressionId());
			if (expressionConfig.HasValue)
			{
				ChatExpression value = expressionConfig.Value;
				SetTextureByPath(value.ExpressionTexturePath, GetTexture(4));
			}
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
	}

	private void RefreshLikeNum()
	{
		long vote = AdviceDataInstance.GetVote();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(vote.ToString(), true);
		}
	}

	private void RefreshLocationText()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int areaId = AdviceDataInstance.GetAreaId();
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		if (areaInfo.HasValue)
		{
			AreaConfig instance = AreaConfig.Instance;
			Area value = areaInfo.Value;
			string areaLocalName = instance.GetAreaLocalName(value.Title);
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(areaLocalName, true);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnModifyAdviceSuccess, (Delegate)new Action<long>(OnOnModifyAdviceSuccess));
	}
}
