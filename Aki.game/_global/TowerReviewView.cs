using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerReviewView : UiViewBase
{
	private enum EChildType
	{
		ConfirmBtnItem,
		ScrollView,
		ReceivedStarText,
		QuickPassTipText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerReviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerReviewView towerReviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerReviewView.ConfirmBtnItem = new ButtonItem();
					UniTask val = towerReviewView.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)towerReviewView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				towerReviewView.ConfirmBtnItem.SetFunction(towerReviewView.OnClickConfirmBtn);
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

	private ButtonItem? ConfirmBtnItem;

	private GenericLayout<TowerReviewItem, int>? AreaLayout;

	private bool HasQuickPass;

	public TowerReviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AreaLayout = new GenericLayout<TowerReviewItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), RefreshItem);
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		AreaLayout = null;
		if (HasQuickPass)
		{
			EventSystem.Instance.Emit(EEventName.OnTowerReviewGoToReward);
		}
	}

	private void RefreshView()
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		int difficulty = 3;
		int[] difficultyAllAreaFirstFloor = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(difficulty, useHandle: true);
		if (difficultyAllAreaFirstFloor == null)
		{
			return;
		}
		AreaLayout.RefreshByData(difficultyAllAreaFirstFloor);
		GetText(2).SetText(TowerModel.Instance.GetDifficultyMaxStars(difficulty, useHandle: true) + "/" + TowerModel.Instance.GetDifficultyAllStars(difficulty, useHandle: true), true);
		HasQuickPass = false;
		int[] difficultyAllFloor = TowerModel.Instance.GetDifficultyAllFloor(difficulty);
		foreach (int floorId in difficultyAllFloor)
		{
			TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(floorId);
			if (floorData != null && floorData.IsQuickPass)
			{
				HasQuickPass = true;
				break;
			}
		}
		((UUIItem)GetText(3)).SetUIActive(HasQuickPass);
		if (HasQuickPass)
		{
			int quickPassId = TowerModel.Instance.QuickPassId;
			Nullable config = ConfigTowerQuickPassById.GetConfig(quickPassId, true);
			if (!config.HasValue)
			{
				Log.Instance.Error((ELogModule)171, (ELogAuthor)44, "TowerReviewView: QuickPass config not found", new ReadOnlySpan<(string, object)>(("QuickPassId", (object)quickPassId)));
			}
			else
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(3);
				TowerQuickPass value = config.Value;
				instance.SetLocalTextNew(text, value.TipText);
			}
		}
		string textId = (HasQuickPass ? "CycleTowerReward" : "CycleTowerConfirm");
		ConfirmBtnItem.SetLocalTextNew(textId);
	}

	private TowerReviewItem RefreshItem()
	{
		return new TowerReviewItem();
	}

	private void OnClickConfirmBtn(int _)
	{
		TowerModel.Instance.ClearHandleData();
		CloseMe();
	}
}
