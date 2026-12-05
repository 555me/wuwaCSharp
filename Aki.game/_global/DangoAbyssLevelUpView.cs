using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssLevelUpView : UiViewBase
{
	private enum EComponent
	{
		BtnClose,
		PanelCost,
		ItemCost,
		NameText,
		CurrentLevelText,
		SpriteArrow,
		NextLevelText,
		AttributeLayout,
		AttributeItem,
		CostItem,
		MaxLevelItem,
		ConfirmBtnItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssLevelUpView dangoAbyssLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					dangoAbyssLevelUpView.CostItem = new CostItem();
					list.Add(dangoAbyssLevelUpView.CostItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssLevelUpView.GetItem(9)).GetOwner()));
					dangoAbyssLevelUpView.LevelUpItem = new ButtonItem();
					ButtonItem? levelUpItem = dangoAbyssLevelUpView.LevelUpItem;
					AActor owner = ((UActorComponent)dangoAbyssLevelUpView.GetItem(11)).GetOwner();
					list.Add(levelUpItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null));
					dangoAbyssLevelUpView.LevelUpItem.SetFunction(dangoAbyssLevelUpView.OnConfirmBtnClick);
					dangoAbyssLevelUpView.GetItem(2).SetUIActive(false);
					dangoAbyssLevelUpView.CurrencyList = new CommonCurrencyItemListComponent(dangoAbyssLevelUpView.GetItem(1));
					list.Add(dangoAbyssLevelUpView.CurrencyList.SetCurrencyItemList(new int[2] { 80200001, 80200002 }));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				dangoAbyssLevelUpView.Layout = new GenericLayout<CommonLevelUpAttributeItem, IAttributeInfo>((UUILayoutBase)(object)dangoAbyssLevelUpView.GetVerticalLayout(7), dangoAbyssLevelUpView.InitItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int DangoId;

	private CommonCurrencyItemListComponent? CurrencyList;

	private CostItem? CostItem;

	private ButtonItem? LevelUpItem;

	private GenericLayout<CommonLevelUpAttributeItem, IAttributeInfo>? Layout;

	public DangoAbyssLevelUpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIVerticalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickClose)) };
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		DangoId = (int)OpenParam;
		EventSystem.Instance.Emit(EEventName.OnAbyssPluginDangoSelect, 0);
	}

	private AbyssDangoRoleData GetCurrentDangoData()
	{
		return DangoAbyssModel.Instance.GetDangoAbyssRoleData(DangoId);
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		AbyssDangoRoleData currentDangoData = GetCurrentDangoData();
		RefreshCostItem(currentDangoData);
		RefreshMaxLevel(currentDangoData);
		RefreshLevelPreviewText(currentDangoData);
		RefreshNameText(currentDangoData);
		RefreshLevelUpItem(currentDangoData);
		RefreshAttribute(currentDangoData);
	}

	private void RefreshCostItem(AbyssDangoRoleData? data)
	{
		if (data != null)
		{
			bool ifCanLevelUp = data.GetIfCanLevelUp();
			CostItem.SetActive(ifCanLevelUp);
			if (ifCanLevelUp)
			{
				CostItem.RefreshCost(data.GetCurrentLevelUpConsume());
			}
		}
	}

	private void RefreshMaxLevel(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			((UActorComponent)GetItem(10)).SetActive(false, false);
			return;
		}
		bool ifLock = data.GetIfLock();
		bool ifMaxLevel = data.GetIfMaxLevel();
		((UActorComponent)GetItem(10)).SetActive(!ifLock & ifMaxLevel, false);
	}

	private void RefreshLevelUpItem(AbyssDangoRoleData? data)
	{
		if (data == null)
		{
			LevelUpItem?.SetActive(visibility: false);
			return;
		}
		bool ifCanLevelUp = data.GetIfCanLevelUp();
		LevelUpItem?.SetActive(ifCanLevelUp);
		bool dangoLevelUpRedDotById = DangoAbyssModel.Instance.GetDangoLevelUpRedDotById(data.GetId(), false);
		LevelUpItem?.SetRedDotVisible(dangoLevelUpRedDotById);
	}

	private void RefreshLevelPreviewText(AbyssDangoRoleData? data)
	{
		GetText(4).SetText(StringUtils.Format("Lv.{0}", new string[1] { data.GetLevel().ToString() }), true);
		if (data.GetIfMaxLevel())
		{
			GetItem(5).SetUIActive(false);
			GetText(6).SetText("", true);
		}
		else
		{
			GetItem(5).SetUIActive(true);
			GetText(6).SetText(StringUtils.Format("Lv.{0}", new string[1] { (data.GetLevel() + 1).ToString() }), true);
		}
	}

	private void RefreshAttribute(AbyssDangoRoleData? data)
	{
		int newLevel = data.GetLevel() + 1;
		if (data.GetIfMaxLevel())
		{
			newLevel = data.GetLevel();
		}
		IAttributeInfo[] levelUpViewAttributeInfo = data.GetLevelUpViewAttributeInfo(newLevel, data.GetIfMaxLevel());
		Layout.RefreshByData(levelUpViewAttributeInfo);
	}

	private void RefreshNameText(AbyssDangoRoleData? data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.GetName());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRoleInfoUpdate, (Action)OnAbyssRoleInfoUpdate);
		EventSystem.Instance.Add<int, int>(EEventName.OnAbyssDangoLevelUp, OnAbyssDangoLevelUp);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRoleInfoUpdate, (Action)OnAbyssRoleInfoUpdate);
		EventSystem.Instance.Remove(EEventName.OnAbyssDangoLevelUp, (Delegate)new Action<int, int>(OnAbyssDangoLevelUp));
	}

	private void OnAbyssRoleInfoUpdate()
	{
		RefreshView();
	}

	private void OnAbyssDangoLevelUp(int dangoId, int level)
	{
		if (DangoId == dangoId)
		{
			ILevelUpSuccessAttributeData levelUpViewData = GetCurrentDangoData().GetLevelUpViewData(level);
			levelUpViewData.ClickFunction = OnClickCloseSuccess;
			RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(levelUpViewData);
		}
	}

	private CommonLevelUpAttributeItem InitItem()
	{
		return new CommonLevelUpAttributeItem();
	}

	private void OnConfirmBtnClick(int _)
	{
		AbyssDangoRoleData currentDangoData = GetCurrentDangoData();
		if (currentDangoData.GetIfCanLevelUp())
		{
			if (!currentDangoData.GetIfLevelUpEnough())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("GenericPrompt_LevelUpMaterialShort_TipsText");
			}
			else
			{
				DangoAbyssActivityController.Instance.RequestAbyssDangoLevelUp(currentDangoData.GetId(), currentDangoData.GetLevel() + 1);
			}
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickCloseSuccess()
	{
		if (GetCurrentDangoData().GetIfMaxLevel())
		{
			CloseMe();
		}
	}
}
