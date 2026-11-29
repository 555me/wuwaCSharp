using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VersionPreheatVoteView : UiViewBase
{
	private class EComponent
	{
		public const int Crest1Item = 0;

		public const int Crest2Item = 1;

		public const int TitleText = 2;

		public const int ContentText = 3;

		public const int LeftToggleItem = 4;

		public const int RightToggleItem = 5;

		public const int ItemLayout = 6;

		public const int ItemTemplateItem = 7;

		public const int ExitButton = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatVoteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VersionPreheatVoteView versionPreheatVoteView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0109;
					}
					versionPreheatVoteView.LeftToggle = new VersionPreheatToggleItem();
					val2 = versionPreheatVoteView.LeftToggle.CreateThenShowByActorAsync(((UActorComponent)versionPreheatVoteView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				versionPreheatVoteView.RightToggle = new VersionPreheatToggleItem();
				val2 = versionPreheatVoteView.RightToggle.CreateThenShowByActorAsync(((UActorComponent)versionPreheatVoteView.GetItem(5)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0109;
				IL_0109:
				val.GetResult();
				versionPreheatVoteView.ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)versionPreheatVoteView.GetHorizontalLayout(6), versionPreheatVoteView.GridProxyCreateFunction);
				versionPreheatVoteView.RefreshExternal(versionPreheatVoteView.OpenParam as VersionPreheatVoteData);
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

	private VersionPreheatToggleItem LeftToggle;

	private VersionPreheatToggleItem RightToggle;

	private GenericLayout<CommonItemSmallItemGrid, TItem> ItemLayout;

	public VersionPreheatVoteView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(HandleOnClickExit));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.VersionPreheatRewardResponse, HandleVersionPreheatRewardResponse);
		EventSystem.Instance.Add<bool>(EEventName.VersionPreheatOnClickVote, HandleVersionPreheatOnClickVote);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.VersionPreheatRewardResponse, (Delegate)new _003C_003Ef__AnonymousDelegate2<int>(HandleVersionPreheatRewardResponse));
		EventSystem.Instance.Remove(EEventName.VersionPreheatOnClickVote, (Delegate)new Action<bool>(HandleVersionPreheatOnClickVote));
	}

	private void HandleOnClickExit()
	{
		CloseMe();
	}

	private void HandleVersionPreheatRewardResponse(int i = 0)
	{
		CloseMe();
	}

	private void HandleVersionPreheatOnClickVote(bool isLeft)
	{
		LeftToggle.RefreshToggle(isLeft);
		RightToggle.RefreshToggle(!isLeft);
	}

	private CommonItemSmallItemGrid GridProxyCreateFunction()
	{
		return new CommonItemSmallItemGrid();
	}

	public void RefreshExternal(VersionPreheatVoteData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.TitleTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.ContentTextId);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(data.CrestIndex == 0);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(data.CrestIndex == 1);
		}
		LeftToggle.RefreshExternal(data.LeftToggleData);
		RightToggle.RefreshExternal(data.RightToggleData);
		ItemLayout.RefreshByData(data.ItemListData);
		if (!data.IsLeftChosen.HasValue)
		{
			LeftToggle.RefreshToggleDirectly(isChosen: false);
			RightToggle.RefreshToggleDirectly(isChosen: false);
		}
		else
		{
			HandleVersionPreheatOnClickVote(data.IsLeftChosen.Value);
		}
	}
}
