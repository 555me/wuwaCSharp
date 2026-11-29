using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestReviewNodeItem : GridProxyAbstract<QuestReviewNodeParam>
{
	private class ENodeComponentDefine
	{
		public const int ItemSelf = 0;

		public const int ItemNormal = 1;

		public const int ItemDestroy = 2;

		public const int ItemStar = 3;

		public const int ItemStarDestroy = 4;

		public const int ItemRedDot = 5;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public QuestReviewNodeItem _003C_003E4__this;

		public QuestReviewLineData lineData;

		internal void _003CPlayFirstLineDestroyAnim_003Eb__0(float _)
		{
			_003C_003E4__this.ItemDestroy?.SetUiActive(visibility: true);
			_003C_003E4__this.SeqPlayer?.PlayLevelSequenceByName(lineData.DestroySeqName);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public QuestReviewNodeItem _003C_003E4__this;

		public QuestReviewLineData lineData;

		internal void _003CPlayFirstLineStarAnim_003Eb__0(float _)
		{
			_003C_003E4__this.ItemStarDestroy?.SetUiActive(!lineData.IsFusionLine);
			_003C_003E4__this.SeqPlayer?.PlayLevelSequenceByName("NotFlameA");
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestReviewNodeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestReviewNodeItem questReviewNodeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questReviewNodeItem.SeqPlayer = new LevelSequencePlayer(questReviewNodeItem.GetRootItem());
					questReviewNodeItem.ItemNormal = new QuestReviewNodeNormalItem(questReviewNodeItem.GetItem(5));
					questReviewNodeItem.ItemDestroy = new QuestReviewNodeDestroyItem();
					questReviewNodeItem.ItemStar = new QuestReviewNodeStarItem();
					questReviewNodeItem.ItemStarDestroy = new QuestReviewNodeStarDestroyItem();
					List<UniTask> list = new List<UniTask>();
					AActor owner = ((UActorComponent)questReviewNodeItem.GetItem(1)).GetOwner();
					list.Add(questReviewNodeItem.ItemNormal.CreateByActorAsync(owner));
					AActor owner2 = ((UActorComponent)questReviewNodeItem.GetItem(2)).GetOwner();
					list.Add(questReviewNodeItem.ItemDestroy.CreateByActorAsync(owner2));
					AActor owner3 = ((UActorComponent)questReviewNodeItem.GetItem(3)).GetOwner();
					list.Add(questReviewNodeItem.ItemStar.CreateByActorAsync(owner3));
					AActor owner4 = ((UActorComponent)questReviewNodeItem.GetItem(4)).GetOwner();
					list.Add(questReviewNodeItem.ItemStarDestroy.CreateByActorAsync(owner4));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				questReviewNodeItem.ItemNormal.SetSeqPlayer(questReviewNodeItem.SeqPlayer);
				questReviewNodeItem.ItemDestroy.SetSeqPlayer(questReviewNodeItem.SeqPlayer);
				questReviewNodeItem.ItemStar.SetSeqPlayer(questReviewNodeItem.SeqPlayer);
				questReviewNodeItem.ItemStarDestroy.SetSeqPlayer(questReviewNodeItem.SeqPlayer);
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
	private struct _003CPlayFirstLineDestroyAnim_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestReviewNodeItem _003C_003E4__this;

		public IQuestReviewNodeParam param;

		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

		private Awaiter<object> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Expected Obj, but got Unknown
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestReviewNodeItem questReviewNodeItem = _003C_003E4__this;
			try
			{
				Awaiter<object> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass22_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					questReviewNodeItem.ItemDestroy?.SetUiActive(visibility: false);
					questReviewNodeItem.ItemNormal?.SetUiActive(visibility: true);
					questReviewNodeItem.ItemNormal?.SetToggleInteractive(interactive: false);
					questReviewNodeItem.ItemNormal?.Refresh(param);
					_003C_003E8__1.lineData = QuestReviewModel.Instance.GetQuestReviewLineDataById(param.LineId);
					if (_003C_003E8__1.lineData.IsFusionLine)
					{
						questReviewNodeItem.SeqPlayer?.PlayLevelSequenceByName("Flame");
						questReviewNodeItem.SeqPlayer?.StopCurrentSequence();
						val2 = QuestReviewController.Instance.BurnFinishPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CPlayFirstLineDestroyAnim_003Ed__22>(ref val2, ref this);
							return;
						}
						goto IL_0153;
					}
					questReviewNodeItem.Timer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						_003C_003E8__1._003C_003E4__this.ItemDestroy?.SetUiActive(visibility: true);
						_003C_003E8__1._003C_003E4__this.SeqPlayer?.PlayLevelSequenceByName(_003C_003E8__1.lineData.DestroySeqName);
					}), (Stat)null, (string)null);
					break;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0153;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d1;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0259;
					}
					IL_01d1:
					val.GetResult();
					val3 = questReviewNodeItem.SeqPlayer.PlaySequenceAsync(_003C_003E8__1.lineData.DestroySeqName, new CustomPromise<bool>());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFirstLineDestroyAnim_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0259;
					IL_0153:
					val2.GetResult();
					val3 = TimerSystem.Instance.Wait((float)Math.Max(100 * param.SlotIndex, 20), (Stat)null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFirstLineDestroyAnim_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_01d1;
					IL_0259:
					val.GetResult();
					if (_003C_003E8__1.lineData.DisplayOrder == 4)
					{
						QuestReviewController.Instance.SetFusionFinish();
					}
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayFirstLineStarAnim_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestReviewNodeItem _003C_003E4__this;

		public IQuestReviewNodeParam param;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

		private Awaiter<object> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Expected Obj, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestReviewNodeItem questReviewNodeItem = _003C_003E4__this;
			try
			{
				Awaiter<object> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass23_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					questReviewNodeItem.ItemStarDestroy?.SetUiActive(visibility: false);
					questReviewNodeItem.ItemStar?.SetUiActive(visibility: true);
					questReviewNodeItem.ItemStar?.Refresh(param);
					_003C_003E8__1.lineData = QuestReviewModel.Instance.GetQuestReviewLineDataById(param.LineId);
					if (_003C_003E8__1.lineData.IsFusionLine)
					{
						val2 = QuestReviewController.Instance.BurnFinishPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CPlayFirstLineStarAnim_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_010c;
					}
					questReviewNodeItem.Timer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						_003C_003E8__1._003C_003E4__this.ItemStarDestroy?.SetUiActive(!_003C_003E8__1.lineData.IsFusionLine);
						_003C_003E8__1._003C_003E4__this.SeqPlayer?.PlayLevelSequenceByName("NotFlameA");
					}), (Stat)null, (string)null);
					break;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0179;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f6;
					}
					IL_010c:
					val2.GetResult();
					val3 = TimerSystem.Instance.Wait(20f, (Stat)null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFirstLineStarAnim_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0179;
					IL_0179:
					val.GetResult();
					val3 = TimerSystem.Instance.Wait((float)Math.Max(100 * param.SlotIndex, 20), (Stat)null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFirstLineStarAnim_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_01f6;
					IL_01f6:
					val.GetResult();
					questReviewNodeItem.ItemStarDestroy?.SetUiActive(!_003C_003E8__1.lineData.IsFusionLine);
					questReviewNodeItem.SeqPlayer?.PlayLevelSequenceByName("Unchange");
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private QuestReviewNodeNormalItem ItemNormal;

	private QuestReviewNodeDestroyItem ItemDestroy;

	private QuestReviewNodeStarItem ItemStar;

	private QuestReviewNodeStarDestroyItem ItemStarDestroy;

	private LevelSequencePlayer SeqPlayer;

	private TimerHandle TimerInternal;

	private QuestReviewNodeParam Param;

	private TimerHandle Timer
	{
		get
		{
			return TimerInternal;
		}
		set
		{
			if (TimerInternal != null && TimerSystem.Instance.Has(TimerInternal))
			{
				TimerSystem.Instance.Remove(TimerInternal);
			}
			TimerInternal = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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

	protected override void OnStart()
	{
		SeqPlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		EventSystem.Instance.Add(EEventName.OnQuestReviewMainViewBeforeHide, (Action)OnMainViewBeforeHide);
	}

	protected override void OnBeforeDestroy()
	{
		Timer = null;
		EventSystem.Instance.Remove(EEventName.OnQuestReviewMainViewBeforeHide, (Action)OnMainViewBeforeHide);
	}

	public override void Refresh(QuestReviewNodeParam param, bool isSelected, int gridIndex)
	{
		Param = param;
		if (param == null)
		{
			ItemNormal.SetUiActive(visibility: false);
			ItemDestroy.SetUiActive(visibility: false);
			ItemStar.SetUiActive(visibility: false);
			ItemStarDestroy.SetUiActive(visibility: false);
			GetRootItem().SetAlpha(0f);
			return;
		}
		ItemNormal.SetUiActive(ShouldShowNormal(param));
		ItemDestroy.SetUiActive(ShouldShowDestroy(param));
		ItemStar.SetUiActive(ShouldShowStar(param));
		ItemStarDestroy.SetUiActive(ShouldShowStarDestroy(param));
		if (param.ShouldHide)
		{
			GetRootItem().SetAlpha(0f);
			return;
		}
		GetRootItem().SetAlpha(1f);
		if (ShouldShowNormal(param))
		{
			SeqPlayer?.PlayLevelSequenceByName("Flame");
			SeqPlayer?.StopCurrentSequence();
			ItemNormal.Refresh(param);
		}
		if (ShouldShowDestroy(param))
		{
			ItemDestroy.Refresh(param);
		}
		if (ShouldShowStar(param))
		{
			ItemStar.Refresh(param);
		}
		if (ShouldShowStarDestroy(param))
		{
			ItemStarDestroy.Refresh(param);
		}
		HandleAnim(param);
	}

	private void HandleAnim(IQuestReviewNodeParam param)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		QuestReviewLineData questReviewLineDataById = QuestReviewModel.Instance.GetQuestReviewLineDataById(param.LineId);
		if (questReviewLineDataById != null && questReviewLineDataById.SkipAnim)
		{
			return;
		}
		if (ShouldShowNormal(param))
		{
			if (QuestReviewModel.Instance.IsFirstEntry())
			{
				PlayFirstEntryNodeAnim(param);
				QuestReviewNodeData? data = param.Data;
				if (data != null && data.IsFirstTimeShow)
				{
					param.Data.IsFirstTimeShow = false;
				}
				if (questReviewLineDataById != null && questReviewLineDataById.IsFirstTimeShow)
				{
					questReviewLineDataById.IsFirstTimeShow = false;
				}
				return;
			}
			if (questReviewLineDataById != null && questReviewLineDataById.IsShow && questReviewLineDataById != null && questReviewLineDataById.IsFirstTimeShow)
			{
				PlayFirstShowAnim(param);
				QuestReviewNodeData? data2 = param.Data;
				if (data2 != null && data2.IsFirstTimeShow)
				{
					param.Data.IsFirstTimeShow = false;
				}
			}
			QuestReviewNodeData? data3 = param.Data;
			if (data3 != null && data3.IsFirstTimeShow)
			{
				PlayFirstShowAnim(param);
				param.Data.IsFirstTimeShow = false;
			}
			else
			{
				SeqPlayer.PlayLevelSequenceByName("ActivateStart");
			}
		}
		else if (ShouldShowDestroy(param))
		{
			if (questReviewLineDataById != null && questReviewLineDataById.IsDestroy && questReviewLineDataById != null && questReviewLineDataById.IsFirstTimeDestroy)
			{
				PlayFirstLineDestroyAnim(param);
				QuestReviewNodeData? data4 = param.Data;
				if (data4 != null && data4.IsFirstTimeShow)
				{
					param.Data.IsFirstTimeShow = false;
				}
			}
			else
			{
				SeqPlayer.PlayLevelSequenceByName("ActivateStartC");
			}
		}
		else if (ShouldShowStar(param))
		{
			bool flag = param.LineId == 3200;
			bool flag2 = QuestReviewModel.Instance.HasQuestLineFused();
			if (flag && !flag2)
			{
				ItemStar?.SetUiActive(visibility: false);
				Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					ItemStar?.SetUiActive(visibility: true);
					SeqPlayer.PlayLevelSequenceByName("UnTrigger");
				}), 20f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				SeqPlayer.PlayLevelSequenceByName("NotStart");
			}
		}
		else
		{
			if (!ShouldShowStarDestroy(param))
			{
				return;
			}
			if (questReviewLineDataById != null && questReviewLineDataById.IsDestroy && questReviewLineDataById != null && questReviewLineDataById.IsFirstTimeDestroy)
			{
				PlayFirstLineStarAnim(param);
				QuestReviewNodeData? data5 = param.Data;
				if (data5 != null && data5.IsFirstTimeShow)
				{
					param.Data.IsFirstTimeShow = false;
				}
			}
			else
			{
				SeqPlayer.PlayLevelSequenceByName("NotStartB");
			}
		}
	}

	private bool ShouldShowNormal(IQuestReviewNodeParam param)
	{
		if (param == null)
		{
			return false;
		}
		QuestReviewNodeData predecessorNodeByNodeId = QuestReviewModel.Instance.GetPredecessorNodeByNodeId(param.Data?.Id ?? 0);
		if (param.Data != null && param.Data.State != EQuestReviewNodeState.Locked && !param.IsDestroy)
		{
			if (!param.Data.ShowOnceUnlock && predecessorNodeByNodeId != null)
			{
				if (predecessorNodeByNodeId == null)
				{
					return false;
				}
				return predecessorNodeByNodeId.State == EQuestReviewNodeState.Finished;
			}
			return true;
		}
		return false;
	}

	private bool ShouldShowDestroy(IQuestReviewNodeParam param)
	{
		if (param == null)
		{
			return false;
		}
		if (param.Data != null)
		{
			return param.IsDestroy;
		}
		return false;
	}

	private bool ShouldShowStar(IQuestReviewNodeParam param)
	{
		if (param == null)
		{
			return false;
		}
		QuestReviewNodeData predecessorNodeByNodeId = QuestReviewModel.Instance.GetPredecessorNodeByNodeId(param.Data?.Id ?? 0);
		if (param.Data == null || param.Data.State == EQuestReviewNodeState.Locked || (!param.Data.ShowOnceUnlock && predecessorNodeByNodeId != null && predecessorNodeByNodeId.State < EQuestReviewNodeState.Finished))
		{
			return !param.IsDestroy;
		}
		return false;
	}

	private bool ShouldShowStarDestroy(IQuestReviewNodeParam param)
	{
		if (param == null)
		{
			return false;
		}
		QuestReviewNodeData predecessorNodeByNodeId = QuestReviewModel.Instance.GetPredecessorNodeByNodeId(param.Data?.Id ?? 0);
		if (param.Data == null || param.Data.State == EQuestReviewNodeState.Locked || (!param.Data.ShowOnceUnlock && predecessorNodeByNodeId != null && predecessorNodeByNodeId.State < EQuestReviewNodeState.Finished))
		{
			return param.IsDestroy;
		}
		return false;
	}

	private void PlayFirstShowAnim(IQuestReviewNodeParam param)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		ItemNormal?.SetUiActive(visibility: false);
		ItemStar?.SetUiActive(visibility: true);
		ItemStar?.Refresh(param);
		SeqPlayer.PlayLevelSequenceByName("NotStart");
		QuestReviewLineData lineData = QuestReviewModel.Instance.GetQuestReviewLineDataById(param.LineId);
		Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ItemNormal?.SetUiActive(visibility: true);
			SeqPlayer?.PlayLevelSequenceByName(lineData.ShowSeqName);
		}), 20f, (Stat)null, (string)null, true, 1f);
	}

	private void PlayFirstEntryNodeAnim(IQuestReviewNodeParam param)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		ItemNormal?.SetUiActive(visibility: false);
		ItemStar?.SetUiActive(visibility: true);
		ItemStar?.Refresh(param);
		QuestReviewLineData lineData = QuestReviewModel.Instance.GetQuestReviewLineDataById(param.LineId);
		Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ItemNormal?.SetUiActive(visibility: true);
			SeqPlayer?.PlayLevelSequenceByName(lineData.NodeFirstActivateSeqName);
		}), 1800f, (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003CPlayFirstLineDestroyAnim_003Ed__22))]
	private UniTask PlayFirstLineDestroyAnim(IQuestReviewNodeParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFirstLineDestroyAnim_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFirstLineDestroyAnim_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFirstLineStarAnim_003Ed__23))]
	private UniTask PlayFirstLineStarAnim(IQuestReviewNodeParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFirstLineStarAnim_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFirstLineStarAnim_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMainViewBeforeHide()
	{
		string sequenceName = "ActivateClose";
		if (ShouldShowNormal(Param))
		{
			sequenceName = "ActivateClose";
		}
		else if (ShouldShowDestroy(Param))
		{
			sequenceName = "ActivateCloseC";
		}
		else if (ShouldShowStar(Param))
		{
			sequenceName = "NotClose";
		}
		else if (ShouldShowStarDestroy(Param))
		{
			sequenceName = "NotCloseB";
		}
		SeqPlayer?.PlayLevelSequenceByName(sequenceName);
	}

	private void OnSequenceEndEvent(string seqName)
	{
		if (((UnrealObject)GetRootActor()).IsValid())
		{
			if (seqName == "Flame")
			{
				ItemNormal?.SetUiActive(visibility: false);
				ItemNormal?.SetToggleInteractive(interactive: true);
				QuestReviewController.Instance.SetBurnFinish();
			}
			if (seqName == "Change")
			{
				ItemNormal?.SetUiActive(visibility: false);
				ItemNormal?.SetToggleInteractive(interactive: true);
			}
			if (seqName == "Trigger")
			{
				QuestReviewController.Instance.SetNewTabUnlockFinish();
			}
		}
	}
}
