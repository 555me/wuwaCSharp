using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossItem : GridProxyAbstract<ItemData>
{
	private class EItemComponent
	{
		public const int Button = 0;

		public const int CircleTexture = 1;

		public const int ClawItem = 2;

		public const int SpriteLevelDesc = 3;

		public const int NameText = 4;

		public const int ProgressText = 5;

		public const int LevelIndexText = 6;

		public const int LockSprite = 7;

		public const int ProgressDescSprite = 8;

		public const int RedDot = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LineCrossItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LineCrossItem lineCrossItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					lineCrossItem.ClawItem = new LineCrossClawItem();
					UniTask val = lineCrossItem.ClawItem.CreateThenShowByActorAsync(((UActorComponent)lineCrossItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	protected ItemData? CurrentData;

	private LineCrossClawItem? ClawItem;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtn()
	{
		int id = CurrentData.Data.Id;
		int groupId = CurrentData.GroupId;
		if (!LineCrossModel.Instance.GetGroupUnlockState(id, groupId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("LineCross_Challenge_LockTime");
			return;
		}
		LineCrossDetailViewModel lineCrossDetailViewModel = new LineCrossDetailViewModel();
		lineCrossDetailViewModel.GroupId = groupId;
		lineCrossDetailViewModel.LineCrossActivityData = CurrentData.Data;
		lineCrossDetailViewModel.GridIndex = GridIndex;
		UiManager.Instance.OpenView(EUiViewName.LineCrossDetailView, lineCrossDetailViewModel);
	}

	public override void Refresh(ItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		ELineCrossGroupState groupState = LineCrossModel.Instance.GetGroupState(data.Data.Id, data.GroupId);
		bool ifHiddenGroup = LineCrossModel.Instance.GetIfHiddenGroup(data.Data.Id, data.GroupId);
		switch (groupState)
		{
		case ELineCrossGroupState.Normal:
			RefreshNormal();
			break;
		case ELineCrossGroupState.Passed:
			RefreshClear();
			break;
		case ELineCrossGroupState.Lock:
			RefreshLock();
			break;
		default:
			RefreshNormal();
			break;
		}
		RefreshNameText(data.GroupId);
		RefreshProgressText(groupState, data);
		RefreshLevelIndexText(gridIndex);
		RefreshLockSprite(groupState == ELineCrossGroupState.Lock);
		RefreshRedDot(data.GroupId);
		RefreshClawItem(ifHiddenGroup, groupState);
	}

	private void RefreshClawItem(bool ifHidden, ELineCrossGroupState state)
	{
		ClawItem?.Refresh(ifHidden, state);
	}

	private void RefreshRedDot(int groupId)
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.LineCrossGroupRedDot, GetItem(9), groupId);
		RedDotController.Instance.BindRedDot(ERedDotName.LineCrossGroupRedDot, GetItem(9), null, groupId);
	}

	private void RefreshLevelIndexText(int gridIndex)
	{
		GetText(6).SetText((gridIndex + 1).ToString(), true);
	}

	private void RefreshLockSprite(bool isLock)
	{
		((UUIItem)GetSprite(7)).SetUIActive(isLock);
	}

	private void RefreshProgressText(ELineCrossGroupState state, ItemData data)
	{
		string text = "";
		text = state switch
		{
			ELineCrossGroupState.Normal => LineCrossModel.Instance.GetGroupRewardProgress(data.Data.Id, data.GroupId), 
			ELineCrossGroupState.Passed => ConfigMultiTextLang.GetLocalTextNew("LineCrossPass", (string)null) ?? "", 
			ELineCrossGroupState.Lock => LineCrossModel.Instance.GetLockDescription(data.Data.Id, data.GroupId), 
			_ => ConfigMultiTextLang.GetLocalTextNew("LineCrossPass", (string)null) ?? "", 
		};
		GetText(5).SetText(text, true);
	}

	private void RefreshNameText(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		string name = value.Name;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), name);
	}

	private void RefreshNormal()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("3c187d"));
		((UUIItem)GetSprite(3)).SetColor(FColor.FromHex("a591b7"));
		((UUIItem)GetText(5)).SetColor(FColor.FromHex("ffffff"));
		((UUIItem)GetSprite(8)).SetColor(FColor.FromHex("ffffff"));
	}

	private void RefreshClear()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("1a5e45"));
		((UUIItem)GetSprite(3)).SetColor(FColor.FromHex("84c991"));
		((UUIItem)GetText(5)).SetColor(FColor.FromHex("93de9e"));
		((UUIItem)GetSprite(8)).SetColor(FColor.FromHex("00ffc4"));
	}

	private void RefreshLock()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("881e32"));
		((UUIItem)GetSprite(3)).SetColor(FColor.FromHex("5c4949"));
		((UUIItem)GetText(5)).SetColor(FColor.FromHex("ff4141"));
		((UUIItem)GetSprite(8)).SetColor(FColor.FromHex("ff4e4e"));
	}
}
