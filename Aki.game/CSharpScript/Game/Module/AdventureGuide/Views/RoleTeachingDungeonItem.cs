using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

internal class RoleTeachingDungeonItem : GridProxyAbstract<RoleTeachingDungeonItemData>
{
	private enum EComponent
	{
		RewardScroll,
		ConfirmButton,
		TagNew,
		NameText,
		Icon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTeachingDungeonItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTeachingDungeonItem roleTeachingDungeonItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTeachingDungeonItem.GetItem(2).SetUIActive(false);
					roleTeachingDungeonItem.ConfirmButton = new ButtonItem();
					UniTask val = roleTeachingDungeonItem.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)roleTeachingDungeonItem.GetItem(1)).GetOwner());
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
				roleTeachingDungeonItem.ConfirmButton.SetFunction(roleTeachingDungeonItem.OnClickChallenge);
				roleTeachingDungeonItem.ConfirmButton.SetLocalTextNew("NewSoundDetectDirectChallenge");
				roleTeachingDungeonItem.RewardScroll = new GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>(roleTeachingDungeonItem.GetScrollViewWithScrollbar(0), () => new NewSoundDetectRewardItem());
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

	private RoleTeachingDungeonItemData? Data;

	private ButtonItem? ConfirmButton;

	private GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>? RewardScroll;

	private int RewardRefreshVersion;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("#182B34"));
		EventSystem.Instance.Add<int>(EEventName.NewSoundAreaRefreshReward, RefreshRewards);
	}

	public override void Refresh(RoleTeachingDungeonItemData data, bool isSelected, int gridIndex)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SoundAreaDetectionRecord detectRecordData = data.DetectRecordData;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), detectRecordData.Name);
		SetSpriteByPath(detectRecordData.BigIcon, GetSprite(4), setSize: false);
		DungeonDetection val = (DungeonDetection)detectRecordData.Conf.Value;
		int subDungeonId = val.SubDungeonId;
		bool uiActive = AdventureGuideController.Instance.IsTeachingDungeonUnlocked(subDungeonId);
		ConfirmButton.SetUiActive(uiActive);
		RefreshRewards(AdventureGuideModel.Instance.CurrentShowLevel);
	}

	private void RefreshRewards(int worldLevel)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		SoundAreaDetectionRecord detectRecordData = Data.DetectRecordData;
		DungeonDetection val = (DungeonDetection)detectRecordData.Conf.Value;
		int subDungeonId = val.SubDungeonId;
		int valueOrDefault = InstanceDungeonConfig.Instance.GetInstanceFirstRewardId(subDungeonId).GetValueOrDefault();
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(valueOrDefault, worldLevel);
		bool haveFinish = AdventureGuideModel.Instance.IsDetectionFinished(detectRecordData);
		List<INewSoundDetectRewardItemData> list = new List<INewSoundDetectRewardItemData>(exchangeRewardPreviewRewardList.Count);
		foreach (TItem item in exchangeRewardPreviewRewardList)
		{
			list.Add(new NewSoundDetectRewardItemData
			{
				ItemData = item,
				HaveFinish = haveFinish
			});
		}
		int refreshVersion = ++RewardRefreshVersion;
		GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData> rewardScroll = RewardScroll;
		rewardScroll.RefreshByData(list, () =>
		{
			if (refreshVersion == RewardRefreshVersion && !IsDestroyOrDestroying && !WaitToDestroy)
			{
				UUIItem itemByIndex = rewardScroll.GetItemByIndex(0);
				if (itemByIndex != null)
				{
					rewardScroll.ScrollToLeftByItem(itemByIndex);
				}
			}
		});
	}

	private void OnClickChallenge(int _)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		RoleTeachingDungeonItemData data = Data;
		SoundAreaDetectionRecord record = data.DetectRecordData;
		DungeonDetection val = (DungeonDetection)record.Conf.Value;
		if (!AdventureGuideController.Instance.IsTeachingDungeonUnlocked(val.SubDungeonId))
		{
			return;
		}
		AdventureGuideModel.Instance.SendAdventureGuideBtnClickLogData(EAdventureGuideBtnClickType.DirectChallenge, record.Id, record.Secondary, EAdventureGuideBtnComboType.OnlyGoTo);
		string text = ConfigMultiTextLang.GetLocalTextNew(val.Name, (string)null) ?? string.Empty;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleTeachTip);
		if (record.Secondary == 6)
		{
			int num = ((data.RoleId > 0) ? data.RoleId : val.RoleId);
			Nullable val2 = ((num > 0) ? RoleConfig.Instance.GetRoleConfig(num) : ((Nullable)null));
			string text2;
			if (!val2.HasValue)
			{
				text2 = string.Empty;
			}
			else
			{
				RoleConfig instance = RoleConfig.Instance;
				RoleInfo value = val2.Value;
				text2 = instance.GetRoleName(value.Name);
			}
			string text3 = text2;
			confirmBoxDataNew.SetTextArgs(text3, text);
		}
		else
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ConfirmBox_94_Content_01", (string)null);
			confirmBoxDataNew.CustomContentText = StringUtils.Format(localTextNew, new string[1] { text });
		}
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(AdventureGuideController.Instance.EnterTeachingDungeonAsync(record.Id));
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public override void Clear()
	{
		Data = null;
		RewardRefreshVersion++;
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
		EventSystem.Instance.Remove(EEventName.NewSoundAreaRefreshReward, (Delegate)new Action<int>(RefreshRewards));
		RewardScroll?.GetGenericLayout()?.ClearChildren();
		RewardScroll = null;
		ConfirmButton?.Destroy();
		ConfirmButton = null;
	}
}
