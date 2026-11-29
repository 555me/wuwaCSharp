using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VersionPreheatQuestDetailView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int QuestContentText = 0;

		public const int Crest1Texture = 1;

		public const int Crest2Texture = 2;

		public const int QuestTitleText = 3;

		public const int VoteRootItem = 4;

		public const int BlueSprite = 5;

		public const int RedSprite = 6;

		public const int BlueAndRedSlider = 7;

		public const int HandleSprite = 8;

		public const int LeftPercentageText = 9;

		public const int LeftCheckSprite = 10;

		public const int RightPercentageText = 11;

		public const int RightCheckSprite = 12;

		public const int LeftTipsText = 13;

		public const int RightTipsText = 14;

		public const int PhotoTexture = 15;

		public const int ShareButton = 16;

		public const int RewardRootItem = 17;

		public const int RewardTitleText = 18;

		public const int RewardItemLayout = 19;

		public const int RewardItemLayoutItem = 20;

		public const int ChatRootItem = 21;

		public const int NpcRoleItem = 22;

		public const int NpcChatContentText = 23;

		public const int SelfChatRootItem = 24;

		public const int SelfRoleItem = 25;

		public const int SelfChatContentRootItem = 26;

		public const int SelfChatContentButton = 27;

		public const int SelfChatContentText = 28;

		public const int SelfChatRedDotItem = 29;

		public const int BonusTipsText = 30;

		public const int Quest1RootItem = 31;

		public const int Quest2RootItem = 32;

		public const int Quest3RootItem = 33;

		public const int Quest4RootItem = 34;

		public const int Quest5RootItem = 35;

		public const int Quest6RootItem = 36;

		public const int Quest7RootItem = 37;

		public const int ExitButton = 38;

		public const int ShareBgTexture = 39;

		public const int RewardConfirmButtonItem = 40;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatQuestDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VersionPreheatQuestDetailView versionPreheatQuestDetailView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					versionPreheatQuestDetailView.NpcRoleItem = new VersionPreheatQuestDetailRoleItem();
					val2 = versionPreheatQuestDetailView.NpcRoleItem.CreateThenShowByActorAsync(((UActorComponent)versionPreheatQuestDetailView.GetItem(22)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0097;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0115:
					val.GetResult();
					versionPreheatQuestDetailView.ItemLayoutInReward = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)versionPreheatQuestDetailView.GetHorizontalLayout(19), versionPreheatQuestDetailView.GridProxyCreateFunction);
					versionPreheatQuestDetailView.RewardConfirmButtonItem = new VersionPreheatButton();
					val2 = versionPreheatQuestDetailView.RewardConfirmButtonItem.CreateThenShowByActorAsync(((UActorComponent)versionPreheatQuestDetailView.GetItem(40)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_0097:
					val.GetResult();
					versionPreheatQuestDetailView.SelfRoleItem = new VersionPreheatQuestDetailRoleItem();
					val2 = versionPreheatQuestDetailView.SelfRoleItem.CreateThenShowByActorAsync(((UActorComponent)versionPreheatQuestDetailView.GetItem(25)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0115;
				}
				val.GetResult();
				VersionPreheatQuestDetailData data = versionPreheatQuestDetailView.OpenParam as VersionPreheatQuestDetailData;
				versionPreheatQuestDetailView.RefreshExternal(data);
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
	private struct _003CRefreshRewardItemsAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatQuestDetailView _003C_003E4__this;

		public VersionPreheatQuestDetailRewardData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VersionPreheatQuestDetailView versionPreheatQuestDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = versionPreheatQuestDetailView.ItemLayoutInReward.RefreshByDataAsync(data.ItemListData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRewardItemsAsync_003Ed__21>(ref val2, ref this);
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
				List<CommonItemSmallItemGrid>.Enumerator enumerator = versionPreheatQuestDetailView.ItemLayoutInReward.GetLayoutItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetReceivedVisible(data.IsReceived);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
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

	private readonly List<int> QuestItemList = new List<int> { 31, 32, 33, 34, 35, 36, 37 };

	private VersionPreheatQuestDetailRoleItem NpcRoleItem;

	private VersionPreheatQuestDetailRoleItem SelfRoleItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem> ItemLayoutInReward;

	private VersionPreheatButton RewardConfirmButtonItem;

	private bool IsFirstIn = true;

	protected override void OnRegisterComponent()
	{
		int num = 41;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISliderComponent));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUIText));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (39, typeof(UUITexture));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(HandleOnClickShare));
		num++;
		span2[num] = (27, new Action(HandleOnClickSelfChatContent));
		num++;
		span2[num] = (38, new Action(HandleOnClickExit));
		BtnBindInfo = list2;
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

	protected override void OnBeforeShow()
	{
		if (IsFirstIn)
		{
			IsFirstIn = false;
			return;
		}
		VersionPreheatModel instance = VersionPreheatModel.Instance;
		if (instance.CurrentUsingVersionPreheatId.HasValue)
		{
			VersionPreheatQuestDetailData data = instance.BuildQuestDetailDataById(instance.CurrentUsingVersionPreheatId.Value);
			RefreshExternal(data);
		}
	}

	protected override void OnBeforeDestroy()
	{
		VersionPreheatModel.Instance.CurrentUsingVersionPreheatId = null;
	}

	private void HandleOnClickShare()
	{
		VersionPreheatQuestDetailPersistentData persistentData = (OpenParam as VersionPreheatQuestDetailData).PersistentData;
		ActivityVersionPreheatController.Instance.OpenShareView(persistentData.QuestSharePhotoPath, persistentData.QuestTitleTextId, persistentData.QuestContentTextId);
	}

	private void HandleOnClickSelfChatContent()
	{
	}

	private void HandleOnClickExit()
	{
		CloseMe();
	}

	private CommonItemSmallItemGrid GridProxyCreateFunction()
	{
		return new CommonItemSmallItemGrid();
	}

	private void RefreshPersistentByData(VersionPreheatQuestDetailPersistentData data)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		SetTextureByPath(data.QuestPhotoPath, GetTexture(15));
		RefreshQuestItem(data.Index);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.QuestContentTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.QuestTitleTextId);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.QuestCrestIndex == 0);
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(data.QuestCrestIndex == 1);
		}
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.CanShare);
		}
		UUITexture? texture3 = GetTexture(39);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(data.CanShare);
		}
	}

	private void RefreshQuestItem(int index)
	{
		for (int i = 0; i < QuestItemList.Count; i++)
		{
			UUIItem? item = GetItem(QuestItemList[i]);
			if (item != null)
			{
				item.SetUIActive(i == index);
			}
		}
	}

	private void RefreshVoteByData(VersionPreheatQuestDetailVoteData data)
	{
		if (data == null)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(data.LeftPercentageText, true);
		}
		UUIText? text2 = GetText(11);
		if (text2 != null)
		{
			text2.SetText(data.RightPercentageText, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(13), data.LeftThemeTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), data.RightThemeTextId);
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsLeftChosen);
		}
		UUISprite? sprite2 = GetSprite(12);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!data.IsLeftChosen);
		}
		UUISprite? sprite3 = GetSprite(6);
		if (sprite3 != null)
		{
			sprite3.SetFillAmount(data.LeftNormalized);
		}
		UUISprite? sprite4 = GetSprite(5);
		if (sprite4 != null)
		{
			sprite4.SetFillAmount(data.RightNormalized);
		}
		UUISliderComponent? slider = GetSlider(7);
		if (slider != null)
		{
			slider.SetValue(data.LeftNormalized, true);
		}
	}

	private void RefreshChatByData(VersionPreheatQuestDetailChatData data)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(21);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		NpcRoleItem.RefreshExternal(data.NpcIconPath);
		LguiUtil.Instance.SetLocalTextNew(GetText(23), data.NpcContentTextId);
		VersionPreheatQuestDetailChatData selfChatData = data.SelfChatData;
		if (selfChatData == null)
		{
			UUIItem? item3 = GetItem(24);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			return;
		}
		UUIItem? item4 = GetItem(24);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		SelfRoleItem.RefreshExternal(selfChatData.NpcIconPath);
		if (selfChatData.NpcContentTextId == null)
		{
			UUIItem? item5 = GetItem(26);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
		}
		else
		{
			UUIItem? item6 = GetItem(26);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(28), selfChatData.NpcContentTextId);
		}
		UUIButtonComponent? button = GetButton(27);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void RefreshRewardByData(VersionPreheatQuestDetailRewardData data)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(18), data.QuestContentTextId);
		RefreshRewardItemsAsync(data);
		RewardConfirmButtonItem.ClickRewardFunc = data.ClickFunc;
		RewardConfirmButtonItem.ClickRewardPassData = data.ClickPassData;
	}

	[AsyncStateMachine(typeof(_003CRefreshRewardItemsAsync_003Ed__21))]
	private UniTask RefreshRewardItemsAsync(VersionPreheatQuestDetailRewardData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRewardItemsAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRewardItemsAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBonus(string data)
	{
		if (data == null)
		{
			UUIText? text = GetText(30);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		UUIText? text2 = GetText(30);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(30), data);
	}

	private void RefreshExternal(VersionPreheatQuestDetailData data)
	{
		RefreshPersistentByData(data.PersistentData);
		RefreshVoteByData(data.VoteData);
		RefreshChatByData(data.ChatData);
		RefreshRewardByData(data.RewardData);
		RefreshBonus(data.BonusTextId);
	}
}
