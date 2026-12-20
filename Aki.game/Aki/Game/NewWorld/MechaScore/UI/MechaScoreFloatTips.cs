using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.NewWorld.MechaScore.UI;

public sealed class MechaScoreFloatTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private sealed class MergedItemState
	{
		public bool HasAppliedRealScore;

		public MechaScoreItem? VisibleItem;

		public int WindowScore;
	}

	private static class EComponent
	{
		public const int TotalScoreText = 0;

		public const int MultiplierBackground = 1;

		public const int MultiplierText = 2;

		public const int ScoreItemList = 3;

		public const int ScoreItemTemplate = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetItemAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MechaScoreItem> _003C_003Et__builder;

		public MechaScoreFloatTips _003C_003E4__this;

		private UUIItem _003CcopiedItem_003E5__2;

		private MechaScoreItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScoreFloatTips mechaScoreFloatTips = _003C_003E4__this;
			MechaScoreItem result;
			try
			{
				if (num == 0)
				{
					goto IL_005f;
				}
				Awaiter<bool> val;
				if (num == 1)
				{
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016a;
				}
				if (mechaScoreFloatTips.ItemPool.Count <= 0)
				{
					_003CcopiedItem_003E5__2 = LguiUtil.Instance.CopyItem(mechaScoreFloatTips.ItemTemplate, (USceneComponent?)(object)mechaScoreFloatTips.ItemListRoot);
					_003Citem_003E5__3 = new MechaScoreItem();
					goto IL_005f;
				}
				result = mechaScoreFloatTips.ItemPool.Pop();
				goto end_IL_000e;
				IL_016a:
				val.GetResult();
				result = null;
				goto end_IL_000e;
				IL_005f:
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = _003Citem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)_003CcopiedItem_003E5__2).GetOwner());
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetItemAsync_003Ed__48>(ref val3, ref this);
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
				catch
				{
					AActor owner = ((UActorComponent)_003CcopiedItem_003E5__2).GetOwner();
					if (owner != null && ((UnrealObject)owner).IsValid())
					{
						ULGUIBPLibrary.DestroyActorWithHierarchy(owner, true);
					}
					throw;
				}
				if (mechaScoreFloatTips.IsShuttingDown || mechaScoreFloatTips.WaitToDestroy)
				{
					val = _003Citem_003E5__3.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGetItemAsync_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_016a;
				}
				mechaScoreFloatTips.AddChild(_003Citem_003E5__3);
				result = _003Citem_003E5__3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcopiedItem_003E5__2 = null;
				_003Citem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcopiedItem_003E5__2 = null;
			_003Citem_003E5__3 = null;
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScoreFloatTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScoreFloatTips mechaScoreFloatTips = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num != 1)
					{
						goto IL_0077;
					}
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				Awaiter val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0070;
				IL_00d7:
				val.GetResult();
				goto end_IL_000e;
				IL_0077:
				if (mechaScoreFloatTips.IsProcessingPerforms)
				{
					YieldAwaitable val3 = UniTask.Yield();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__41>(ref val2, ref this);
						return;
					}
					goto IL_0070;
				}
				UniTask val4 = ((UiViewBase)mechaScoreFloatTips).OnDestroyAsyncImplementImplement();
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__41>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_0070:
				val2.GetResult();
				goto IL_0077;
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
	private struct _003CProcessPendingCommandsAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScoreFloatTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScoreFloatTips mechaScoreFloatTips = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_002e;
				}
				if (mechaScoreFloatTips.IsReady && !mechaScoreFloatTips.IsProcessingPerforms)
				{
					mechaScoreFloatTips.IsProcessingPerforms = true;
					goto IL_002e;
				}
				goto end_IL_000e;
				IL_002e:
				try
				{
					if (num == 0)
					{
						goto IL_0043;
					}
					goto IL_00e6;
					IL_00e6:
					MechaScoreUiCommand mechaScoreUiCommand = default;
					if (mechaScoreFloatTips.PendingCommands.Count > 0 && !mechaScoreFloatTips.WaitToDestroy && !mechaScoreFloatTips.IsShuttingDown && !mechaScoreFloatTips.IsClosingWindow)
					{
						mechaScoreUiCommand = mechaScoreFloatTips.PendingCommands.Dequeue();
						goto IL_0043;
					}
					goto end_IL_002e;
					IL_0043:
					try
					{
						Awaiter val;
						if (num == 0)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00b7;
						}
						if (mechaScoreUiCommand.Type != EMechaScoreUiCommandType.EndContinuous)
						{
							MechaScorePerformData performData = mechaScoreUiCommand.PerformData;
							UniTask val2 = mechaScoreFloatTips.ShowPerformAsync(performData);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessPendingCommandsAsync_003Ed__46>(ref val, ref this);
								return;
							}
							goto IL_00b7;
						}
						goto end_IL_0043;
						IL_00b7:
						val.GetResult();
						end_IL_0043:;
					}
					catch (Exception ex)
					{
						Log.Instance.ErrorWithStack((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分UI:处理得分命令失败", ex, default(ReadOnlySpan<(string, object)>));
					}
					goto IL_00e6;
					end_IL_002e:;
				}
				finally
				{
					if (num < 0)
					{
						mechaScoreFloatTips.IsProcessingPerforms = false;
					}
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
	private struct _003CShowPerformAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScoreFloatTips _003C_003E4__this;

		public MechaScorePerformData data;

		private MergedItemState _003Cstate_003E5__2;

		private Awaiter<MechaScoreItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScoreFloatTips mechaScoreFloatTips = _003C_003E4__this;
			try
			{
				Awaiter<MechaScoreItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				}
				if (!mechaScoreFloatTips.MergedItemStates.TryGetValue(data.ScoreId, out _003Cstate_003E5__2))
				{
					_003Cstate_003E5__2 = new MergedItemState();
					mechaScoreFloatTips.MergedItemStates[data.ScoreId] = _003Cstate_003E5__2;
				}
				MechaScoreItem visibleItem = _003Cstate_003E5__2.VisibleItem;
				if (visibleItem == null || visibleItem.IsClosing)
				{
					_003Cstate_003E5__2.WindowScore = data.FinalScore;
					_003Cstate_003E5__2.HasAppliedRealScore = data.FinalScore > 0;
					mechaScoreFloatTips.RecycleItemsForIncomingItem(data.IsContinuous);
					val = mechaScoreFloatTips.GetItemAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MechaScoreItem>, _003CShowPerformAsync_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_0174;
				}
				_003Cstate_003E5__2.WindowScore += data.FinalScore;
				_003Cstate_003E5__2.VisibleItem.UpdateAccumulatedScore(_003Cstate_003E5__2.WindowScore);
				if (_003Cstate_003E5__2.HasAppliedRealScore)
				{
					_003Cstate_003E5__2.VisibleItem.PlayRefreshSequence();
				}
				_003Cstate_003E5__2.HasAppliedRealScore = true;
				goto end_IL_000e;
				IL_0174:
				MechaScoreItem result = val.GetResult();
				if (result != null)
				{
					if (mechaScoreFloatTips.IsClosingWindow)
					{
						mechaScoreFloatTips.ItemPool.Push(result);
					}
					else
					{
						_003Cstate_003E5__2.VisibleItem = result;
						int index = ((!data.IsContinuous) ? NoLinq.Count<MechaScoreItem>((IEnumerable<MechaScoreItem>)mechaScoreFloatTips.VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem existingItem) => existingItem.IsContinuous)) : 0);
						mechaScoreFloatTips.VisibleItems.Insert(index, result);
						result.ShowData(data, _003Cstate_003E5__2.WindowScore, mechaScoreFloatTips.RecycleItem);
						mechaScoreFloatTips.RefreshItemOrder();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cstate_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cstate_003E5__2 = null;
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

	private const float DISPLAY_DURATION_MS = 5000f;

	private const int MAX_VISIBLE_ITEM_COUNT = 3;

	private const int MAX_CONTINUOUS_ITEM_COUNT = 2;

	private const string TOTAL_SCORE_TEXT_KEY = "MechaScore_TotalScore_Text";

	private const string MULTIPLIER_BG2 = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntScoreBg1.T_MechStuntScoreBg1";

	private const string MULTIPLIER_BG3 = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntScoreBg2.T_MechStuntScoreBg2";

	private const string MULTIPLIER_BG5 = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntScoreBg3.T_MechStuntScoreBg3";

	private const string MULTIPLIER_MATERIAL2 = "/Game/Aki/UI/UIResources/UiActivity/Materials/Activity40/MechStunt/MI_LGUI_TextMaterial_Texture_MechStuntScore1.MI_LGUI_TextMaterial_Texture_MechStuntScore1";

	private const string MULTIPLIER_MATERIAL3 = "/Game/Aki/UI/UIResources/UiActivity/Materials/Activity40/MechStunt/MI_LGUI_TextMaterial_Texture_MechStuntScore2.MI_LGUI_TextMaterial_Texture_MechStuntScore2";

	private const string MULTIPLIER_MATERIAL5 = "/Game/Aki/UI/UIResources/UiActivity/Materials/Activity40/MechStunt/MI_LGUI_TextMaterial_Texture_MechStuntScore3.MI_LGUI_TextMaterial_Texture_MechStuntScore3";

	private readonly Stack<MechaScoreItem> ItemPool = new Stack<MechaScoreItem>();

	private readonly Dictionary<int, MergedItemState> MergedItemStates = new Dictionary<int, MergedItemState>();

	private readonly Queue<MechaScoreUiCommand> PendingCommands = new Queue<MechaScoreUiCommand>();

	private readonly List<MechaScoreItem> VisibleItems = new List<MechaScoreItem>();

	private float CurrentMultiplier = 1f;

	private bool IsCloseAnimationSkipped;

	private string? CloseSequenceFinishName;

	private bool IsProcessingPerforms;

	private bool IsReady;

	private bool IsShuttingDown;

	private UUIItem? ItemListRoot;

	private UUIItem? ItemTemplate;

	private int MaterialLoadId = -1;

	private double DisplayDeadlineMs;

	private int WindowTotalScore;

	public bool IsClosingWindow { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemListRoot = GetItem(3);
		ItemTemplate = GetItem(4);
		ItemTemplate.SetUIActive(false);
		if (!(OpenParam is MechaScoreFloatTipsParam mechaScoreFloatTipsParam))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分UI:打开参数无效", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		WindowTotalScore = 0;
		RefreshTotalScore();
		UpdateMultiplier(mechaScoreFloatTipsParam.InitialMultiplier);
		foreach (MechaScoreUiCommand initialCommand in mechaScoreFloatTipsParam.InitialCommands)
		{
			PushCommand(initialCommand);
		}
		RefreshLifetime();
	}

	protected override void OnAfterPlayStartSequence()
	{
		IsReady = true;
		RefreshLifetime();
		KickProcessCommands();
	}

	protected override void OnTick(float delta)
	{
		if (!IsClosingWindow && IsReady && !(Time.Instance.TimeDilation <= 0f) && !(Time.Instance.FlowTimeDilation <= 0f) && Time.Instance.FlowTime >= DisplayDeadlineMs && !WaitToDestroy && !IsProcessingPerforms && PendingCommands.Count == 0)
		{
			BeginCloseWindow();
		}
	}

	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (!LastHide)
		{
			return UniTask.CompletedTask;
		}
		IsClosingWindow = true;
		if (IsCloseAnimationSkipped)
		{
			UiViewSequence.CloseSequenceName = "Empty";
			RecycleAllItemsImmediately();
			return UniTask.CompletedTask;
		}
		CloseSequenceFinishName = UiViewSequence.CloseSequenceName.ToString();
		UiViewSequence.AddSequenceFinishEvent(CloseSequenceFinishName, OnWindowCloseSequenceFinished);
		foreach (MechaScoreItem item in NoLinq.ToList<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems))
		{
			if (!item.IsClosing)
			{
				item.PlayClose();
			}
		}
		return UniTask.CompletedTask;
	}

	private void OnWindowCloseSequenceFinished(string sequenceName)
	{
		UnregisterCloseSequenceFinishEvent();
		RecycleAllItemsImmediately();
	}

	private void UnregisterCloseSequenceFinishEvent()
	{
		if (CloseSequenceFinishName != null)
		{
			UiViewSequence?.RemoveSequenceFinishEvent(CloseSequenceFinishName, OnWindowCloseSequenceFinished);
			CloseSequenceFinishName = null;
		}
	}

	public void SkipCloseAnimation()
	{
		if (IsClosingWindow && !IsCloseAnimationSkipped)
		{
			IsCloseAnimationSkipped = true;
			string sequenceName = UiViewSequence.CloseSequenceName.ToString();
			if (UiViewSequence.HasSequenceNameInPlaying(sequenceName))
			{
				UiViewSequence.StopSequenceByKey(sequenceName, needEvent: true, toLastFrame: true);
			}
			RecycleAllItemsImmediately();
		}
	}

	private void RecycleAllItemsImmediately()
	{
		foreach (MechaScoreItem item in NoLinq.ToList<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems))
		{
			item.RecycleImmediately();
		}
	}

	private void BeginCloseWindow()
	{
		IsClosingWindow = true;
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		IsShuttingDown = true;
		UnregisterCloseSequenceFinishEvent();
		CancelMaterialLoad();
		VisibleItems.Clear();
		ItemPool.Clear();
		MergedItemStates.Clear();
		PendingCommands.Clear();
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__41))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PushScorePerform(MechaScorePerformData data)
	{
		PushCommand(new MechaScoreUiCommand
		{
			Type = EMechaScoreUiCommandType.Perform,
			PerformData = data,
			GroupId = data.GroupId,
			ScoreId = data.ScoreId
		});
	}

	public void PushCommand(MechaScoreUiCommand command)
	{
		if (IsClosingWindow)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分UI:窗口关闭中,忽略新命令", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (command.Type == EMechaScoreUiCommandType.Perform)
		{
			WindowTotalScore += command.PerformData.FinalScore;
			RefreshTotalScore();
			RefreshLifetime();
		}
		PendingCommands.Enqueue(command);
		KickProcessCommands();
	}

	private void KickProcessCommands()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ProcessPendingCommandsAsync(), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.ErrorWithStack((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分UI:创建得分Item失败", exception, default(ReadOnlySpan<(string, object)>));
		}), true);
	}

	public void UpdateMultiplier(float multiplier)
	{
		RefreshLifetime();
		CurrentMultiplier = multiplier;
		UUIText text = GetText(2);
		UUITexture texture = GetTexture(1);
		if (MathF.Abs(multiplier - 1f) < 0.0001f)
		{
			CancelMaterialLoad();
			((UUIBatchGeometryRenderable)text).SetCustomUIMaterial((UMaterialInterface)null);
			((UUIItem)text).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		string text2 = null;
		string text3 = null;
		if (MathF.Abs(multiplier - 2f) < 0.0001f)
		{
			text2 = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntScoreBg1.T_MechStuntScoreBg1";
			text3 = "/Game/Aki/UI/UIResources/UiActivity/Materials/Activity40/MechStunt/MI_LGUI_TextMaterial_Texture_MechStuntScore1.MI_LGUI_TextMaterial_Texture_MechStuntScore1";
		}
		else if (MathF.Abs(multiplier - 3f) < 0.0001f)
		{
			text2 = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntScoreBg2.T_MechStuntScoreBg2";
			text3 = "/Game/Aki/UI/UIResources/UiActivity/Materials/Activity40/MechStunt/MI_LGUI_TextMaterial_Texture_MechStuntScore2.MI_LGUI_TextMaterial_Texture_MechStuntScore2";
		}
		else if (MathF.Abs(multiplier - 5f) < 0.0001f)
		{
			text2 = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntScoreBg3.T_MechStuntScoreBg3";
			text3 = "/Game/Aki/UI/UIResources/UiActivity/Materials/Activity40/MechStunt/MI_LGUI_TextMaterial_Texture_MechStuntScore3.MI_LGUI_TextMaterial_Texture_MechStuntScore3";
		}
		if (text2 == null || text3 == null)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分UI:倍率无对应表现资源,已隐藏倍率表现", new ReadOnlySpan<(string, object)>(("Multiplier", (object)multiplier)));
			CancelMaterialLoad();
			((UUIBatchGeometryRenderable)text).SetCustomUIMaterial((UMaterialInterface)null);
			((UUIItem)text).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
		}
		else
		{
			text.SetText($"{multiplier:0.##}x", true);
			((UUIItem)text).SetUIActive(true);
			((UUIItem)texture).SetUIActive(true);
			((UUIBatchGeometryRenderable)text).SetCustomUIMaterial((UMaterialInterface)null);
			SetTextureByPath(text2, texture);
			LoadMultiplierMaterial(text3, multiplier);
		}
	}

	[AsyncStateMachine(typeof(_003CProcessPendingCommandsAsync_003Ed__46))]
	private UniTask ProcessPendingCommandsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessPendingCommandsAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessPendingCommandsAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowPerformAsync_003Ed__47))]
	private UniTask ShowPerformAsync(MechaScorePerformData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPerformAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPerformAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetItemAsync_003Ed__48))]
	private UniTask<MechaScoreItem?> GetItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetItemAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MechaScoreItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetItemAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecycleItemsForIncomingItem(bool isContinuous)
	{
		while (NoLinq.Count<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem item) => !item.IsClosing)) >= 3 || (isContinuous && NoLinq.Count<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem item) => item != null && item.IsContinuous && !item.IsClosing)) >= 2))
		{
			MechaScoreItem mechaScoreItem = ((isContinuous && NoLinq.Count<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem item) => item != null && item.IsContinuous && !item.IsClosing)) >= 2) ? NoLinq.LastOrDefault<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem item) => item != null && item.IsContinuous && !item.IsClosing)) : (NoLinq.LastOrDefault<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem item) => item != null && !item.IsContinuous && !item.IsClosing)) ?? NoLinq.LastOrDefault<MechaScoreItem>((IEnumerable<MechaScoreItem>)VisibleItems, (Func<MechaScoreItem, bool>)((MechaScoreItem item) => !item.IsClosing))));
			if (mechaScoreItem == null)
			{
				break;
			}
			mechaScoreItem.PlayClose();
		}
	}

	private void RecycleItem(MechaScoreItem item)
	{
		VisibleItems.Remove(item);
		if (MergedItemStates.TryGetValue(item.ScoreId, out MergedItemState value) && value.VisibleItem == item)
		{
			value.VisibleItem = null;
		}
		ItemPool.Push(item);
		RefreshItemOrder();
	}

	private void RefreshItemOrder()
	{
		int num = 0;
		foreach (MechaScoreItem visibleItem in VisibleItems)
		{
			visibleItem.GetRootItem().SetHierarchyIndex(num++);
		}
	}

	private void RefreshTotalScore()
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, "MechaScore_TotalScore_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(WindowTotalScore));
	}

	private void RefreshLifetime()
	{
		DisplayDeadlineMs = Time.Instance.FlowTime + 5000.0;
	}

	private void LoadMultiplierMaterial(string path, float expectedMultiplier)
	{
		CancelMaterialLoad();
		bool wasCallback = false;
		int num = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(path, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
		{
			wasCallback = true;
			MaterialLoadId = -1;
			if (!WaitToDestroy && MathF.Abs(CurrentMultiplier - expectedMultiplier) < 0.0001f)
			{
				UUIText? text = GetText(2);
				if (text != null)
				{
					((UUIBatchGeometryRenderable)text).SetCustomUIMaterial(material);
				}
			}
		}), 102, MemoryTag);
		if (!wasCallback && num != -1)
		{
			MaterialLoadId = num;
		}
	}

	private void CancelMaterialLoad()
	{
		if (MaterialLoadId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MaterialLoadId);
			MaterialLoadId = -1;
		}
	}
}
