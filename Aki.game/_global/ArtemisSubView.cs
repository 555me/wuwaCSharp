using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int CurrentDayText = 0;

		public const int TargetDayText = 1;

		public const int ActivityInfoUiItem = 2;

		public const int AircraftTexture = 3;

		public const int AirPoint1Item = 4;

		public const int AirPoint2Item = 5;

		public const int AirPoint3Item = 6;

		public const int AirPoint4Item = 7;

		public const int AirPoint5Item = 8;

		public const int AirPoint6Item = 9;

		public const int AirPoint7Item = 10;

		public const int GitchItem = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisSubView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0136;
					}
					AUIBaseActor? rootActor = CS_0024_003C_003E8__locals10.RootActor;
					if (rootActor != null)
					{
						rootActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals10.OnPlaySequenceEvent);
					}
					val2 = ((UiPanelBase)CS_0024_003C_003E8__locals10).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				CS_0024_003C_003E8__locals10.CommonInfoPanel = new ActivitySubViewGeneralInfo();
				CS_0024_003C_003E8__locals10.CommonInfoPanel.SetData(CS_0024_003C_003E8__locals10.ActivityBaseData);
				CS_0024_003C_003E8__locals10.CommonInfoPanel.SetClickFunc((ActivityBaseData? _) =>
				{
					CS_0024_003C_003E8__locals10.ClickCommonInfo();
				});
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(2)).GetOwner();
				val2 = CS_0024_003C_003E8__locals10.CommonInfoPanel.CreateThenShowByActorAsync(owner);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0136;
				IL_0136:
				val.GetResult();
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private bool FullPlaneVisible;

	private int MaxDay;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnArtemisStateRefresh, (Action)RefreshAircraftStatus);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnArtemisStateRefresh, (Action)RefreshAircraftStatus);
	}

	protected override void OnBeforeShow()
	{
		RefreshAircraftStatus();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Loop_Stop")
		{
			LevelSequencePlayer?.StopSequenceByKey("Loop");
			LevelSequencePlayer?.StopSequenceByKey("Loop_Last");
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(!FullPlaneVisible);
			}
			UUITexture? texture = GetTexture(3);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(FullPlaneVisible);
			}
		}
		if (eventName == "Loop_Play")
		{
			LevelSequencePlayer?.PlaySequencePurely(FullPlaneVisible ? "Loop_Last" : "Loop");
		}
		if (eventName == "Day_Start" && ActivityBaseData is ArtemisActivityData { GetRewardedIndex: >0 } artemisActivityData && !AlreadyPlayedPlaneAnim(artemisActivityData.GetRewardedIndex))
		{
			LevelSequencePlayer?.PlaySequencePurely($"Day{artemisActivityData.GetRewardedIndex}");
			SetPlayedPlaneAnim(artemisActivityData.GetRewardedIndex);
		}
	}

	private void ClickCommonInfo()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ArtemisActivityData artemisActivityData = ActivityBaseData as ArtemisActivityData;
			int artemisDefaultOpenIndex = artemisActivityData.GetArtemisDefaultOpenIndex();
			ArtemisActivityRoleChatViewParams param = new ArtemisActivityRoleChatViewParams
			{
				Data = artemisActivityData,
				DefaultIndex = artemisDefaultOpenIndex
			};
			UiManager.Instance.OpenView(EUiViewName.ArtemisActivityRoleChatView, param);
		});
	}

	private void RefreshAircraftStatus()
	{
		if (ActivityBaseData is ArtemisActivityData artemisActivityData)
		{
			MaxDay = ArtemisActivityConfig.Instance.GetArtemisGroupByActivityId(artemisActivityData.GetCacheActivityId)?.Count ?? 0;
			FullPlaneVisible = artemisActivityData.GetRewardedIndex >= MaxDay;
			SetPlaneVisibleVisible(artemisActivityData.GetRewardedIndex);
			UUIArtText? artText = GetArtText(0);
			if (artText != null)
			{
				artText.SetText($"0{artemisActivityData.GetRewardedIndex}");
			}
			UUIArtText? artText2 = GetArtText(1);
			if (artText2 != null)
			{
				artText2.SetText($"0{MaxDay}");
			}
			bool canReceive = artemisActivityData.GetCanReceive();
			CommonInfoPanel?.SetBtnText("FarmGoldEnterText");
			CommonInfoPanel?.SetFunctionRedDotVisible(canReceive);
		}
	}

	private void SetPlaneVisibleVisible(int targetIndex)
	{
		int num = (AlreadyPlayedPlaneAnim(targetIndex) ? targetIndex : (targetIndex - 1));
		for (int i = 0; i < MaxDay; i++)
		{
			bool flag = num > i;
			UUIItem? item = GetItem(4 + i);
			if (item != null)
			{
				item.SetAlpha((float)(flag ? 1 : 0));
			}
		}
	}

	private bool AlreadyPlayedPlaneAnim(int index)
	{
		if (!(ActivityBaseData is ArtemisActivityData { GetCacheActivityId: var getCacheActivityId }))
		{
			return false;
		}
		Dictionary<int, int> player = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.FirstPlayArtemisPlaneAnimMap);
		if (player == null || !player.TryGetValue(getCacheActivityId, out var value))
		{
			return false;
		}
		return value >= index;
	}

	private void SetPlayedPlaneAnim(int index)
	{
		if (ActivityBaseData is ArtemisActivityData { GetCacheActivityId: var getCacheActivityId })
		{
			Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.FirstPlayArtemisPlaneAnimMap) ?? new Dictionary<int, int>();
			dictionary[getCacheActivityId] = index;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FirstPlayArtemisPlaneAnimMap, dictionary);
		}
	}
}
