using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryMapLevelView : BattleVisibleChildView
{
	private enum EPollutionStateType
	{
		Safe,
		Warning,
		Danger
	}

	private enum EComponentType
	{
		IconBgSprite,
		IconTexture,
		LevelBarSprite,
		BarLightItem,
		LevelText,
		ShineTexture,
		LevelUpItem,
		LevelUpMaxItem,
		HoverItem,
		Toggle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryMapLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleHonamiStoryMapLevelView battleHonamiStoryMapLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battleHonamiStoryMapLevelView.HoverItem = new BattleHonamiStoryMapLevelHoverItem();
					battleHonamiStoryMapLevelView.HoverItem.RegisterOnAutoClose(battleHonamiStoryMapLevelView.OnAutoClose);
					UniTask val = battleHonamiStoryMapLevelView.HoverItem.CreateByResourceIdAsync("UiItem_HoverTipsC", battleHonamiStoryMapLevelView.GetItem(8));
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

	private const float BAR_MAX_FILL = 0.186f;

	private const float BAR_MIN_YAW = 10f;

	private const float BAR_MAX_YAW = 76f;

	private EPollutionStateType CurrentState;

	private TimerHandle? PollutionTimer;

	private BattleUiTweenAnimPlayer? TweenPlayer;

	private int LastLevel;

	private BattleHonamiStoryMapLevelHoverItem? HoverItem;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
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

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		TweenPlayer = new BattleUiTweenAnimPlayer();
		TweenPlayer.InitTweenAnim(6, GetItem(6));
		TweenPlayer.InitTweenAnim(7, GetItem(7));
		OnPollutionInit();
		AddEvents();
		if (!FunctionModel.Instance.IsOpen(10114))
		{
			SetVisible(1, bVisible: false);
			EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenUpdate);
			EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		}
	}

	public override void Reset()
	{
		RemoveEvents();
		TimerHandle? pollutionTimer = PollutionTimer;
		if (pollutionTimer != null)
		{
			pollutionTimer.Remove();
		}
		PollutionTimer = null;
		TweenPlayer?.Clear();
		TweenPlayer = null;
		base.Reset();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiStoryInstInfoUpdate, (Action)OnPollutionInit);
		EventSystem.Instance.Add<int>(EEventName.OnHonamiStoryPollutionUpdate, OnPollutionUpdate);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryInstInfoUpdate, (Action)OnPollutionInit);
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryPollutionUpdate, (Delegate)new Action<int>(OnPollutionUpdate));
		RemoveFunctionOpenEvents();
	}

	private void RemoveFunctionOpenEvents()
	{
		if (EventSystem.Instance.Has(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate)))
		{
			EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		}
		if (EventSystem.Instance.Has(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate)))
		{
			EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		}
	}

	private void OnPollutionInit()
	{
		RefreshPollution(isInit: true);
	}

	private void OnPollutionUpdate(int _)
	{
		RefreshPollution();
		HoverItem?.Refresh();
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if ((functionType == EFunctionType.HonamiStoryPollution) & isOpen)
		{
			SetVisible(1, bVisible: true);
			RemoveFunctionOpenEvents();
		}
	}

	private void RefreshPollution(bool isInit = false)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		int pollutionLevel = HonamiStoryModel.Instance.PollutionLevel;
		int pollutionMaxLevel = HonamiStoryModel.Instance.PollutionMaxLevel;
		bool flag = pollutionMaxLevel > 0 && pollutionLevel == pollutionMaxLevel;
		EPollutionStateType ePollutionStateType = (flag ? EPollutionStateType.Danger : GetPollutionState(pollutionLevel));
		if (isInit || ePollutionStateType != CurrentState)
		{
			RefreshPollutionState(ePollutionStateType);
			CurrentState = ePollutionStateType;
		}
		string text = "#ffffff";
		((UUIItem)GetSprite(0)).SetColor(FColor.FromHex(flag ? "#a02649" : text));
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex(flag ? "#f54667" : text));
		GetText(4).SetText(flag ? "Max" : pollutionLevel.ToString(), true);
		if (TweenPlayer != null && pollutionLevel > LastLevel)
		{
			TweenPlayer.PlayTweenAnim(6);
			if (flag)
			{
				TweenPlayer.PlayTweenAnim(7);
			}
		}
		LastLevel = pollutionLevel;
		bool flag2 = HonamiStoryUtil.CheckInHonamiStoryTopTower();
		if (flag | flag2)
		{
			TimerHandle? pollutionTimer = PollutionTimer;
			if (pollutionTimer != null)
			{
				pollutionTimer.Remove();
			}
			PollutionTimer = null;
			float yaw = (flag ? 76f : 10f);
			float fillAmount = (flag ? 0.186f : 0f);
			GetSprite(2).SetFillAmount(fillAmount);
			UUIItem? item = GetItem(3);
			FRotator val = new FRotator
			{
				Yaw = yaw
			};
			item.SetUIRelativeRotation(ref val);
		}
		else if (PollutionTimer == null)
		{
			PollutionTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				int pollutionLevel2 = HonamiStoryModel.Instance.PollutionLevel;
				float pollutionStarTime = HonamiStoryModel.Instance.PollutionStarTime;
				float num = ((pollutionStarTime > 0f) ? ((float)TimeUtil.Instance.GetServerStopTimeStamp() - pollutionStarTime) : 0f);
				int num2 = HonamiStoryModel.Instance.PollutionLevelMap?.GetValueOrDefault(pollutionLevel2)?.PersistMilliseconds ?? 1;
				float fillAmount2 = MathUtils.Instance.RangeClamp(num, 0f, (float)num2, 0f, 0.186f);
				GetSprite(2).SetFillAmount(fillAmount2);
				UUIItem? item2 = GetItem(3);
				FRotator val2 = new FRotator
				{
					Yaw = MathUtils.Instance.RangeClamp(num, 0f, (float)num2, 10f, 76f)
				};
				item2.SetUIRelativeRotation(ref val2);
			}), 500f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void RefreshPollutionState(EPollutionStateType state)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		string text;
		string text2;
		switch (state)
		{
		case EPollutionStateType.Safe:
			text = "#bbf0b4";
			text2 = "#ffffff";
			break;
		case EPollutionStateType.Warning:
			text = "#e9ce83";
			text2 = "#fff6c9";
			break;
		default:
			text = "#f54667";
			text2 = "#f51818";
			break;
		}
		FColor color = FColor.FromHex(text);
		FColor color2 = FColor.FromHex(text2);
		((UUIItem)GetSprite(2)).SetColor(color);
		((UUIItem)GetText(4)).SetColor(color);
		((UUIItem)GetTexture(5)).SetColor(color2);
	}

	private EPollutionStateType GetPollutionState(int level)
	{
		int pollutionWarningLevel = HonamiStoryModel.Instance.PollutionWarningLevel;
		int pollutionDangerLevel = HonamiStoryModel.Instance.PollutionDangerLevel;
		if (pollutionDangerLevel > 0 && level >= pollutionDangerLevel)
		{
			return EPollutionStateType.Danger;
		}
		if (pollutionWarningLevel > 0 && level >= pollutionWarningLevel)
		{
			return EPollutionStateType.Warning;
		}
		return EPollutionStateType.Safe;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		HoverItem?.SetActive((int)toggleState == 1);
	}

	private void OnAutoClose()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(9);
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
}
