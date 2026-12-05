using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.ChallengeDetail;

public class PhantomArenaChallengeDetailDeckItem : GridProxyAbstract<DeckInfo?>
{
	private static class EComponents
	{
		public const int ItemButton = 0;

		public const int CardItem = 1;

		public const int DeckFaceTexture = 2;

		public const int IndexText = 3;

		public const int NameText = 4;

		public const int NormalCardCountText = 5;

		public const int EmptyDeckItem = 6;

		public const int CoreCardCountText = 7;

		public const int CoreCardTagSprite = 8;

		public const int FirstElementItem = 9;

		public const int SecondElementItem = 10;

		public const int ItemFieldPanel = 11;

		public const int TextFieldNum = 12;

		public const int SpriteFieldTagIcon = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaChallengeDetailDeckItem _003C_003E4__this;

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
			PhantomArenaChallengeDetailDeckItem phantomArenaChallengeDetailDeckItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 9; i <= 10; i++)
					{
						CardElementItem cardElementItem = new CardElementItem();
						phantomArenaChallengeDetailDeckItem.ElementList.Add(cardElementItem);
						list.Add(cardElementItem.CreateByActorAsync(((UActorComponent)phantomArenaChallengeDetailDeckItem.GetItem(i)).GetOwner()));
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

	protected LevelSequencePlayer? SequencePlayer;

	protected List<CardElementItem> ElementList = new List<CardElementItem>();

	public Action? OnButtonClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnItemButtonInternal)) };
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

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(DeckInfo? data, bool isSelected, int gridIndex)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		DeckInfo = data;
		UUIText text = GetText(5);
		UUIText text2 = GetText(7);
		UUITexture texture = GetTexture(2);
		if (data == null)
		{
			GetItem(6).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			((UUIItem)text).SetUIActive(false);
			((UUIItem)text2).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		GetItem(6).SetUIActive(false);
		GetItem(1).SetUIActive(true);
		GetText(3).SetText("1", true);
		GetText(4).SetText(data.GetName(), true);
		((UUIItem)text).SetUIActive(true);
		((UUIItem)text2).SetUIActive(true);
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
		bool flag = data.IsCoreCardSlotLocked();
		((UUIBatchGeometryRenderable)GetSprite(8)).SetIsGray(flag);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag2, ref val);
		if (flag)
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
		GetItem(11).SetUIActive(data.GetFieldCardCountLimit() != 0);
		UUIText text3 = GetText(12);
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
		int? num = data.GetFieldCardSlot()?.Element;
		string path;
		if (num.HasValue)
		{
			PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(num.Value);
			path = phantomBattleElementConfig.FieldCardElementInDeck;
		}
		else
		{
			path = UiResourceConfig.Instance.GetResourcePath("SP_IconSoundRemnantArenaField");
		}
		SetSpriteByPath(path, GetSprite(13), setSize: false);
		int deckFaceCardId = data.GetDeckFaceCardId();
		((UUIItem)texture).SetUIActive(deckFaceCardId > 0);
		if (deckFaceCardId > 0)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(deckFaceCardId);
			SetTextureByPath(phantomBattleCardConfig.DeckFaceTexture, texture);
		}
		List<ECardElement> elementList = data.GetElementList();
		for (int i = 0; i < ElementList.Count; i++)
		{
			if (i >= elementList.Count)
			{
				ElementList[i].SetActive(visibility: false);
				continue;
			}
			ElementList[i].SetActive(visibility: true);
			ElementList[i].RefreshElement(elementList[i]);
		}
	}

	public void PlaySelectAnim()
	{
		SequencePlayer?.PlayLevelSequenceByName("In");
	}

	private void OnItemButtonInternal()
	{
		OnButtonClick?.Invoke();
	}
}
