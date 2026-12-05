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

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAtmosphereLevelUpView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunExpAdd_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorAtmosphereLevelUpView _003C_003E4__this;

		private bool _003CisFull_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorAtmosphereLevelUpView springManorAtmosphereLevelUpView = _003C_003E4__this;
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
						goto IL_0124;
					}
					_003CisFull_003E5__2 = springManorAtmosphereLevelUpView.CurAtmosphere >= springManorAtmosphereLevelUpView.CurMaxAtmosphere;
					val2 = springManorAtmosphereLevelUpView.StartBarAnim(springManorAtmosphereLevelUpView.PreAtmosphere - springManorAtmosphereLevelUpView.CurNeed, springManorAtmosphereLevelUpView.CurAtmosphere - springManorAtmosphereLevelUpView.CurNeed, springManorAtmosphereLevelUpView.CurNext);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExpAdd_003Ed__21>(ref val, ref this);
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
					val2 = springManorAtmosphereLevelUpView.UiViewSequence.PlaySequenceAsync("Full", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExpAdd_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0124;
				}
				goto IL_012b;
				IL_0124:
				val.GetResult();
				goto IL_012b;
				IL_012b:
				springManorAtmosphereLevelUpView.CloseMe();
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
	private struct _003CRunLevelUp_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorAtmosphereLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorAtmosphereLevelUpView springManorAtmosphereLevelUpView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = springManorAtmosphereLevelUpView.StartBarAnim(springManorAtmosphereLevelUpView.PreAtmosphere - springManorAtmosphereLevelUpView.PreNeed, springManorAtmosphereLevelUpView.PreNext, springManorAtmosphereLevelUpView.PreNext);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0090;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b8;
					}
					IL_012f:
					val.GetResult();
					if (springManorAtmosphereLevelUpView.CurAtmosphere < springManorAtmosphereLevelUpView.CurMaxAtmosphere)
					{
						break;
					}
					val2 = springManorAtmosphereLevelUpView.UiViewSequence.PlaySequenceAsync("Full", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_01b8;
					IL_0090:
					val.GetResult();
					springManorAtmosphereLevelUpView.UiViewSequence.PlaySequence("LevelUp");
					springManorAtmosphereLevelUpView.RefreshBar(0f, springManorAtmosphereLevelUpView.CurNext);
					val2 = springManorAtmosphereLevelUpView.StartBarAnim(0, springManorAtmosphereLevelUpView.CurAtmosphere - springManorAtmosphereLevelUpView.CurNeed, springManorAtmosphereLevelUpView.CurNext);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_012f;
					IL_01b8:
					val.GetResult();
					break;
				}
				springManorAtmosphereLevelUpView.CloseMe();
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

		public SpringManorAtmosphereLevelUpView _003C_003E4__this;

		public int current;

		public int target;

		public int end;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorAtmosphereLevelUpView springManorAtmosphereLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num != 0)
				{
					springManorAtmosphereLevelUpView.StartValue = current;
					springManorAtmosphereLevelUpView.TargetValue = Math.Min(target, end);
					springManorAtmosphereLevelUpView.EndValue = end;
					springManorAtmosphereLevelUpView.RunBarAnim = true;
					springManorAtmosphereLevelUpView.RunBarAnimTime = 0f;
					springManorAtmosphereLevelUpView.BarAnimPromise.SetResult(default(UniTaskVoid));
					springManorAtmosphereLevelUpView.BarAnimPromise = new CustomPromise<UniTaskVoid>();
					val = springManorAtmosphereLevelUpView.BarAnimPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CStartBarAnim_003Ed__31>(ref val, ref this);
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

	private const int BAR_ANIM_TIME = 750;

	private ETipsType TipsType;

	private int PreLevel;

	private int PreAtmosphere;

	private int CurLevel;

	private int CurAtmosphere;

	private int CurMaxAtmosphere;

	private int PreNeed;

	private int PreNext;

	private int CurNeed;

	private int CurNext;

	protected TimerHandle? TickHandle;

	protected bool RunBarAnim;

	protected float RunBarAnimTime;

	protected int StartValue;

	protected int TargetValue;

	protected int EndValue;

	protected CustomPromise<UniTaskVoid> BarAnimPromise = new CustomPromise<UniTaskVoid>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SpringManorAtmosphereLevelUpViewData springManorAtmosphereLevelUpViewData = OpenParam as SpringManorAtmosphereLevelUpViewData;
		PreLevel = springManorAtmosphereLevelUpViewData.OldLevel;
		CurLevel = springManorAtmosphereLevelUpViewData.NewLevel;
		PreAtmosphere = springManorAtmosphereLevelUpViewData.OldAtmosphere;
		CurAtmosphere = springManorAtmosphereLevelUpViewData.NewAtmosphere;
		CurMaxAtmosphere = springManorAtmosphereLevelUpViewData.MaxAtmosphere;
		SpringManorConfig instance = SpringManorConfig.Instance;
		Nullable levelConfigById = instance.GetLevelConfigById(PreLevel);
		AtmosphereLevel value = levelConfigById.Value;
		PreNeed = value.AtmosphereNeed;
		value = levelConfigById.Value;
		PreNext = value.AtmosphereNext;
		Nullable levelConfigById2 = instance.GetLevelConfigById(CurLevel);
		value = levelConfigById2.Value;
		CurNeed = value.AtmosphereNeed;
		value = levelConfigById2.Value;
		CurNext = value.AtmosphereNext;
		if (CurLevel > PreLevel)
		{
			TipsType = ETipsType.LevelUp;
		}
		else
		{
			TipsType = ETipsType.ExpAdd;
		}
		UUIText? text = GetText(0);
		AActor obj = ((text != null) ? ((UActorComponent)text).GetOwner() : null);
		((AUIBaseActor)((obj is AUIBaseActor) ? obj : null)).OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		UUIText? text2 = GetText(2);
		AActor obj2 = ((text2 != null) ? ((UActorComponent)text2).GetOwner() : null);
		((AUIBaseActor)((obj2 is AUIBaseActor) ? obj2 : null)).OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
	}

	private void OnSequencePlayEvent(string seqName, string eventName)
	{
		if (eventName == "Max")
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.ShowTextNew("Spring26_Atmosphere_Max");
			}
		}
		else if (eventName == "LevelChange")
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.SetText(CurLevel.ToString(), true);
			}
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
		SetExpText(CurAtmosphere, CurMaxAtmosphere);
		switch (TipsType)
		{
		case ETipsType.LevelUp:
			RefreshBar(PreAtmosphere - PreNeed, PreNext);
			break;
		case ETipsType.ExpAdd:
			RefreshBar(PreAtmosphere - PreNeed, PreNext);
			break;
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		switch (TipsType)
		{
		case ETipsType.LevelUp:
			RunLevelUp();
			break;
		case ETipsType.ExpAdd:
			RunExpAdd();
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTick();
	}

	[AsyncStateMachine(typeof(_003CRunExpAdd_003Ed__21))]
	private UniTask RunExpAdd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunExpAdd_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunExpAdd_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunLevelUp_003Ed__22))]
	private UniTask RunLevelUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLevelUp_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLevelUp_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void Refresh(float delta)
	{
		if (RunBarAnim)
		{
			RunBarAnimTime += delta;
			float current = MathUtils.Instance.Lerp((float)StartValue, (float)TargetValue, RunBarAnimTime / 750f);
			RefreshBar(current, EndValue);
			if (RunBarAnimTime >= 750f)
			{
				EndBarAnim();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStartBarAnim_003Ed__31))]
	private UniTask StartBarAnim(int current, int target, int end)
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
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		RunBarAnim = false;
		BarAnimPromise.SetResult(default(UniTaskVoid));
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
		GetSprite(1).SetFillAmount(fillAmount);
	}

	private void SetExpTextVisible(bool bVisible)
	{
		((UUIItem)GetText(2)).SetUIActive(bVisible);
	}

	private void SetExpText(int current, int currentMax)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{current}/{currentMax}", true);
		}
	}

	private void SetExpMaxText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "MapTravelLevelCanUp_Text");
		SetExpTextVisible(bVisible: true);
	}

	private void SetLevelText(int level)
	{
		GetText(0).SetText(level.ToString(), true);
	}
}
