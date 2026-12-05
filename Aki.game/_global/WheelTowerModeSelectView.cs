using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerModeSelectView : UiTickViewBase
{
	private class ModeToggleItem : UiPanelBase
	{
		private readonly string IconPlay;

		private readonly string IconLock;

		private Action? ToggleClickCallback;

		public ModeToggleItem(string iconPlay, string iconLock)
		{
			IconPlay = iconPlay;
			IconLock = iconLock;
		}

		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUIExtendToggleSpriteTransition));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnToggleClick));
			BtnBindInfo = list2;
		}

		protected override void OnStart()
		{
			UUIExtendToggle toggle = GetExtendToggle(0);
			toggle.CanExecuteChange.Bind((Func<bool>)(() =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Invalid comparison between Unknown and I4
				return (int)toggle.ToggleState != 1;
			}));
			SetToggleStateForce(isSelect: false);
		}

		public void Refresh(bool endless)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			WheelTowerModel instance = WheelTowerModel.Instance;
			bool flag = instance.ActivityData.IsLevelUnlocked(endless);
			bool flag2 = instance.IsLevelCompleted(endless);
			UniTaskExtensions.Forget(SetExtendToggleSpriteTransitionByPath(flag ? IconPlay : IconLock, GetUiExtendToggleSpriteTransition(1)));
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				((UUISelectableComponent)extendToggle).SetSelfInteractive(flag);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(flag2);
			}
			UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(1);
			if (uiExtendToggleSpriteTransition != null)
			{
				((ULGUIBehaviour)uiExtendToggleSpriteTransition).RootUIComp.Get().SetUIActive(!flag2);
			}
			if (endless)
			{
				UUIText? text = GetText(2);
				if (text != null)
				{
					text.ShowTextNew(flag ? "PrefabTextItem_2898489298_Text" : "WheelTower_EndlessCondition");
				}
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(instance.ActivityData.HasLevelRedDot(endless));
			}
		}

		public void SetToggleClickCallback(Action callback)
		{
			ToggleClickCallback = callback;
		}

		public void SetToggleStateForce(bool isSelect)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), false, false, false);
			}
		}

		private void OnToggleClick(EToggleState state)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				ToggleClickCallback?.Invoke();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerModeSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerModeSelectView wheelTowerModeSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = wheelTowerModeSelectView.RefreshBossBgImage();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__16>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerModeSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerModeSelectView wheelTowerModeSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerModeSelectView.Caption = new PopupCaptionItem();
					wheelTowerModeSelectView.NormalToggleItem = new ModeToggleItem("/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/Main/SP_IconPlay.SP_IconPlay", "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/Main/SP_IconLock.SP_IconLock");
					wheelTowerModeSelectView.EndlessToggleItem = new ModeToggleItem("/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/Main/SP_IconPlay.SP_IconPlay", "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/Main/SP_IconLock.SP_IconLock");
					List<UniTask> list = new List<UniTask>
					{
						wheelTowerModeSelectView.Caption.CreateThenShowByActorAsync(((UActorComponent)wheelTowerModeSelectView.GetItem(0)).GetOwner()),
						wheelTowerModeSelectView.NormalToggleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerModeSelectView.GetItem(7)).GetOwner()),
						wheelTowerModeSelectView.EndlessToggleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerModeSelectView.GetItem(8)).GetOwner()),
						wheelTowerModeSelectView.RefreshBossBgImage()
					};
					WheelTowerData? activityData = WheelTowerModel.Instance.ActivityData;
					bool flag = activityData.IsLevelUnlocked(endless: false);
					bool flag2 = activityData.IsLevelUnlocked(endless: true);
					if (flag | flag2)
					{
						list.Add(WheelTowerController.Instance.RequestRoleEnergyUpdate());
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
	private struct _003CRefreshBossBgImage_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerModeSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerModeSelectView wheelTowerModeSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					WheelTowerModel instance = WheelTowerModel.Instance;
					List<UniTask> list = new List<UniTask>();
					NewTowerWave value;
					if (instance.ActivityData.IsLevelUnlocked(endless: false))
					{
						MonsterInfoPreview nextMonsterInfoPreview = instance.ActivityData.GetLevelRecord(isEndless: false).NextMonsterInfoPreview;
						if (nextMonsterInfoPreview != null)
						{
							Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(nextMonsterInfoPreview.WaveConfigId);
							if (waveConfigById.HasValue)
							{
								value = waveConfigById.Value;
								if (value.BigIconLength >= 2)
								{
									value = waveConfigById.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[0], wheelTowerModeSelectView.GetTexture(3)));
									value = waveConfigById.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[1], wheelTowerModeSelectView.GetTexture(4)));
									value = waveConfigById.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[0], wheelTowerModeSelectView.GetTexture(17)));
									value = waveConfigById.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[1], wheelTowerModeSelectView.GetTexture(18)));
								}
							}
						}
					}
					if (instance.ActivityData.IsLevelUnlocked(endless: true))
					{
						MonsterInfoPreview nextMonsterInfoPreview2 = instance.ActivityData.GetLevelRecord(isEndless: true).NextMonsterInfoPreview;
						if (nextMonsterInfoPreview2 != null)
						{
							Nullable waveConfigById2 = WheelTowerConfig.Instance.GetWaveConfigById(nextMonsterInfoPreview2.WaveConfigId);
							if (waveConfigById2.HasValue)
							{
								value = waveConfigById2.Value;
								if (value.BigIconLength >= 2)
								{
									value = waveConfigById2.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[0], wheelTowerModeSelectView.GetTexture(19)));
									value = waveConfigById2.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[1], wheelTowerModeSelectView.GetTexture(21)));
									value = waveConfigById2.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[0], wheelTowerModeSelectView.GetTexture(20)));
									value = waveConfigById2.Value;
									list.Add(wheelTowerModeSelectView.SetTextureAsync(value.BigIcon()[1], wheelTowerModeSelectView.GetTexture(22)));
								}
							}
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBossBgImage_003Ed__22>(ref val2, ref this);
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

	private const string IconPlay = "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/Main/SP_IconPlay.SP_IconPlay";

	private const string IconLock = "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/Main/SP_IconLock.SP_IconLock";

	private PopupCaptionItem? Caption;

	private ModeToggleItem? NormalToggleItem;

	private ModeToggleItem? EndlessToggleItem;

	private WheelTowerScoreItem? ScoreItem;

	private LevelSequencePlayer? SeqPlayer;

	public WheelTowerModeSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 26;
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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnRewardClick));
		num++;
		span2[num] = (15, new Action(OnBattleClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Caption?.SetCloseCallBack(OnCloseClick);
		NormalToggleItem?.SetToggleClickCallback(() =>
		{
			SetEndlessMode(endless: false);
			RefreshView();
		});
		EndlessToggleItem?.SetToggleClickCallback(() =>
		{
			SetEndlessMode(endless: true);
			RefreshView();
		});
		ScoreItem = new WheelTowerScoreItem(this, GetItem(10));
		SeqPlayer = new LevelSequencePlayer(RootItem);
		InitBgActive();
		SelectDefaultMode();
		AddHomeBtnExtraCallback();
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
	}

	protected override void OnTick(float delta)
	{
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(WheelTowerModel.Instance.ActivityData);
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		UUIText text = GetText(16);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
		}
		if (item && text != null)
		{
			text.SetText(item2, true);
		}
	}

	protected override void OnBeforeShow()
	{
		OnTick(0f);
		OnRedDotRefresh(0);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__16))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectDefaultMode()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		RefreshToggle();
		bool flag = instance.EndlessMode;
		if (!instance.ActivityData.IsLevelUnlocked(flag))
		{
			flag = false;
		}
		SetEndlessMode(flag);
		NormalToggleItem?.SetToggleStateForce(!flag);
		EndlessToggleItem?.SetToggleStateForce(flag);
	}

	private void SetEndlessMode(bool endless)
	{
		WheelTowerModel.Instance.SetEndlessMode(endless);
	}

	private void InitBgActive()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(23);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(24);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
	}

	private void RefreshView(bool skipSwitchAnim = false)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		bool endlessMode = WheelTowerModel.Instance.EndlessMode;
		string sequenceName = (endlessMode ? "SwitchB_W" : "SwitchW_B");
		SeqPlayer?.PlayOrReplaySequenceByName(sequenceName);
		if (skipSwitchAnim)
		{
			SeqPlayer?.EndSequenceLastFrame(sequenceName);
		}
		RefreshToggle();
		NormalToggleItem?.SetToggleStateForce(!endlessMode);
		EndlessToggleItem?.SetToggleStateForce(endlessMode);
		WheelTowerModel instance = WheelTowerModel.Instance;
		int num = instance.GetMaxChallengeRound() + 1;
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		int totalScore = instance.GetTotalScore();
		UUIText? text2 = GetText(11);
		if (text2 != null)
		{
			text2.SetText(totalScore.ToString(), true);
		}
		EScoreLevel totalScoreLevel = instance.GetTotalScoreLevel(totalScore);
		ScoreItem?.Refresh(totalScoreLevel);
		MonsterInfoPreview nextMonsterInfoPreview = instance.GetCurrentLevelRecord().NextMonsterInfoPreview;
		if (nextMonsterInfoPreview != null)
		{
			Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(nextMonsterInfoPreview.WaveConfigId);
			if (waveConfigById.HasValue)
			{
				NewTowerWave value = waveConfigById.Value;
				SetTextureShowUntilLoaded(value.SmallIcon, GetTexture(6));
			}
		}
		int currentRewardProgress = instance.ActivityData.GetCurrentRewardProgress();
		int totalRewardProgress = instance.ActivityData.GetTotalRewardProgress();
		UUIText? text3 = GetText(13);
		if (text3 != null)
		{
			text3.SetText(currentRewardProgress.ToString(), true);
		}
		UUIText? text4 = GetText(14);
		if (text4 != null)
		{
			text4.SetText(totalRewardProgress.ToString(), true);
		}
	}

	private void RefreshToggle()
	{
		NormalToggleItem?.Refresh(endless: false);
		EndlessToggleItem?.Refresh(endless: true);
	}

	[AsyncStateMachine(typeof(_003CRefreshBossBgImage_003Ed__22))]
	private UniTask RefreshBossBgImage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBossBgImage_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBossBgImage_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRewardClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnBattleClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerRoundSelectView);
	}

	private void OnCloseClick()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
		}
		else
		{
			CloseMe();
		}
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__26_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__26_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__26_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void OnRedDotRefresh(int _)
	{
		RefreshView(skipSwitchAnim: true);
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(WheelTowerModel.Instance.ActivityData.ShouldShowRewardRedDot());
		}
	}
}
