using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25MainView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponent
	{
		public const int CaptionItem = 0;

		public const int TicketCountText = 1;

		public const int InviteButton = 2;

		public const int GiftButton = 3;

		public const int LetterButton = 4;

		public const int AbuItem = 5;

		public const int SanhuaItem = 6;

		public const int MaleItem = 7;

		public const int FemaleItem = 8;

		public const int BulanteItem = 9;

		public const int LuokekeItem = 10;

		public const int ChangliItem = 11;

		public const int KelaitaItem = 12;

		public const int JinxiItem = 13;

		public const int RewardRedDotItem = 14;

		public const int LetterRedDotItem = 15;

		public const int InviteRedDotItem = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Spring25MainView _003C_003E4__this;

		private ItemInMain _003CtempAbuItem_003E5__2;

		private ItemInMain _003CtempSanhuaItem_003E5__3;

		private ItemInMain _003CtempBulanteItem_003E5__4;

		private ItemInMain _003CtempLuokekeItem_003E5__5;

		private ItemInMain _003CtempChangliItem_003E5__6;

		private ItemInMain _003CtempKelaitaItem_003E5__7;

		private ItemInMain _003CtempJinxiItem_003E5__8;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Spring25MainView spring25MainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtempAbuItem_003E5__2 = new ItemInMain();
					_003CtempSanhuaItem_003E5__3 = new ItemInMain();
					_003CtempBulanteItem_003E5__4 = new ItemInMain();
					_003CtempLuokekeItem_003E5__5 = new ItemInMain();
					_003CtempChangliItem_003E5__6 = new ItemInMain();
					_003CtempKelaitaItem_003E5__7 = new ItemInMain();
					_003CtempJinxiItem_003E5__8 = new ItemInMain();
					spring25MainView.SelfItem = new ItemInMain();
					EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
					int name = ((playerGender == EPlayerGender.Male) ? 7 : 8);
					int name2 = ((playerGender == EPlayerGender.Male) ? 8 : 7);
					UUIItem? item = spring25MainView.GetItem(name2);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem item2 = spring25MainView.GetItem(name);
					item2.SetUIActive(true);
					UniTask val = UniTask.WhenAll(new UniTask[8]
					{
						_003CtempAbuItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(5)).GetOwner()),
						_003CtempSanhuaItem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(6)).GetOwner()),
						_003CtempBulanteItem_003E5__4.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(9)).GetOwner()),
						_003CtempLuokekeItem_003E5__5.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(10)).GetOwner()),
						_003CtempChangliItem_003E5__6.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(11)).GetOwner()),
						_003CtempKelaitaItem_003E5__7.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(12)).GetOwner()),
						_003CtempJinxiItem_003E5__8.CreateThenShowByActorAsync(((UActorComponent)spring25MainView.GetItem(13)).GetOwner()),
						spring25MainView.SelfItem.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				spring25MainView.CharacterItemCache[ESpring25RoleType.Abu] = _003CtempAbuItem_003E5__2;
				spring25MainView.CharacterItemCache[ESpring25RoleType.Sanhua] = _003CtempSanhuaItem_003E5__3;
				spring25MainView.CharacterItemCache[ESpring25RoleType.Bulante] = _003CtempBulanteItem_003E5__4;
				spring25MainView.CharacterItemCache[ESpring25RoleType.Luokeke] = _003CtempLuokekeItem_003E5__5;
				spring25MainView.CharacterItemCache[ESpring25RoleType.Changli] = _003CtempChangliItem_003E5__6;
				spring25MainView.CharacterItemCache[ESpring25RoleType.Kamola] = _003CtempKelaitaItem_003E5__7;
				spring25MainView.CharacterItemCache[ESpring25RoleType.Jinxi] = _003CtempJinxiItem_003E5__8;
				spring25MainView.CaptionItem = new PopupCaptionItem(spring25MainView.GetItem(0));
				spring25MainView.CaptionItem.SetCloseCallBack(spring25MainView.HandleOnCloseClick);
				spring25MainView.CaptionItem.SetHelpCallBack(spring25MainView.HandleOnHelpClick);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtempAbuItem_003E5__2 = null;
				_003CtempSanhuaItem_003E5__3 = null;
				_003CtempBulanteItem_003E5__4 = null;
				_003CtempLuokekeItem_003E5__5 = null;
				_003CtempChangliItem_003E5__6 = null;
				_003CtempKelaitaItem_003E5__7 = null;
				_003CtempJinxiItem_003E5__8 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtempAbuItem_003E5__2 = null;
			_003CtempSanhuaItem_003E5__3 = null;
			_003CtempBulanteItem_003E5__4 = null;
			_003CtempLuokekeItem_003E5__5 = null;
			_003CtempChangliItem_003E5__6 = null;
			_003CtempKelaitaItem_003E5__7 = null;
			_003CtempJinxiItem_003E5__8 = null;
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
	private struct _003CTryPlayOpening_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Spring25MainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Spring25MainView spring25MainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				if (Spring25Model.Instance.NeedStartDialog)
				{
					spring25MainView.ClickLock = true;
					UniTask val2 = spring25MainView.SelfItem.RefreshByInvitedAsync(isInvited: true, isNew: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryPlayOpening_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_007f;
				}
				goto end_IL_000e;
				IL_007f:
				val.GetResult();
				ActivitySpring25Controller.Instance.HandleOpenOpeningDialogViewInMainView();
				spring25MainView.ClickLock = false;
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

	private readonly Dictionary<ESpring25RoleType, ItemInMain> CharacterItemCache = new Dictionary<ESpring25RoleType, ItemInMain>();

	private ItemInMain SelfItem;

	private PopupCaptionItem CaptionItem;

	private bool ClickLock;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem))
		};
		int num = 3;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, new Action(HandleInviteClick));
		num2++;
		span[num2] = (3, new Action(HandleGiftClick));
		num2++;
		span[num2] = (4, new Action(HandleLetterClick));
		BtnBindInfo = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		RefreshByOpenParam();
		RedDotController.Instance.BindRedDot(ERedDotName.Spring25AllLetter, GetItem(15));
		RedDotController.Instance.BindRedDot(ERedDotName.Spring25Reward, GetItem(14));
		RedDotController.Instance.BindRedDot(ERedDotName.Spring25Invite, GetItem(16));
		SelfItem.RefreshByInvitedAsync(!Spring25Model.Instance.NeedStartDialog);
	}

	protected override void OnBeforeDestroy()
	{
		ActivitySpring25Controller.Instance.HandleResetCurrentSignId();
		RedDotController.Instance.UnBindRedDot(ERedDotName.Spring25AllLetter);
		RedDotController.Instance.UnBindRedDot(ERedDotName.Spring25Reward);
		RedDotController.Instance.UnBindRedDot(ERedDotName.Spring25Invite);
	}

	protected override void OnBeforeShow()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.Spring25AllLetter, GetItem(15));
		RedDotController.Instance.BindRedDot(ERedDotName.Spring25Reward, GetItem(14));
		RedDotController.Instance.BindRedDot(ERedDotName.Spring25Invite, GetItem(16));
	}

	protected override void OnAfterHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.Spring25AllLetter, GetItem(15));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.Spring25Reward, GetItem(14));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.Spring25Invite, GetItem(16));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.Spring25InviteDone, (Action)HandleSpring25InviteDone);
		EventSystem.Instance.Add(EEventName.Spring25ActivityParseDone, (Action)HandleSpring25ActivityParseDone);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, HandleCloseEnvelopeView);
		EventSystem.Instance.Add(EEventName.Spring25UnlockAnimDone, (Action)HandleSpring25UnlockAnimDone);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.Spring25InviteDone, (Action)HandleSpring25InviteDone);
		EventSystem.Instance.Remove(EEventName.Spring25ActivityParseDone, (Action)HandleSpring25ActivityParseDone);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(HandleCloseEnvelopeView));
		EventSystem.Instance.Remove(EEventName.Spring25UnlockAnimDone, (Action)HandleSpring25UnlockAnimDone);
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TryPlayOpening();
	}

	[AsyncStateMachine(typeof(_003CTryPlayOpening_003Ed__15))]
	private UniTask TryPlayOpening()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryPlayOpening_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryPlayOpening_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshByOpenParam()
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is Spring25MainViewData spring25MainViewData))
		{
			return;
		}
		if (spring25MainViewData.CharacterInvitedMap.Count != CharacterItemCache.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("data count", spring25MainViewData.CharacterInvitedMap.Count);
			buffer[1] = ("item count", CharacterItemCache.Count);
			instance.Error((ELogModule)239, (ELogAuthor)65, "春节活动角色信息和UI节点不符，隐藏全部节点", (ReadOnlySpan<(string, object)>)buffer);
			{
				foreach (ItemInMain value2 in CharacterItemCache.Values)
				{
					value2.SetUiActive(visibility: false);
				}
				return;
			}
		}
		foreach (KeyValuePair<ESpring25RoleType, bool> item in spring25MainViewData.CharacterInvitedMap)
		{
			if (CharacterItemCache.TryGetValue(item.Key, out ItemInMain value))
			{
				value.RefreshByInvitedAsync(item.Value, item.Key == spring25MainViewData.NewRoleType);
			}
		}
		CaptionItem.SetTitleByTextIdAndArgNew(spring25MainViewData.TitleTextId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(spring25MainViewData.InviteRemainCount.ToString(), true);
		}
	}

	private void HandleInviteClick()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!ClickLock)
		{
			ClickLock = true;
			ActivitySpring25Controller.Instance.HandleInviteClickInMainView();
		}
	}

	private void HandleGiftClick()
	{
		if (!ClickLock)
		{
			ActivitySpring25Controller.Instance.HandleGiftClickInMainView();
		}
	}

	private void HandleLetterClick()
	{
		if (!ClickLock)
		{
			ActivitySpring25Controller.Instance.HandleLetterClickInMainView();
		}
	}

	private void HandleOnCloseClick()
	{
		if (!ClickLock)
		{
			CloseMe();
		}
	}

	private void HandleOnHelpClick()
	{
		ActivitySpring25Controller.Instance.HandleHelpClick();
	}

	private void HandleSpring25InviteDone()
	{
		OpenParam = Spring25Model.Instance.BuildMainViewData();
		RefreshByOpenParam();
	}

	private void HandleSpring25ActivityParseDone()
	{
		OpenParam = Spring25Model.Instance.BuildMainViewData(isOnlyRefresh: true);
		RefreshByOpenParam();
	}

	private void HandleCloseEnvelopeView(EUiViewName viewName, int i)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (viewName == EUiViewName.Spring25EnvelopeView)
		{
			ActivitySpring25Controller.Instance.HandleTryOpenShareViewAsync();
		}
	}

	private void HandleSpring25UnlockAnimDone()
	{
		ClickLock = false;
	}
}
