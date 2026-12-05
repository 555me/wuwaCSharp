using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;

public class DangoBrawlBackpackOptionProxy
{
	private readonly ActivityDangoBrawlData ActData;

	private readonly UUIItem? ContentOption;

	private readonly UUIButtonComponent? BtnRevert;

	private readonly UUIButtonComponent? BtnSell;

	private readonly UUIButtonComponent? BtnRotate;

	private readonly UUIButtonComponent? BtnConfirm;

	private readonly UUIText? TxtSellNum;

	protected UiSequencePlayer? BtnConfimSequencePlayer;

	private DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private InteractionStateMachine? Fsm => DangoBrawlModel.Instance.GetTouchController()?.GetInteractionFsm();

	private DangoBrawlOperationDispatcher? Operations => DangoBrawlModel.Instance.GetOperationDispatcher();

	public DangoBrawlBackpackOptionProxy(ActivityDangoBrawlData actData, UUIItem? contentOption, UUIButtonComponent? btnRevert, UUIButtonComponent? btnSell, UUIButtonComponent? btnRotate, UUIButtonComponent? btnConfirm, UUIText? txtSellNum)
	{
		ActData = actData;
		ContentOption = contentOption;
		BtnRevert = btnRevert;
		BtnSell = btnSell;
		BtnRotate = btnRotate;
		BtnConfirm = btnConfirm;
		TxtSellNum = txtSellNum;
	}

	public void Start()
	{
		InitSequencePlayer();
		BindEvents();
	}

