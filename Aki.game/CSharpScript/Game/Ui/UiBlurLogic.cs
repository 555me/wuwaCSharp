using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiBlurLogic : Singleton
{
	private readonly List<UiBehaviourUiBlur> BlurViewSet = new List<UiBehaviourUiBlur>();

	private static UiBlurLogic? _instance;

	public static UiBlurLogic Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiBlurLogic();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.OnViewHidden, (Delegate)new Action<EUiViewName>(OnViewHidden));
		EventSystem.Instance.Add(EEventName.OnViewShow, (Delegate)new Action<EUiViewName, UiViewBase>(OnViewShow));
		return true;
	}

	protected override bool OnClear()
	{
		BlurViewSet.Clear();
		EventSystem.Instance.Remove(EEventName.OnViewHidden, (Delegate)new Action<EUiViewName>(OnViewHidden));
		EventSystem.Instance.Remove(EEventName.OnViewShow, (Delegate)new Action<EUiViewName, UiViewBase>(OnViewShow));
		return true;
	}

	public void RegisterBlurView(UiBehaviourUiBlur behaviour)
	{
		if (!BlurViewSet.Contains(behaviour))
		{
			BlurViewSet.Add(behaviour);
		}
	}

	public void UnregisterBlurView(UiBehaviourUiBlur behaviour)
	{
		BlurViewSet.Remove(behaviour);
	}

	private IEnumerable<UiViewBase> GetBlurViews()
	{
		foreach (UiBehaviourUiBlur item in BlurViewSet)
		{
			UiViewBase blurView = item.GetBlurView();
			if (blurView != null)
			{
				yield return blurView;
			}
		}
	}

	private void SetGlobalBlurIndex(UUIItem? uiItem)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (uiItem == null)
		{
			return;
		}
		TsUiBlur tsUiBlur = ((UActorComponent)uiItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) as TsUiBlur;
		UUIItem val = null;
		if (tsUiBlur != null)
		{
			object obj;
			if (tsUiBlur.OverrideItem != null)
			{
				USceneComponent rootComponent = tsUiBlur.OverrideItem.RootComponent;
				obj = ((rootComponent is UUIItem) ? rootComponent : null);
			}
			else
			{
				obj = uiItem;
			}
			val = (UUIItem)obj;
		}
		if (val == null || !tsUiBlur.EnableUiBlur)
		{
			ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectGlobals.GetWorld((UObject)(object)uiItem));
		}
		else
		{
			ULGUIBPLibrary.SetGlobalBlurUIItem(val, UObjectGlobals.GetWorld((UObject)(object)uiItem));
		}
	}

	private UUIItem GetRootItem(UiViewBase view)
	{
		if (view is IPopViewWithCustomUiBlurItem popViewWithCustomUiBlurItem)
		{
			return popViewWithCustomUiBlurItem.GetOverrideRootItem();
		}
		if (view.ChildPopView != null)
		{
			return view.ChildPopView.GetPopViewRootItem();
		}
		return view.GetBlurRootItem();
	}

	public bool IsUiBlurActive(UiViewBase view)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = GetRootItem(view);
		if (!((UnrealObject)rootItem).IsValid() || !rootItem.IsUIActiveInHierarchy())
		{
			return false;
		}
		AActor owner = ((UActorComponent)rootItem).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return false;
		}
		if (!(owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) is TsUiBlur tsUiBlur) || !((UnrealObject)tsUiBlur).IsValid() || !tsUiBlur.EnableUiBlur)
		{
			return false;
		}
		AActor overrideItem = tsUiBlur.OverrideItem;
		if (overrideItem == null)
		{
			return true;
		}
		if (!((UnrealObject)overrideItem).IsValid())
		{
			return false;
		}
		USceneComponent rootComponent = overrideItem.RootComponent;
		UUIItem val = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return val.IsUIActiveInHierarchy();
		}
		return false;
	}

	public void SetNormalUiRenderAfterBlur(UiViewBase view)
	{
		RefreshUiBlur();
	}

	public void ResumeTopUiRenderAfterBlur()
	{
		RefreshUiBlur();
	}

	public void RefreshUiBlur()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UiViewBase topBlurView = GetTopBlurView();
		int num;
		if (topBlurView != null)
		{
			Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(topBlurView.ViewInfo.Name);
			if (!uiShowConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				UiShow valueOrDefault = uiShowConfig.GetValueOrDefault();
				num = (valueOrDefault.PartialBlur ? 1 : 0);
			}
		}
		else
		{
			num = 0;
		}
		bool value = (byte)num != 0;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.kuro.LGUIBlurTexture.save {(value ? 1 : 0)}", (APlayerController)null);
		if (topBlurView == null)
		{
			ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectGlobals.GetWorld((UObject)(object)GlobalData.GameInstance));
		}
		else
		{
			SetGlobalBlurIndex(GetRootItem(topBlurView));
		}
	}

	private UiViewBase? GetTopBlurView()
	{
		UiViewBase uiViewBase = null;
		List<UUIItem> list = new List<UUIItem>();
		List<UUIItem> list2 = new List<UUIItem>();
		foreach (UiViewBase blurView in GetBlurViews())
		{
			UUIItem rootItem = blurView.GetRootItem();
			if (ObjectUtils.IsValid((UObject)(object)rootItem) && rootItem.IsUIActiveInHierarchy() && IsUiBlurActive(blurView))
			{
				list2.Clear();
				UUIItem val = rootItem;
				while (ObjectUtils.IsValid((UObject)(object)val))
				{
					list2.Add(val);
					val = val.GetParentAsUIItem();
				}
				if (uiViewBase == null || IsInFrontOf(list2, list))
				{
					uiViewBase = blurView;
					List<UUIItem> list3 = list2;
					list2 = list;
					list = list3;
				}
			}
		}
		return uiViewBase;
	}

	private static bool IsInFrontOf(List<UUIItem> itemChain, List<UUIItem> otherItemChain)
	{
		int num = itemChain.Count - 1;
		int num2 = otherItemChain.Count - 1;
		while (num >= 0 && num2 >= 0 && itemChain[num] == otherItemChain[num2])
		{
			num--;
			num2--;
		}
		if (num < 0)
		{
			return false;
		}
		if (num2 < 0)
		{
			return true;
		}
		return itemChain[num].GetHierarchyIndex() > otherItemChain[num2].GetHierarchyIndex();
	}

	private void OnViewHidden(EUiViewName viewName)
	{
		RefreshUiBlur();
	}

	private void OnViewShow(EUiViewName viewName, UiViewBase view)
	{
		RefreshUiBlur();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiBlurLogic? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiBlurLogic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
