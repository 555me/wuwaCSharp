using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterMapDetailPanel : UiPanelBase
{
	private enum EComponents
	{
		BackBtn,
		TextTitle,
		TextDesc01,
		PnlTips,
		TextDesc02,
		TextDesc03,
		ItemRewardContent,
		ItemReward,
		BtnGo
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTipsItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapDetailPanel redNameMonsterMapDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				UUIItem? item = redNameMonsterMapDetailPanel.GetItem(3);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					redNameMonsterMapDetailPanel.TipsItem = new RedNameMonsterMapDetailTipItem();
					UniTask val3 = redNameMonsterMapDetailPanel.TipsItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTipsItem_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapDetailPanel _003C_003E4__this;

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
			RedNameMonsterMapDetailPanel redNameMonsterMapDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = redNameMonsterMapDetailPanel.CreateTipsItem();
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

	private int MonsterId;

	private bool IsFirstPassed;

	private bool isShowing;

	private bool NotifyAfterHide;

	private Action? HideCallback;

	private Action<int>? OnClickGo;

	private RedNameMonsterMapDetailTipItem? TipsItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickBackBtn)),
			(8, new Action(OnClickBtnGo))
		};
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
		InitRewardLayout();
		InitSequencePlayer();
	}

	protected override void OnDestroy()
	{
		ClearSequencePlayer();
	}

	public void DataInit(Action onHide, Action<int> onClickGo)
	{
		HideCallback = onHide;
		OnClickGo = onClickGo;
	}

	public void ShowPanel(int monsterId, bool playSeq = true)
	{
		bool flag = isShowing;
		isShowing = true;
		NotifyAfterHide = false;
		SetUiActive(visibility: true);
		RefreshView(monsterId);
		if (!flag & playSeq)
		{
			SequencePlayer?.PlaySequencePurely("Start");
		}
	}

	public void HidePanel(bool notify = false)
	{
		if (isShowing)
		{
			isShowing = false;
			NotifyAfterHide = notify;
			if (SequencePlayer != null)
			{
				SequencePlayer.PlaySequencePurely("Close");
			}
			else
			{
				OnHideFinished();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTipsItem_003Ed__17))]
	private UniTask CreateTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTipsItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTipsItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRewardLayout()
	{
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(6), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsFirstPassed
		};
	}

	private void InitSequencePlayer()
	{
		if (SequencePlayer == null)
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				SequencePlayer = new UiSequencePlayer(rootItem);
				SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
			}
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			OnHideFinished();
		}
	}

	private void OnHideFinished()
	{
		if (NotifyAfterHide)
		{
			NotifyAfterHide = false;
			HideCallback?.Invoke();
		}
	}

	private void RefreshView(int monsterId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		MonsterId = monsterId;
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
		if (!redNameMonsterConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapDetailPanel] 找不到红名配置", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterId)));
			return;
		}
		RedNameMonster value = redNameMonsterConfig.Value;
		IsFirstPassed = RedNameMonsterUtil.RedNameMonsterState(value.PlayId) == ERedNameMonsterState.Checked;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		value = redNameMonsterConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = redNameMonsterConfig.Value;
		instance2.SetLocalTextNew(text2, value.Desc01);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(4);
		value = redNameMonsterConfig.Value;
		instance3.SetLocalTextNew(text3, value.Desc02);
		LguiUtil instance4 = LguiUtil.Instance;
		UUIText? text4 = GetText(5);
		value = redNameMonsterConfig.Value;
		instance4.SetLocalTextNew(text4, value.Desc03);
		RefreshCdTips();
		value = redNameMonsterConfig.Value;
		RefreshFirstPassReward(value.FirstDropId);
	}

	private void RefreshFirstPassReward(int dropId)
	{
		if (dropId <= 0 || !RewardConfig.Instance.GetDropPackage(dropId).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("monsterId", MonsterId);
			buffer[1] = ("dropId", dropId);
			instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapDetailPanel] 首通奖励掉落包配置无效", (ReadOnlySpan<(string, object)>)buffer);
			RewardLayout?.RefreshByData(new List<TItem>());
		}
		else
		{
			RewardLayout?.RefreshByData(RewardConfig.Instance.GetDropPackagePreviewItemList(dropId));
		}
	}

	private void RefreshCdTips()
	{
		if (TipsItem != null)
		{
			if ((RedNameMonsterUtil.GetMonsterViewState(MonsterId) & ERedNameMonsterViewState.InCd) == 0)
			{
				TipsItem.SetUiActive(visibility: false);
				return;
			}
			TipsItem.SetUiActive(visibility: true);
			TipsItem.SetLeftTextKey("HMMonster_ReflashTime_Map");
			TipsItem.SetRightText(GetRefreshCountdownText());
		}
	}

	private string GetRefreshCountdownText()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RedNameMonsterConfig.Instance.TryGetRedNameMonsterConfig(MonsterId);
		int num;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			RedNameMonster valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.PlayId;
		}
		int id = num;
		LevelPlayInfo levelPlayInfo = LevelPlayModel.Instance.GetLevelPlayInfo(id);
		if (levelPlayInfo == null)
		{
			return "";
		}
		double num2 = (double)levelPlayInfo.RefreshTime - TimeUtil.Instance.GetServerTime();
		if (num2 <= 0.0)
		{
			return "";
		}
		return TimeUtil.Instance.GetCountDownTextFormat10(num2);
	}

	private void OnClickBackBtn()
	{
		HidePanel(notify: true);
	}

	private void OnClickBtnGo()
	{
		OnClickGo?.Invoke(MonsterId);
	}
}
