using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderFieldCardItem : UiPanelBase
{
	private static class EComponents
	{
		public const int LayoutElement = 0;

		public const int ItemElement = 1;

		public const int TextNum = 2;

		public const int ItemCardSlot = 3;

		public const int ItemEffect = 4;

		public const int ItemActivatePanel = 5;

		public const int ItemInactivatePanel = 6;

		public const int ItemCardPanel = 7;

		public const int ItemNonePanel = 8;

		public const int TextEffectCondition = 9;

		public const int SpriteEffectCondition = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderFieldCardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderFieldCardItem deckBuilderFieldCardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderFieldCardItem.FieldElementLayout = new GenericLayout<CardElementItem, ECardElement>((UUILayoutBase)(object)deckBuilderFieldCardItem.GetHorizontalLayout(0), deckBuilderFieldCardItem.CreateElementItem);
					UniTask val = deckBuilderFieldCardItem.FieldSlotItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderFieldCardItem.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				deckBuilderFieldCardItem.LevelSequencePlayer = new LevelSequencePlayer(deckBuilderFieldCardItem.GetItem(4));
				UUIText? text = deckBuilderFieldCardItem.GetText(9);
				if (text != null)
				{
					text.SetText(string.Empty, true);
				}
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

	private bool IsSkillActivate;

	public DeckBuilderCardSlotItem? FieldSlotItem;

	protected GenericLayout<CardElementItem, ECardElement>? FieldElementLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	public Action<DeckBuilderCardSlotItem>? OnEffectBtnClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshItem(DeckInfo deckInfo, int? needPlayAddAnimCard = null)
	{
		DeckCardSlotInfo fieldCardSlot = deckInfo.GetFieldCardSlot();
		bool flag = fieldCardSlot != null;
		GetItem(7).SetUIActive(flag);
		GetItem(8).SetUIActive(!flag);
		if (!flag)
		{
			IsSkillActivate = false;
		}
		int value = fieldCardSlot?.Count ?? 0;
		int fieldCardCountLimit = deckInfo.GetFieldCardCountLimit();
		GetText(2).SetText($"{value}/{fieldCardCountLimit}", true);
		List<int> list = new List<int>();
		if (fieldCardSlot != null)
		{
			list.Add(fieldCardSlot.Element);
		}
		List<ECardElement> list2 = new List<ECardElement>();
		foreach (int item in list)
		{
			list2.Add((ECardElement)item);
		}
		FieldElementLayout?.RefreshByData(list2);
	}

	public void RefreshSlotItem(IDeckBuilderCardSlotItemData data)
	{
		FieldSlotItem?.Refresh(data, isSelected: false, 0);
	}

	public void RefreshEffectUnlock(ICardDetailConditionOutData data)
	{
		bool flag = data.CurrentProgress >= data.MaxProgress;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		string textStringId = (flag ? "PhantomBattle_1163" : "PhantomBattle_1162");
		LguiUtil.Instance.SetLocalTextNew(GetText(9), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.CurrentProgress, data.MaxProgress }));
		if (!string.IsNullOrEmpty(data.Icon))
		{
			SetSpriteByPath(data.Icon, GetSprite(10), setSize: false);
		}
		if (flag != IsSkillActivate)
		{
			OnFieldCardSkillActivated(flag);
			IsSkillActivate = flag;
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	private void OnFieldCardSkillActivated(bool isActivate)
	{
		string sequenceName = (isActivate ? "Activate" : "InActivate");
		LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
	}

	private CardElementItem CreateElementItem()
	{
		return new CardElementItem();
	}
}
