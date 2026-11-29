using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SilentAreaInfoPanel : BattleChildView
{
	private enum EChildComponent
	{
		ItemsRoot,
		InfoItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SilentAreaInfoPanel _003C_003E4__this;

		private SilentAreaInfoItem _003CsubItemObj_003E5__2;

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
			SilentAreaInfoPanel silentAreaInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = silentAreaInfoPanel.GetItem(1);
					_003CsubItemObj_003E5__2 = new SilentAreaInfoItem();
					UniTask val = _003CsubItemObj_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__6>(ref val2, ref this);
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
				silentAreaInfoPanel.Items.Add(_003CsubItemObj_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubItemObj_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubItemObj_003E5__2 = null;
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

	private bool Created;

	private SilentAreaShowInfo? SilentAreaInfo;

	private TimerHandle? TimerHandle;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly List<SilentAreaInfoItem> Items = new List<SilentAreaInfoItem>();

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__6))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffsetX(0f);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetAnchorOffsetY(0f);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetActive(visibility: false);
			}
		});
	}

	public void CreateAndShow(string resourceId, UUIItem parent, SilentAreaShowInfo? silentAreaInfo)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (Created)
		{
			UpdateInfo(silentAreaInfo);
			SetActive(visibility: true);
			StartCountdown();
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(NewByResourceId(parent, resourceId), (Action)(() =>
		{
			Created = true;
			UpdateInfo(silentAreaInfo);
			StartCountdown();
		})));
	}

	protected override void OnShowBattleChildView()
	{
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlaySequencePurely("Start");
	}

	public void UpdateInfo(SilentAreaShowInfo? silentAreaInfo)
	{
		SilentAreaInfo = silentAreaInfo;
		if (Created)
		{
			UpdateItems();
		}
	}

	private List<ILevelPlayInformation> GetInfoInformationConfig()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		if (SilentAreaInfo == null)
		{
			return new List<ILevelPlayInformation>();
		}
		if ((int)SilentAreaInfo.ShowInfo.Type != 0)
		{
			if ((int)SilentAreaInfo.ShowInfo.Type == 1)
			{
				int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
				int bossRushSelectedBuffId = BossRushController.Instance.GetBossRushSelectedBuffId(instanceId);
				Nullable bossRushBuffConfigById = BossRushConfig.Instance.GetBossRushBuffConfigById(bossRushSelectedBuffId);
				if (!bossRushBuffConfigById.HasValue)
				{
					return new List<ILevelPlayInformation>();
				}
				IInformationSubTitle val = new IInformationSubTitle();
				BossRushBuff value = bossRushBuffConfigById.Value;
				val.TidTitle = value.BuffTitle;
				value = bossRushBuffConfigById.Value;
				val.TidContent = value.BuffDesc;
				IInformationSubTitle val2 = val;
				ILevelPlayInformation val3 = new ILevelPlayInformation
				{
					TidMainTitle = "BossRushBuffDesc"
				};
				int num = 1;
				List<IInformationSubTitle> list = new List<IInformationSubTitle>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<IInformationSubTitle> span = CollectionsMarshal.AsSpan(list);
				int index = 0;
				span[index] = val2;
				val3.SubTitles = list;
				ILevelPlayInformation val4 = val3;
				index = 1;
				List<ILevelPlayInformation> list2 = new List<ILevelPlayInformation>(index);
				CollectionsMarshal.SetCount(list2, index);
				Span<ILevelPlayInformation> span2 = CollectionsMarshal.AsSpan(list2);
				num = 0;
				span2[num] = val4;
				return list2;
			}
			return new List<ILevelPlayInformation>();
		}
		return ((ILevelPlayInformationView)SilentAreaInfo.ShowInfo).InformationConfig;
	}

	private void UpdateItems()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (SilentAreaInfo == null)
		{
			return;
		}
		List<ILevelPlayInformation> infoInformationConfig = GetInfoInformationConfig();
		for (int i = 0; i < infoInformationConfig.Count; i++)
		{
			ILevelPlayInformation config = infoInformationConfig[i];
			if (i < Items.Count)
			{
				SilentAreaInfoItem silentAreaInfoItem = Items[i];
				silentAreaInfoItem.SetCurrentShowType(SilentAreaInfo.ShowInfo.Type);
				silentAreaInfoItem.UpdateItem(config);
			}
			else
			{
				UUIItem val = LguiUtil.Instance.CopyItem(GetItem(1), (USceneComponent?)(object)GetItem(0));
				SilentAreaInfoItem silentAreaInfoItem = new SilentAreaInfoItem();
				silentAreaInfoItem.SetCurrentShowType(SilentAreaInfo.ShowInfo.Type);
				silentAreaInfoItem.Initialize(((UActorComponent)val).GetOwner(), config);
				Items.Add(silentAreaInfoItem);
			}
		}
		for (int j = 0; j < Items.Count; j++)
		{
			Items[j].SetActive(j < infoInformationConfig.Count);
		}
	}

	private void StartCountdown()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnTimerEnd, 8000f, (Stat)null, (string)null, true, 1f);
	}

	public void EndShow()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnTimerEnd(float _)
	{
		EndShow();
		EventSystem.Instance.Emit(EEventName.BattleUiToggleSilentAreaInfoView);
	}
}