	public void Destroy()
	{
		UnBindEvents();
		ClearSequencePlayer();
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShortcutKey, (Delegate)new Action<EDangoBrawlOptionType>(OnShortcutKey));
		UUIButtonComponent? btnRevert = BtnRevert;
		if (btnRevert != null)
		{
			btnRevert.OnClickCallBack.Bind((Action)OnClickOptionRevert);
		}
		UUIButtonComponent? btnSell = BtnSell;
		if (btnSell != null)
		{
			btnSell.OnClickCallBack.Bind((Action)OnClickOptionSell);
		}
		UUIButtonComponent? btnRotate = BtnRotate;
		if (btnRotate != null)
		{
			btnRotate.OnClickCallBack.Bind((Action)OnClickOptionRotate);
		}
		UUIButtonComponent? btnConfirm = BtnConfirm;
		if (btnConfirm != null)
		{
			btnConfirm.OnClickCallBack.Bind((Action)OnClickOptionConfim);
		}
	}

	private void UnBindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShortcutKey, (Delegate)new Action<EDangoBrawlOptionType>(OnShortcutKey));
		UUIButtonComponent? btnRevert = BtnRevert;
		if (btnRevert != null)
		{
			((FScriptDelegate)btnRevert.OnClickCallBack).Unbind();
		}
		UUIButtonComponent? btnSell = BtnSell;
		if (btnSell != null)
		{
			((FScriptDelegate)btnSell.OnClickCallBack).Unbind();
		}
		UUIButtonComponent? btnRotate = BtnRotate;
		if (btnRotate != null)
		{
			((FScriptDelegate)btnRotate.OnClickCallBack).Unbind();
		}
		UUIButtonComponent? btnConfirm = BtnConfirm;
		if (btnConfirm != null)
		{
			((FScriptDelegate)btnConfirm.OnClickCallBack).Unbind();
		}
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIButtonComponent? btnConfirm = BtnConfirm;
		UUIItem val = ((btnConfirm != null) ? ((ULGUIBehaviour)btnConfirm).GetRootComponent() : null);
		if (val != null)
		{
			BtnConfimSequencePlayer = new UiSequencePlayer(val);
		}
	}

	private void ClearSequencePlayer()
	{
		BtnConfimSequencePlayer?.Clear();
		BtnConfimSequencePlayer = null;
	}

	private int GetSelectedBagUid()
	{
		DangoBrawlSelection dangoBrawlSelection = DangoBrawlModel.Instance?.GetTouchController()?.GetContext().GetSelection();
		if (dangoBrawlSelection == null || dangoBrawlSelection.Source != EDragSourceKind.Bag)
		{
			return -1;
		}
		return dangoBrawlSelection.Id;
	}

	public void RefreshOptionButtons()
	{
		int selectedBagUid = GetSelectedBagUid();
		bool flag = selectedBagUid != -1;
		bool flag2 = Fsm?.IsHolding() ?? false;
		bool flag3 = Fsm?.IsSticky() ?? false;
		int num;
		if (flag2)
		{
			DangoBrawlTouchController? touch = Touch;
			num = ((touch == null || touch.FsmPayLoadSource != EDragSourceKind.Bag) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag4 = (byte)num != 0;
		bool flag5 = flag2 && (Operations?.CanExecute(EDangoBrawlOptionType.Confim) ?? false);
		UUIButtonComponent? btnRevert = BtnRevert;
		if (btnRevert != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)btnRevert).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(flag2);
			}
		}
		UUIButtonComponent? btnConfirm = BtnConfirm;
		if (btnConfirm != null)
		{
			UUIItem rootComponent2 = ((ULGUIBehaviour)btnConfirm).GetRootComponent();
			if (rootComponent2 != null)
			{
				rootComponent2.SetUIActive(flag2);
			}
		}
		UUIButtonComponent? btnConfirm2 = BtnConfirm;
		if (btnConfirm2 != null)
		{
			UUIItem rootComponent3 = ((ULGUIBehaviour)btnConfirm2).GetRootComponent();
			if (rootComponent3 != null)
			{
				rootComponent3.SetUIItemAlpha(flag5 ? 1f : 0.5f);
			}
		}
		BtnConfimSequencePlayer?.PlaySequencePurely(flag5 ? "Usable" : "Unusable");
		bool flag6 = Operations?.CanExecute(EDangoBrawlOptionType.Sell, selectedBagUid) ?? false;
		UUIButtonComponent? btnSell = BtnSell;
		if (btnSell != null)
		{
			UUIItem rootComponent4 = ((ULGUIBehaviour)btnSell).GetRootComponent();
			if (rootComponent4 != null)
			{
				rootComponent4.SetUIActive((flag && !flag4) & flag6);
			}
		}
		RefreshSellNum(selectedBagUid);
		UUIButtonComponent? btnRotate = BtnRotate;
		if (btnRotate != null)
		{
			UUIItem rootComponent5 = ((ULGUIBehaviour)btnRotate).GetRootComponent();
			if (rootComponent5 != null)
			{
				rootComponent5.SetUIActive(flag | flag2);
			}
		}
		UUIItem? contentOption = ContentOption;
		if (contentOption != null)
		{
			contentOption.SetUIActive(!flag3 && (flag | flag4 | flag2));
		}
	}

	private void RefreshSellNum(int selectedUid)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (TxtSellNum == null)
		{
			return;
		}
		if (selectedUid == -1)
		{
			TxtSellNum.SetText("0", true);
			return;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = ActData.BagpackData?.GetItem(selectedUid);
		if (dangoBrawlBackpackItemData == null)
		{
			TxtSellNum.SetText("0", true);
			return;
		}
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(dangoBrawlBackpackItemData.MyConfigId);
		int num;
		if (!dangoBrawlItemById.HasValue)
		{
			num = 0;
		}
		else
		{
			DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
			num = valueOrDefault.Price;
		}
		int num2 = num;
		TxtSellNum.SetText(((int)Math.Floor((double)num2 / 2.0)).ToString(), true);
	}

	public void OnClickOptionRevert()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			DangoBrawlOperationDispatcher? operations = Operations;
			if (operations != null)
			{
				UniTaskExtensions.Forget<bool>(operations.Execute(EDangoBrawlOptionType.Revoke));
			}
		}
	}

	public void OnClickOptionSell()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (DangoBrawlViewManager.TryBlockIfThreeChoose() || DangoBrawlViewManager.TryBlockIfLayerMode())
		{
			return;
		}
		int selectedBagUid = GetSelectedBagUid();
		if (selectedBagUid != -1)
		{
			DangoBrawlOperationDispatcher? operations = Operations;
			if (operations != null && operations.CanExecute(EDangoBrawlOptionType.Sell, selectedBagUid))
			{
				UniTaskExtensions.Forget<bool>(Operations.Execute(EDangoBrawlOptionType.Sell, selectedBagUid));
			}
		}
	}

	public void OnClickOptionRotate()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			return;
		}
		DangoBrawlTouchController? touch = Touch;
		int num = ((touch != null && touch.IsFsmBlocking) ? (Touch?.FsmSourceUid ?? (-1)) : GetSelectedBagUid());
		if (num == -1)
		{
			return;
		}
		DangoBrawlOperationDispatcher? operations = Operations;
		if (operations != null && operations.CanExecute(EDangoBrawlOptionType.Rotate, num))
		{
			DangoBrawlOperationDispatcher? operations2 = Operations;
			if (operations2 != null)
			{
				UniTaskExtensions.Forget<bool>(operations2.Execute(EDangoBrawlOptionType.Rotate, num));
			}
		}
	}

	public void OnClickOptionConfim()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			DangoBrawlOperationDispatcher? operations = Operations;
			if (operations != null && operations.CanExecute(EDangoBrawlOptionType.Confim))
			{
				UniTaskExtensions.Forget<bool>(Operations.Execute(EDangoBrawlOptionType.Confim));
			}
		}
	}

	private void OnSelectionChanged()
	{
		RefreshOptionButtons();
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		RefreshOptionButtons();
	}

	private void OnShortcutKey(EDangoBrawlOptionType type)
	{
		switch (type)
		{
		case EDangoBrawlOptionType.Revoke:
			OnClickOptionRevert();
			break;
		case EDangoBrawlOptionType.Sell:
			OnClickOptionSell();
			break;
		case EDangoBrawlOptionType.Confim:
			OnClickOptionConfim();
			break;
		case EDangoBrawlOptionType.Rotate:
			OnClickOptionRotate();
			break;
		}
	}
}
