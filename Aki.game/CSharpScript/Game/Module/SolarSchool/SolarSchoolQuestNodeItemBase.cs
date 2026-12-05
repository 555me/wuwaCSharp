using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolQuestNodeItemBase : SyncGridProxyAbstract<int>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAppearAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestNodeItemBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestNodeItemBase solarSchoolQuestNodeItemBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolQuestNodeItemBase.PlayNodeSequenceAsync("Mission_In");
					solarSchoolQuestNodeItemBase.RootItem.SetAlpha(1f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAppearAsync_003Ed__16>(ref val2, ref this);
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

	private Action<int>? ClickCallback;

	private LevelSequencePlayer? Animation;

	protected int QuestId { get; private set; }

	protected bool PendingUnlock { get; private set; }

	protected override void OnStart()
	{
		Animation = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(int questId)
	{
		RefreshByQuest(questId);
	}

	public override void Clear()
	{
		StopAnimation();
		UnBindQuestRedDot();
		PendingUnlock = false;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(1f);
		}
		QuestId = 0;
	}

	public void SetClickCallback(Action<int>? callback)
	{
		ClickCallback = callback;
	}

	public void RefreshByQuest(int questId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		UnBindQuestRedDot();
		QuestId = questId;
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(questId);
		SolarSchoolSingleQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(questId);
		if (!quest.HasValue || questData == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool] 任务树节点找不到配置或运行态", new ReadOnlySpan<(string, object)>(("questId", (object)questId)));
			return;
		}
		OnRefreshNode(quest.Value, questData);
		BindQuestRedDot();
	}

	public void PreparePresentation(SolarSchoolQuestPresentationState state)
	{
		PendingUnlock = state.IsUnlocked && state.InShowTime && !state.IsExpired && !state.FirstUnlockCompleted;
		SnapNodeSequence("Mission_In");
		RefreshByQuest(state.QuestId);
		RootItem.SetAlpha((state.IsExpired || state.FirstShowCompleted) ? 1f : 0f);
	}

	[AsyncStateMachine(typeof(_003CPlayAppearAsync_003Ed__16))]
	public UniTask PlayAppearAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAppearAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAppearAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual UniTask PlayUnlockAsync()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PendingUnlock = false;
		RefreshByQuest(QuestId);
		return UniTask.CompletedTask;
	}

	protected UniTask PlayNodeSequenceAsync(string sequenceName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		StopAnimation();
		UniTask result = Animation.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
		Animation.SequenceJumpToStartWhenPlaying(sequenceName);
		return result;
	}

	protected void SnapNodeSequence(string sequenceName)
	{
		StopAnimation();
		Animation.PlayLevelSequenceByName(sequenceName, blockClick: false, null, bJumpToLastFrame: true);
		Animation.StopSequenceByKey(sequenceName, needEvent: false, toLastFrame: true);
	}

	protected void CompleteUnlock()
	{
		PendingUnlock = false;
		RefreshByQuest(QuestId);
	}

	public void StopAnimation()
	{
		Animation?.StopPlayingSequence(needEvent: false, toLastFrame: false);
	}

	protected override void OnBeforeDestroy()
	{
		StopAnimation();
		Animation?.Clear();
		Animation = null;
		UnBindQuestRedDot();
	}

	protected abstract void OnRefreshNode(SolarSchoolQuest quest, SolarSchoolSingleQuestData questData);

	protected virtual UUIItem? GetQuestRedDotItem()
	{
		return null;
	}

	private void BindQuestRedDot()
	{
		UUIItem questRedDotItem = GetQuestRedDotItem();
		if (questRedDotItem != null && QuestId != 0)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotSolarSchoolQuestItem, questRedDotItem, null, QuestId);
		}
	}

	private void UnBindQuestRedDot()
	{
		UUIItem questRedDotItem = GetQuestRedDotItem();
		if (questRedDotItem != null && QuestId != 0)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotSolarSchoolQuestItem, questRedDotItem, QuestId);
		}
	}

	protected void NotifyClick()
	{
		ClickCallback?.Invoke(QuestId);
	}

	protected string GetDateStr(int endDayIndex, bool isExpired)
	{
		var (num, num2) = SolarSchoolUtils.GetMonthDay(endDayIndex);
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(isExpired ? "SolarSchool_QuestTree_Complete" : "SolarSchool_QuestTree_Deadline", (string)null), new string[2]
		{
			num.ToString("D2"),
			num2.ToString("D2")
		});
	}
}
