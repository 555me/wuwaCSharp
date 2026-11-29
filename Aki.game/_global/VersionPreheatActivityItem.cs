using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class VersionPreheatActivityItem : UiPanelBase
{
	internal class EActivityComponent
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardItem = 2;

		public const int BottomItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatActivityItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VersionPreheatActivityItem versionPreheatActivityItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					versionPreheatActivityItem.Title = new ActivityTitleTypeA();
					versionPreheatActivityItem.Description = new ActivityDescriptionTypeA();
					versionPreheatActivityItem.Reward = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					versionPreheatActivityItem.Bottom = new VersionPreheatActivityBottom();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						versionPreheatActivityItem.Title.CreateThenShowByActorAsync(((UActorComponent)versionPreheatActivityItem.GetItem(0)).GetOwner()),
						versionPreheatActivityItem.Description.CreateThenShowByActorAsync(((UActorComponent)versionPreheatActivityItem.GetItem(1)).GetOwner()),
						versionPreheatActivityItem.Reward.CreateThenShowByActorAsync(((UActorComponent)versionPreheatActivityItem.GetItem(2)).GetOwner()),
						versionPreheatActivityItem.Bottom.CreateThenShowByActorAsync(((UActorComponent)versionPreheatActivityItem.GetItem(3)).GetOwner())
					});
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

	private ActivityTitleTypeA Title;

	private ActivityDescriptionTypeA Description;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem> Reward;

	private VersionPreheatActivityBottom Bottom;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		Reward.SetUiActive(visibility: false);
		Bottom.SetUiActive(visibility: false);
	}

	public void RefreshExternal(VersionPreheatActivityInfoData data)
	{
		RefreshTitle(data.TitleData);
		RefreshDescription(data.DescriptionData);
	}

	public void RefreshSubTitleExternal(bool isShow, string text)
	{
		Title.SetTimeTextVisible(isShow);
		if (isShow)
		{
			Title.SetTimeTextByText(text);
		}
	}

	private void RefreshTitle(VersionPreheatActivityTitleData data)
	{
		Title.SetTitleByTextId(data.TitleTextId);
		Title.SetSubTitleByTextId(data.SubTitleTextId);
		Title.SetSubTitleVisible(bVisible: true);
		Title.SetTimeTextVisible(bVisible: false);
	}

	private void RefreshDescription(VersionPreheatActivityDescriptionData data)
	{
		Description.SetContentByTextId(data.ContentTextId);
	}
}
