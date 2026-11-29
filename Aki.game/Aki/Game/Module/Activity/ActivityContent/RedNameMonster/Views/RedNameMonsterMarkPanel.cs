using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterMarkPanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCdTipItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMarkPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMarkPanel redNameMonsterMarkPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				UUIItem? item = redNameMonsterMarkPanel.GetItem(6);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					redNameMonsterMarkPanel.CdTipItem = new PopupListItemPanel();
					UniTask val3 = redNameMonsterMarkPanel.CdTipItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCdTipItem_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_009d;
				}
				goto end_IL_000e;
				IL_009d:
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
	private struct _003CCreateDescProxies_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMarkPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMarkPanel redNameMonsterMarkPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				UUIItem item = redNameMonsterMarkPanel.GetItem(57);
				if (item != null && ((UnrealObject)item).IsValid())
				{
					redNameMonsterMarkPanel.Desc02Proxy = new MapTipTxtItem();
					redNameMonsterMarkPanel.Desc03Proxy = new MapTipTxtItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						redNameMonsterMarkPanel.Desc02Proxy.CreateThenShowByResourceIdAsync("UiItem_MapTipTxt", item),
						redNameMonsterMarkPanel.Desc03Proxy.CreateThenShowByResourceIdAsync("UiItem_MapTipTxt", item)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDescProxies_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				goto end_IL_000e;
				IL_00cf:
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
	private struct _003CCreateRewardsView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMarkPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMarkPanel redNameMonsterMarkPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				AActor owner = ((UActorComponent)redNameMonsterMarkPanel.GetItem(8)).GetOwner();
				if (owner != null && ((UnrealObject)owner).IsValid())
				{
					redNameMonsterMarkPanel.RewardsView = new RewardItemBar();
					UniTask val2 = redNameMonsterMarkPanel.RewardsView.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardsView_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMarkPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMarkPanel redNameMonsterMarkPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						redNameMonsterMarkPanel.CreateRewardsView(),
						redNameMonsterMarkPanel.CreateDescProxies(),
						redNameMonsterMarkPanel.CreateCdTipItem(),
						((WorldMapSecondaryUiLayoutA)redNameMonsterMarkPanel).OnBeforeStartAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private int CurrentMonsterId;

	private MapTipTxtItem? Desc02Proxy;

	private MapTipTxtItem? Desc03Proxy;

	private RewardItemBar? RewardsView;

	private PopupListItemPanel? CdTipItem;

	private TimerHandle? CdRefreshTimer;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		StopCdRefreshTimer();
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		StopCdRefreshTimer();
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length != 0 && param[0] is RedNameMonsterMarkItem redNameMonsterMarkItem)
		{
			LayoutContext.MarkItem = redNameMonsterMarkItem;
			Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(redNameMonsterMarkItem.MarkId);
			int currentMonsterId;
			if (!monsterConfigByMarkId.HasValue)
			{
				currentMonsterId = 0;
			}
			else
			{
				RedNameMonster valueOrDefault = monsterConfigByMarkId.GetValueOrDefault();
				currentMonsterId = valueOrDefault.Id;
			}
			CurrentMonsterId = currentMonsterId;
			RefreshHeader(redNameMonsterMarkItem.MarkId);
			RefreshDesc(redNameMonsterMarkItem.MarkId);
			RefreshRewards(redNameMonsterMarkItem.MarkId);
			RefreshCdTip();
			RefreshConfirmButton();
		}
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(32);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(57);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(8);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		StopCdRefreshTimer();
		HideCdTip();
	}

	[AsyncStateMachine(typeof(_003CCreateRewardsView_003Ed__12))]
	private UniTask CreateRewardsView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardsView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardsView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCdTipItem_003Ed__13))]
	private UniTask CreateCdTipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCdTipItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCdTipItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDescProxies_003Ed__14))]
	private UniTask CreateDescProxies()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDescProxies_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDescProxies_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshHeader(int markId)
	{
		WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(LayoutContext);
		UpdateTopRightIconActive();
	}

	private void RefreshDesc(int markId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(markId);
		UUIText? descriptionText = LayoutContext.DescriptionText;
		RedNameMonster valueOrDefault;
		if (descriptionText != null)
		{
			object obj;
			if (!monsterConfigByMarkId.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = monsterConfigByMarkId.GetValueOrDefault();
				obj = valueOrDefault.Desc01;
			}
			if (obj == null)
			{
				obj = "";
			}
			descriptionText.ShowTextNew((string)obj);
		}
		MapTipTxtItem? desc02Proxy = Desc02Proxy;
		object contentKey;
		if (!monsterConfigByMarkId.HasValue)
		{
			contentKey = null;
		}
		else
		{
			valueOrDefault = monsterConfigByMarkId.GetValueOrDefault();
			contentKey = valueOrDefault.Desc02;
		}
		RefreshDescProxy(desc02Proxy, "HMMonster_Buff_Map", (string?)contentKey);
		MapTipTxtItem? desc03Proxy = Desc03Proxy;
		object contentKey2;
		if (!monsterConfigByMarkId.HasValue)
		{
			contentKey2 = null;
		}
		else
		{
			valueOrDefault = monsterConfigByMarkId.GetValueOrDefault();
			contentKey2 = valueOrDefault.Desc03;
		}
		RefreshDescProxy(desc03Proxy, "HMMonster_DeBuff_Map", (string?)contentKey2);
	}

	private void RefreshDescProxy(MapTipTxtItem? proxy, string titleKey, string? contentKey)
	{
		if (proxy != null)
		{
			bool flag = !string.IsNullOrEmpty(contentKey);
			proxy.SetUiActive(flag);
			if (flag)
			{
				proxy.SetData(titleKey, contentKey);
			}
		}
	}

	private void RefreshConfirmButton()
	{
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		UpdateEnableFastMoveLayout();
	}

	private void RefreshRewards(int markId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(markId);
		if (!monsterConfigByMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMarkPanel] 找不到 MarkId 对应的红名配置", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
			RewardsView?.RebuildRewardsByData(new List<TItem>());
			return;
		}
		RedNameMonster value = monsterConfigByMarkId.Value;
		int firstDropId = value.FirstDropId;
		if (firstDropId <= 0 || !RewardConfig.Instance.GetDropPackage(firstDropId).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			value = monsterConfigByMarkId.Value;
			reference = ("monsterId", value.Id);
			buffer[1] = ("dropId", firstDropId);
			instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMarkPanel] 首通奖励掉落包配置无效", (ReadOnlySpan<(string, object)>)buffer);
			RewardsView?.RebuildRewardsByData(new List<TItem>());
		}
		else
		{
			RewardsView?.RebuildRewardsByData(RewardConfig.Instance.GetDropPackagePreviewItemList(firstDropId));
			RewardsView?.SetTitleNewTxt("FirstPassReward");
		}
	}

	private void RefreshCdCountdown(double leftTime)
	{
		CdTipItem?.SetTxtRTxt(TimeUtil.Instance.GetCountDownTextFormat10(leftTime));
	}

	private void RefreshCdTip()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentMonsterId <= 0 || (RedNameMonsterUtil.GetMonsterViewState(CurrentMonsterId) & ERedNameMonsterViewState.InCd) == 0)
		{
			HideCdTip();
			StopCdRefreshTimer();
			return;
		}
		double cdLeftTime = GetCdLeftTime();
		if (cdLeftTime <= 0.0)
		{
			HideCdTip();
			StopCdRefreshTimer();
			return;
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		CdTipItem?.SetUiActive(visibility: true);
		CdTipItem?.SetBtnHelpA2Active(active: false);
		CdTipItem?.SetTexIconActive(active: false);
		CdTipItem?.SetIconActive(active: false);
		CdTipItem?.SetTxtLActive(active: true);
		CdTipItem?.SetTxtLNewTxt("HMMonster_ReflashTime_Map");
		CdTipItem?.SetTxtRActive(active: true);
		RefreshCdCountdown(cdLeftTime);
		StartCdRefreshTimer();
	}

	private double GetCdLeftTime()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RedNameMonsterConfig.Instance.TryGetRedNameMonsterConfig(CurrentMonsterId);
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
		if (levelPlayInfo != null)
		{
			return (double)levelPlayInfo.RefreshTime - TimeUtil.Instance.GetServerTime();
		}
		return 0.0;
	}

	private void HideCdTip()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		CdTipItem?.SetUiActive(visibility: false);
	}

	private void StartCdRefreshTimer()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		if (CdRefreshTimer == null || !TimerSystem.Instance.Has(CdRefreshTimer))
		{
			CdRefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnCdRefreshTimer, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	private void StopCdRefreshTimer()
	{
		if (CdRefreshTimer != null && TimerSystem.Instance.Has(CdRefreshTimer))
		{
			TimerSystem.Instance.Remove(CdRefreshTimer);
		}
		CdRefreshTimer = null;
	}

	private void OnCdRefreshTimer(float _)
	{
		double cdLeftTime = GetCdLeftTime();
		if (cdLeftTime <= 0.0)
		{
			HideCdTip();
			StopCdRefreshTimer();
		}
		else
		{
			RefreshCdCountdown(cdLeftTime);
		}
	}
}
