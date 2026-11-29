using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameUpdateBadgeMarkAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameUpdateBadgeMarkAction _003C_003E4__this;

		private DiceGameBadgeDataComponent _003Cdata_003E5__2;

		private DiceGameBadgeMarkInfo _003CmarkInfo_003E5__3;

		private int _003CpreviousCount_003E5__4;

		private bool _003CisSelfCore_003E5__5;

		private DiceGameEntityViewComponent _003Cview_003E5__6;

		private DiceGameCoreBadgeViewComponent _003CcoreView_003E5__7;

		private DiceGameBattleMainView _003CbattleView_003E5__8;

		private bool _003CvalidTrialCounter_003E5__9;

		private Awaiter _003C_003Eu__1;

		private bool _003CallStarsActive_003E5__10;

		private void MoveNext()
		{
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0589: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0596: Unknown result type (might be due to invalid IL or missing references)
			//IL_0601: Unknown result type (might be due to invalid IL or missing references)
			//IL_0606: Unknown result type (might be due to invalid IL or missing references)
			//IL_060e: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Invalid comparison between Unknown and I4
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			//IL_0554: Unknown result type (might be due to invalid IL or missing references)
			//IL_0559: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0570: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0636: Unknown result type (might be due to invalid IL or missing references)
			//IL_063c: Invalid comparison between Unknown and I4
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Invalid comparison between Unknown and I4
			//IL_0670: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_0679: Unknown result type (might be due to invalid IL or missing references)
			//IL_067e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0693: Unknown result type (might be due to invalid IL or missing references)
			//IL_0695: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameUpdateBadgeMarkAction diceGameUpdateBadgeMarkAction = _003C_003E4__this;
			try
			{
				UniTask val5;
				Awaiter val;
				DiceGameBadgeMarkInfo val6;
				switch (num)
				{
				default:
				{
					cancellationToken.ThrowIfCancellationRequested();
					DiceGameMatchUpdateBadgeMarkAction updateBadgeMark = diceGameUpdateBadgeMarkAction.Action.UpdateBadgeMark;
					_003Cdata_003E5__2 = diceGameUpdateBadgeMarkAction.Model.GetEntity(updateBadgeMark.UnitIncId)?.GetComponent<DiceGameBadgeDataComponent>();
					if (_003Cdata_003E5__2 != null)
					{
						DiceGameBadgeMarkInfo markInfo = _003Cdata_003E5__2.MarkInfo;
						_003CmarkInfo_003E5__3 = NoLinq.FirstOrDefault<DiceGameBadgeMarkInfo>((IEnumerable<DiceGameBadgeMarkInfo>)updateBadgeMark.UpdateMark);
						Nullable val2 = ((markInfo != null) ? new Nullable(markInfo.Type) : ((Nullable)null));
						DiceGameBadgeMarkInfo val3 = _003CmarkInfo_003E5__3;
						_003CpreviousCount_003E5__4 = ((val2 == ((val3 != null) ? new Nullable(val3.Type) : ((Nullable)null))) ? ((markInfo != null) ? markInfo.Count : 0) : 0);
						DiceGameBadgeMarkInfo val4 = _003CmarkInfo_003E5__3;
						bool flag = val4 != null && (int)val4.Type == 1 && _003CmarkInfo_003E5__3.Count > _003CpreviousCount_003E5__4;
						_003CisSelfCore_003E5__5 = _003Cdata_003E5__2 == diceGameUpdateBadgeMarkAction.Model.SelfPlayer?.CoreBadge;
						_003Cview_003E5__6 = _003Cdata_003E5__2.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
						_003CcoreView_003E5__7 = _003Cview_003E5__6 as DiceGameCoreBadgeViewComponent;
						_003CbattleView_003E5__8 = diceGameUpdateBadgeMarkAction.GetBattleView();
						_003CvalidTrialCounter_003E5__9 = flag && _003CmarkInfo_003E5__3.MaxCount > 0 && _003CmarkInfo_003E5__3.MaxCount <= 4 && _003CpreviousCount_003E5__4 >= 0 && _003CmarkInfo_003E5__3.Count <= _003CmarkInfo_003E5__3.MaxCount;
						if (flag && !_003CvalidTrialCounter_003E5__9)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][TrialTask] invalid star count Entity={_003Cdata_003E5__2.IncId} Previous={_003CpreviousCount_003E5__4} Count={_003CmarkInfo_003E5__3.Count} Max={_003CmarkInfo_003E5__3.MaxCount}", default(ReadOnlySpan<(string, object)>));
						}
						if ((_003CvalidTrialCounter_003E5__9 & _003CisSelfCore_003E5__5) && _003CbattleView_003E5__8 != null && _003CcoreView_003E5__7 != null)
						{
							val5 = _003CbattleView_003E5__8.CompleteTrialTaskAsync(_003CpreviousCount_003E5__4, cancellationToken);
							val = val5.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_038c;
						}
						goto IL_0393;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][UpdateBadgeMark] badge data missing MatchId={diceGameUpdateBadgeMarkAction.Model.MatchId} Entity={updateBadgeMark.UnitIncId}", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_038c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04ee;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05a5;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_061d;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0393:
					_003Cdata_003E5__2.SetMarkInfo(_003CmarkInfo_003E5__3);
					val6 = _003CmarkInfo_003E5__3;
					if (val6 != null && (int)val6.Type == 1 && _003CmarkInfo_003E5__3.MaxCount > 0 && _003CmarkInfo_003E5__3.Count == _003CmarkInfo_003E5__3.MaxCount)
					{
						_003Cdata_003E5__2.ClearTrialTask();
					}
					if (_003Cview_003E5__6 == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][UpdateBadgeMark] badge view missing MatchId={diceGameUpdateBadgeMarkAction.Model.MatchId} Entity={_003Cdata_003E5__2.IncId}", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						_003Cview_003E5__6.RefreshData();
						if (_003CvalidTrialCounter_003E5__9 && _003CcoreView_003E5__7 != null)
						{
							val5 = _003CcoreView_003E5__7.PlayTrialCounterActivateAsync(_003CpreviousCount_003E5__4, cancellationToken);
							val = val5.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_04ee;
						}
						DiceGameBadgeMarkInfo val7 = _003CmarkInfo_003E5__3;
						if (val7 != null && (int)val7.Type == 2 && _003CmarkInfo_003E5__3.Count > _003CpreviousCount_003E5__4 && _003CcoreView_003E5__7 != null)
						{
							val5 = _003CcoreView_003E5__7.PlayBountyCounterActivateAsync(_003CpreviousCount_003E5__4, cancellationToken);
							val = val5.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
					IL_061d:
					val.GetResult();
					goto end_IL_000e;
					IL_05a5:
					val.GetResult();
					goto IL_05ac;
					IL_038c:
					val.GetResult();
					goto IL_0393;
					IL_04ee:
					val.GetResult();
					_003CallStarsActive_003E5__10 = _003CmarkInfo_003E5__3.Count == _003CmarkInfo_003E5__3.MaxCount;
					if (_003CisSelfCore_003E5__5 && _003CbattleView_003E5__8 != null)
					{
						val5 = _003CbattleView_003E5__8.FinishTrialMarkAsync(_003Cdata_003E5__2, _003CallStarsActive_003E5__10, cancellationToken);
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_05a5;
					}
					goto IL_05ac;
					IL_05ac:
					if (_003CallStarsActive_003E5__10)
					{
						val5 = _003CcoreView_003E5__7.PlayIconChangeAnimAsync(cancellationToken);
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_061d;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003CmarkInfo_003E5__3 = null;
				_003Cview_003E5__6 = null;
				_003CcoreView_003E5__7 = null;
				_003CbattleView_003E5__8 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
			_003CmarkInfo_003E5__3 = null;
			_003Cview_003E5__6 = null;
			_003CcoreView_003E5__7 = null;
			_003CbattleView_003E5__8 = null;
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

	internal DiceGameUpdateBadgeMarkAction(DiceGameMatchActionMsg action)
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
}
