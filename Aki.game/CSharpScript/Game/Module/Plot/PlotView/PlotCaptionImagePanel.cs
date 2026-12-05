using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotCaptionImagePanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sequenceName;

		public PlotCaptionImagePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotCaptionImagePanel plotCaptionImagePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				}
				if (!string.IsNullOrEmpty(sequenceName) && plotCaptionImagePanel.SequencePlayers.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<UiSequencePlayer>.Enumerator enumerator = plotCaptionImagePanel.SequencePlayers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UiSequencePlayer current = enumerator.Current;
							list.Add(current.PlaySequenceAsyncNoStopRunning(sequenceName, new CustomPromise<bool>()));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00e9;
				}
				goto end_IL_000e;
				IL_00e9:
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

	private readonly List<UiSequencePlayer> SequencePlayers = new List<UiSequencePlayer>();

	protected override void OnRegisterComponent()
	{
	}

	protected override void OnStart()
	{
		if (RootItem != null)
		{
			SequencePlayers.Add(new UiSequencePlayer(RootItem));
		}
		UUIItem val = GetLangPrefabRootItem((AActor?)(object)RootActor) ?? GetLangPrefabRootItem(GetOriginalActor());
		if (val != null)
		{
			SequencePlayers.Add(new UiSequencePlayer(val));
		}
	}

	protected override void OnBeforeDestroy()
	{
		foreach (UiSequencePlayer sequencePlayer in SequencePlayers)
		{
			sequencePlayer.Clear();
		}
		SequencePlayers.Clear();
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__4))]
	public UniTask PlaySequenceAsync(string? sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem? GetLangPrefabRootItem(AActor? actor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent obj = ((actor != null) ? actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILangToPrefabComp.StaticClass())) : null);
		UActorComponent obj2 = ((obj is UUILangToPrefabComp) ? obj : null);
		if (obj2 == null)
		{
			return null;
		}
		return ((UUILangToPrefabComp)obj2).GetRootItem();
	}
}
