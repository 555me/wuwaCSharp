using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoLevelTipsView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunExpAdd_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArchipelagoLevelTipsView _003C_003E4__this;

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
			ArchipelagoLevelTipsView archipelagoLevelTipsView = _003C_003E4__this;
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
					_003CisFull_003E5__2 = archipelagoLevelTipsView.CurExpCount >= archipelagoLevelTipsView.CurTargetExp;
					val2 = archipelagoLevelTipsView.StartBarAnim(archipelagoLevelTipsView.PreCurExpCount, archipelagoLevelTipsView.CurExpCount, archipelagoLevelTipsView.CurTargetExp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExpAdd_003Ed__27>(ref val, ref this);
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
					val2 = archipelagoLevelTipsView.UiViewSequence.PlaySequenceAsync("Full", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExpAdd_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0119;
				}
				goto IL_0120;
				IL_0119:
				val.GetResult();
				goto IL_0120;
				IL_0120:
				archipelagoLevelTipsView.CloseMe();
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
	private struct _003CRunLevelUp_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArchipelagoLevelTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArchipelagoLevelTipsView archipelagoLevelTipsView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int num2;
				switch (num)
				{
				default:
					val2 = archipelagoLevelTipsView.StartBarAnim(archipelagoLevelTipsView.PreCurExpCount, archipelagoLevelTipsView.PreLevelTargetExp, archipelagoLevelTipsView.PreLevelTargetExp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0091;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01af;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023c;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0243:
					num2 = 500;
					val2 = TimerSystem.Instance.Wait((float)num2, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__28>(ref val, ref this);
						return;
					}
					break;
					IL_0091:
					val.GetResult();
					archipelagoLevelTipsView.UiViewSequence.PlaySequence("LevelChange");
					archipelagoLevelTipsView.OffsetTweenX?.PlayTween(archipelagoLevelTipsView.LevelLayout.GetRootUiItem().GetAnchorOffsetX(), archipelagoLevelTipsView.GetOffsetX(archipelagoLevelTipsView.CurLevel), 1f);
					archipelagoLevelTipsView.LevelLayout.GetLayoutItemByIndex(archipelagoLevelTipsView.PreLevel)?.PlaySmallAnim();
					archipelagoLevelTipsView.LevelLayout.GetLayoutItemByIndex(archipelagoLevelTipsView.CurLevel)?.PlayBigAnim();
					archipelagoLevelTipsView.RefreshBar(archipelagoLevelTipsView.CurExpCount, archipelagoLevelTipsView.CurTargetExp);
					archipelagoLevelTipsView.RefreshBarAdd(0f, archipelagoLevelTipsView.CurTargetExp);
					val2 = archipelagoLevelTipsView.StartBarAnim(0f, archipelagoLevelTipsView.CurExpCount, archipelagoLevelTipsView.CurTargetExp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_01af;
					IL_023c:
					val.GetResult();
					goto IL_0243;
					IL_01af:
					val.GetResult();
					if (archipelagoLevelTipsView.CurExpCount >= archipelagoLevelTipsView.CurTargetExp)
					{
						val2 = archipelagoLevelTipsView.UiViewSequence.PlaySequenceAsync("Full", new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelUp_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_023c;
					}
					goto IL_0243;
				}
				val.GetResult();
				archipelagoLevelTipsView.CloseMe();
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
	private struct _003CStartBarAnim_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArchipelagoLevelTipsView _003C_003E4__this;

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
			ArchipelagoLevelTipsView archipelagoLevelTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					archipelagoLevelTipsView.StartValue = current;
					archipelagoLevelTipsView.TargetValue = Math.Min(target, end);
					archipelagoLevelTipsView.EndValue = end;
					archipelagoLevelTipsView.RunBarAnim = true;
					archipelagoLevelTipsView.RunBarAnimTime = 0f;
					archipelagoLevelTipsView.BarAnimPromise.SetResult();
					archipelagoLevelTipsView.BarAnimPromise = new CustomPromise();
					UniTask promise = archipelagoLevelTipsView.BarAnimPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartBarAnim_003Ed__38>(ref val, ref this);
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

	private GenericLayout<LevelItemGrid, int> LevelLayout;

	private float LevelItemWidth;

	private LguiFloatTween? OffsetTweenX;

	private float LevelItemSpacing;

	protected TimerHandle? TickHandle;

	protected int BarAnimTime = ConfigCommonParamById.GetIntConfig("TravelExpBarDisplayTime").Value;

	protected bool RunBarAnim;

	protected float RunBarAnimTime;

	protected float StartValue;

	protected float TargetValue;

	protected float EndValue;

	protected CustomPromise BarAnimPromise = new CustomPromise();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		OffsetTweenX = new LguiFloatTween();
		OffsetTweenX.BindUpdateTween(UpdateOffsetX);
		OffsetTweenX.BindCompleteTween(OnCompleteOffsetX);
		ActivityArchipelagoData activityArchipelagoData = OpenParam as ActivityArchipelagoData;
		PreLevel = activityArchipelagoData.LastTravelLevel;
		CurLevel = activityArchipelagoData.TravelLevel;
		PreExpTotalCount = activityArchipelagoData.LastExpCount;
		CurExpTotalCount = activityArchipelagoData.GetExpItemCount();
		PreCurExpCount = activityArchipelagoData.LastCurrentExpCount;
		activityArchipelagoData.TravelLevelData.TryGetValue(PreLevel, out IArchipelagoLevelData value);
		PreLevelTargetExp = value.TargetExp;
		CurExpCount = activityArchipelagoData.GetCurrentExp();
		CurTargetExp = activityArchipelagoData.GetCurrentTargetExp();
		if (CurLevel == activityArchipelagoData.MaxTravelLevel)
		{
			CurExpCount = CurTargetExp;
		}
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
		LevelLayout = new GenericLayout<LevelItemGrid, int>((UUILayoutBase)(object)GetHorizontalLayout(2), OnCreateItem);
		LevelItemWidth = GetItem(3).Width;
		LevelItemSpacing = GetHorizontalLayout(2).Spacing;
		RefreshLayout(activityArchipelagoData.MaxTravelLevel);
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
		switch (TipsType)
		{
		case ETipsType.LevelUpAndExpAdd:
			SetExpText(CurExpTotalCount - PreExpTotalCount);
			SetExpTextVisible(bVisible: true);
			RefreshBar(PreLevelTargetExp, PreLevelTargetExp);
			RefreshBarAdd(PreLevelTargetExp, PreLevelTargetExp);
			break;
		case ETipsType.ExpAdd:
			SetExpText(CurExpCount - PreCurExpCount);
			SetExpTextVisible(bVisible: true);
			RefreshBar(CurExpCount, CurTargetExp);
			RefreshBarAdd(PreCurExpCount, CurTargetExp);
			break;
		case ETipsType.LevelUp:
			SetExpTextVisible(bVisible: false);
			RefreshBar(PreLevelTargetExp, PreLevelTargetExp);
			RefreshBarAdd(PreLevelTargetExp, PreLevelTargetExp);
			break;
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		switch (TipsType)
		{
		case ETipsType.LevelUpAndExpAdd:
			UniTaskExtensions.Forget(RunLevelUp());
			break;
		case ETipsType.ExpAdd:
			UniTaskExtensions.Forget(RunExpAdd());
			break;
		case ETipsType.LevelUp:
			UniTaskExtensions.Forget(RunLevelUp());
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTick();
		OffsetTweenX?.Destroy();
	}

	private void UpdateOffsetX(float value)
	{
		UUIItem? rootUiItem = LevelLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetAnchorOffsetX(value);
		}
	}

	private void OnCompleteOffsetX()
	{
		LevelLayout.GetLayoutItemByIndex(CurLevel)?.PlayLevelUpAnim();
	}

	private void RefreshLayout(int maxLevel)
	{
		List<int> list = new List<int>();
		for (int i = 0; i <= maxLevel; i++)
		{
			list.Add(i);
		}
		LevelLayout.RefreshByData(list, () =>
		{
			LevelLayout.SelectGridProxy(PreLevel);
		});
		UUIItem? rootUiItem = LevelLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetAnchorOffsetX(GetOffsetX(PreLevel));
		}
	}

	private float GetOffsetX(int index)
	{
		return 0f - ((float)index * (LevelItemWidth + LevelItemSpacing) + LevelItemWidth * 0.5f);
	}

	private LevelItemGrid OnCreateItem()
	{
		return new LevelItemGrid();
	}

	[AsyncStateMachine(typeof(_003CRunExpAdd_003Ed__27))]
	private UniTask RunExpAdd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunExpAdd_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunExpAdd_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunLevelUp_003Ed__28))]
	private UniTask RunLevelUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLevelUp_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLevelUp_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void Refresh(float delta)
	{
		if (TickHandle != null && RunBarAnim)
		{
			RunBarAnimTime += delta;
			float current = MathUtils.Instance.Lerp(StartValue, TargetValue, RunBarAnimTime / (float)BarAnimTime);
			RefreshBarAdd(current, EndValue);
			if (RunBarAnimTime >= (float)BarAnimTime)
			{
				EndBarAnim();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CStartBarAnim_003Ed__38))]
	private UniTask StartBarAnim(float current, float target, float end)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartBarAnim_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.current = current;
		obj.target = target;
		obj.end = end;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartBarAnim_003Ed__38>(ref obj);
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
		float fillAmount = ((target > 0f) ? MathUtils.Instance.Clamp(current / target, 0f, 1f) : 0f);
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
	}

	private void RefreshBarAdd(float current, float target)
	{
		float fillAmount = ((target > 0f) ? MathUtils.Instance.Clamp(current / target, 0f, 1f) : 0f);
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
	}

	private void SetExpTextVisible(bool bVisible)
	{
		GetItem(6).SetUIActive(bVisible);
	}

	private void SetExpText(int expCount)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "NewFederationLevelUpTipsExp_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(expCount));
	}

	private void SetExpMaxText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "NewFederationLevelCanUp_Text");
		SetExpTextVisible(bVisible: true);
	}
}
