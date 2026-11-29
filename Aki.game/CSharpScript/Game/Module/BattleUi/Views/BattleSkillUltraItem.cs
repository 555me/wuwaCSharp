using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillUltraItem : UiPanelBase
{
	private enum ESkillUltraItem
	{
		BarSprite,
		UltNiagara,
		UltTipsNiagara,
		UltUpNiagara,
		UltDynamicNiagara
	}

	public bool Visible;

	private UUISprite? FrameSprite;

	private Nullable FrameSpriteColor;

	private string UltNiagaraPath = string.Empty;

	private Nullable UltNiagaraColor;

	private string UltTipsNiagaraPath = string.Empty;

	private string UltDynamicNiagaraPath = string.Empty;

	private int? LoadUltraNiagaraHandleId;

	private int? LoadUltraTipsNiagaraHandleId;

	private int? LoadUltraDynamicNiagaraHandleId;

	private float CurrentEnergyPercent = -1f;

	private readonly Dictionary<string, Action> OperationMap = new Dictionary<string, Action>();

	private bool HasBattleLinkEvent;

	public BattleSkillUltraItem(UUIItem rootUiItem)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateByResourceIdAsync("UiItem_BattleSkillUltraItem", rootUiItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUINiagara));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		FrameSprite = GetSprite(0);
		foreach (Action value in OperationMap.Values)
		{
			value();
		}
		if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			RefreshLinkEffect();
			HasBattleLinkEvent = true;
			EventSystem.Instance.Add<ELinkStatus>(EEventName.OnBattleLinkStatusChanged, OnBattleLinkStatusChanged);
		}
	}

	protected override void OnBeforeDestroy()
	{
		FrameSprite = null;
		OperationMap.Clear();
		CancelLoadUltraNiagara();
		CancelLoadUltraTipsNiagara();
		if (HasBattleLinkEvent)
		{
			HasBattleLinkEvent = false;
			EventSystem.Instance.Remove(EEventName.OnBattleLinkStatusChanged, (Delegate)new Action<ELinkStatus>(OnBattleLinkStatusChanged));
		}
	}

	public void SetComponentActive(bool visibility)
	{
		Visible = visibility;
		if (InAsyncLoading())
		{
			OperationMap["SetActive"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			SetActive(Visible);
		}
	}

	public void SetBarPercent(float energyPercent, bool bPlayUpEffect)
	{
		if (CurrentEnergyPercent != energyPercent)
		{
			if (InAsyncLoading())
			{
				OperationMap["SetBarPercent"] = Callback;
			}
			else
			{
				Callback();
			}
		}
		void Callback()
		{
			FrameSprite.SetFillAmount(energyPercent);
			CurrentEnergyPercent = energyPercent;
		}
	}

	public void SetBarVisible(bool flag)
	{
		if (InAsyncLoading())
		{
			OperationMap["SetBarVisible"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			if (((UUIItem)FrameSprite).bIsUIActive != flag)
			{
				((UUIItem)FrameSprite).SetUIActive(flag);
			}
		}
	}

	public void SetFrameSprite(FColor frameSpriteColor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable frameSpriteColor2 = FrameSpriteColor;
		FColor val = frameSpriteColor;
		if (!frameSpriteColor2.HasValue || !(frameSpriteColor2.GetValueOrDefault() == val))
		{
			if (InAsyncLoading())
			{
				OperationMap["SetFrameSprite"] = Callback;
			}
			else
			{
				Callback();
			}
		}
		void Callback()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			UUISprite? frameSprite = FrameSprite;
			if (frameSprite != null)
			{
				((UUIItem)frameSprite).SetColor(frameSpriteColor);
			}
			FrameSpriteColor = frameSpriteColor;
		}
	}

	private void SetEffectEnable(UUINiagara? effect, bool bEnable)
	{
		if (effect != null && ((UUIItem)effect).bIsUIActive != bEnable)
		{
			((UUIItem)effect).SetUIActive(bEnable);
			if (bEnable)
			{
				effect.ActivateSystem(true);
			}
			else
			{
				effect.DeactivateSystem();
			}
		}
	}

	public void SetUltraEffectEnable(bool bEnable)
	{
		if (InAsyncLoading())
		{
			OperationMap["SetUltraEffectEnable"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			if (HasValidUltDynamicEffect())
			{
				if (bEnable)
				{
					SetBarVisible(flag: false);
					SetEffectEnable(GetUiNiagara(1), bEnable: false);
					SetEffectEnable(GetUiNiagara(4), bEnable: true);
				}
				else
				{
					SetBarVisible(flag: true);
					SetEffectEnable(GetUiNiagara(1), bEnable: false);
					SetEffectEnable(GetUiNiagara(4), bEnable: false);
				}
			}
			else
			{
				SetBarVisible(flag: true);
				SetEffectEnable(GetUiNiagara(1), bEnable);
				SetEffectEnable(GetUiNiagara(4), bEnable: false);
			}
		}
	}

	public void SetUltraTipsEffectEnable(bool bEnable)
	{
		if (InAsyncLoading())
		{
			OperationMap["SetUltraTipsEffectEnable"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			UUINiagara uiNiagara = GetUiNiagara(2);
			if (((UUIItem)uiNiagara).bIsUIActive != bEnable)
			{
				((UUIItem)uiNiagara).SetUIActive(bEnable);
			}
			if (bEnable)
			{
				uiNiagara.ActivateSystem(true);
			}
			else
			{
				uiNiagara.DeactivateSystem();
			}
		}
	}

	public void SetUltraUpEffectEnable(bool bEnable)
	{
		if (InAsyncLoading())
		{
			OperationMap["SetUltraUpEffectEnable"] = Callback;
		}
		else
		{
			Callback();
		}
		void Callback()
		{
			UUINiagara uiNiagara = GetUiNiagara(3);
			if (((UUIItem)uiNiagara).bIsUIActive != bEnable)
			{
				((UUIItem)uiNiagara).SetUIActive(bEnable);
			}
			if (bEnable)
			{
				uiNiagara.SetNiagaraVarFloat("Time", CurrentEnergyPercent);
				uiNiagara.ActivateSystem(true);
			}
			else
			{
				uiNiagara.DeactivateSystem();
			}
		}
	}

	public void RefreshUltraEffect(string effectPath, FLinearColor effectColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(UltNiagaraPath) && UltNiagaraPath == effectPath)
		{
			Nullable ultNiagaraColor = UltNiagaraColor;
			FLinearColor val = effectColor;
			if (ultNiagaraColor.HasValue && !(ultNiagaraColor.GetValueOrDefault() != val))
			{
				return;
			}
			UltNiagaraColor = effectColor;
			if (!InAsyncLoading())
			{
				UUINiagara? uiNiagara = GetUiNiagara(1);
				if (uiNiagara != null)
				{
					uiNiagara.SetNiagaraVarLinearColor("Color", effectColor);
				}
			}
		}
		else
		{
			UltNiagaraColor = effectColor;
			if (InAsyncLoading())
			{
				OperationMap["RefreshUltraEffect"] = Callback;
			}
			else
			{
				Callback();
			}
		}
		void Callback()
		{
			CancelLoadUltraNiagara();
			LoadUltraNiagaraHandleId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(effectPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
			{
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				if (effectObject != null && ((UnrealObject)effectObject).IsValid())
				{
					UUINiagara? uiNiagara2 = GetUiNiagara(1);
					if (uiNiagara2 != null)
					{
						uiNiagara2.SetNiagaraSystem(effectObject);
					}
					if (uiNiagara2 != null)
					{
						uiNiagara2.SetNiagaraVarLinearColor("Color", effectColor);
					}
				}
			}), 100, "js_undefined");
			UltNiagaraPath = effectPath;
		}
	}

	private void CancelLoadUltraNiagara()
	{
		if (LoadUltraNiagaraHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadUltraNiagaraHandleId.Value);
			LoadUltraNiagaraHandleId = null;
		}
	}

	public void RefreshUltraTipsEffect(string effectPath)
	{
		if (string.IsNullOrEmpty(UltTipsNiagaraPath) || !(UltTipsNiagaraPath == effectPath))
		{
			if (InAsyncLoading())
			{
				OperationMap["RefreshUltraTipsEffect"] = Callback;
			}
			else
			{
				Callback();
			}
		}
		void Callback()
		{
			CancelLoadUltraTipsNiagara();
			LoadUltraTipsNiagaraHandleId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(effectPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
			{
				if (effectObject != null && ((UnrealObject)effectObject).IsValid())
				{
					UUINiagara? uiNiagara = GetUiNiagara(2);
					if (uiNiagara != null)
					{
						uiNiagara.SetNiagaraSystem(effectObject);
					}
				}
			}), 100, "js_undefined");
			UltTipsNiagaraPath = effectPath;
		}
	}

	private void CancelLoadUltraTipsNiagara()
	{
		if (LoadUltraTipsNiagaraHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadUltraTipsNiagaraHandleId.Value);
			LoadUltraTipsNiagaraHandleId = null;
		}
	}

	public void RefreshUltraDynamicEffect(string effectPath, Nullable effectColor = null)
	{
		if (string.IsNullOrEmpty(UltDynamicNiagaraPath) || !(UltDynamicNiagaraPath == effectPath))
		{
			if (InAsyncLoading())
			{
				OperationMap["RefreshUltraDynamicEffect"] = Callback;
			}
			else
			{
				Callback();
			}
		}
		void Callback()
		{
			CancelLoadUltraDynamicNiagara();
			LoadUltraDynamicNiagaraHandleId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(effectPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
			{
				if (effectObject != null && ((UnrealObject)effectObject).IsValid())
				{
					UUINiagara? uiNiagara = GetUiNiagara(4);
					if (uiNiagara != null)
					{
						uiNiagara.SetNiagaraSystem(effectObject);
					}
				}
			}), 100, "js_undefined");
			UltDynamicNiagaraPath = effectPath;
		}
	}

	private void CancelLoadUltraDynamicNiagara()
	{
		if (LoadUltraDynamicNiagaraHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadUltraDynamicNiagaraHandleId.Value);
			LoadUltraDynamicNiagaraHandleId = null;
		}
	}

	public void StopUltraDynamicEffect()
	{
		UUINiagara? uiNiagara = GetUiNiagara(4);
		if (uiNiagara != null)
		{
			uiNiagara.DeactivateSystem();
		}
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	public bool HasValidUltDynamicEffect()
	{
		if (LoadUltraDynamicNiagaraHandleId.HasValue && BattleLinkModel.Instance.CheckInDreamLink())
		{
			return BattleLinkModel.Instance.CanUseLinkSkill();
		}
		return false;
	}

	private void OnBattleLinkStatusChanged(ELinkStatus state)
	{
		RefreshLinkEffect();
	}

	private void RefreshLinkEffect()
	{
		bool ultraEffectEnable = BattleLinkModel.Instance.CanUseLinkSkill();
		SetUltraEffectEnable(ultraEffectEnable);
	}
}
