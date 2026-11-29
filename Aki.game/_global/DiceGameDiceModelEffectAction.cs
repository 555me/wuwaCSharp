using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameDiceModelEffectAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameDiceModelEffectAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0516: Unknown result type (might be due to invalid IL or missing references)
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0590: Unknown result type (might be due to invalid IL or missing references)
			//IL_0595: Unknown result type (might be due to invalid IL or missing references)
			//IL_059d: Unknown result type (might be due to invalid IL or missing references)
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0612: Unknown result type (might be due to invalid IL or missing references)
			//IL_061a: Unknown result type (might be due to invalid IL or missing references)
			//IL_068c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0691: Unknown result type (might be due to invalid IL or missing references)
			//IL_0699: Unknown result type (might be due to invalid IL or missing references)
			//IL_0706: Unknown result type (might be due to invalid IL or missing references)
			//IL_070b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0713: Unknown result type (might be due to invalid IL or missing references)
			//IL_077d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0782: Unknown result type (might be due to invalid IL or missing references)
			//IL_078a: Unknown result type (might be due to invalid IL or missing references)
			//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0801: Unknown result type (might be due to invalid IL or missing references)
			//IL_0809: Unknown result type (might be due to invalid IL or missing references)
			//IL_0875: Unknown result type (might be due to invalid IL or missing references)
			//IL_087a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0882: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Invalid comparison between Unknown and I4
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Invalid comparison between Unknown and I4
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Invalid comparison between Unknown and I4
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Invalid comparison between Unknown and I4
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Invalid comparison between Unknown and I4
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Invalid comparison between Unknown and I4
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Invalid comparison between Unknown and I4
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Expected I4, but got Unknown
			//IL_0453: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_046d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0552: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_055b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0560: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0732: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0744: Unknown result type (might be due to invalid IL or missing references)
			//IL_0748: Unknown result type (might be due to invalid IL or missing references)
			//IL_074d: Unknown result type (might be due to invalid IL or missing references)
			//IL_07be: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0829: Unknown result type (might be due to invalid IL or missing references)
			//IL_0836: Unknown result type (might be due to invalid IL or missing references)
			//IL_083b: Unknown result type (might be due to invalid IL or missing references)
			//IL_083f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0844: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_064e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0653: Unknown result type (might be due to invalid IL or missing references)
			//IL_0657: Unknown result type (might be due to invalid IL or missing references)
			//IL_065c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0762: Unknown result type (might be due to invalid IL or missing references)
			//IL_0764: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_085a: Unknown result type (might be due to invalid IL or missing references)
			//IL_085c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0671: Unknown result type (might be due to invalid IL or missing references)
			//IL_0673: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceModelEffectAction diceGameDiceModelEffectAction = _003C_003E4__this;
			try
			{
				DiceGameShowDiceModelEffectAction showDiceModelEffect;
				UniTask val2;
				Awaiter val;
				bool flag;
				List<long> list;
				List<DiceGameDiceViewComponent> list2;
				bool preview;
				switch (num)
				{
				default:
				{
					cancellationToken.ThrowIfCancellationRequested();
					showDiceModelEffect = diceGameDiceModelEffectAction.Action.ShowDiceModelEffect;
					if ((int)showDiceModelEffect.ShowType == 2)
					{
						if (showDiceModelEffect.UnitIncIdList.Count != 1)
						{
							throw new DiceGameActionExecutionException(DiceGameActionAbortReason.MissingData, "Copy requires exactly one target die.");
						}
						val2 = diceGameDiceModelEffectAction.Board.PlayCopyAsync(diceGameDiceModelEffectAction.Action.ProducerIncId, showDiceModelEffect.UnitIncIdList[0], cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_00f9;
					}
					flag = (int)showDiceModelEffect.ShowType == 5;
					DiceGameDiceShowType showType = showDiceModelEffect.ShowType;
					if (((int)showType == 4 || (int)showType == 6) ? true : false)
					{
						flag = diceGameDiceModelEffectAction.Board.IsSelectionReady();
					}
					bool flag2 = flag;
					if (!flag2)
					{
						showType = showDiceModelEffect.ShowType;
						bool flag3 = (((int)showType == 0 || (int)showType == 7 || (int)showType == 9) ? true : false);
						flag2 = flag3;
					}
					flag2 = flag2;
					if (flag2)
					{
						DiceGameDiceShowClearType clearType = showDiceModelEffect.ClearType;
						bool flag3 = clearType - 1 <= 1;
						flag2 = !flag3;
					}
					if (flag2)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DiceModelEffect] Invalid loop ClearType={showDiceModelEffect.ClearType} ShowType={showDiceModelEffect.ShowType} MatchId={diceGameDiceModelEffectAction.Model.MatchId} Producer={diceGameDiceModelEffectAction.Action.ProducerIncId} Dice={string.Join(",", (IEnumerable<int>)showDiceModelEffect.UnitIncIdList)}", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						list = new List<long>(showDiceModelEffect.UnitIncIdList.Count);
						HashSet<int> hashSet = new HashSet<int>();
						list2 = new List<DiceGameDiceViewComponent>(showDiceModelEffect.UnitIncIdList.Count);
						IEnumerator<int> enumerator = showDiceModelEffect.UnitIncIdList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								if (!hashSet.Add(current))
								{
									continue;
								}
								DiceGameDiceDataComponent diceGameDiceDataComponent = diceGameDiceModelEffectAction.Model.GetEntity(current)?.GetComponent<DiceGameDiceDataComponent>();
								if (diceGameDiceDataComponent == null)
								{
									Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DiceModelEffect] dice data missing MatchId={diceGameDiceModelEffectAction.Model.MatchId} Entity={current}", default(ReadOnlySpan<(string, object)>));
									continue;
								}
								DiceGameDiceViewComponent diceGameDiceViewComponent = diceGameDiceDataComponent.GetEntity()?.GetComponent<DiceGameDiceViewComponent>();
								if (diceGameDiceViewComponent == null)
								{
									Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DiceModelEffect] dice view missing MatchId={diceGameDiceModelEffectAction.Model.MatchId} Entity={diceGameDiceDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
								}
								else
								{
									list.Add(diceGameDiceDataComponent.IncId);
									list2.Add(diceGameDiceViewComponent);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						if (list.Count != 0)
						{
							preview = diceGameDiceModelEffectAction.Model.Fsm.GetCurrentState() is DiceGameSelectDiceStage diceGameSelectDiceStage && diceGameSelectDiceStage.IsPlayingPreview;
							showType = showDiceModelEffect.ShowType;
							switch ((int)showType)
							{
							case 0:
								break;
							case 1:
								goto IL_04c5;
							case 3:
								goto IL_0539;
							case 4:
							case 6:
								goto IL_05b8;
							case 5:
								goto IL_06b4;
							case 7:
								goto IL_072e;
							case 8:
								goto IL_07a5;
							case 9:
								goto IL_0824;
							default:
								Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][DiceModelEffect] unsupported show type Entity={string.Join(",", list)} ShowType={showDiceModelEffect.ShowType}", default(ReadOnlySpan<(string, object)>));
								goto end_IL_000e;
							}
							val2 = PlayLoopBatchAsync(list2, DiceGameDiceFx.GuangZhu, showDiceModelEffect.ClearType, preview: false, cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_04b9;
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04b9;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_052d;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05ac;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0629;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06a8;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0722;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0799;
				case 8:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0818;
				case 9:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_04c5:
					val2 = diceGameDiceModelEffectAction.Board.PlayRageAsync(list, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_052d;
					IL_05b8:
					if (flag)
					{
						val2 = diceGameDiceModelEffectAction.Board.PlayUpGrowGoldAsync(list, showDiceModelEffect.ClearType, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0629;
					}
					val2 = diceGameDiceModelEffectAction.Board.PlayEffectBatchAsync(DiceGameDiceFx.SphereBurstPurple, list, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_06a8;
					IL_0818:
					val.GetResult();
					goto end_IL_000e;
					IL_04b9:
					val.GetResult();
					goto end_IL_000e;
					IL_00f9:
					val.GetResult();
					goto end_IL_000e;
					IL_052d:
					val.GetResult();
					goto end_IL_000e;
					IL_0539:
					val2 = diceGameDiceModelEffectAction.Board.PlayEffectBatchAsync(DiceGameDiceFx.SphereBurstBlue, list, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_05ac;
					IL_06b4:
					val2 = diceGameDiceModelEffectAction.Board.PlayUpGrowGoldAsync(list, showDiceModelEffect.ClearType, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0722;
					IL_072e:
					val2 = PlayLoopBatchAsync(list2, DiceGameDiceFx.DeBuffLoop, showDiceModelEffect.ClearType, preview, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0799;
					IL_0799:
					val.GetResult();
					goto end_IL_000e;
					IL_0722:
					val.GetResult();
					goto end_IL_000e;
					IL_05ac:
					val.GetResult();
					goto end_IL_000e;
					IL_0629:
					val.GetResult();
					goto end_IL_000e;
					IL_0824:
					val2 = PlayLoopBatchAsync(list2, DiceGameDiceFx.BuffLoop, showDiceModelEffect.ClearType, preview, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					break;
					IL_06a8:
					val.GetResult();
					goto end_IL_000e;
					IL_07a5:
					val2 = diceGameDiceModelEffectAction.Board.PlayEffectBatchAsync(DiceGameDiceFx.SphereBurstRed, list, cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0818;
				}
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

	internal DiceGameDiceModelEffectAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__1))]
	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static UniTask PlayLoopBatchAsync(IReadOnlyList<DiceGameDiceViewComponent> views, DiceGameDiceFx effect, DiceGameDiceShowClearType clearType, bool preview, CancellationToken cancellationToken)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<UniTask> list = new List<UniTask>(views.Count);
		foreach (DiceGameDiceViewComponent view in views)
		{
			list.Add(preview ? view.PlayScoreEffectPreviewAsync(effect, cancellationToken) : view.PlayActionLoopAsync(effect, clearType, cancellationToken));
		}
		return UniTask.WhenAll((IEnumerable<UniTask>)list);
	}
}
