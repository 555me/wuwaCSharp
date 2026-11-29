using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayShortcutPanel : ComboTimelineReplayControlPanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateShortcutItem_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InputMultiKeyItem keyItem;

		public AActor shortcutActor;

		public string actionName;

		public string descriptionId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = keyItem.CreateThenShowByActorAsync(shortcutActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateShortcutItem_003Ed__3>(ref val2, ref this);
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
				if (string.IsNullOrEmpty(actionName))
				{
					keyItem.SetActive(visibility: false);
				}
				else
				{
					keyItem.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
					{
						ActionOrAxisName = actionName,
						DescriptionId = descriptionId
					});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTimelineReplayShortcutPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineReplayShortcutPanel comboTimelineReplayShortcutPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ca;
				}
				AActor owner = ((UActorComponent)comboTimelineReplayShortcutPanel.GetItem(2)).GetOwner();
				UUIItem item = comboTimelineReplayShortcutPanel.GetItem(1);
				int num2 = ComboTimelineDefine.playbackActionNames.Length;
				List<AActor> list = new List<AActor>(num2) { owner };
				for (int i = 1; i < num2; i++)
				{
					AActor val2 = LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)item);
					list.Add(val2);
					if (val2 == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Index", i);
						buffer[1] = ("ActionName", ComboTimelineReplayControlPanel.GetActionName(i));
						instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][UI] 生成回放快捷键条目失败", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				List<UniTask> list2 = new List<UniTask>(list.Count);
				for (int j = 0; j < list.Count; j++)
				{
					AActor val3 = list[j];
					if (val3 != null)
					{
						string actionName = ComboTimelineReplayControlPanel.GetActionName(j);
						InputMultiKeyItem inputMultiKeyItem = new InputMultiKeyItem(bListenPlatformChanged: true, bListenKeyChanged: true, $"ComboTimelinePlayback_{j}");
						comboTimelineReplayShortcutPanel.ShortcutItems.Add(inputMultiKeyItem);
						list2.Add(CreateShortcutItem(inputMultiKeyItem, val3, actionName, ComboTimelineReplayControlPanel.GetActionTextId(actionName)));
					}
				}
				if (list2.Count > 0)
				{
					UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_01ca;
				}
				goto end_IL_000e;
				IL_01ca:
				val.GetResult();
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

	private readonly List<InputMultiKeyItem> ShortcutItems = new List<InputMultiKeyItem>();

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__1))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		foreach (InputMultiKeyItem shortcutItem in ShortcutItems)
		{
			shortcutItem.Destroy();
		}
		ShortcutItems.Clear();
	}

	[AsyncStateMachine(typeof(_003CCreateShortcutItem_003Ed__3))]
	private static UniTask CreateShortcutItem(InputMultiKeyItem keyItem, AActor shortcutActor, string actionName, string descriptionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShortcutItem_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.keyItem = keyItem;
		obj.shortcutActor = shortcutActor;
		obj.actionName = actionName;
		obj.descriptionId = descriptionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShortcutItem_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
