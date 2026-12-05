using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueShopView : UiViewBase, ISurvivorsRogueCommandView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefresh_003Eb__24_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueShopView survivorsRogueShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = survivorsRogueShopView.RefreshAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__24_0_003Ed>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueShopView survivorsRogueShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a3;
				}
				survivorsRogueShopView.CommandIncId = (survivorsRogueShopView.OpenParam as SurvivorsRogueCommandViewData).CommandIncId;
				UniTask val2;
				if (survivorsRogueShopView.CommandIncId == 0)
				{
					Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 界面打开时缺少CommandIncId", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					SurvivorsRogueCommandBase commandByIncId = SurvivorsRogueModel.Instance.CommandQueue.GetCommandByIncId(survivorsRogueShopView.CommandIncId);
					if (commandByIncId != null)
					{
						survivorsRogueShopView.Command = (SurvivorsRogueCommandShop)commandByIncId;
						List<UniTask> list = new List<UniTask>();
						survivorsRogueShopView.CardList = new GenericLayout<SurvivorsRogueCardShopItem, GoodsDetail>((UUILayoutBase)(object)survivorsRogueShopView.GetHorizontalLayout(1), survivorsRogueShopView.CreateCardItem, null, isRefreshAsync: true);
						survivorsRogueShopView.BaseItem = new SurvivorsRogueViewBase();
						list.Add(survivorsRogueShopView.BaseItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueShopView.GetItem(0)).GetOwner()));
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_0138;
					}
					survivorsRogueShopView.CloseMe();
				}
				goto end_IL_000e;
				IL_01a3:
				val.GetResult();
				if (survivorsRogueShopView.Command.AfterDelete)
				{
					survivorsRogueShopView.CloseMe();
				}
				else
				{
					survivorsRogueShopView.Command.BindView(survivorsRogueShopView);
				}
				goto end_IL_000e;
				IL_0138:
				val.GetResult();
				survivorsRogueShopView.BaseItem.SetMainTitleVisible(bVisible: false);
				val2 = survivorsRogueShopView.RefreshAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_01a3;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueShopView survivorsRogueShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				ISurvivorsShopViewInfo viewInfo = survivorsRogueShopView.Command.GetViewInfo();
				if (viewInfo != null)
				{
					survivorsRogueShopView.RefreshCurrencyCount = viewInfo.RefreshCost;
					survivorsRogueShopView.GetText(6).SetText(survivorsRogueShopView.RefreshCurrencyCount.ToString(), true);
					survivorsRogueShopView.RefreshCurrency();
					survivorsRogueShopView.CardList.DeselectCurrentGridProxy();
					survivorsRogueShopView.OnCurrentSelectGoodsStateChange(bSelected: false);
					bool refreshDirty = survivorsRogueShopView.RefreshDirty;
					survivorsRogueShopView.RefreshDirty = false;
					UniTask val2 = survivorsRogueShopView.CardList.RefreshByDataAsync(viewInfo.DataList, refreshDirty);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				goto end_IL_000e;
				IL_00e0:
				val.GetResult();
				end_IL_000e:;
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

	public int CommandIncId;

	public SurvivorsRogueCommandShop Command;

	private SurvivorsRogueViewBase? BaseItem;

	private GenericLayout<SurvivorsRogueCardShopItem, GoodsDetail>? CardList;

	private bool RefreshDirty = true;

	private GoodsDetail? CurrentSelectGoodsInfo;

	private int RefreshCurrencyCount;

	int ISurvivorsRogueCommandView.CommandIncId => CommandIncId;

	SurvivorsRogueCommandBase ISurvivorsRogueCommandView.Command => Command;

	public SurvivorsRogueShopView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickBtnRefresh)),
			(4, new Action(OnClickBtnConfirm))
		};
	}

	public void CloseView()
	{
		CloseMe();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SurvivorsRogueRoleGainUpdate, RefreshRoleGain);
		EventSystem.Instance.Add<int, bool>(EEventName.SurvivorsRogueWeaponGainUpdate, RefreshWeaponGain);
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), RefreshCurrency);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SurvivorsRogueRoleGainUpdate, RefreshRoleGain);
		EventSystem.Instance.Remove<int, bool>(EEventName.SurvivorsRogueWeaponGainUpdate, RefreshWeaponGain);
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), RefreshCurrency);
	}

	private void OnPurchase(GoodsDetail data)
	{
		if (!Command.IsFinished)
		{
			Command.RequestCommand(new int[1] { data.SurvivorsGainData.IncId });
		}
	}

	private void OnLock(GoodsDetail data, bool bLock)
	{
		Command.RequestLock(data.SurvivorsGainData.IncId, bLock, (bool success) =>
		{
			if (success)
			{
				data.IsLock = bLock;
				CardList?.GetLayoutItemByKey(data.SurvivorsGainData.IncId)?.CardItem?.SetLock(bLock);
			}
		});
	}

	private void OnClickBtnRefresh()
	{
		ISurvivorsShopViewInfo viewInfo = Command.GetViewInfo();
		if (SurvivorsRogueModel.Instance.BattleData.GetCurrencyCount() < viewInfo.RefreshCost)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsStore_InsufficientCurrencyTips");
			return;
		}
		RefreshDirty = true;
		Command.RequestCommand(new int[1] { -1 });
	}

	private void OnClickBtnConfirm()
	{
		if (!SurvivorsRogueModel.Instance.NotTipsShopPurchaseAvailable && Command.IsShopPurchaseAvailable())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShopPurchaseAvailableConfirm);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleTextKey = "SurvivorsShopConfirmationDialog_PrompText";
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				Command.Execute();
			};
			confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
			{
				SurvivorsRogueModel.Instance.NotTipsShopPurchaseAvailable = isSelectOn;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			Command.Execute();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		Command?.BindView(null);
	}

	private SurvivorsRogueCardShopItem CreateCardItem()
	{
		return new SurvivorsRogueCardShopItem
		{
			OnPurchaseBtnClickCallback = OnPurchase,
			OnClickLockCallback = OnLock,
			OnStateChangeCallback = OnStateChangeCallback
		};
	}

	private void OnStateChangeCallback(GoodsDetail data, bool bChosen)
	{
		CardList.DeselectCurrentGridProxy();
		OnCurrentSelectGoodsStateChange(bSelected: false);
		if (bChosen)
		{
			CardList.SelectGridProxy(data.Index);
			CurrentSelectGoodsInfo = data;
			OnCurrentSelectGoodsStateChange(bSelected: true);
		}
	}

	public void Refresh()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("SurvivorsRogueShopView.Refresh", [AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__24_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__24_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__24_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__25))]
	private UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCurrency(VarDefinePb lastVarDefine, VarDefinePb newVarDefine)
	{
		RefreshCurrency();
	}

	private void RefreshCurrency()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SurvivorsRogueModel.Instance.BattleData.GetCurrencyCount() >= RefreshCurrencyCount;
		UUIText text = GetText(6);
		bool flag2 = !flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
	}

	private void OnCurrentSelectGoodsStateChange(bool bSelected)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectGoodsInfo == null)
		{
			return;
		}
		SurvivorsGainData survivorsGainData = CurrentSelectGoodsInfo.SurvivorsGainData;
		string text = ((object)survivorsGainData.DataCase/*cast due to constrained. prefix*/).ToString();
		if (!(text == "Proto_SurvivorsRoleLv"))
		{
			if (text == "Proto_SurvivorsWeaponLv")
			{
				int weaponId = survivorsGainData.SurvivorsWeaponLv.WeaponId;
				SurvivorsWeapon survivorsWeapon = survivorsGainData.SurvivorsWeaponLv.SurvivorsWeapon;
				if (!bSelected || (survivorsWeapon.Level != survivorsWeapon.MaxLevel && !CurrentSelectGoodsInfo.IsSell))
				{
					BaseItem.RoleStatePanel.GetWeaponGrid(weaponId)?.SetSelectOn(bSelected);
				}
			}
		}
		else
		{
			SurvivorsRole survivorsRole = survivorsGainData.SurvivorsRoleLv.SurvivorsRole;
			if (!bSelected || (survivorsRole.Level != survivorsRole.MaxLevel && !CurrentSelectGoodsInfo.IsSell))
			{
				BaseItem.RoleStatePanel.RoleGrid?.SetSelectOn(bSelected);
			}
		}
	}

	private void RefreshRoleGain(int roleId)
	{
		BaseItem.RoleStatePanel.RoleGrid?.SetLevelUp();
	}

	private void RefreshWeaponGain(int weaponId, bool isLevelUp)
	{
		if (isLevelUp)
		{
			BaseItem.RoleStatePanel.GetWeaponGrid(weaponId)?.SetLevelUp();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "ShopCardLock")
		{
			UUIItem val = (CardList?.GetLayoutItemByIndex(0))?.CardItem?.GetGuideUiItem("0");
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (text == "SurvivorFightInfo")
		{
			if (configParams.Length < 3)
			{
				return null;
			}
			string text2 = configParams[2];
			if (text2 == "FirstWeapon")
			{
				return BaseItem?.RoleStatePanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
			}
			if (text2 == "FirstTwoWeapon")
			{
				UUIItem guideUiItem = GetGuideUiItem("3");
				if (guideUiItem == null)
				{
					return null;
				}
				return new UUIItem[2] { guideUiItem, guideUiItem };
			}
		}
		if (text == "EvolveBar")
		{
			return (CardList?.GetLayoutItemByIndex(0))?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
