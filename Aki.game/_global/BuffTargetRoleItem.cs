using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BuffTargetRoleItem : UiPanelBase
{
	private enum EChildType
	{
		ItemGridItem,
		AddValueText,
		CurrentValueText,
		AnimationValueBarSprite,
		CurrentValueBarSprite,
		PreviewValueBarSprite,
		RoleDetailItem,
		SelectedButton,
		NoneRoleItem,
		NiagaraBuff
	}

	private const int ANIMATION_LENGTH = 200;

	private const float LOW_HP_PERCENT = 0.2f;

	private UseBuffItemRoleData? UseBuffItemRoleData;

	private float AnimationCurrentAttribute = -1f;

	private float AnimationTargetAttribute;

	private float AnimationCurrentTime;

	private bool IsPlayingAnimation;

	private Action<BuffTargetRoleItem>? OnClickedCallback;

	private float AnimationMaxAttribute;

	private Action? OnUseItemAnimationFinishedCallback;

	private MediumItemGrid? ItemGrid;

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUINiagara? NiagaraBuffItem;

	private bool NiagaraBuffResourceFlag;

	private bool IsRoleSelected;

	public void Initialize(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(9, typeof(UUINiagara))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickedSelectedRoleButton)) };
	}

	private void OnClickedSelectedRoleButton()
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback(this);
		}
	}

	protected override void OnStart()
	{
		ItemGrid = new MediumItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		NiagaraBuffItem = GetUiNiagara(9);
		((UUIItem)NiagaraBuffItem).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		ItemGrid = null;
		LevelSequencePlayer?.Clear();
		ResetBuffTargetRoleItem();
		EndNiagaraBuff();
		NiagaraBuffItem = null;
	}

	public void ResetBuffTargetRoleItem()
	{
		UseBuffItemRoleData = null;
		NiagaraBuffResourceFlag = false;
		RemoveEntityEvents();
	}

	public void Tick(float delta)
	{
		if (IsPlayingAnimation)
		{
			if (AnimationCurrentTime > 200f)
			{
				FinishUseItemAnimation();
				return;
			}
			RefreshAnimationValueBar();
			AnimationCurrentTime += delta;
		}
	}

	public void RefreshBuffTargetRoleItem(UseBuffItemRoleData useBuffItemRoleData)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UseBuffItemRoleData = useBuffItemRoleData;
		int roleConfigId = useBuffItemRoleData.RoleConfigId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleConfigId).Value;
		int roleLevel = useBuffItemRoleData.RoleLevel;
		float num = (float)Math.Floor(useBuffItemRoleData.CurrentAttribute);
		float num2 = (float)Math.Floor(useBuffItemRoleData.MaxAttribute);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = roleConfigId;
		characterMediumItemGrid.SkinId = value.SkinId;
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { roleLevel };
		characterMediumItemGrid.ElementId = value.ElementId;
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		ItemGrid.Apply(parameters);
		SetCurrentValueBarPercent(num / num2);
		SetValueText((int)num, (int)num2);
		SetPreviewValueBarVisible(bVisible: false);
		SetAnimationValueBarVisible(bVisible: false);
		SetAddValueTextVisible(bVisible: false);
		SetSelected(bSelected: false);
		SetNoneRole(bNone: false);
		AddEntityEvents();
	}

	public void RemoveRole()
	{
		SetNoneRole(bNone: true);
		RemoveEntityEvents();
		UseBuffItemRoleData = null;
	}

	private void AddEntityEvents()
	{
		if (UseBuffItemRoleData != null)
		{
			UseBuffItemRoleData.Entity.GetComponent<BaseAttributeComponent>().AddListener((EAttributeType)3, OnCharOnHealthChanged, "Life.BuffTargetRoleItem");
		}
	}

	private void RemoveEntityEvents()
	{
		if (UseBuffItemRoleData != null)
		{
			UseBuffItemRoleData.Entity.GetComponent<BaseAttributeComponent>().RemoveListener((EAttributeType)3, OnCharOnHealthChanged);
		}
	}

	private void OnCharOnHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (newValue != oldValue && UseBuffItemRoleData != null)
		{
			float currentValue = UseBuffItemRoleData.Entity.GetComponent<BaseAttributeComponent>().GetCurrentValue((EAttributeType)2);
			UseBuffItemRoleData.SetCurrentAttribute(newValue);
			PlayPreviewBarAnimation(oldValue, newValue, currentValue);
		}
	}

	public void RefreshPreviewUseItem(float currentAttribute, float maxAttribute, float addAttribute)
	{
		float num = Math.Min(currentAttribute + addAttribute, maxAttribute);
		float num2 = Math.Min(addAttribute, maxAttribute - currentAttribute);
		SetCurrentValueBarPercent(currentAttribute / maxAttribute);
		SetPreviewValueBarPercent(num / maxAttribute);
		SetPreviewValueBarVisible(addAttribute > 0f);
		SetAddValueText((int)Math.Floor(num2));
		SetAddValueTextVisible(addAttribute > 0f);
		SetPreviewValueText((int)Math.Floor(num), (int)Math.Floor(maxAttribute));
	}

	public void ResetPreviewUseItem()
	{
		float currentAttribute = UseBuffItemRoleData.CurrentAttribute;
		float maxAttribute = UseBuffItemRoleData.MaxAttribute;
		SetPreviewValueBarVisible(bVisible: false);
		SetAddValueTextVisible(bVisible: false);
		SetValueText((int)currentAttribute, (int)maxAttribute);
	}

	public void SetCurrentValueBarPercent(float percent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(4);
		bool flag = percent <= 0.2f;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		sprite.SetFillAmount(percent);
	}

	public void SetPreviewValueBarPercent(float percent)
	{
		GetSprite(5).SetFillAmount(percent);
	}

	public void SetPreviewValueBarVisible(bool bVisible)
	{
		((UUIItem)GetSprite(5)).SetUIActive(bVisible);
	}

	public void SetAnimationValueBarPercent(float percent)
	{
		GetSprite(3).SetFillAmount(percent);
	}

	private void SetAnimationColorState(float percent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(3);
		bool flag = percent <= 0.2f;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
	}

	public void SetAnimationValueBarVisible(bool bVisible)
	{
		((UUIItem)GetSprite(3)).SetUIActive(bVisible);
	}

	public void SetAddValueText(int addValue)
	{
		GetText(1).SetText($"+{addValue}", true);
	}

	private void SetAddValueTextVisible(bool bVisible)
	{
		((UUIItem)GetText(1)).SetUIActive(bVisible);
	}

	private void SetValueText(int currentValue, int maxValue)
	{
		UUIText text = GetText(2);
		if (currentValue <= 0)
		{
			text.SetText($"<color=#ff0000ff>{Math.Ceiling((double)currentValue)}</color>/{Math.Ceiling((double)maxValue)}", true);
		}
		else
		{
			text.SetText($"{Math.Ceiling((double)currentValue)}/{Math.Ceiling((double)maxValue)}", true);
		}
	}

	public void SetPreviewValueText(int value, int maxValue)
	{
		GetText(2).SetText($"<color=#00ff00ff>{value}</color>/{maxValue}", true);
	}

	public void SetSelected(bool bSelected)
	{
		if (bSelected)
		{
			ItemGrid.SetSelected(bSelected: true);
			LevelSequencePlayer.PlayLevelSequenceByName("Selected");
		}
		else
		{
			ResetPreviewUseItem();
			SetAnimationValueBarVisible(bVisible: false);
			ItemGrid.SetSelected(bSelected: false);
		}
		IsRoleSelected = bSelected;
	}

	public bool IsSelected()
	{
		return IsRoleSelected;
	}

	public void SetNoneRole(bool bNone)
	{
		UUIItem item = GetItem(8);
		UUIItem? item2 = GetItem(6);
		item.SetUIActive(bNone);
		item2.SetUIActive(!bNone);
	}

	public UseBuffItemRoleData? GetUseBuffItemRoleData()
	{
		return UseBuffItemRoleData;
	}

	public void BindOnClickedBuffTargetRoleItem(Action<BuffTargetRoleItem> onClickedCallback)
	{
		OnClickedCallback = onClickedCallback;
	}

	private void StartNiagaraBuff()
	{
		Action startNiagaraAnimation = () =>
		{
			((UUIItem)NiagaraBuffItem).SetUIActive(true);
			NiagaraBuffItem.ActivateSystem(true);
		};
		if (!NiagaraBuffResourceFlag)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("Niagara_BuffTreat");
			SetNiagaraSystemByPath(resourcePath, NiagaraBuffItem, (bool _) =>
			{
				NiagaraBuffResourceFlag = true;
				startNiagaraAnimation();
			});
		}
		else
		{
			startNiagaraAnimation();
		}
	}

	private void EndNiagaraBuff()
	{
		NiagaraBuffItem.DeactivateSystem();
		((UUIItem)NiagaraBuffItem).SetUIActive(false);
	}

	private void PlayPreviewBarAnimation(float currentAttribute, float targetAttribute, float maxAttribute)
	{
		if (currentAttribute != targetAttribute)
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)38, $"播放属性进度条动画，currentAttribute：{currentAttribute},targetAttribute:{targetAttribute},maxAttribute:{maxAttribute}", default(ReadOnlySpan<(string, object)>));
			if (!IsPlayingAnimation)
			{
				AnimationCurrentAttribute = currentAttribute;
			}
			StartNiagaraBuff();
			AnimationTargetAttribute = targetAttribute;
			AnimationMaxAttribute = maxAttribute;
			AnimationCurrentTime = 0f;
			IsPlayingAnimation = true;
			SetAnimationValueBarVisible(bVisible: true);
			SetAnimationColorState(AnimationCurrentAttribute / AnimationMaxAttribute);
			ResetPreviewUseItem();
			LevelSequencePlayer.PlayLevelSequenceByName("Reply");
		}
	}

	private void FinishUseItemAnimation()
	{
		IsPlayingAnimation = false;
		AnimationCurrentTime = -1f;
		float currentAttribute = UseBuffItemRoleData.CurrentAttribute;
		float maxAttribute = UseBuffItemRoleData.MaxAttribute;
		float addAttribute = UseBuffItemRoleData.GetAddAttribute();
		SetAnimationColorState(currentAttribute / maxAttribute);
		RefreshPreviewUseItem(currentAttribute, maxAttribute, addAttribute);
		SetAnimationValueBarVisible(bVisible: false);
		if (OnUseItemAnimationFinishedCallback != null)
		{
			OnUseItemAnimationFinishedCallback();
		}
	}

	public void BindOnUseItemAnimationFinished(Action onUseItemAnimationFinishedCallback)
	{
		OnUseItemAnimationFinishedCallback = onUseItemAnimationFinishedCallback;
	}

	private void RefreshAnimationValueBar()
	{
		float num = Math.Min(AnimationCurrentTime / 200f, 1f);
		AnimationCurrentAttribute = MathUtils.Instance.Lerp(AnimationCurrentAttribute, AnimationTargetAttribute, num);
		SetAnimationValueBarPercent(AnimationCurrentAttribute / AnimationMaxAttribute);
	}
}
