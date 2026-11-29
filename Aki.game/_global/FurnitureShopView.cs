using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurnitureShopView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureShopView furnitureShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IFurnitureShopViewOpenData furnitureShopViewOpenData = furnitureShopView.OpenParam as IFurnitureShopViewOpenData;
					furnitureShopView.ShopId = furnitureShopViewOpenData.ShopId;
					PayShop payShopConfig = PayShopConfig.Instance.GetPayShopConfig(furnitureShopView.ShopId);
					furnitureShopView.PopupCaption = new PopupCaptionItem(furnitureShopView.GetItem(0));
					furnitureShopView.PopupCaption.SetCloseCallBack(furnitureShopView.OnClickBack);
					furnitureShopView.PopupCaption.SetHelpBtnActive(state: false);
					furnitureShopView.FilterConfigList = FurnitureConfig.Instance.GetFurnitureFilterConfigList();
					furnitureShopView.FilterDropDownList = new CommonDropDown<TableTextArgNew, FurnitureFilterConfig>(furnitureShopView.GetItem(5), (UUIItem uiItem, FurnitureFilterConfig _) => new OneTextDropDownItem(uiItem), (UUIItem uiItem) => new OneTextTitleItem(uiItem));
					furnitureShopView.FilterDropDownList.SetOnSelectCall(furnitureShopView.OnDropDownSelect);
					furnitureShopView.FilterDropDownList.SetShowType(ECommonDropDownShowType.Down);
					UUILoopScrollViewComponent loopScrollViewComponent = furnitureShopView.GetLoopScrollViewComponent(3);
					UUIItem item = furnitureShopView.GetItem(4);
					furnitureShopView.ShopScrollItem = new FurnitureShopScrollItem(loopScrollViewComponent, item);
					UniTask[] array = new UniTask[4];
					FurnitureShopScrollItem? shopScrollItem = furnitureShopView.ShopScrollItem;
					AActor owner = ((UActorComponent)loopScrollViewComponent).GetOwner();
					array[0] = shopScrollItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					array[1] = furnitureShopView.PopupCaption.SetCurrencyItemList(payShopConfig.Money());
					array[2] = furnitureShopView.FilterDropDownList.Init();
					array[3] = UniTask<PayShopUpdateResponse>.op_Implicit(PayShopController.Instance.SendRequestPayShopUpdateAsync((PayShopDefine.EPayShopTabType)furnitureShopView.ShopId, isSwitch: false));
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				furnitureShopView.FilterDropDownList.InitScroll(furnitureShopView.FilterConfigList, (FurnitureFilterConfig data) => new TableTextArgNew(data.Name ?? ""));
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
	private struct _003CRefreshShopAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureShopView furnitureShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (furnitureShopView.CurrentFilterConfig.HasValue)
				{
					UniTask val2 = furnitureShopView.ShopScrollItem.Refresh(furnitureShopView.ShopId, furnitureShopView.CurrentFilterConfig.Value);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshShopAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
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

	private int ShopId;

	private Nullable CurrentFilterConfig;

	private IReadOnlyList<FurnitureFilterConfig> FilterConfigList = new List<FurnitureFilterConfig>();

	public PopupCaptionItem PopupCaption;

	private FurnitureShopScrollItem? ShopScrollItem;

	private CommonDropDown<TableTextArgNew, FurnitureFilterConfig>? FilterDropDownList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUILoopScrollViewComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		HideCharacter();
		PlayNpcPerformance();
		EnableSpareShopNpcEntity();
	}

	protected override void OnAfterShow()
	{
		IFurnitureShopViewOpenData furnitureShopViewOpenData = OpenParam as IFurnitureShopViewOpenData;
		if (furnitureShopViewOpenData.GoodsId > 0)
		{
			FurnitureShopExchangePopViewProxy furnitureShopExchangePopViewProxy = new FurnitureShopExchangePopViewProxy();
			PayShopGoods payShopGoods = PayShopModel.Instance.GetPayShopGoods(furnitureShopViewOpenData.GoodsId);
			if (payShopGoods != null)
			{
				furnitureShopExchangePopViewProxy.UpdateFromPayShopGoods(payShopGoods);
				UiManager.Instance.OpenView(EUiViewName.GameplayExchangePopView, furnitureShopExchangePopViewProxy);
			}
		}
	}

	protected override void OnBeforeHide()
	{
		ResumeTimeDilation();
		ShowCharacter();
		DisableSpareShopNpcEntity();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ActivityPayShopGoodsBuy, (Delegate)new Action<int, IReadOnlyList<ActivityBuyItem>, string>(OnRefreshShop));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActivityPayShopGoodsBuy, (Delegate)new Action<int, IReadOnlyList<ActivityBuyItem>, string>(OnRefreshShop));
	}

	protected virtual void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("FurnitureShopView");
	}

	protected virtual void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("FurnitureShopView");
	}

	private void HideCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: false, collision: true, movable: true, "FurnitureShopView");
		}
	}

	private void ShowCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: true, collision: true, movable: true, "FurnitureShopView");
		}
	}

	private void EnableSpareShopNpcEntity()
	{
		if (OpenParam is IFurnitureShopViewOpenData { UseSpareShopNpc: not false })
		{
			FurnitureModel.Instance.FurnitureEntityVisibleManager.EnableSpareShopNpcEntity();
		}
	}

	private void DisableSpareShopNpcEntity()
	{
		if (OpenParam is IFurnitureShopViewOpenData { UseSpareShopNpc: not false })
		{
			FurnitureModel.Instance.FurnitureEntityVisibleManager.DisableSpareShopNpcEntity();
		}
	}

	private void PlayNpcPerformance()
	{
		if (OpenParam is IFurnitureShopViewOpenData furnitureShopViewOpenData)
		{
			_ = furnitureShopViewOpenData.NpcEntityId;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), furnitureShopViewOpenData.NpcName);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), furnitureShopViewOpenData.NpcDesc);
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(furnitureShopViewOpenData.NpcEntityId);
			if (entityByPbDataId != null)
			{
				NpcPerformComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<NpcPerformComponent>();
				BaseAnimationComponent component2 = ((Entity)entityByPbDataId.Entity).GetComponent<BaseAnimationComponent>();
				component?.PlayPerformMontage(EPerformMode.Action, new IPlayMontageParam
				{
					MontagePath = component2?.GetMontageResPathByName(furnitureShopViewOpenData.NpcStartMontagePath)
				});
			}
		}
	}

	private void OnRefreshShop(int payShopId, IReadOnlyList<ActivityBuyItem> buyItems, string version)
	{
		RefreshShop();
	}

	private void RefreshShop()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("RefreshShop", RefreshShopAsync);
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CRefreshShopAsync_003Ed__23))]
	private UniTask RefreshShopAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshShopAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshShopAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDropDownSelect(int index, FurnitureFilterConfig data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CurrentFilterConfig = FilterConfigList[index];
		RefreshShop();
	}

	private void OnClickBack()
	{
		FurnitureController.Instance.SetAllFurnitureShopItemRedDotAsRead();
		CloseMe();
	}
}
