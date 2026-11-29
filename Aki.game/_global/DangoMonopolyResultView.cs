using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoMonopolyResultView : DangoMonopolyViewBase
{
	private enum EChildType
	{
		BtnClose,
		LoopScrollRoundList,
		ItemRound,
		ItemRight,
		TxtTitle,
		TxtDesc,
		GridLayoutRewardList,
		ItemReward,
		TxtTips,
		BtnEmpty,
		ItemRewardEmpty,
		TxtEmptyTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnClickClose_003Eb__46_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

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
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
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
				dangoMonopolyResultView.CloseMe();
				if (dangoMonopolyResultView.OpenParam?.ClosePromise != null)
				{
					UniTask promise = dangoMonopolyResultView.OpenParam.ClosePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickClose_003Eb__46_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyDangoActor_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private Awaiter<List<TsUiSceneDangoActor>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			try
			{
				Awaiter<List<TsUiSceneDangoActor>> val;
				if (num != 0)
				{
					if (dangoMonopolyResultView.DangoActorPromise == null)
					{
						goto IL_007d;
					}
					val = dangoMonopolyResultView.DangoActorPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CDestroyDangoActor_003Ed__62>(ref val, ref this);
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
				goto IL_007d;
				IL_007d:
				Dictionary<int, List<TsUiSceneDangoActor>>.Enumerator enumerator = dangoMonopolyResultView.DangoActorListMap.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						List<TsUiSceneDangoActor>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								TsUiSceneDangoActor current = enumerator2.Current;
								UiSceneManager.Instance.DestroyDangoActor(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				dangoMonopolyResultView.ShowDangoActorList.Clear();
				dangoMonopolyResultView.LastDangoActorList.Clear();
				dangoMonopolyResultView.DangoActorListMap.Clear();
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
	private struct _003CGetShowDangoActorList_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<TsUiSceneDangoActor>> _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private int _003CshowId_003E5__2;

		private UniTaskCompletionSource<List<TsUiSceneDangoActor>> _003CdangoActorPromise_003E5__3;

		private Awaiter<List<TsUiSceneDangoActor>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			List<TsUiSceneDangoActor> showDangoActorList;
			try
			{
				Awaiter<List<TsUiSceneDangoActor>> val;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_0152;
					}
					if (dangoMonopolyResultView.DangoActorPromise == null)
					{
						goto IL_0088;
					}
					val = dangoMonopolyResultView.DangoActorPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CGetShowDangoActorList_003Ed__55>(ref val, ref this);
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
				goto IL_0088;
				IL_0088:
				dangoMonopolyResultView.LastDangoActorList = dangoMonopolyResultView.ShowDangoActorList;
				_003CshowId_003E5__2 = dangoMonopolyResultView.ShowChangeId;
				List<IRacingBetsDangoActorData> list = default;
				if (!dangoMonopolyResultView.DangoActorListMap.TryGetValue(_003CshowId_003E5__2, out List<TsUiSceneDangoActor> value))
				{
					list = new List<IRacingBetsDangoActorData>();
					int[] showDangoIdList = dangoMonopolyResultView.ShowDangoIdList;
					foreach (int dangoId in showDangoIdList)
					{
						RacingBetsDangoActorData item = new RacingBetsDangoActorData
						{
							UiModelUseWay = EUiModelUseWay.Dango,
							DangoId = dangoId,
							Odds = 0,
							DangoPointCase = dangoMonopolyResultView.ShowCase,
							DangoCamera = "",
							DangoOffset = 0f
						};
						list.Add(item);
					}
					_003CdangoActorPromise_003E5__3 = new UniTaskCompletionSource<List<TsUiSceneDangoActor>>();
					dangoMonopolyResultView.DangoActorPromise = _003CdangoActorPromise_003E5__3;
					goto IL_0152;
				}
				dangoMonopolyResultView.ShowDangoActorList = value;
				showDangoActorList = dangoMonopolyResultView.ShowDangoActorList;
				goto end_IL_000e;
				IL_0152:
				try
				{
					if (num != 1)
					{
						val = UiSceneManager.Instance.LoadDangoActorList(list, (TsUiSceneDangoActor actor) =>
						{
							((AActor)actor).SetActorHiddenInGame(true);
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CGetShowDangoActorList_003Ed__55>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					List<TsUiSceneDangoActor> result = val.GetResult();
					dangoMonopolyResultView.ShowDangoActorList = result;
					_003CdangoActorPromise_003E5__3.TrySetResult(dangoMonopolyResultView.ShowDangoActorList);
				}
				catch (Exception ex)
				{
					_003CdangoActorPromise_003E5__3.TrySetException(ex);
					throw;
				}
				dangoMonopolyResultView.DangoActorListMap[_003CshowId_003E5__2] = dangoMonopolyResultView.ShowDangoActorList;
				dangoMonopolyResultView.UpdateDangoAttach();
				showDangoActorList = dangoMonopolyResultView.ShowDangoActorList;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdangoActorPromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdangoActorPromise_003E5__3 = null;
			_003C_003Et__builder.SetResult(showDangoActorList);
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
	private struct _003CInitCurve_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00de;
					}
					val = dangoMonopolyResultView.LoadCurveFloat("MonopolyDangoInCurve").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurve_003Ed__64>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				dangoMonopolyResultView.MoveInCurve = result;
				val = dangoMonopolyResultView.LoadCurveFloat("MonopolyDangoOutCurve").GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurve_003Ed__64>(ref val, ref this);
					return;
				}
				goto IL_00de;
				IL_00de:
				result = val.GetResult();
				dangoMonopolyResultView.MoveOutCurve = result;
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
	private struct _003CLoadCurveFloat_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string resId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath(resId), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveFloat_003Ed__65>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadDangoActorList_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (dangoMonopolyResultView.MoveDangoPromise == null || !dangoMonopolyResultView.MoveDangoPromise.IsPending)
				{
					val = dangoMonopolyResultView.MoveDangoActorList().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadDangoActorList_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				dangoMonopolyResultView.IsMovingChange = true;
				goto end_IL_000e;
				IL_0086:
				val.GetResult();
				CustomPromise? moveDangoPromise = dangoMonopolyResultView.MoveDangoPromise;
				if (moveDangoPromise != null)
				{
					moveDangoPromise.SetResult();
				}
				dangoMonopolyResultView.LogMovingProcessState("MoveProcessEnd");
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveDangoActorList_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private Awaiter<List<TsUiSceneDangoActor>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<List<TsUiSceneDangoActor>> val3;
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val4;
				switch (num)
				{
				default:
					dangoMonopolyResultView.LastChangeId = dangoMonopolyResultView.ShowChangeId;
					dangoMonopolyResultView.ShowChangeId = dangoMonopolyResultView.ShowBoardData?.Id ?? 0;
					dangoMonopolyResultView.MoveDangoPromise = new CustomPromise();
					dangoMonopolyResultView.UpdateShowDangoIdList();
					val3 = dangoMonopolyResultView.GetShowDangoActorList().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CMoveDangoActorList_003Ed__54>(ref val3, ref this);
						return;
					}
					goto IL_00ad;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a8;
					}
					IL_00ad:
					val3.GetResult();
					val4 = UniTask.WhenAll(new UniTask[2]
					{
						dangoMonopolyResultView.MoveOutLastDangoList(),
						dangoMonopolyResultView.MoveInShowDangoList()
					});
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoActorList_003Ed__54>(ref val2, ref this);
						return;
					}
					goto IL_012f;
					IL_01a8:
					val.GetResult();
					break;
					IL_012f:
					val2.GetResult();
					if (!dangoMonopolyResultView.IsMovingChange)
					{
						break;
					}
					dangoMonopolyResultView.IsMovingChange = false;
					dangoMonopolyResultView.LogMovingProcessState("移动结束,触发移动过程中的变更");
					val = dangoMonopolyResultView.MoveDangoActorList().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CMoveDangoActorList_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_01a8;
				}
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CMoveInShowDangoList_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				UniTask val2;
				if (dangoMonopolyResultView.ShowChangeId != dangoMonopolyResultView.LastChangeId)
				{
					val2 = TimerSystem.GameplayTimeInstance.Wait(20f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveInShowDangoList_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_00fb:
				val.GetResult();
				goto end_IL_000e;
				IL_008c:
				val.GetResult();
				dangoMonopolyResultView.MoveInStart();
				if (dangoMonopolyResultView.MoveInPromise != null)
				{
					val2 = dangoMonopolyResultView.MoveInPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveInShowDangoList_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_00fb;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveOutLastDangoList_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				UniTask val2;
				if (dangoMonopolyResultView.LastChangeId != 0 && dangoMonopolyResultView.LastChangeId != dangoMonopolyResultView.ShowChangeId)
				{
					dangoMonopolyResultView.ReturnStand(dangoMonopolyResultView.LastDangoActorList, "MoveOutStart");
					val2 = TimerSystem.GameplayTimeInstance.Wait(20f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveOutLastDangoList_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				}
				goto end_IL_000e;
				IL_00a5:
				val.GetResult();
				dangoMonopolyResultView.MoveOutStart();
				if (dangoMonopolyResultView.MoveOutPromise != null)
				{
					val2 = dangoMonopolyResultView.MoveOutPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveOutLastDangoList_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_0114;
				}
				goto end_IL_000e;
				IL_0114:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyResultView _003C_003E4__this;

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
			DangoMonopolyResultView dangoMonopolyResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoMonopolyResultView.InitDataParam();
					UniTask val = ((UiPanelBase)dangoMonopolyResultView).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val2, ref this);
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
				UUILoopScrollViewComponent? loopScrollViewComponent = dangoMonopolyResultView.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)dangoMonopolyResultView.GetItem(2)).GetOwner();
				dangoMonopolyResultView.RoundScrollView = new LoopScrollView<DangoMonopolyResultRoundItem, DangoMonopolyBoardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), dangoMonopolyResultView.CreateRoundItem, isAsync: true);
				UUIGridLayout? gridLayout = dangoMonopolyResultView.GetGridLayout(6);
				Func<RewardSmallItemGrid> gridProxyCreateFunction = dangoMonopolyResultView.CreateRewardItem;
				AActor owner2 = ((UActorComponent)dangoMonopolyResultView.GetItem(7)).GetOwner();
				dangoMonopolyResultView.RewardScrollView = new GenericLayout<RewardSmallItemGrid, RewardItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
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

	public LoopScrollView<DangoMonopolyResultRoundItem, DangoMonopolyBoardData>? RoundScrollView;

	public GenericLayout<RewardSmallItemGrid, RewardItemData>? RewardScrollView;

	public DangoMonopolyBoardData? ShowBoardData;

	public DangoMonopolyBoardData? LastBoardData;

	public List<TsUiSceneDangoActor> ShowDangoActorList = new List<TsUiSceneDangoActor>();

	public List<TsUiSceneDangoActor> LastDangoActorList = new List<TsUiSceneDangoActor>();

	public Dictionary<int, List<TsUiSceneDangoActor>> DangoActorListMap = new Dictionary<int, List<TsUiSceneDangoActor>>();

	public UniTaskCompletionSource<List<TsUiSceneDangoActor>>? DangoActorPromise;

	public int[] ShowDangoIdList;

	public CustomPromise? MoveDangoPromise;

	public readonly float MoveInTime;

	public readonly float MoveOutTime;

	public readonly float MoveOutDelayTime;

	public readonly float MoveChangeCheckTime;

	public UCurveFloat? MoveInCurve;

	public UCurveFloat? MoveOutCurve;

	public FVectorDouble TempVec = new FVectorDouble(0.0);

	public FVectorDouble ShowVec = new FVectorDouble(0.0);

	public readonly string ShowCase = "DangoMonopolyCase";

	public bool IsMovingIn;

	public bool IsMovingOut;

	public bool IsMoveChangeCheck;

	public float MoveInDelta;

	public float MoveOutDelta;

	public float MoveOutDelayDelta;

	public float MoveChangeCheckDelta;

	public CustomPromise? MoveInPromise;

	public CustomPromise? MoveOutPromise;

	public bool ShowLog;

	public int LastChangeId;

	public int ShowChangeId;

	public bool IsMovingChange;

	public new DangoMonopolyResultViewParams? OpenParam => base.OpenParam as DangoMonopolyResultViewParams;

	public DangoMonopolyResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		MoveInTime = ActivityDangoMonopolyConfig.Instance.GetDangoMoveInTime();
		MoveOutTime = ActivityDangoMonopolyConfig.Instance.GetDangoMoveOutTime();
		MoveOutDelayTime = ActivityDangoMonopolyConfig.Instance.GetDangoMoveOutDelayTime();
		MoveChangeCheckTime = ActivityDangoMonopolyConfig.Instance.GetDangoChangeCheckTime();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIGridLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickClose)) };
	}

	private void InitDataParam()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DangoMonopolyEnterNextRound, (Action)EventEnterNextRound);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DangoMonopolyEnterNextRound, (Action)EventEnterNextRound);
	}

	private void EventEnterNextRound()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ActivityData.UpdateBoardGridUiInfoShow(isShow: false));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__41))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UpdateMoveParam();
		UniTaskExtensions.Forget(ActivityData.UpdateBoardGridUiInfoShow(isShow: false));
		UniTaskExtensions.Forget(InitCurve());
		UpdateData();
	}

	protected override void OnBeforeShow()
	{
		if (OpenParam?.ShowPromise != null && OpenParam.ShowPromise.IsPending)
		{
			OpenParam.ShowPromise.SetResult();
		}
	}

	protected override void OnAfterShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ActivityData.UpdateBoardGridUiInfoShow(isShow: true));
		UniTaskExtensions.Forget(DestroyDangoActor());
		DangoMonopolyResultViewParams? openParam = OpenParam;
		if (openParam != null)
		{
			CustomPromise? closePromise = openParam.ClosePromise;
			if (closePromise != null)
			{
				closePromise.SetResult();
			}
		}
	}

	private void OnClickClose()
	{
		if (ActivityData.IsShowRoundWelcome(isUpdate: false))
		{
			CloseMe();
			return;
		}
		ActivityData.OpenViewDangoMonopolyTransition([AsyncStateMachine(typeof(_003C_003COnClickClose_003Eb__46_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickClose_003Eb__46_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickClose_003Eb__46_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private DangoMonopolyResultRoundItem CreateRoundItem()
	{
		return new DangoMonopolyResultRoundItem
		{
			ClickCallBack = OnClickRoundItem
		};
	}

	private void OnClickRoundItem(DangoMonopolyBoardData data)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		LastBoardData = ShowBoardData;
		ShowBoardData = data;
		bool flag = ShowBoardData.IsFinish();
		List<RewardItemData> data2 = (flag ? ShowBoardData.GetAllGridRewardItemList() : new List<RewardItemData>());
		RewardScrollView?.RefreshByData(data2);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText text = GetText(4);
			string finishTitle = ShowBoardData.FinishTitle;
			LguiUtil.Instance.SetLocalTextNew(text, finishTitle, new _003C_003Ez__ReadOnlySingleElementList<object>(data.GetPosition()));
			UUIText text2 = GetText(5);
			string finishDesc = ShowBoardData.FinishDesc;
			List<IDangoMonopolyRoundBuffData> dangoBuffShowList = ShowBoardData.GetDangoBuffShowList();
			List<string> list = new List<string>();
			foreach (IDangoMonopolyRoundBuffData item6 in dangoBuffShowList)
			{
				list.Add(item6.DangoName);
			}
			List<string> list2 = new List<string>();
			foreach (string item7 in list)
			{
				string item3 = ConfigMultiTextLang.GetLocalTextNew(item7, (string)null) ?? item7;
				list2.Add(item3);
			}
			string item4 = ShowBoardData.RecordRollDiceTimes.ToString();
			string item5 = ShowBoardData.GetRecordTriggerBuffTotalTimes().ToString();
			List<object> list3 = new List<object>();
			foreach (string item8 in list2)
			{
				list3.Add(item8);
			}
			list3.Add(item4);
			list3.Add(item5);
			LguiUtil.Instance.SetLocalTextNew(text2, finishDesc, list3.ToArray());
		}
		else
		{
			UUIText? text3 = GetText(11);
			if (text3 != null)
			{
				text3.ShowTextNew(GetEmptyTipsKey());
			}
		}
		if (LastBoardData == ShowBoardData)
		{
			UniTaskExtensions.Forget(LoadDangoActorList());
		}
		else
		{
			IsMoveChangeCheck = true;
			MoveChangeCheckDelta = 0f;
		}
		if (IsShow)
		{
			PlaySequence("Switch");
		}
	}

	private string GetEmptyTipsKey()
	{
		DangoMonopolyBoardData? showBoardData = ShowBoardData;
		if (showBoardData != null && showBoardData.IsRunning())
		{
			DangoMonopolyBoardData? showBoardData2 = ShowBoardData;
			if (showBoardData2 != null && showBoardData2.IsLock())
			{
				return "DangoMonopoly_title_17";
			}
			return "DangoMonopoly_title_12";
		}
		return "DangoMonopoly_title_13";
	}

	private RewardSmallItemGrid CreateRewardItem()
	{
		RewardSmallItemGrid rewardSmallItemGrid = new RewardSmallItemGrid();
		rewardSmallItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		rewardSmallItemGrid.BindOnExtendToggleClicked(OnClickedRewardItem);
		return rewardSmallItemGrid;
	}

	private void OnClickedRewardItem(MediumItemGridExtendCallback info)
	{
		int itemId = (info.Data as RewardItemData)?.ConfigId ?? 0;
		ItemController.Instance.OpenItemTipsByItemId(itemId);
	}

	public void UpdateData()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		int key = OpenParam?.BoardId ?? 1;
		if (!ActivityData.BoardMap.TryGetValue(key, out DangoMonopolyBoardData value))
		{
			value = null;
		}
		ShowBoardData = value;
		List<DangoMonopolyBoardData> data = ActivityData.BoardList ?? new List<DangoMonopolyBoardData>();
		RoundScrollView?.RefreshByData(data, keepContentPosition: false, () =>
		{
			RoundScrollView?.DeselectCurrentGridProxy();
			int gridIndex = ShowBoardData?.Index ?? 0;
			RoundScrollView?.ScrollToGridIndex(gridIndex);
			RoundScrollView?.SelectGridProxy(gridIndex);
		});
		DangoMonopolyResultViewParams? openParam = OpenParam;
		bool uIActive = openParam != null && openParam.ShowType == EDangoMonopolyResultType.Record;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadDangoActorList_003Ed__53))]
	public UniTask LoadDangoActorList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDangoActorList_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDangoActorList_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveDangoActorList_003Ed__54))]
	public UniTask<bool> MoveDangoActorList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveDangoActorList_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveDangoActorList_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetShowDangoActorList_003Ed__55))]
	public UniTask<List<TsUiSceneDangoActor>> GetShowDangoActorList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetShowDangoActorList_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<TsUiSceneDangoActor>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetShowDangoActorList_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateShowDangoIdList()
	{
		int dangoId = ActivityData.GetDangoId();
		List<int> list = new List<int>();
		if (ShowBoardData != null)
		{
			foreach (IDangoMonopolyRoundBuffData dangoBuffShow in ShowBoardData.GetDangoBuffShowList())
			{
				list.Add(dangoBuffShow.DangoId);
			}
			list.Reverse();
		}
		list.Add(dangoId);
		ShowDangoIdList = list.ToArray();
	}

	public void UpdateDangoFadeIn(List<TsUiSceneDangoActor>? list = null)
	{
		foreach (TsUiSceneDangoActor item in list ?? ShowDangoActorList)
		{
			UiModelUtil.Instance.DangoFadeOut(item, null);
		}
	}

	public void UpdateDangoFadeOut(List<TsUiSceneDangoActor>? list = null)
	{
		foreach (TsUiSceneDangoActor item in list ?? LastDangoActorList)
		{
			UiModelUtil.Instance.DangoFadeIn(item, null);
		}
	}

	[AsyncStateMachine(typeof(_003CMoveOutLastDangoList_003Ed__59))]
	public UniTask MoveOutLastDangoList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveOutLastDangoList_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveOutLastDangoList_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveInShowDangoList_003Ed__60))]
	public UniTask MoveInShowDangoList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveInShowDangoList_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveInShowDangoList_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateDangoAttach()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		TempVec.Set(0.0, 0.0, 0.0);
		for (int i = 1; i < ShowDangoActorList.Count; i++)
		{
			TsUiSceneDangoActor tsUiSceneDangoActor = ShowDangoActorList[i];
			USkeletalMeshComponent val = (ShowDangoActorList[i - 1].Model?.CheckGetComponent<UiModelActorComponent>())?.MainMeshComponent;
			if (val != null)
			{
				TempVec.Z = DangoManager.Instance.GetDangoData(ShowDangoIdList[i - 1]).ModelHeight;
				EAttachmentRule val2 = (EAttachmentRule)2;
				FName val3 = new FName("Root");
				((AActor)tsUiSceneDangoActor).K2_AttachToComponent((USceneComponent)(object)val, val3, val2, val2, val2, false, true);
				FHitResult val4 = new FHitResult();
				((AActor)tsUiSceneDangoActor).D_K2_AddActorLocalOffset(TempVec, true, ref val4, false);
				((AActor)tsUiSceneDangoActor).SetActorHiddenInGame(false);
			}
		}
		if (ShowDangoActorList.Count > 0)
		{
			TsUiSceneDangoActor tsUiSceneDangoActor2 = ShowDangoActorList[0];
			int num = 1000;
			TempVec.Set((double)num, (double)num, (double)num);
			FHitResult val5 = new FHitResult();
			((AActor)tsUiSceneDangoActor2).D_K2_AddActorLocalOffset(TempVec, true, ref val5, false);
			((AActor)tsUiSceneDangoActor2).SetActorHiddenInGame(false);
		}
	}

	[AsyncStateMachine(typeof(_003CDestroyDangoActor_003Ed__62))]
	public UniTask DestroyDangoActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyDangoActor_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyDangoActor_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateMoveParam()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(ShowCase).Value, (ECollectActorType)1);
		if (actorWithTag != null)
		{
			FTransformDouble val = actorWithTag.D_GetTransform();
			FVectorDouble location = val.GetLocation();
			ShowVec.Set(location.X, location.Y, location.Z);
		}
	}

	[AsyncStateMachine(typeof(_003CInitCurve_003Ed__64))]
	public UniTask InitCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurve_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurve_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCurveFloat_003Ed__65))]
	public UniTask<UCurveFloat> LoadCurveFloat(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveFloat_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveFloat_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public float GetTotalDistance(UCurveFloat? curve)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (curve == null)
		{
			return 0f;
		}
		int num = curve.FloatCurve.Keys.Num();
		if (num > 0)
		{
			FRichCurveKey val = curve.FloatCurve.Keys.Get(num - 1);
			return val.Time;
		}
		return 0f;
	}

	public float GetTotalHeight(UCurveFloat? curve)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (curve == null)
		{
			return 0f;
		}
		if (curve.FloatCurve.Keys.Num() > 1)
		{
			FRichCurveKey val = curve.FloatCurve.Keys.Get(1);
			return val.Value;
		}
		return 0f;
	}

	private void SetDangoMoveProgress(float percent, bool isIn, UCurveFloat? curve, List<TsUiSceneDangoActor> list)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		float num = MathUtils.Instance.Clamp(percent, 0f, 1f);
		float totalDistance = GetTotalDistance(curve);
		float num2 = (isIn ? (1f - num) : num);
		float num3 = totalDistance * num2;
		float num4 = ((curve != null) ? curve.GetFloatValue(num3) : 0f);
		float num5 = (isIn ? num3 : (0f - num3));
		if (list.Count > 0)
		{
			TsUiSceneDangoActor tsUiSceneDangoActor = list[0];
			TempVec.Set(ShowVec.X, (double)num5 + ShowVec.Y, (double)num4 + ShowVec.Z);
			FHitResult val = new FHitResult();
			if (tsUiSceneDangoActor != null)
			{
				((AActor)tsUiSceneDangoActor).D_K2_SetActorLocation(TempVec, true, ref val, false);
			}
		}
		if (ShowLog)
		{
			_ = $"Percent: {num2}";
		}
	}

	public void SetDangoMoveInProgress(float percent)
	{
		SetDangoMoveProgress(percent, isIn: true, MoveInCurve, ShowDangoActorList);
	}

	public void SetDangoMoveOutProgress(float percent)
	{
		SetDangoMoveProgress(percent, isIn: false, MoveOutCurve, LastDangoActorList);
	}

	protected override void OnBeforeShowImplementImplement()
	{
		UiManager.Instance.AddTickView(this);
	}

	protected override void OnAfterHideImplementImplement()
	{
		UiManager.Instance.RemoveTickView(this);
		MoveInEnd();
		MoveOutEnd();
	}

	protected override void OnTick(float delta)
	{
		UpdateMoveInTick(delta);
		UpdateMoveOutTick(delta);
		UpdateMoveChangeCheckTick(delta);
	}

	protected void OnAfterTick()
	{
	}

	public bool MoveInStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		if (IsMovingIn)
		{
			return false;
		}
		IsMovingIn = true;
		MoveInDelta = 0f;
		MoveInPromise = new CustomPromise();
		SetActorListHidden(hide: false, ShowDangoActorList);
		PlayJumpAni(ShowDangoActorList, MoveInCurve);
		return true;
	}

	public bool MoveOutStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (IsMovingOut)
		{
			return false;
		}
		IsMovingOut = true;
		MoveOutDelta = 0f;
		MoveOutDelayDelta = 0f;
		MoveOutPromise = new CustomPromise();
		SetDangoMoveOutProgress(0f);
		SetActorListHidden(hide: false, LastDangoActorList);
		PlayJumpAni(LastDangoActorList, MoveOutCurve);
		return true;
	}

	public bool MoveInEnd()
	{
		if (!IsMovingIn)
		{
			return false;
		}
		ResetMoveInRecord();
		return true;
	}

	public bool MoveOutEnd()
	{
		if (!IsMovingOut)
		{
			return false;
		}
		ReturnStand(LastDangoActorList, "MoveOutEnd");
		SetActorListHidden(hide: true, LastDangoActorList);
		ResetMoveOutRecord();
		return true;
	}

	public bool UpdateMoveInTick(float delta)
	{
		if (!IsMovingIn)
		{
			return false;
		}
		if (MoveInDelta >= MoveInTime)
		{
			MoveInEnd();
			return true;
		}
		MoveInDelta += delta;
		float dangoMoveInProgress = MoveInDelta / MoveInTime;
		SetDangoMoveInProgress(dangoMoveInProgress);
		return true;
	}

	public bool UpdateMoveOutTick(float delta)
	{
		if (!IsMovingOut)
		{
			return false;
		}
		if (UpdateMoveOutDelayTick(delta))
		{
			return true;
		}
		if (MoveOutDelta >= MoveOutTime)
		{
			MoveOutEnd();
			return true;
		}
		MoveOutDelta += delta;
		float dangoMoveOutProgress = MoveOutDelta / MoveOutTime;
		SetDangoMoveOutProgress(dangoMoveOutProgress);
		return true;
	}

	public bool UpdateMoveOutDelayTick(float delta)
	{
		if (!IsMovingOut)
		{
			return false;
		}
		if (MoveOutDelayDelta >= MoveOutDelayTime)
		{
			return false;
		}
		MoveOutDelayDelta += delta;
		return true;
	}

	public void ResetMoveInRecord()
	{
		IsMovingIn = false;
		MoveInDelta = 0f;
		CustomPromise? moveInPromise = MoveInPromise;
		if (moveInPromise != null)
		{
			moveInPromise.SetResult();
		}
	}

	public void ResetMoveOutRecord()
	{
		IsMovingOut = false;
		MoveOutDelta = 0f;
		MoveOutDelayDelta = 0f;
		CustomPromise? moveOutPromise = MoveOutPromise;
		if (moveOutPromise != null)
		{
			moveOutPromise.SetResult();
		}
	}

	public void SetActorListHidden(bool hide, List<TsUiSceneDangoActor> list)
	{
		foreach (TsUiSceneDangoActor item in list)
		{
			((AActor)item).SetActorHiddenInGame(hide);
		}
	}

	public bool UpdateMoveChangeCheckTick(float delta)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMoveChangeCheck)
		{
			return false;
		}
		if (MoveChangeCheckDelta >= MoveChangeCheckTime)
		{
			IsMoveChangeCheck = false;
			MoveChangeCheckDelta = 0f;
			UniTaskExtensions.Forget(LoadDangoActorList());
			return true;
		}
		MoveChangeCheckDelta += delta;
		return true;
	}

	public void PlayJumpAni(List<TsUiSceneDangoActor> list, UCurveFloat? curve)
	{
		float totalDistance = GetTotalDistance(curve);
		float totalHeight = GetTotalHeight(curve);
		PlayJumpAniParam(list, totalDistance, totalHeight);
	}

	public void PlayJumpAniParam(List<TsUiSceneDangoActor> list, float dis = 0f, float height = 0f)
	{
		foreach (TsUiSceneDangoActor item in list)
		{
			item.SetState(EDangoState.MoveJump, dis, height);
		}
	}

	public void ReturnStand(List<TsUiSceneDangoActor> list, string title = "")
	{
		foreach (TsUiSceneDangoActor item in list)
		{
			item.GetStateMachine()?.GetDangoBp()?.ReturnStand();
		}
	}

	[Conditional("DEBUG")]
	public void LogDangoAniState(TsUiSceneDangoActor actor, string title = "")
	{
	}

	[Conditional("DEBUG")]
	public void LogMoveIn(string title)
	{
	}

	[Conditional("DEBUG")]
	public void LogMoveOut(string title)
	{
	}

	[Conditional("DEBUG")]
	public void LogMoveChangeCheck(string title)
	{
	}

	public void LogInfo()
	{
		string title = "Sum";
		LogMovingProcessState(title);
	}

	public void LogMovingProcessState(string title)
	{
	}
}
