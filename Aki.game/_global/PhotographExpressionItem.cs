using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotographExpressionItem : UiPanelBase
{
	private enum EChildType
	{
		Toggle,
		SpriteIcon,
		TextTitle,
		TextLock,
		ItemLock
	}

	private int PhotoMontageId;

	private Action<PhotographExpressionItem, bool>? OnSelected;

	private Func<PhotographExpressionItem, bool>? OnCanExecuteChangeFunc;

	private Nullable PhotoMontageConfig;

	private const float LOCK_ALPHA = 0.3f;

	private const float UNLOCK_ALPHA = 1f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClicked)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
	}

	private bool OnCanExecuteChange()
	{
		bool flag = IsUnLock();
		if (flag && OnCanExecuteChangeFunc != null)
		{
			return OnCanExecuteChangeFunc(this);
		}
		return flag;
	}

	public void Refresh(int photoMontageId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		PhotoMontageId = photoMontageId;
		if (photoMontageId == 0)
		{
			return;
		}
		PhotoMontageConfig = PhotographConfig.Instance.GetPhotoMontageConfig(photoMontageId);
		if (PhotoMontageConfig.HasValue)
		{
			PhotoMontage value = PhotoMontageConfig.Value;
			string name = value.Name;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), name);
			bool flag = IsUnLock();
			UUIExtendToggle extendToggle = GetExtendToggle(0);
			if (flag)
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetAlpha(1f);
				value = PhotoMontageConfig.Value;
				int iconType = value.IconType;
				string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_PhotoMotionIcon{iconType}");
				SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
			}
			else
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetAlpha(0.3f);
				value = PhotoMontageConfig.Value;
				string conditionTipsId = value.ConditionTipsId;
				LguiUtil.Instance.SetLocalTextNew(GetText(3), conditionTipsId);
			}
			((UUIItem)GetText(3)).SetUIActive(!flag);
			((UUIItem)GetSprite(1)).SetUIActive(flag);
			GetItem(4).SetUIActive(!flag);
		}
	}

	private bool IsUnLock()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (PhotoMontageId == 0)
		{
			return true;
		}
		PhotoMontage value = PhotoMontageConfig.Value;
		int unLockConditionGroup = value.UnLockConditionGroup;
		if (unLockConditionGroup == 0)
		{
			return true;
		}
		return LevelGeneralController.Instance.CheckCondition(unLockConditionGroup.ToString(), null, true);
	}

	public void BindOnSelected(Action<PhotographExpressionItem, bool> onSelected)
	{
		OnSelected = onSelected;
	}

	public void BindOnCanExecuteChange(Func<PhotographExpressionItem, bool> canExecuteChange)
	{
		OnCanExecuteChangeFunc = canExecuteChange;
	}

	public void SetSelected(bool bSelected, bool bFireEvent = false)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, bFireEvent, false, false);
		}
		else
		{
			extendToggle.SetToggleStateForce((EToggleState)0, bFireEvent, false, false);
		}
	}

	public int GetPhotoMontageId()
	{
		return PhotoMontageId;
	}

	public Nullable GetPhotoMontageConfig()
	{
		return PhotoMontageConfig;
	}

	private void OnClicked(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (IsUnLock())
		{
			bool arg = (int)state == 1;
			if (OnSelected != null)
			{
				OnSelected(this, arg);
			}
		}
	}
}
