using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TravelLevelTipsView(UiViewInfo info) : UiViewBase(info)
{
	private enum ETipsType
	{
		ExpAdd,
		LevelUp,
		LevelUpAndExpAdd
	}

	private class EComponents
	{
		public const int TxtLv = 0;

		public const int TxtExp = 1;

		public const int BarExp = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunExpAdd_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TravelLevelTipsView _003C_003E4__this;

		private bool _003CisFull_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TravelLevelTipsView travelLevelTipsView = _003C_003E4__this;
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
						goto IL_0119;
					}
					_003CisFull_003E5__2 = travelLevelTipsView.CurExpCount >= travelLevelTipsView.CurTargetExp;
					val2 = travelLevelTipsView.StartBarAnim(travelLevelTipsView.PreCurExpCount, travelLevelTipsView.CurExpCount, travelLevelTipsView.CurTargetExp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExpAdd_003Ed__20>(ref val, ref this);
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
				if (_003CisFull_003E5__2)
				{
					val2 = travelLevelTipsView.UiViewSequence.PlaySequenceAsync("Full", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExpAdd_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0119;
				}
				goto IL_0120;
				IL_0119:
				val.GetResult();
				goto IL_0120;
				IL_0120:
				travelLevelTipsView.CloseMe();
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
	private struct _003CRunLevelUp_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TravelLevelTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TravelLevelTipsView travelLevelTipsView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = travelLevelTipsView.StartBarAnim(travelLevelTipsView.PreCurExpCount, travelLevelTipsView.PreLevelTargetExp, travelLevelTipsView.PreLevelTargetExp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_008c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bf;
					}
					IL_0136:
					val.GetResult();
					if (travelLevelTipsView.CurExpCount < travelLevelTipsView.CurTargetExp)
					{
						break;
					}
					val2 = travelLevelTipsView.UiViewSequence.PlaySequenceAsync("Full", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_01bf;
					IL_008c:
					val.GetResult();
					travelLevelTipsView.SetLevelText(travelLevelTipsView.CurLevel);
					travelLevelTipsView.UiViewSequence.PlaySequence("LevelChange");
					travelLevelTipsView.RefreshBar(0f, travelLevelTipsView.CurTargetExp);
					val2 = travelLevelTipsView.StartBarAnim(0f, travelLevelTipsView.CurExpCount, travelLevelTipsView.CurTargetExp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0136;
					IL_01bf:
					val.GetResult();
					break;
				}
				travelLevelTipsView.CloseMe();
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
	private struct _003CStartBarAnim_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TravelLevelTipsView _003C_003E4__this;

		public float current;

		public float target;

		public float end;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected Obj, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TravelLevelTipsView travelLevelTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					travelLevelTipsView.StartValue = current;
					travelLevelTipsView.TargetValue = Math.Min(target, end);
					travelLevelTipsView.EndValue = end;
					travelLevelTipsView.RunBarAnim = true;
					travelLevelTipsView.RunBarAnimTime = 0f;
					travelLevelTipsView.BarAnimPromise.SetResult();
					travelLevelTipsView.BarAnimPromise = new CustomPromise();
					UniTask promise = travelLevelTipsView.BarAnimPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartBarAnim_003Ed__31>(ref val, ref this);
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

	private ETipsType TipsType;

	private int PreLevel;

	private int CurLevel;

	private int PreExpTotalCount;

	private int CurExpTotalCount;

	private int PreLevelTargetExp;

	private int PreCurExpCount;

	private int CurExpCount;

	private int CurTargetExp;

	protected TimerHandle TickHandle;

	protected int BarAnimTime = ConfigCommonParamById.GetIntConfig("TravelExpBarDisplayTime").Value;

	protected bool RunBarAnim;

	protected float RunBarAnimTime;

	protected float StartValue;

	protected float TargetValue;

	protected float EndValue;

	protected CustomPromise BarAnimPromise = new CustomPromise();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ActivityMapTravelData activityMapTravelData = OpenParam as ActivityMapTravelData;
		PreLevel = activityMapTravelData.LastTravelLevel;
		CurLevel = activityMapTravelData.TravelLevel;
		PreExpTotalCount = activityMapTravelData.LastExpCount;
		CurExpTotalCount = activityMapTravelData.GetExpItemCount();
		PreCurExpCount = activityMapTravelData.LastCurrentExpCount;
		IMapTravelLevelData mapTravelLevelData = activityMapTravelData.TravelLevelData[PreLevel];
		PreLevelTargetExp = mapTravelLevelData.TargetExp;
		CurExpCount = activityMapTravelData.GetCurrentExp();
		CurTargetExp = activityMapTravelData.GetCurrentTargetExp();
		bool flag = CurLevel > PreLevel;
		bool flag2 = CurExpTotalCount > PreExpTotalCount;
		if (flag)
		{
			if (flag2)
			{
				TipsType = ETipsType.LevelUpAndExpAdd;
			}
			else
			{
				TipsType = ETipsType.LevelUp;
			}
		}
		else if (flag2)
		{
			TipsType = ETipsType.ExpAdd;
		}
		else
		{
			CloseMe();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "TipsChange")
		{
			SetExpMaxText();
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TickHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)Refresh, 20f, 1f, (Stat)null, (string)null, true);
		RefreshBar(0f, 1f);
		SetLevelText(PreLevel);
		switch (TipsType)
		{
		case ETipsType.LevelUpAndExpAdd:
			SetExpText(CurExpTotalCount - PreExpTotalCount);
			SetExpTextVisible(bVisible: true);
			RefreshBar(PreCurExpCount, PreLevelTargetExp);
			break;
		case ETipsType.ExpAdd:
			SetExpText(CurExpCount - PreCurExpCount);
			SetExpTextVisible(bVisible: true);
			RefreshBar(PreCurExpCount, CurTargetExp);
			break;
		case ETipsType.LevelUp:
			SetExpTextVisible(bVisible: false);
			RefreshBar(PreCurExpCount, PreLevelTargetExp);
			break;
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		switch (TipsType)
		{
		case ETipsType.LevelUpAndExpAdd:
			RunLevelUp();
			break;
		case ETipsType.ExpAdd:
			RunExpAdd();
			break;
		case ETipsType.LevelUp:
			RunLevelUp();
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTick();
	}

	[AsyncStateMachine(typeof(_003CRunExpAdd_003Ed__20))]
	private UniTask RunExpAdd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunExpAdd_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunExpAdd_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunLevelUp_003Ed__21))]
	private UniTask RunLevelUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLevelUp_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLevelUp_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void Refresh(float delta)
	{
		if (RunBarAnim)
		{
			RunBarAnimTime += delta;
			float current = MathUtils.Instance.Lerp(StartValue, TargetValue, RunBarAnimTime / (float)BarAnimTime);
			RefreshBar(current, EndValue);
			if (RunBarAnimTime >= (float)BarAnimTime)
			{
				EndBarAnim();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStartBarAnim_003Ed__31))]
	private UniTask StartBarAnim(float current, float target, float end)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartBarAnim_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.current = current;
		obj.target = target;
		obj.end = end;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartBarAnim_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EndBarAnim()
	{
		RunBarAnim = false;
		BarAnimPromise.SetResult();
	}

	private void RemoveTick()
	{
		if (TickHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TickHandle);
			TickHandle = null;
		}
	}

	private void RefreshBar(float current, float target)
	{
		float fillAmount = MathUtils.Instance.Clamp(current / target, 0f, 1f);
		GetSprite(2).SetFillAmount(fillAmount);
	}

	private void SetExpTextVisible(bool bVisible)
	{
		((UUIItem)GetText(1)).SetUIActive(bVisible);
	}

	private void SetExpText(int expCount)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "MapTravelLevelUp_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(expCount));
	}

	private void SetExpMaxText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "MapTravelLevelCanUp_Text");
		SetExpTextVisible(bVisible: true);
	}

	private void SetLevelText(int level)
	{
		GetText(0).SetText(level.ToString(), true);
	}
}
