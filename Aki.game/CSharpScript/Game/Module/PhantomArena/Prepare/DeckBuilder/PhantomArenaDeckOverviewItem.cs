using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class PhantomArenaDeckOverviewItem : GridProxyAbstract<DeckInfo>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int IndexText = 1;

		public const int DeckFaceTexture = 2;

		public const int NameText = 3;

		public const int NormalCardCountText = 4;

		public const int UnDoneItem = 5;

		public const int CreateDeckItem = 6;

		public const int LastUsedItem = 7;

		public const int CoreCardCountText = 8;

		public const int CoreCardTagSprite = 9;

		public const int FirstElementItem = 10;

		public const int SecondElementItem = 11;

		public const int ItemFieldPanel = 12;

		public const int TextFieldNum = 13;

		public const int SpriteFieldTagIcon = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckOverviewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckOverviewItem phantomArenaDeckOverviewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 10; i <= 11; i++)
					{
						CardElementItem cardElementItem = new CardElementItem();
						phantomArenaDeckOverviewItem.ElementList.Add(cardElementItem);
						list.Add(cardElementItem.CreateByActorAsync(((UActorComponent)phantomArenaDeckOverviewItem.GetItem(i)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	protected DeckInfo? DeckInfo;

	public int ActivityId;

	protected List<CardElementItem> ElementList = new List<CardElementItem>();

	public Action<int>? OnToggleSelect;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleSelectInternal)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(DeckInfo data, bool isSelected, int gridIndex)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		DeckInfo = data;
		List<ECardElement> list = data?.GetElementList();
		int num = list?.Count ?? 0;
		for (int i = 0; i < ElementList.Count; i++)
		{
			if (i >= num)
			{
				ElementList[i].SetActive(visibility: false);
				continue;
			}
			ElementList[i].SetActive(visibility: true);
			ElementList[i].RefreshElement(list[i]);
		}
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		UUIText text = GetText(4);
		UUIText text2 = GetText(8);
		UUITexture texture = GetTexture(2);
		UUIItem item = GetItem(12);
		GetText(1).SetText((gridIndex + 1).ToString(), true);
		if (data.GetDeckServerId() == -100)
		{
			string deckDefaultName = PhantomArenaConfig.Instance.GetDeckDefaultName();
			GetText(3).SetText(deckDefaultName, true);
			GetItem(6).SetUIActive(true);
			GetItem(5).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			((UUIItem)text).SetUIActive(false);
			((UUIItem)text2).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
			item.SetUIActive(false);
			return;
		}
		GetText(3).SetText(data.GetName(), true);
		GetItem(6).SetUIActive(false);
		bool uIActive = PhantomArenaModel.Instance.GetLastUsedCardDeckServerId(ActivityId) == data.GetDeckServerId();
		GetItem(7).SetUIActive(uIActive);
		((UUIItem)text).SetUIActive(true);
		((UUIItem)text2).SetUIActive(true);
		item.SetUIActive(data.GetFieldCardCountLimit() != 0);
		bool flag = data.CanDeckBeUsed();
		GetItem(5).SetUIActive(!flag);
		int normalCardCount = data.GetNormalCardCount();
		int normalCardCountLimit = data.GetNormalCardCountLimit();
		if (normalCardCount == normalCardCountLimit)
		{
			text.SetText($"{normalCardCount}/{normalCardCountLimit}", true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "PhantomBattle_1042", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { normalCardCount, normalCardCountLimit }));
		}
		bool flag2 = data.IsCoreCardSlotLocked();
		((UUIBatchGeometryRenderable)GetSprite(9)).SetIsGray(flag2);
		bool flag3 = flag2;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag3, ref val);
		if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "PhantomBattle_1039");
		}
		else
		{
			int coreCardCount = data.GetCoreCardCount();
			int coreCardCountLimit = data.GetCoreCardCountLimit();
			if (coreCardCount == coreCardCountLimit)
			{
				text2.SetText($"{coreCardCount}/{coreCardCountLimit}", true);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text2, "PhantomBattle_1042", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { coreCardCount, coreCardCountLimit }));
			}
		}
		UUIText text3 = GetText(13);
		int fieldCardCount = data.GetFieldCardCount();
		int fieldCardCountLimit = data.GetFieldCardCountLimit();
		if (fieldCardCount == fieldCardCountLimit)
		{
			text3.SetText($"{fieldCardCount}/{fieldCardCountLimit}", true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text3, "PhantomBattle_1042", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { fieldCardCount, fieldCardCountLimit }));
		}
		int? num2 = data.GetFieldCardSlot()?.Element;
		string path;
		if (num2.HasValue)
		{
			PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(num2.Value);
			path = phantomBattleElementConfig.FieldCardElementInDeck;
		}
		else
		{
			path = UiResourceConfig.Instance.GetResourcePath("SP_IconSoundRemnantArenaField");
		}
		SetSpriteByPath(path, GetSprite(14), setSize: false);
		int deckFaceCardId = data.GetDeckFaceCardId();
		((UUIItem)texture).SetUIActive(deckFaceCardId > 0);
		if (deckFaceCardId > 0)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(deckFaceCardId);
			SetTextureByPath(phantomBattleCardConfig.DeckFaceTexture, texture);
			bool flag4 = !flag;
			val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag4, ref val);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	private void OnToggleSelectInternal(EToggleState toggleState)
	{
		OnToggleSelect?.Invoke(GridIndex);
	}
}
