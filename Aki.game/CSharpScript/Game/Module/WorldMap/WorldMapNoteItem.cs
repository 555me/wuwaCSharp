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

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapNoteItem : UiPanelBase
{
	public static class EChildComponents
	{
		public const int NoteIcon = 0;

		public const int NoteDesc = 1;

		public const int NoteButton = 2;

		public const int TexBg = 3;

		public const int TexReceivedBg = 4;

		public const int NiaAvailable = 5;

		public const int NiaUnAvailable = 6;
	}

	public static class EMapNoteStyle
	{
		public static readonly int Normal = 0;

		public static readonly int Available = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResumeSequence_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapNoteItem _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapNoteItem worldMapNoteItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (worldMapNoteItem.Sequence != null)
				{
					if (index > 0)
					{
						UniTask val2 = TimerSystem.GameplayTimeInstance.Wait((float)(20 * index), (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResumeSequence_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_008a;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				UUIItem? rootItem = worldMapNoteItem.RootItem;
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
				}
				worldMapNoteItem.Sequence?.ResumeSequence();
				goto end_IL_000e;
				IL_008a:
				val.GetResult();
				goto IL_0091;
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

	private int MarkId;

	private Action<int>? ClickCallback;

	private LevelSequencePlayer? Sequence;

	public WorldMapNoteItem(UUIItem item)
	{
		item.SetUIActive(true);
		CreateThenShowByActor(((UActorComponent)item).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		Sequence?.Clear();
		Sequence = null;
	}

	public void UpdateNoteItem(int mapNoteId, Action<int> callback, int? mapMarkId = null, string? customDesc = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		Nullable config = ConfigMapNoteById.GetConfig(mapNoteId, true);
		MapNote value = config.Value;
		SetSpriteByPath(value.Icon, sprite, setSize: true);
		UUIText text = GetText(1);
		if (customDesc != null)
		{
			text.SetText(customDesc, true);
		}
		else
		{
			value = config.Value;
			text.ShowTextNew(value.Desc);
		}
		value = config.Value;
		int style = value.Style;
		GetItem(3).SetUIActive(style == EMapNoteStyle.Normal);
		GetItem(6).SetUIActive(style == EMapNoteStyle.Normal);
		GetItem(4).SetUIActive(style == EMapNoteStyle.Available);
		GetItem(5).SetUIActive(style == EMapNoteStyle.Available);
		MarkId = mapMarkId.GetValueOrDefault();
		ClickCallback = callback;
	}

	private void OnClick()
	{
		ClickCallback?.Invoke(MarkId);
	}

	public void PlayStartToPause()
	{
		if (Sequence == null)
		{
			Sequence = new LevelSequencePlayer(RootItem);
		}
		Sequence.PlayLevelSequenceByName("Start");
		Sequence.PauseSequence();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CResumeSequence_003Ed__12))]
	public UniTask ResumeSequence(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResumeSequence_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResumeSequence_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
