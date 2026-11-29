using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffProgress : UiPanelBase
{
	private class EComponent
	{
		public const int CountText = 0;

		public const int ProgressSprite = 1;

		public const int BuffLayout = 2;

		public const int UpwardBuffTemplateItem = 3;

		public const int DownwardBuffTemplateItem = 4;

		public const int BuffIntroduceItem = 5;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshByCustomData_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass13_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshByCustomDataAsync(obj.data);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshByCustomData_003Eb__0_003Ed>(ref val2, ref this);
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

		public MowingBuffProgress _003C_003E4__this;

		public IMowingBuffProgressData data;

		[AsyncStateMachine(typeof(_003C_003CRefreshByCustomData_003Eb__0_003Ed))]
		internal UniTask _003CRefreshByCustomData_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshByCustomData_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshByCustomData_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuffItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int index;

		public MowingBuffProgress _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffProgress mowingBuffProgress = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					int name = ((index % 2 == 0) ? 3 : 4);
					UUIItem val = LguiUtil.Instance.CopyItem(mowingBuffProgress.GetItem(name), (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)mowingBuffProgress.GetHorizontalLayout(2)).RootUIComp));
					MowingBuffUnit mowingBuffUnit = new MowingBuffUnit();
					if (index >= mowingBuffProgress.BuffUnitList.Count)
					{
						mowingBuffProgress.BuffUnitList.Add(mowingBuffUnit);
					}
					else
					{
						mowingBuffProgress.BuffUnitList[index] = mowingBuffUnit;
					}
					UniTask val2 = mowingBuffUnit.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuffItem_003Ed__12>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffProgress _003C_003E4__this;

		private MowingBuffIntroduce _003CtempIntroduce_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffProgress mowingBuffProgress = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtempIntroduce_003E5__2 = new MowingBuffIntroduce();
					UniTask val = _003CtempIntroduce_003E5__2.CreateThenShowByActorAsync(((UActorComponent)mowingBuffProgress.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				mowingBuffProgress.BuffIntroduce = _003CtempIntroduce_003E5__2;
				UUIItem? item = mowingBuffProgress.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = mowingBuffProgress.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				mowingBuffProgress.Player = new UiSequencePlayer(mowingBuffProgress.RootItem);
				mowingBuffProgress.Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(mowingBuffProgress.PlayFillAmount));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtempIntroduce_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtempIntroduce_003E5__2 = null;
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
	private struct _003CPlayProgressTween_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffProgress _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffProgress mowingBuffProgress = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				if (mowingBuffProgress.NeedPlayTween)
				{
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					mowingBuffProgress.CheckKillTweener();
					mowingBuffProgress.Tweener = ULTweenBPLibrary.FloatTo((UObject)(object)mowingBuffProgress.RootItem, mowingBuffProgress.Delegate, mowingBuffProgress.FromProgress, mowingBuffProgress.ToProgress, 0.2f, 0f, (LTweenEase)5);
					ULTweener? tweener = mowingBuffProgress.Tweener;
					if (tweener != null)
					{
						tweener.OnCompleteCallBack.Bind((Action)(() =>
						{
							customPromise.SetResult(true);
						}));
					}
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayProgressTween_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				goto end_IL_000e;
				IL_00e2:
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
	private struct _003CPlayStartSequenceAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffProgress _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffProgress mowingBuffProgress = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = mowingBuffProgress.Player.LitePlayAsync("Start", blockClick: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayStartSequenceAsync_003Ed__15>(ref val, ref this);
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
	private struct _003CRefreshByCustomDataAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingBuffProgress _003C_003E4__this;

		public IMowingBuffProgressData data;

		private IMowingBuffUnitData[] _003CbuffDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingBuffProgress mowingBuffProgress = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LguiUtil.Instance.SetLocalTextNew(mowingBuffProgress.GetText(0), data.CountTextId, data.CountTextArgs);
					_003CbuffDataList_003E5__2 = data.SuperBuffList;
					if (mowingBuffProgress.BuffUnitList.Count >= _003CbuffDataList_003E5__2.Length)
					{
						goto IL_00fe;
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = mowingBuffProgress.BuffUnitList.Count; i < _003CbuffDataList_003E5__2.Length; i++)
					{
						list.Add(mowingBuffProgress.CreateBuffItem(i));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByCustomDataAsync_003Ed__14>(ref val2, ref this);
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
				goto IL_00fe;
				IL_00fe:
				for (int j = 0; j < mowingBuffProgress.BuffUnitList.Count; j++)
				{
					MowingBuffUnit mowingBuffUnit = mowingBuffProgress.BuffUnitList[j];
					if (j < _003CbuffDataList_003E5__2.Length)
					{
						mowingBuffUnit.RefreshByCustomData(_003CbuffDataList_003E5__2[j]);
					}
					else
					{
						mowingBuffUnit.SetUiActive(visibility: false);
					}
				}
				mowingBuffProgress.BuffIntroduce.RefreshByCustomData(data.IntroduceData);
				MowingRiskModel instance = MowingRiskModel.Instance;
				int progressPanelBasicBuffCountRecord = instance.GetProgressPanelBasicBuffCountRecord();
				int curBasicBuffCount = data.CurBasicBuffCount;
				if (progressPanelBasicBuffCountRecord == curBasicBuffCount)
				{
					mowingBuffProgress.NeedPlayTween = false;
					mowingBuffProgress.GetSprite(1).SetFillAmount(data.ProgressPercentage);
				}
				else
				{
					instance.RecordProgressPanelBasicBuffCount(curBasicBuffCount);
					float progressOverallPercentage = instance.GetProgressOverallPercentage(data.ArtifactId, progressPanelBasicBuffCountRecord);
					float progressPercentage = data.ProgressPercentage;
					if (MathUtils.Instance.IsNearlyEqual((double)progressOverallPercentage, (double)progressPercentage, (double?)null))
					{
						mowingBuffProgress.NeedPlayTween = false;
						mowingBuffProgress.GetSprite(1).SetFillAmount(data.ProgressPercentage);
					}
					else
					{
						mowingBuffProgress.CheckKillTweener();
						mowingBuffProgress.GetSprite(1).SetFillAmount(progressOverallPercentage);
						mowingBuffProgress.NeedPlayTween = true;
						mowingBuffProgress.FromProgress = progressOverallPercentage;
						mowingBuffProgress.ToProgress = progressPercentage;
						mowingBuffProgress.BuffNodeTweenDataQueue.Clear();
						for (int k = 0; k < _003CbuffDataList_003E5__2.Length; k++)
						{
							int thresholdCount = _003CbuffDataList_003E5__2[k].ThresholdCount;
							if (progressPanelBasicBuffCountRecord < thresholdCount && curBasicBuffCount >= thresholdCount)
							{
								float progressOverallPercentage2 = instance.GetProgressOverallPercentage(data.ArtifactId, thresholdCount);
								MowingBuffUnit mowingBuffUnit2 = mowingBuffProgress.BuffUnitList[k];
								BuffNodeTweenData buffNodeTweenData = new BuffNodeTweenData(progressOverallPercentage2, mowingBuffUnit2);
								mowingBuffUnit2.UpdateUnlockState(isUnlock: false);
								mowingBuffProgress.BuffNodeTweenDataQueue.Push(buffNodeTweenData);
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbuffDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbuffDataList_003E5__2 = null;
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

	private readonly List<MowingBuffUnit> BuffUnitList = new List<MowingBuffUnit>();

	private MowingBuffIntroduce BuffIntroduce;

	private UiSequencePlayer Player;

	protected FLTweenFloatSetterDynamic? Delegate;

	protected ULTweener? Tweener;

	private bool NeedPlayTween;

	private float FromProgress;

	private float ToProgress;

	private readonly Queue<BuffNodeTweenData> BuffNodeTweenDataQueue = new Queue<BuffNodeTweenData>(4);

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBuffItem_003Ed__12))]
	private UniTask CreateBuffItem(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuffItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuffItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshByCustomData(IMowingBuffProgressData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.data = data;
		UiAsyncTask task = new UiAsyncTask("MowingBuffProgress.RefreshByCustomDataAsync", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass13_0._003C_003CRefreshByCustomData_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass13_0._003C_003CRefreshByCustomData_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass13_0._003C_003CRefreshByCustomData_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshByCustomDataAsync_003Ed__14))]
	public UniTask RefreshByCustomDataAsync(IMowingBuffProgressData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByCustomDataAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByCustomDataAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequenceAsync_003Ed__15))]
	public UniTask PlayStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequenceAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequenceAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayProgressTween_003Ed__16))]
	public UniTask PlayProgressTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayProgressTween_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayProgressTween_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayFillAmount(float value)
	{
		GetSprite(1).SetFillAmount(value);
		if (BuffNodeTweenDataQueue.Size != 0)
		{
			BuffNodeTweenData front = BuffNodeTweenDataQueue.Front;
			if (front != null && value >= front.Percentage)
			{
				front.BuffNodeItem.PlayUnlockSequence();
				BuffNodeTweenDataQueue.Pop();
			}
		}
	}

	private void CheckKillTweener()
	{
		if (Tweener != null && ((UnrealObject)Tweener).IsValid())
		{
			Tweener.Kill(false);
		}
		Tweener = null;
	}

	protected override void OnBeforeDestroy()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayFillAmount));
		CheckKillTweener();
	}
}
