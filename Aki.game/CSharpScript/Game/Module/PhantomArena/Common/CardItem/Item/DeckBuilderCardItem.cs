using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class DeckBuilderCardItem : CommonGridCardItem<DeckBuilderCardItemData>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass6_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass6_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshAsync(obj.data, isSelected: false, 0);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val2, ref this);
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

		public DeckBuilderCardItem _003C_003E4__this;

		public DeckBuilderCardItemData data;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask _003CRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderCardItem _003C_003E4__this;

		public DeckBuilderCardItemData data;

		private CardSpineComponentData _003CspineCompData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderCardItem deckBuilderCardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderCardItem.Data = data;
					_003CspineCompData_003E5__2 = new CardSpineComponentData
					{
						CardSpineData = data.CardSpineData,
						ShowSpine = (data.CardFaceType == ECardFaceType.Spine)
					};
					CardSpineComponent component = deckBuilderCardItem.GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent);
					if (component == null)
					{
						goto IL_00c4;
					}
					UniTask val = component.RefreshAsync(_003CspineCompData_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val2, ref this);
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
				goto IL_00c4;
				IL_00c4:
				deckBuilderCardItem.SpineComponentData = _003CspineCompData_003E5__2;
				ICommonBaseCardComponent commonBaseCardComponent;
				if (!deckBuilderCardItem.IsNewPhantomArenaActivity)
				{
					ICommonBaseCardComponent component2 = deckBuilderCardItem.GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent);
					commonBaseCardComponent = component2;
				}
				else
				{
					ICommonBaseCardComponent component2 = deckBuilderCardItem.GetComponent<NewCommonBaseCardComponent>(ECardItemComponent.NewCommonBaseCardComponent);
					commonBaseCardComponent = component2;
				}
				ICommonBaseCardComponent commonBaseCardComponent2 = commonBaseCardComponent;
				if (commonBaseCardComponent2 != null)
				{
					CommonBaseCardComponentData commonBaseCardComponentData = new CommonBaseCardComponentData
					{
						CardId = data.CardId,
						Attack = data.Attack,
						Life = data.Life,
						Element = data.Element,
						CardFaceTexturePath = data.CardFaceTexturePath,
						ShowCardFaceTexture = (data.CardFaceType == ECardFaceType.Texture),
						Cost = data.Cost,
						CanToggleExecuteChange = deckBuilderCardItem.CanToggleChange,
						OnPointerUp = deckBuilderCardItem.OnPointerUp,
						OutlookUnlocked = data.OutlookUnlocked
					};
					commonBaseCardComponent2.Refresh(commonBaseCardComponentData);
					deckBuilderCardItem.CommonBaseCardComponentData = commonBaseCardComponentData;
				}
				deckBuilderCardItem.RefreshLockComponent();
				deckBuilderCardItem.RefreshAllInDeckComponent();
				deckBuilderCardItem.RefreshDisabledComponent();
				deckBuilderCardItem.RefreshLeftCount();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CspineCompData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CspineCompData_003E5__2 = null;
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

	protected DeckBuilderCardItemData Data;

	protected ICommonBaseCardComponentData CommonBaseCardComponentData;

	protected ICardSpineComponentData SpineComponentData;

	public bool IsNewPhantomArenaActivity;

	protected override void OnRegisterCardComponent()
	{
		if (IsNewPhantomArenaActivity)
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.NewCommonBaseCardComponent, GetRootItem())
			};
		}
		else
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.CommonBaseCardComponent, GetRootItem())
			};
		}
		string resourceId = (IsNewPhantomArenaActivity ? "UiItem_CardLockNew" : "UiItem_CardLock");
		string resourceId2 = (IsNewPhantomArenaActivity ? "UiItem_CardDisableNew" : "UiItem_CardDisable");
		string resourceId3 = (IsNewPhantomArenaActivity ? "UiItem_CardUseNew" : "UiItem_CardUse");
		string resourceId4 = (IsNewPhantomArenaActivity ? "NewUiItem_CardCheck" : "UiItem_CardCheck");
		ComponentsRegisterInfoByResourceId = new List<TCardComponentsRegisterInfoByResourceId>
		{
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardLockComponent, resourceId, GetContentRootItem()),
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardAllInDeckComponent, resourceId3, GetContentRootItem()),
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardDisabledComponent, resourceId2, GetContentRootItem()),
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardCheckComponent, resourceId4, GetContentRootItem()),
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSpineComponent, "UiItem_SoundRemnantItem512Spine", GetSpineRootItem())
		};
	}

	protected override void OnStart()
	{
		GetComponent<CardCheckComponent>(ECardItemComponent.CardCheckComponent).SetActive(visibility: true);
	}

	public override void Refresh(DeckBuilderCardItemData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.data = data;
		UiAsyncTask task = new UiAsyncTask("DeckBuilderCardItem", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass6_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public override UniTask RefreshAsync(DeckBuilderCardItemData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshLeftCount()
	{
		CardCheckComponentData data = new CardCheckComponentData
		{
			LeftCount = Data.LeftCount,
			MaxCount = Data.MaxCount,
			OnCheckBtnClick = OpenCardInfoViewInternal
		};
		GetComponent<CardCheckComponent>(ECardItemComponent.CardCheckComponent).Refresh(data);
	}

	public void RefreshAllInDeckComponent()
	{
		CardAllInDeckComponentData data = new CardAllInDeckComponentData
		{
			IsAllInDeck = Data.IsAllInDeck,
			ShowComponent = (Data.IsAllInDeck && !Data.IsLocked)
		};
		GetComponent<CardAllInDeckComponent>(ECardItemComponent.CardAllInDeckComponent).Refresh(data);
	}

	public void RefreshDisabledComponent()
	{
		CardDisabledComponentData data = new CardDisabledComponentData
		{
			Disabled = Data.Disabled,
			ShowComponent = (Data.Disabled && !Data.IsLocked && !Data.IsAllInDeck)
		};
		GetComponent<CardDisabledComponent>(ECardItemComponent.CardDisabledComponent).Refresh(data);
	}

	public void RefreshLockComponent()
	{
		GetComponent<CardLockComponent>(ECardItemComponent.CardLockComponent).Refresh(Data.IsLocked);
	}

	public void RefreshOutlook()
	{
		ECardFaceType cardFaceType = PhantomArenaModel.Instance.GetCardFaceType(Data.CardId);
		Data.CardFaceType = cardFaceType;
		CommonBaseCardComponentData.ShowCardFaceTexture = cardFaceType == ECardFaceType.Texture;
		CommonBaseCardComponentData.OutlookUnlocked = Data.OutlookUnlocked;
		GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent)?.RefreshOutlook();
		SpineComponentData.ShowSpine = cardFaceType == ECardFaceType.Spine;
		GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent).Refresh(SpineComponentData);
	}

	private void OpenCardInfoViewInternal()
	{
		Data?.OpenCardInfoView(Data?.CardId ?? 0);
	}

	protected void OnPointerUp()
	{
		Data?.AddCardToDeck(Data.CardId, 1);
	}

	private bool CanToggleChange()
	{
		return false;
	}

	public override object GetKey(DeckBuilderCardItemData data, int gridIndex)
	{
		return data.CardId;
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "CardDetail")
		{
			return GetComponent<CardCheckComponent>(ECardItemComponent.CardCheckComponent)?.GetGuideUiItemAndUiItemForShowEx(configParams) ?? Array.Empty<UUIItem>();
		}
		if (text == "New:CardDetail")
		{
			CardCheckComponent? component = GetComponent<CardCheckComponent>(ECardItemComponent.CardCheckComponent);
			object obj;
			if (component == null)
			{
				obj = null;
			}
			else
			{
				UUIItem[] guideUiItemAndUiItemForShowEx = component.GetGuideUiItemAndUiItemForShowEx(configParams);
				obj = ((guideUiItemAndUiItemForShowEx != null) ? guideUiItemAndUiItemForShowEx[0] : null);
			}
			UUIItem val = (UUIItem)obj;
			UUIItem rootItem = GetRootItem();
			if (val != null && rootItem != null)
			{
				return new UUIItem[2] { val, rootItem };
			}
		}
		return null;
	}
}
