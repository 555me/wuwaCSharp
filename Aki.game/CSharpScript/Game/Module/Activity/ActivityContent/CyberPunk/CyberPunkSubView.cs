using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkSubView : ActivitySubViewBase
{
	private static class EComponents
	{
		public const int TitleInfo = 0;

		public const int StoryLockItem = 1;

		public const int StoryItem = 2;

		public const int CharacterTrialItem = 3;

		public const int BossItem = 4;

		public const int TaskItem = 5;

		public const int CharacterBtn = 6;

		public const int StoryLockText = 7;

		public const int Spine = 8;
	}

	private static class EEntranceId
	{
		public const int StoryEntrance = 1;

		public const int TaskEntrance = 2;

		public const int CharacterTrialEntrance = 3;

		public const int BossEntrance = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBossEntranceItem_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkSubView cyberPunkSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberPunkSubView.BossEntranceItem = new CyberPunkEntranceItem();
					cyberPunkSubView.BossEntranceItem.SetOnClick(cyberPunkSubView.OnClickBossItem);
					cyberPunkSubView.BossEntranceItem.SetOnLockClick(cyberPunkSubView.OnClickBossItem);
					Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(5);
					if (edgeRunnerUnlockConfigById.HasValue)
					{
						cyberPunkSubView.BossEntranceItem.SetConfig(edgeRunnerUnlockConfigById.Value);
					}
					UniTask val = cyberPunkSubView.BossEntranceItem.CreateThenShowByActorAsync(((UActorComponent)cyberPunkSubView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBossEntranceItem_003Ed__22>(ref val2, ref this);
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
				cyberPunkSubView.BossEntranceItem.BindRedDot(ERedDotName.RedDotCyberPunkBoss);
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
	private struct _003CCreateCharacterTrialEntranceItem_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkSubView cyberPunkSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberPunkSubView.CharacterTrialEntranceItem = new CyberPunkEntranceItem();
					cyberPunkSubView.CharacterTrialEntranceItem.SetOnClick(cyberPunkSubView.OnClickCharacterTrialItem);
					cyberPunkSubView.CharacterTrialEntranceItem.SetOnLockClick(cyberPunkSubView.OnClickCharacterTrialItem);
					Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(3);
					if (edgeRunnerUnlockConfigById.HasValue)
					{
						cyberPunkSubView.CharacterTrialEntranceItem.SetConfig(edgeRunnerUnlockConfigById.Value);
					}
					UniTask val = cyberPunkSubView.CharacterTrialEntranceItem.CreateThenShowByActorAsync(((UActorComponent)cyberPunkSubView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCharacterTrialEntranceItem_003Ed__21>(ref val2, ref this);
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
				cyberPunkSubView.CharacterTrialEntranceItem.BindRedDot(ERedDotName.RedDotCyberPunkTrialRole);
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
	private struct _003CCreateEntranceItems_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkSubView cyberPunkSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						cyberPunkSubView.CreateStoryEntranceItem(),
						cyberPunkSubView.CreateCharacterTrialEntranceItem(),
						cyberPunkSubView.CreateBossEntranceItem(),
						cyberPunkSubView.CreateTaskEntranceItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEntranceItems_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateStoryEntranceItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkSubView cyberPunkSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberPunkSubView.StoryEntranceItem = new CyberPunkEntranceItem();
					cyberPunkSubView.StoryEntranceItem.SetOnClick(cyberPunkSubView.OnClickStoryItem);
					cyberPunkSubView.StoryEntranceItem.SetOnLockClick(cyberPunkSubView.OnClickStoryItem);
					Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(1);
					if (edgeRunnerUnlockConfigById.HasValue)
					{
						cyberPunkSubView.StoryEntranceItem.SetConfig(edgeRunnerUnlockConfigById.Value);
					}
					UniTask val = cyberPunkSubView.StoryEntranceItem.CreateThenShowByActorAsync(((UActorComponent)cyberPunkSubView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateStoryEntranceItem_003Ed__20>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTaskEntranceItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkSubView cyberPunkSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberPunkSubView.TaskEntranceItem = new CyberPunkEntranceItem();
					cyberPunkSubView.TaskEntranceItem.SetOnClick(cyberPunkSubView.OnClickTaskItem);
					cyberPunkSubView.TaskEntranceItem.SetOnLockClick(cyberPunkSubView.OnClickTaskItem);
					Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(2);
					if (edgeRunnerUnlockConfigById.HasValue)
					{
						cyberPunkSubView.TaskEntranceItem.SetConfig(edgeRunnerUnlockConfigById.Value);
					}
					UniTask val = cyberPunkSubView.TaskEntranceItem.CreateThenShowByActorAsync(((UActorComponent)cyberPunkSubView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTaskEntranceItem_003Ed__23>(ref val2, ref this);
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
				cyberPunkSubView.TaskEntranceItem.BindRedDot(ERedDotName.RedDotCyberPunkTask);
				cyberPunkSubView.TaskEntranceItem.BindRedDot(ERedDotName.RedDotCyberPunkReward);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkSubView cyberPunkSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IReadOnlyList<EdgeRunnerUnlock> allEdgeRunnerUnlockConfigList = CyberPunkConfig.Instance.GetAllEdgeRunnerUnlockConfigList();
					UUIItem item = cyberPunkSubView.GetItem(0);
					cyberPunkSubView.TitleComponent = new ActivityTitleTypeA();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						cyberPunkSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						cyberPunkSubView.CreateEntranceItems(allEdgeRunnerUnlockConfigList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private ActivityTitleTypeA? TitleComponent;

	private CyberPunkEntranceItem? StoryEntranceItem;

	private CyberPunkEntranceItem? CharacterTrialEntranceItem;

	private CyberPunkEntranceItem? BossEntranceItem;

	private CyberPunkEntranceItem? TaskEntranceItem;

	private bool IsFirstRefresh = true;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickedCharacterBtn));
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

	protected override void OnRefreshView()
	{
		RefreshTitle();
		RefreshItems();
		if (IsFirstRefresh)
		{
			IsFirstRefresh = false;
		}
		else
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
		}
	}

	protected override void OnStart()
	{
		RefreshDesc();
		PlaySpineIdle();
	}

	private void PlaySpineIdle()
	{
		USpineSkeletonAnimationComponent spine = GetSpine(8);
		if (spine != null && ((UnrealObject)spine).IsValid())
		{
			spine.SetAnimation(0, "idle", true);
		}
	}

	private void RefreshDesc()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			Activity value = localConfig.Value;
			string descTheme = value.DescTheme;
			bool flag = !string.IsNullOrEmpty(descTheme);
			TitleComponent.SetSubTitleVisible(flag);
			if (flag)
			{
				TitleComponent.SetSubTitleByTextId(descTheme);
			}
		}
	}

	private void RefreshTitle()
	{
		if (TitleComponent != null)
		{
			TitleComponent.SetActivityBaseData(ActivityBaseData);
			TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
			var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
			TitleComponent.SetTimeTextVisible(flag);
			if (flag)
			{
				TitleComponent.SetTimeTextByText(timeTextByText);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Add(EEventName.OnCyberPunkItemUnLock, (Action)OnItemUnLock);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Remove(EEventName.OnCyberPunkItemUnLock, (Action)OnItemUnLock);
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (ActivityBaseData != null && ActivityBaseData.Id == activityId)
		{
			RefreshItems();
		}
	}

	private void OnItemUnLock()
	{
		RefreshItems();
	}

	[AsyncStateMachine(typeof(_003CCreateEntranceItems_003Ed__19))]
	private UniTask CreateEntranceItems(IReadOnlyList<EdgeRunnerUnlock> allConfigList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEntranceItems_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEntranceItems_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateStoryEntranceItem_003Ed__20))]
	private UniTask CreateStoryEntranceItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateStoryEntranceItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateStoryEntranceItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCharacterTrialEntranceItem_003Ed__21))]
	private UniTask CreateCharacterTrialEntranceItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCharacterTrialEntranceItem_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCharacterTrialEntranceItem_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBossEntranceItem_003Ed__22))]
	private UniTask CreateBossEntranceItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBossEntranceItem_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBossEntranceItem_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTaskEntranceItem_003Ed__23))]
	private UniTask CreateTaskEntranceItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTaskEntranceItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTaskEntranceItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshItems()
	{
		RefreshStoryLockItem();
		RefreshEntranceItem(StoryEntranceItem, 1);
		RefreshEntranceItem(CharacterTrialEntranceItem, 2);
		RefreshEntranceItem(BossEntranceItem, 3);
		RefreshEntranceItem(TaskEntranceItem, 4);
	}

	private void RefreshStoryLockItem()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!currentActivityData.IsFunctionUnlocked(1));
		}
		int num = StoryEntranceItem?.GetConfigId() ?? 0;
		Nullable val = ((num > 0) ? CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(num) : ((Nullable)null));
		if (val.HasValue)
		{
			EdgeRunnerUnlock value = val.Value;
			Nullable config = ConfigConditionGroupById.GetConfig(value.PreConditionGroup, true);
			if (config.HasValue)
			{
				ConditionGroup value2 = config.Value;
				if (!string.IsNullOrEmpty(value2.HintText))
				{
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = GetText(7);
					value2 = config.Value;
					instance.SetLocalTextNew(text, value2.HintText);
				}
			}
		}
		Nullable edgeRunnerConfigById = CyberPunkConfig.Instance.GetEdgeRunnerConfigById(currentActivityData.Id);
		if (!edgeRunnerConfigById.HasValue)
		{
			return;
		}
		EdgeRunner value3 = edgeRunnerConfigById.Value;
		int endQuestId = value3.EndQuestId;
		if ((int)QuestNewModel.Instance.GetQuestState(endQuestId) == 3)
		{
			UUIItem? item3 = GetItem(1);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	private void RefreshEntranceItem(CyberPunkEntranceItem? item, int conditionGroup)
	{
		if (item != null)
		{
			int configId = item.GetConfigId();
			if (configId > 0)
			{
				Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(configId);
				bool locked = CheckEntranceLocked(edgeRunnerUnlockConfigById, conditionGroup);
				string entranceProgress = GetEntranceProgress(conditionGroup);
				item.Refresh(locked, entranceProgress);
			}
		}
	}

	private bool CheckEntranceLocked(Nullable config, int conditionGroup)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (conditionGroup == 4)
		{
			return false;
		}
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null || !config.HasValue)
		{
			return true;
		}
		if (conditionGroup == 1 && currentActivityData.IsFunctionPreUnlocked(1))
		{
			return false;
		}
		EdgeRunnerUnlock value = config.Value;
		int id = value.Id;
		if (!currentActivityData.IsEntranceUnlockedByProtocol(conditionGroup, id))
		{
			return true;
		}
		if ((conditionGroup == 1 || conditionGroup == 3) && !currentActivityData.IsRecommendTaskAccepted())
		{
			return true;
		}
		return false;
	}

	private string GetEntranceProgress(int conditionGroup)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return "";
		}
		switch (conditionGroup)
		{
		case 1:
		{
			int num2 = 0;
			int value3 = 1;
			CyberPunkData currentActivityData2 = CyberPunkController.Instance.GetCurrentActivityData();
			if (currentActivityData2 == null)
			{
				return "";
			}
			Nullable edgeRunnerConfigById = CyberPunkConfig.Instance.GetEdgeRunnerConfigById(currentActivityData2.Id);
			if (!edgeRunnerConfigById.HasValue)
			{
				return "";
			}
			EdgeRunner value4 = edgeRunnerConfigById.Value;
			int endQuestId = value4.EndQuestId;
			if (endQuestId > 0 && (int)QuestNewModel.Instance.GetQuestState(endQuestId) == 3)
			{
				num2++;
			}
			return $"{num2}/{value3}";
		}
		case 3:
		{
			int value5 = ConfigEdgeRunnerLordGymByActivityId.GetConfigList(currentActivityData.Id, true)?.Count ?? 0;
			int num3 = 0;
			foreach (int value6 in currentActivityData.GetAllLordGymPassRecords().Values)
			{
				if (value6 > 0)
				{
					num3++;
				}
			}
			return $"{num3}/{value5}";
		}
		case 2:
		{
			IReadOnlyList<EdgeRunnerTrial> configList = ConfigEdgeRunnerTrialByCyberPunkActivityId.GetConfigList(currentActivityData.Id, true);
			if (configList == null || configList.Count == 0)
			{
				return "";
			}
			int num = 0;
			foreach (EdgeRunnerTrial item in configList)
			{
				EdgeRunnerTrial current = item;
				if (ActivityModel.Instance.GetActivityById(current.ActivityId) is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.GetRewardStateByRoleId(current.Id) >= ERoleTrialRewardState.FinishedAndClaimed)
				{
					num++;
				}
			}
			return $"{num}/{configList.Count}";
		}
		case 4:
			var (value, value2) = currentActivityData.GetTaskProgress();
			return $"{value}/{value2}";
		default:
			return "";
		}
	}

	private void ShowConditionDetail(int conditionGroup)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (conditionGroup <= 0)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionGroup);
		if (groupConditionIds == null)
		{
			return;
		}
		int[] array = groupConditionIds;
		foreach (int conditionId in array)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			int accessType = -1;
			Condition val;
			if (conditionConfig.HasValue)
			{
				val = conditionConfig.Value;
				if (val.AccessId > 0)
				{
					GetWayConfig instance = GetWayConfig.Instance;
					val = conditionConfig.Value;
					Nullable configById = instance.GetConfigById(val.AccessId);
					if (configById.HasValue)
					{
						AccessPath value = configById.Value;
						accessType = value.SkipName;
					}
				}
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			object obj;
			if (!conditionConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				val = conditionConfig.GetValueOrDefault();
				obj = val.Description;
			}
			if (obj == null)
			{
				obj = "";
			}
			activityConditionData.ConditionTextId = (string)obj;
			activityConditionData.IsFinished = false;
			int accessId;
			if (!conditionConfig.HasValue)
			{
				accessId = 0;
			}
			else
			{
				val = conditionConfig.GetValueOrDefault();
				accessId = val.AccessId;
			}
			activityConditionData.AccessId = accessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		ConditionGroupData param = new ConditionGroupData(conditionGroup, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private void OnClickStoryItem()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		Nullable edgeRunnerConfigById = CyberPunkConfig.Instance.GetEdgeRunnerConfigById(currentActivityData.Id);
		if (!edgeRunnerConfigById.HasValue)
		{
			return;
		}
		EdgeRunner value = edgeRunnerConfigById.Value;
		int endQuestId = value.EndQuestId;
		if (endQuestId > 0 && (int)QuestNewModel.Instance.GetQuestState(endQuestId) == 3)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(ECyberPunkTextIdHelper.ToTextId(ECyberPunkTextId.QUESTFINISH));
			return;
		}
		if (currentActivityData.IsFunctionUnlocked(1))
		{
			QuestNewModel instance = QuestNewModel.Instance;
			value = edgeRunnerConfigById.Value;
			int num;
			if ((int)instance.GetQuestState(value.QuestId) != 2)
			{
				num = endQuestId;
			}
			else
			{
				value = edgeRunnerConfigById.Value;
				num = value.QuestId;
			}
			int num2 = num;
			UiManager.Instance.OpenView(EUiViewName.QuestView, num2);
			return;
		}
		Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(1);
		if (edgeRunnerUnlockConfigById.HasValue)
		{
			if (currentActivityData.IsFunctionPreUnlocked(1))
			{
				ShowStoryPreOpenConfirmBox(edgeRunnerUnlockConfigById.Value);
			}
			else if ((int)QuestNewModel.Instance.GetQuestState(915700000) == 2 || (int)QuestNewModel.Instance.GetQuestState(915700000) == 3)
			{
				EdgeRunnerUnlock value2 = edgeRunnerUnlockConfigById.Value;
				ShowConditionDetail(value2.ConditionGroup);
			}
			else
			{
				ShowDirectTrainGuideConfirmBox();
			}
		}
	}

	private void ShowStoryPreOpenConfirmBox(EdgeRunnerUnlock functionConfig)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CyberpunkConfirm);
		int num = 0;
		foreach (int item in functionConfig.RecommendTaskIter())
		{
			if ((int)QuestNewModel.Instance.GetQuestState(item) == 2)
			{
				num = item;
			}
		}
		int capturedShowQuestId = num;
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			if (capturedShowQuestId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, capturedShowQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView);
			}
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			ActivityController.Instance.OpenActivityById(103000099);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ShowDirectTrainGuideConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CyberPunkDirectionConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			ActivityController.Instance.OpenActivityById(103000004);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBossItem()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		int num = BossEntranceItem?.GetConfigId() ?? 0;
		if (!((num > 0) ? CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(num) : ((Nullable)null)).HasValue)
		{
			return;
		}
		Nullable edgeRunnerUnlockConfigById = CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(5);
		if (edgeRunnerUnlockConfigById.HasValue)
		{
			if (currentActivityData.IsFunctionUnlocked(5))
			{
				InstanceDungeonEntranceController.Instance.EnterEntrance(6090);
			}
			else if ((int)QuestNewModel.Instance.GetQuestState(915700000) == 2 || (int)QuestNewModel.Instance.GetQuestState(915700000) == 3)
			{
				EdgeRunnerUnlock value = edgeRunnerUnlockConfigById.Value;
				ShowConditionDetail(value.ConditionGroup);
			}
			else
			{
				ShowDirectTrainGuideConfirmBox();
			}
		}
	}

	private void OnClickCharacterTrialItem()
	{
		UiManager.Instance.OpenView(EUiViewName.CyberPunkTrialRoleView);
	}

	private void OnClickTaskItem()
	{
		UiManager.Instance.OpenView(EUiViewName.CyberPunkTaskView);
	}

	private void OnClickedCharacterBtn()
	{
		GachaController.Instance.OpenGachaView(100068);
	}
}
