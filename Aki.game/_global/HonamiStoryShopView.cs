using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryShopView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EHonamiStoryShopComponent
	{
		ItemCaption,
		NameText,
		DescText,
		ItemScroller,
		Item,
		BagButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryShopView honamiStoryShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (honamiStoryShopView.ActivityData == null)
					{
						honamiStoryShopView.ActivityData = HonamiStoryModel.Instance.GetActivityData();
					}
					honamiStoryShopView.LastTimeMap = new Dictionary<EHonamiStoryOutDialogType, double>();
					honamiStoryShopView.PopupCaption = new PopupCaptionItem(honamiStoryShopView.GetItem(0));
					honamiStoryShopView.PopupCaption.SetCloseCallBack(honamiStoryShopView.OnClickBack);
					honamiStoryShopView.PopupCaption.SetHelpBtnActive(state: false);
					UUILoopScrollViewComponent loopScrollViewComponent = honamiStoryShopView.GetLoopScrollViewComponent(3);
					UUIItem item = honamiStoryShopView.GetItem(4);
					honamiStoryShopView.ActivityShopScrollItem = new HonamiStoryShopScrollItem<HonamiStoryShopGridItem>(loopScrollViewComponent, item, honamiStoryShopView.GetViewId(), () => new HonamiStoryShopGridItem());
					HonamiStoryShopScrollItem<HonamiStoryShopGridItem>? activityShopScrollItem = honamiStoryShopView.ActivityShopScrollItem;
					AActor owner = ((UActorComponent)loopScrollViewComponent).GetOwner();
					UniTask val = activityShopScrollItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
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

	private HonamiStoryActivityData ActivityData;

	public PopupCaptionItem PopupCaption;

	private HonamiStoryShopScrollItem<HonamiStoryShopGridItem>? ActivityShopScrollItem;

	private Dictionary<EHonamiStoryOutDialogType, double> LastTimeMap = new Dictionary<EHonamiStoryOutDialogType, double>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickBagButton));
		BtnBindInfo = list2;
	}

	public override bool GetBgmSwitch()
	{
		return !HonamiStoryUtil.CheckInHonamiStoryDungeon();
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
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int shopId = ActivityData.ShopId;
		if (shopId > 0)
		{
			PayShop payShopConfig = PayShopConfig.Instance.GetPayShopConfig(shopId);
			PopupCaption.SetCurrencyItemList(payShopConfig.Money());
			PayShopController.Instance.SendRequestPayShopUpdate((PayShopDefine.EPayShopTabType)shopId, isSwitch: false);
		}
		CheckPlayPerformance(EHonamiStoryOutDialogType.OpenShop);
		HideCharacter();
	}

	protected override void OnBeforeHide()
	{
		ShowCharacter();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, RefreshShop);
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)HandleBuyItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, RefreshShop);
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)HandleBuyItem);
	}

	private void CheckPlayPerformance(EHonamiStoryOutDialogType dialogType)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData((int)dialogType);
		if (randomDialogData.HasValue)
		{
			if (!LastTimeMap.TryGetValue(dialogType, out var value))
			{
				value = 0.0;
			}
			double num = Math.Abs(Time.Instance.ServerTimeStamp - value);
			HonamiStoryOutDialog value2 = randomDialogData.Value;
			if (!(num < (double)(value2.Interval * 1000)))
			{
				LastTimeMap[dialogType] = Time.Instance.ServerTimeStamp;
				PlayPlot(randomDialogData.Value);
				PlayNpcMontage(randomDialogData.Value);
				PlayAudio(randomDialogData.Value);
			}
		}
	}

	private void PlayPlot(HonamiStoryOutDialog outDialog)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), outDialog.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), outDialog.Desc);
	}

	private void PlayNpcMontage(HonamiStoryOutDialog outDialog)
	{
		int entityId = outDialog.EntityId;
		if (entityId > 0)
		{
			int entityIdByPbDataId = CreatureModel.Instance.GetEntityIdByPbDataId(entityId);
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityIdByPbDataId);
			if (entityById != null)
			{
				WorldEntity? entity = entityById.Entity;
				NpcPerformComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<NpcPerformComponent>() : null);
				WorldEntity? entity2 = entityById.Entity;
				BaseAnimationComponent baseAnimationComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAnimationComponent>() : null);
				obj?.PlayPerformMontage(EPerformMode.Action, new IPlayMontageParam
				{
					MontagePath = baseAnimationComponent?.GetMontageResPathByName(outDialog.MontagePath)
				});
			}
		}
	}

	private void PlayAudio(HonamiStoryOutDialog outDialog)
	{
		if (outDialog.AudioEvent != "")
		{
			AudioSystem.Instance.PostEvent(outDialog.AudioEvent);
		}
	}

	private void HideCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: false, collision: true, movable: true, "HonamiStoryShopView");
		}
	}

	private void ShowCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: true, collision: true, movable: true, "HonamiStoryShopView");
		}
	}

	private void RefreshShop(int _1, bool _2)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int shopId = ActivityData.ShopId;
		ActivityShopScrollItem.Refresh(shopId);
	}

	private void HandleBuyItem()
	{
		CheckPlayPerformance(EHonamiStoryOutDialogType.BuyGoodsInShop);
	}

	private void OnClickBack()
	{
		PayShopModel.Instance.ReadShopItemCheckFlag((PayShopDefine.EPayShopTabType)ActivityData.ShopId);
		CloseMe();
	}

	private void OnClickBagButton()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryController.Instance.OpenHonamiStoryBag();
	}
}
