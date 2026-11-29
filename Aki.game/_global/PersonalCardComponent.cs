using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalCardComponent : UiPanelBase
{
	public enum EPersonalCardComponentDefine
	{
		ScrollView,
		PersonalCardItem,
		Texture,
		TitleText,
		DescText,
		TipsText,
		RightItem,
		CardPreviewBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalCardComponent _003C_003E4__this;

		private List<PersonalCardData> _003CcardList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalCardComponent personalCardComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CcardList_003E5__2 = personalCardComponent.GetSortedList();
					UniTask val = personalCardComponent.ScrollView.RefreshByDataAsync(_003CcardList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__9>(ref val2, ref this);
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
				if (_003CcardList_003E5__2.Count > 0)
				{
					int num2 = 0;
					personalCardComponent.CurPersonalCardData = _003CcardList_003E5__2[num2];
					personalCardComponent.ScrollView.SelectGridProxy(num2);
					personalCardComponent.ScrollView.ScrollToGridIndex(num2);
					personalCardComponent.RefreshCardInfo(personalCardComponent.CurPersonalCardData);
					personalCardComponent.RefreshConfirmBtnState(personalCardComponent.CurPersonalCardData);
				}
				personalCardComponent.GetItem(6).SetUIActive(_003CcardList_003E5__2.Count > 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcardList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcardList_003E5__2 = null;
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

	private LoopScrollView<PersonalCardBaseItem, PersonalCardData>? ScrollView;

	private readonly bool IsPreview;

	private PersonalCardData? CurPersonalCardData;

	private readonly PersonalInfoData PersonalInfoData;

	private Action<bool, bool>? RefreshConfirmBtn;

	public PersonalCardComponent(UUIItem? uiItem, bool isPreview, PersonalInfoData personalInfoData)
	{
		IsPreview = isPreview;
		PersonalInfoData = personalInfoData;
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent))
		};
		if (!IsPreview)
		{
			BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickCardPreviewBtn)) };
		}
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ScrollView = new LoopScrollView<PersonalCardBaseItem, PersonalCardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateCardItem);
		AddEventListener();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__9))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void OnShowUiTabViewFromToggle()
	{
	}

	private List<PersonalCardData> GetSortedList()
	{
		List<PersonalCardData> list = new List<PersonalCardData>(PersonalInfoData.GetCardList(needShowLockCard: true));
		int num = list.FindIndex((PersonalCardData data) => data.CardId == PersonalInfoData.CurCardId);
		if (num <= 0 || num >= list.Count)
		{
			return list;
		}
		PersonalCardData value = list[num];
		for (int num2 = num; num2 > 0; num2--)
		{
			list[num2] = list[num2 - 1];
		}
		list[0] = value;
		return list;
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCardChange, (Action)OnCardChange);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCardChange, (Action)OnCardChange);
	}

	public void SetRefreshConfirmBtn(Action<bool, bool> refreshConfirmBtn)
	{
		RefreshConfirmBtn = refreshConfirmBtn;
	}

	private void OnCardChange()
	{
		if (!IsPreview)
		{
			RefreshConfirmBtnState(CurPersonalCardData);
			List<PersonalCardData> sortedList = GetSortedList();
			ScrollView.RefreshByData(sortedList);
			ScrollView.SelectGridProxy(0);
			ScrollView.ScrollToGridIndex(0);
			UiNavigationNewController.Instance.SetNavigationFocusForView(ScrollView.GetGridByDisplayIndex(0), checkDirty: true);
		}
	}

	public void OnClickConfirm(int _)
	{
		PersonalController.Instance.SendChangeCardRequest(CurPersonalCardData.CardId);
	}

	private void OnClickCardPreviewBtn()
	{
		ItemController.Instance.OpenItemTipsByItemId(CurPersonalCardData.CardId);
	}

	private PersonalCardItem CreateCardItem()
	{
		PersonalCardItem personalCardItem = new PersonalCardItem();
		personalCardItem.SetToggleCallBack(CardItemToggleClick);
		return personalCardItem;
	}

	private void CardItemToggleClick(int gridIndex, PersonalCardData cardData)
	{
		CurPersonalCardData = cardData;
		List<PersonalCardData> cardDataList = PersonalInfoData.CardDataList;
		int count = cardDataList.Count;
		for (int i = 0; i < count; i++)
		{
			PersonalCardData personalCardData = cardDataList[i];
			if (personalCardData.CardId == cardData.CardId && personalCardData.IsUnLock && !personalCardData.IsRead)
			{
				PersonalController.Instance.SendReadCardRequest(cardData.CardId);
				break;
			}
		}
		if (!IsPreview)
		{
			RefreshConfirmBtnState(cardData);
		}
		RefreshCardInfo(cardData);
		ScrollView.SelectGridProxy(gridIndex);
	}

	protected void RefreshCardInfo(PersonalCardData cardData)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBackgroundCardById.GetConfig(cardData.CardId, true);
		BackgroundCard value = config.Value;
		SetTextureByPath(value.CardPath, GetTexture(2));
		UUIText? text = GetText(3);
		value = config.Value;
		text.ShowTextNew(value.Title);
		UUIText? text2 = GetText(4);
		value = config.Value;
		text2.ShowTextNew(value.AttributesDescription);
		UUIText? text3 = GetText(5);
		value = config.Value;
		text3.ShowTextNew(value.Tips);
	}

	private void RefreshConfirmBtnState(PersonalCardData cardData)
	{
		int? curCardId = PersonalInfoData.CurCardId;
		bool isUnLock = cardData.IsUnLock;
		bool arg = (curCardId != cardData.CardId) & isUnLock;
		if (RefreshConfirmBtn != null)
		{
			RefreshConfirmBtn(arg, curCardId == cardData.CardId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
