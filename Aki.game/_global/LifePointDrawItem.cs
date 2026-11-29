using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LifePointDrawItem : UiPanelBase
{
	private class ELifePointDrawItemComponent
	{
		public const int Button = 0;

		public const int RoundUnlockItem = 1;

		public const int RoundLockItem = 2;

		public const int ColorTexture = 3;

		public const int LineUpActiveItem = 4;

		public const int LineDownActiveItem = 5;

		public const int LineUpInActiveItem = 6;

		public const int LineDownInActiveItem = 7;

		public const int LevelNumSprite = 8;

		public const int LevelNumBg = 9;

		public const int ArrowItem1 = 10;

		public const int ArrowItem2 = 11;

		public const int TitleBgSprite = 12;

		public const int TitleName = 13;

		public const int PassItem = 14;

		public const int ProgressItem = 15;

		public const int LockItem = 16;

		public const int TitleRedDot = 17;

		public const int ProgressDesc = 18;

		public const int UnlockDesc = 19;

		public const int LevelNumSpriteTransition = 20;

		public const int TitleBgSpriteTransition = 21;

		public const int LockBgItem = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshLevelNumSpriteTransition_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int groupId;

		public LifePointDrawItem _003C_003E4__this;

		private bool _003CactiveState_003E5__2;

		private string _003Cpath_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LifePointDrawItem lifePointDrawItem = _003C_003E4__this;
			try
			{
				LifePointGroup value;
				UniTask val2;
				Awaiter val;
				string text;
				switch (num)
				{
				default:
					_003CactiveState_003E5__2 = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
					_003Cpath_003E5__3 = "";
					if (_003CactiveState_003E5__2)
					{
						value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
						_003Cpath_003E5__3 = value.HighlightEntranceResource;
					}
					else
					{
						value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
						_003Cpath_003E5__3 = value.LockHighlightEntranceResource;
					}
					val2 = lifePointDrawItem.SetSpriteTransitionByPath(_003Cpath_003E5__3, lifePointDrawItem.GetUiSpriteTransition(20), (EUISelectableSelectionState)1);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLevelNumSpriteTransition_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0109;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017a:
					val.GetResult();
					text = "";
					if (_003CactiveState_003E5__2)
					{
						value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
						text = value.EntracneGroupNumResource;
					}
					else
					{
						value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
						text = value.LockEntracneGroupNumResource;
					}
					val2 = lifePointDrawItem.SetSpriteTransitionByPath(text, lifePointDrawItem.GetUiSpriteTransition(20), (EUISelectableSelectionState)0);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLevelNumSpriteTransition_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_0109:
					val.GetResult();
					val2 = lifePointDrawItem.SetSpriteTransitionByPath(_003Cpath_003E5__3, lifePointDrawItem.GetUiSpriteTransition(20), (EUISelectableSelectionState)2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLevelNumSpriteTransition_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpath_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpath_003E5__3 = null;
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

	private UiSequencePlayer? SequencePlayer;

	private bool IfUpItem;

	private int GroupId;

	private LifePointDrawActivityData? LifePointDrawActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (21, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new UiSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(0)).RootUIComp));
	}

	public void PlaySequence(string sequenceType)
	{
		if (SequencePlayer != null)
		{
			SequencePlayer.PlaySequence(sequenceType);
		}
	}

	private void OnClickBtn()
	{
		int id = LifePointDrawActivityData.Id;
		int groupId = GroupId;
		if (!LifePointDrawModel.Instance.GetGroupUnlockState(id, groupId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Colorful_Challenge_LockTime");
			return;
		}
		LifePointDrawViewModel lifePointDrawViewModel = new LifePointDrawViewModel();
		lifePointDrawViewModel.GroupId = GroupId;
		lifePointDrawViewModel.LifePointDrawActivityData = LifePointDrawActivityData;
		UiManager.Instance.OpenView(EUiViewName.LifePointDrawDetailView, lifePointDrawViewModel);
	}

	public void SetIndex(int index)
	{
		if (index % 2 == 0)
		{
			IfUpItem = true;
		}
		else
		{
			IfUpItem = false;
		}
	}

	public void RefreshView(int groupId, LifePointDrawActivityData data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		GroupId = groupId;
		LifePointDrawActivityData = data;
		RefreshColorTexture(data.Id, groupId);
		RefreshLine(data.Id, groupId);
		RefreshLevelNumSpriteTransition(data.Id, groupId);
		RefreshSpriteColor(data.Id, groupId);
		RefreshRoundItem(data.Id, groupId);
		RefreshTitleBgSprite(data.Id, groupId);
		RefreshNameTextColor(data.Id, groupId);
		RefreshName(groupId);
		RefreshHintItem(data.Id, groupId);
		RefreshProgressDesc(data.Id, groupId);
		RefreshUnlockDesc(data.Id, groupId);
		RefreshRedDot(groupId);
	}

	private void RefreshRedDot(int groupId)
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.LifePointDrawGroupRedDot, GetItem(17), groupId);
		RedDotController.Instance.BindRedDot(ERedDotName.LifePointDrawGroupRedDot, GetItem(17), null, groupId);
	}

	private void RefreshLine(int activityId, int groupId)
	{
		bool groupUnlockState = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
		bool ifUpItem = IfUpItem;
		GetItem(4).SetUIActive(groupUnlockState & ifUpItem);
		GetItem(5).SetUIActive(groupUnlockState && !ifUpItem);
		GetItem(6).SetUIActive(!groupUnlockState & ifUpItem);
		GetItem(7).SetUIActive(!groupUnlockState && !ifUpItem);
	}

	[AsyncStateMachine(typeof(_003CRefreshLevelNumSpriteTransition_003Ed__12))]
	private UniTask RefreshLevelNumSpriteTransition(int activityId, int groupId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLevelNumSpriteTransition_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.groupId = groupId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLevelNumSpriteTransition_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshColorTexture(int activityId, int groupId)
	{
		string resourceId = (LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId) ? "T_ColorBoardUnLock" : "T_ColorBoardLock");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(3));
	}

	private void RefreshRoundItem(int activityId, int groupId)
	{
		bool groupUnlockState = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(groupUnlockState);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!groupUnlockState);
		}
	}

	private void RefreshSpriteColor(int activityId, int groupId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		bool groupUnlockState = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			bool flag = groupUnlockState;
			Nullable val = ((UUIItem)GetSprite(9)).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
		UUITexture? texture = GetTexture(10);
		if (texture != null)
		{
			bool flag2 = groupUnlockState;
			Nullable val = ((UUIItem)GetTexture(10)).changeColor;
			((UUIItem)texture).SetChangeColor(flag2, ref val);
		}
		UUITexture? texture2 = GetTexture(11);
		if (texture2 != null)
		{
			bool flag3 = groupUnlockState;
			Nullable val = ((UUIItem)GetTexture(10)).changeColor;
			((UUIItem)texture2).SetChangeColor(flag3, ref val);
		}
	}

	private void RefreshTitleBgSprite(int activityId, int groupId)
	{
		bool groupUnlockState = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
		((UUIItem)GetSprite(12)).SetUIActive(groupUnlockState);
		GetItem(22).SetUIActive(!groupUnlockState);
	}

	private void RefreshNameTextColor(int activityId, int groupId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		string text = (LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId) ? "654A17" : "354061");
		GetText(13).outlineColor = FColor.FromHex(text);
	}

	private void RefreshName(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
		string name = value.Name;
		LguiUtil.Instance.SetLocalTextNew(GetText(13), name);
	}

	private void RefreshHintItem(int activityId, int groupId)
	{
		bool groupUnlockState = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
		bool groupRewardState = LifePointDrawModel.Instance.GetGroupRewardState(activityId, groupId);
		bool uIActive = groupUnlockState & groupRewardState;
		bool uIActive2 = groupUnlockState && !groupRewardState;
		bool uIActive3 = !groupUnlockState;
		GetItem(14).SetUIActive(uIActive);
		GetItem(15).SetUIActive(uIActive2);
		GetItem(16).SetUIActive(uIActive3);
	}

	private void RefreshProgressDesc(int activityId, int groupId)
	{
		bool groupUnlockState = LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId);
		bool groupRewardState = LifePointDrawModel.Instance.GetGroupRewardState(activityId, groupId);
		if (!groupUnlockState || groupRewardState)
		{
			GetText(18).SetText("", true);
			return;
		}
		string groupRewardProgress = LifePointDrawModel.Instance.GetGroupRewardProgress(activityId, groupId);
		GetText(18).SetText(groupRewardProgress, true);
	}

	private void RefreshUnlockDesc(int activityId, int groupId)
	{
		if (LifePointDrawModel.Instance.GetGroupUnlockState(activityId, groupId))
		{
			GetText(19).SetText("", true);
			return;
		}
		long groupUnlockTime = LifePointDrawModel.Instance.GetGroupUnlockTime(activityId, groupId);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat((double)groupUnlockTime - TimeUtil.Instance.GetServerTime());
		LguiUtil.Instance.SetLocalTextNew(GetText(19), "LifePointUnlockText", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.LifePointDrawGroupRedDot, GetItem(17), GroupId);
	}
}
