using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseSettleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int TitleText = 1;

		public const int TitleTexture = 2;

		public const int ButtonHorizontalItem = 4;

		public const int ButtonItem = 5;

		public const int ContentItem = 20;
	}

	private class EButton
	{
		public const int Exit = 0;

		public const int Restart = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButtonAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseSettleView _003C_003E4__this;

		public int index;

		public Action onClick;

		private TowerDefenseSettleButton _003Cbutton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseSettleView towerDefenseSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = towerDefenseSettleView.GetItem(5);
					UUIItem item2 = towerDefenseSettleView.GetItem(4);
					AActor rootActor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2);
					_003Cbutton_003E5__2 = new TowerDefenseSettleButton();
					towerDefenseSettleView.ButtonMap[index] = _003Cbutton_003E5__2;
					UniTask val = _003Cbutton_003E5__2.InitializeAsync(rootActor, onClick);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtonAsync_003Ed__15>(ref val2, ref this);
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
				_003Cbutton_003E5__2.SetActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbutton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbutton_003E5__2 = null;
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
	private struct _003CInitButtonsAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseSettleView towerDefenseSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem? item = towerDefenseSettleView.GetItem(5);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						towerDefenseSettleView.CreateButtonAsync(0, towerDefenseSettleView.OnExitBtnClick),
						towerDefenseSettleView.CreateButtonAsync(1, towerDefenseSettleView.OnRestartBtnClick)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonsAsync_003Ed__14>(ref val2, ref this);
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
				towerDefenseSettleView.ButtonMap[0].SetBtnTextById("Text_ButtonTextExit_Text");
				if (towerDefenseSettleView.ButtonMap.TryGetValue(1, out TowerDefenseSettleButton value))
				{
					value.SetBtnTextById("Text_ChallengeAgain_Text");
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
	private struct _003CInitRecordPanelAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseSettleView towerDefenseSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = towerDefenseSettleView.GetItem(20);
					towerDefenseSettleView.RecordPanel = new TowerDefenseSettleRecordPanel();
					UniTask val = towerDefenseSettleView.RecordPanel.CreateThenShowByResourceIdAsync("Uiitem_ResultRecord", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRecordPanelAsync_003Ed__16>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseSettleView towerDefenseSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						towerDefenseSettleView.InitButtonsAsync(),
						towerDefenseSettleView.InitRecordPanelAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				towerDefenseSettleView.RefreshTitle();
				towerDefenseSettleView.RefreshRecordPanel();
				towerDefenseSettleView.RefreshHighestScore();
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

	private const string SUCCESS_OUTLINE_COLOR = "C48B29FF";

	private const string SUCCESS_TEXT_COLOR = "f2efd5";

	private readonly Dictionary<int, TowerDefenseSettleButton> ButtonMap = new Dictionary<int, TowerDefenseSettleButton>();

	private TowerDefenseSettleRecordPanel? RecordPanel;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FriendApplyReceived, (Action)OnRefreshFriendApply);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FriendApplyReceived, (Action)OnRefreshFriendApply);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		TowerDefenceEndNotify? notify = GetNotify();
		uiViewSequence.StartSequenceName = ((notify != null && notify.Success) ? "Success" : "Fail");
	}

	protected override void OnAfterShow()
	{
		OnRefreshFriendApply();
	}

	protected override void OnBeforeDestroy()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.FriendApplyView))
		{
			UiManager.Instance.CloseView(EUiViewName.FriendApplyView);
		}
	}

	private void OnRefreshFriendApply()
	{
		List<int> list = ItemRewardController.Instance.BuildExploreFriendIdList();
		if (FriendController.Instance.CheckHasAnyApplied(list.ToArray()) && !UiManager.Instance.IsViewOpen(EUiViewName.FriendApplyView))
		{
			UiManager.Instance.OpenView(EUiViewName.FriendApplyView, list);
		}
	}

	private TowerDefenceEndNotify? GetNotify()
	{
		object? openParam = OpenParam;
		return (TowerDefenceEndNotify?)((openParam is TowerDefenceEndNotify) ? openParam : null);
	}

	[AsyncStateMachine(typeof(_003CInitButtonsAsync_003Ed__14))]
	private UniTask InitButtonsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonsAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonsAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButtonAsync_003Ed__15))]
	private UniTask CreateButtonAsync(int index, Action onClick)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtonAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.onClick = onClick;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtonAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRecordPanelAsync_003Ed__16))]
	private UniTask InitRecordPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRecordPanelAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRecordPanelAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTitle()
	{
		TowerDefenceEndNotify notify = GetNotify();
		UUIText text = GetText(1);
		if (notify == null)
		{
			text.SetText("", true);
			return;
		}
		string textStringId = (notify.Success ? "Text_ChallengeSuccess_Text" : "TowerDefenceSettlement01");
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		if (notify.Success)
		{
			ApplySuccessTitleStyle(text);
		}
	}

	private void ApplySuccessTitleStyle(UUIText titleText)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)titleText).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectOutline.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIEffectOutline) ? componentByClass : null);
		titleText.outlineColor = FColor.FromHex("C48B29FF");
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex("8C754D7F"));
		if (obj != null)
		{
			((UUIEffectOutline)obj).SetOutlineColor(FColor.FromHex("C48B29FF"));
		}
		((UUIItem)titleText).SetColor(FColor.FromHex("f2efd5"));
	}

	private void RefreshRecordPanel()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenceEndNotify notify = GetNotify();
		if (notify == null || RecordPanel == null)
		{
			return;
		}
		Nullable config = ConfigTowerDefenceInstanceById.GetConfig(notify.InstId, true);
		int num;
		if (config.HasValue)
		{
			TowerDefenceInstance value = config.Value;
			num = (value.IsDifficult ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		if (!notify.Success & flag)
		{
			RecordPanel.SetTitleOnly("TowerDefencelose");
			return;
		}
		RecordPanel.SetTitleById(flag ? "PrefabTextItem_3771425333_Text" : "PrefabTextItem_1350027209_Text");
		if (notify.Success & flag)
		{
			bool isNewRecord = notify.PassTime != 0 && notify.MinPassTime > notify.PassTime;
			RecordPanel.SetRecord(TimeUtil.Instance.GetTimeString(notify.PassTime), isNewRecord);
		}
		else if (notify.Success && !flag)
		{
			bool isNewRecord2 = notify.Score > notify.MaxScore && notify.Score != 0;
			RecordPanel.SetRecordRolling(notify.Score, isNewRecord2);
		}
		else
		{
			RecordPanel.SetRecordRolling(notify.Score, isNewRecord: false);
		}
	}

	private void RefreshHighestScore()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenceEndNotify notify = GetNotify();
		if (notify == null || !ButtonMap.TryGetValue(1, out TowerDefenseSettleButton value))
		{
			return;
		}
		Nullable config = ConfigTowerDefenceInstanceById.GetConfig(notify.InstId, true);
		if (config.HasValue)
		{
			TowerDefenceInstance value2 = config.Value;
			if (value2.IsDifficult)
			{
				value.SetFloatText("TowerDefenceBestTime", TimeUtil.Instance.GetTimeString(notify.MinPassTime));
				return;
			}
		}
		value.SetFloatText("TowerDefence_GPint", notify.MaxScore.ToString());
	}

	private void OnExitBtnClick()
	{
		TowerDefenseController.Instance.RequestChallengeQuit();
	}

	private void OnRestartBtnClick()
	{
		TowerDefenseController.Instance.HandleSettleViewRestart();
	}
}
