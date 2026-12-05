using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseInBattleView : BattleVisibleChildView
{
	private class EViewComponent
	{
		public const int Toggle = 0;

		public const int LevelText = 1;

		public const int ProgressSprite = 2;

		public const int ParentItem = 3;

		public const int LevelUpItem = 4;

		public const int IconSprite = 5;
	}

	private class EVisibleReason
	{
		public const int Default = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseInBattleView _003C_003E4__this;

		private TowerDefenseInBattlePanel _003Ctemp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseInBattleView towerDefenseInBattleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					_003Ctemp_003E5__2 = new TowerDefenseInBattlePanel();
					UUIItem item = towerDefenseInBattleView.GetItem(3);
					UniTask orCreateAsync = _003Ctemp_003E5__2.GetOrCreateAsync(item, "UiItem_HoverTipsE");
					val = orCreateAsync.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				towerDefenseInBattleView.ChildPanel = _003Ctemp_003E5__2;
				towerDefenseInBattleView.SeqPlayer = new LevelSequencePlayer(towerDefenseInBattleView.RootItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemp_003E5__2 = null;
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

	private TowerDefenseInBattlePanel? ChildPanel;

	private int LastLevel = 1;

	private LevelSequencePlayer SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		AddEventListeners();
	}

	public override void Reset()
	{
		base.Reset();
		RemoveEventListeners();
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
		((UUIItem)GetSprite(2)).SetUIActive(true);
		((UUIItem)GetSprite(5)).SetUIActive(true);
		((UUIItem)GetText(1)).SetUIActive(false);
		SeqPlayer.PlayLevelSequenceByName("Start");
		SeqPlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
	}

	protected override void OnAfterDestroy()
	{
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.TowerDefense, visible: false);
	}

	public void StartShow()
	{
		SetVisible(1, bVisible: true);
		OnRefreshAll();
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.TowerDefense, visible: true);
	}

	public void EndShow()
	{
		SetVisible(1, bVisible: false);
		BattleUiModel.Instance.EnvironmentKeyData?.SetEnvironmentKeyVisible(EEnvironmentKey.TowerDefense, visible: false);
	}

	private void AddEventListeners()
	{
		EventSystem.Instance.Add(EEventName.BattleUiToggleTowerDefenseInfoView, (Action)OnToggle);
		EventSystem.Instance.Add(EEventName.TowerDefenseOnPhantomInfoUpdateNotify, (Action)OnRefreshAll);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, TryToggleOff);
		EventSystem.Instance.Add(EEventName.TowerDefenseDataInit, (Action)HandleTowerDefenseDataInit);
	}

	private void RemoveEventListeners()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiToggleTowerDefenseInfoView, (Action)OnToggle);
		EventSystem.Instance.Remove(EEventName.TowerDefenseOnPhantomInfoUpdateNotify, (Action)OnRefreshAll);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(TryToggleOff));
		EventSystem.Instance.Remove(EEventName.TowerDefenseDataInit, (Action)HandleTowerDefenseDataInit);
	}

	private void OnClick(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)toggleState == 1;
		ChildPanel?.SetActive(flag);
		if (flag)
		{
			ChildPanel?.Refresh();
		}
	}

	private void OnToggle()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			if ((int)extendToggle.GetToggleState() == 1)
			{
				extendToggle.SetToggleState((EToggleState)0, true, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)1, true, false, false);
			}
		}
	}

	private void TryToggleOff(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null && (int)extendToggle.GetToggleState() == 1)
		{
			extendToggle.SetToggleState((EToggleState)0, true, false, false);
		}
	}

	private void HandleTowerDefenseDataInit()
	{
		if (GetVisible())
		{
			OnRefreshAll();
		}
	}

	private void OnRefreshAll()
	{
		if (TowerDefenseModel.Instance.PhantomMessageCache.Id != 0)
		{
			OnRefreshLevel();
			ChildPanel?.Refresh();
			RefreshLevelUp();
		}
	}

	private void OnRefreshLevel()
	{
		string levelContentInBattle = TowerDefenseController.Instance.GetLevelContentInBattle();
		GetText(1).SetText(levelContentInBattle, true);
		GetSprite(2).SetFillAmount(TowerDefenseController.Instance.GetProgressInBattle());
	}

	private void RefreshLevelUp()
	{
		int levelInBattle = TowerDefenseController.Instance.GetLevelInBattle();
		if (levelInBattle != LastLevel)
		{
			LastLevel = levelInBattle;
			SeqPlayer.PlayLevelSequenceByName("Start");
		}
	}
}
