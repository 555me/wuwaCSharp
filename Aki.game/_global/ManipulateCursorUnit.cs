using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ManipulateCursorUnit : HudUnitBase
{
	private enum EChildType
	{
		IconSprite,
		ThrowSprite,
		ArrowItem,
		ProcessItem,
		ProcessSprite,
		LockNode,
		ActivateEffect,
		AnimStart,
		AnimProcess,
		AnimComplete,
		AnimInterrupted,
		AnimBanned,
		AnimClose,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ManipulateCursorUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ManipulateCursorUnit manipulateCursorUnit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					manipulateCursorUnit.ArrowItem = manipulateCursorUnit.GetItem(2);
					manipulateCursorUnit.ProcessItem = manipulateCursorUnit.GetItem(3);
					manipulateCursorUnit.ProcessSprite = manipulateCursorUnit.GetSprite(4);
					if (!Info.Instance.IsInTouch())
					{
						UUIItem item = manipulateCursorUnit.GetItem(13);
						if (item != null)
						{
							manipulateCursorUnit.KeyItem = new CombineKeyItem();
							manipulateCursorUnit.KeyItem.SkipDestroyActor = true;
							UniTask val = manipulateCursorUnit.KeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
								return;
							}
							goto IL_00d5;
						}
					}
					else
					{
						manipulateCursorUnit.IconSprite = manipulateCursorUnit.GetSprite(0);
						manipulateCursorUnit.ThrowSprite = manipulateCursorUnit.GetSprite(1);
						((UUIItem)manipulateCursorUnit.IconSprite).SetUIActive(true);
						((UUIItem)manipulateCursorUnit.ThrowSprite).SetUIActive(false);
					}
					goto IL_011b;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00d5;
				IL_011b:
				manipulateCursorUnit.InitAllTweenAnim();
				manipulateCursorUnit.Appear();
				if (manipulateCursorUnit.ProcessSpeed > 0f)
				{
					UUIItem? processItem = manipulateCursorUnit.ProcessItem;
					if (processItem != null)
					{
						processItem.SetUIActive(true);
					}
				}
				goto end_IL_000e;
				IL_00d5:
				val2.GetResult();
				manipulateCursorUnit.SetKeyAction("幻象1");
				goto IL_011b;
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

	private const int CLOSE_ANIM_TIME = 300;

	private const float RAD_2_DEG = 180f / (float)Math.PI;

	private FRotator RotatorCache = new FRotator();

	private UUISprite? IconSprite;

	private UUISprite? ThrowSprite;

	private UUIItem? ArrowItem;

	private CombineKeyItem? KeyItem;

	private UUIItem? ProcessItem;

	private UUISprite? ProcessSprite;

	private TimerHandle? CloseTimer;

	private Action? CloseAnimCallback;

	private bool IsActive;

	private float ProcessSpeed;

	private double StartProcessTime;

	private bool IsCastTarget;

	private string? IconPath;

	private ULGUISpriteData_BaseObject? DefaultIconSpriteData;

	private int LoadHandleId;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((13, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		DestroyCloseTimer();
		if (!string.IsNullOrEmpty(IconPath) && DefaultIconSpriteData != null && IconSprite != null)
		{
			((UUISpriteBase)IconSprite).SetSprite(DefaultIconSpriteData, false);
		}
		IconPath = null;
		DefaultIconSpriteData = null;
		IconSprite = null;
		ThrowSprite = null;
		ArrowItem = null;
		if (KeyItem != null)
		{
			KeyItem.Destroy();
			KeyItem = null;
		}
		ProcessItem = null;
		ProcessSprite = null;
		CloseAnimCallback = null;
		if (LoadHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
			LoadHandleId = 0;
		}
		base.OnBeforeDestroy();
	}

	public void Refresh(bool isInScreen, Vector2D position, bool isCastTarget)
	{
		UpdateProcess();
		RotatorCache.Yaw = (float)(Math.Atan2(position.Y, position.X) * 57.2957763671875 - 90.0);
		RotatorCache.Roll = 0f;
		RotatorCache.Pitch = 0f;
		bool flag = !isInScreen;
		if (ArrowItem.IsUIActiveInHierarchy() != flag)
		{
			ArrowItem.SetUIActive(flag);
		}
		if (flag)
		{
			ArrowItem.SetUIRelativeRotation(ref RotatorCache);
		}
		SetAnchorOffset((float)position.X, (float)position.Y);
		SetIsCastTarget(isCastTarget);
	}

	private void SetIsCastTarget(bool isCastTarget)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (IsCastTarget == isCastTarget)
		{
			return;
		}
		IsCastTarget = isCastTarget;
		if ((int)Info.Instance.OperationType == 2)
		{
			if (isCastTarget)
			{
				SetKeyAction("攻击");
			}
			else
			{
				SetKeyAction("幻象1");
			}
		}
		else
		{
			((UUIItem)IconSprite).SetUIActive(!isCastTarget);
			((UUIItem)ThrowSprite).SetUIActive(isCastTarget);
		}
	}

	public void SetIconPath(string? iconPath)
	{
		if (IconSprite == null || IconPath == iconPath)
		{
			return;
		}
		if (IconPath == null && DefaultIconSpriteData == null)
		{
			DefaultIconSpriteData = ((UUISpriteBase)IconSprite).GetSprite();
		}
		IconPath = iconPath;
		if (LoadHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
			LoadHandleId = 0;
		}
		if (iconPath == null)
		{
			((UUISpriteBase)IconSprite).SetSprite(DefaultIconSpriteData, false);
			((UUIItem)IconSprite).SetUIActive(true);
			return;
		}
		((UUIItem)IconSprite).SetUIActive(false);
		LoadHandleId = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(iconPath, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? spriteData, string _) =>
		{
			if (IconSprite != null && !(IconPath != iconPath) && spriteData != null)
			{
				((UUISpriteBase)IconSprite).SetSprite(spriteData, false);
				((UUIItem)IconSprite).SetUIActive(true);
			}
		}), (EResourceLoadPriority)103, MemoryTag);
	}

	public void SetKeyAction(string actionName)
	{
		KeyItem?.RefreshAction(actionName);
	}

	public void StartProcess(float totalSeconds)
	{
		UUIItem? processItem = ProcessItem;
		if (processItem != null)
		{
			processItem.SetUIActive(true);
		}
		SetProcess(0f);
		if (totalSeconds > 0f)
		{
			ProcessSpeed = 1f / (totalSeconds * (float)TimeUtil.Instance.InverseMillisecond);
		}
		else
		{
			ProcessSpeed = 0f;
		}
		StartProcessTime = Time.Instance.WorldTime;
	}

	public void EndProcess(bool resetProcess)
	{
		StopProcessAnim();
		ProcessSpeed = 0f;
		if (resetProcess)
		{
			SetProcess(0f);
		}
	}

	private void UpdateProcess()
	{
		if (!(ProcessSpeed <= 0f))
		{
			float process = MathF.Min((float)((Time.Instance.WorldTime - StartProcessTime) * (double)ProcessSpeed), 1f);
			SetProcess(process);
		}
	}

	private void SetProcess(float percent)
	{
		UUISprite? processSprite = ProcessSprite;
		if (processSprite != null)
		{
			processSprite.SetFillAmount(percent);
		}
	}

	public void PlayActivateEffect()
	{
		UUINiagara? uiNiagara = GetUiNiagara(6);
		((UUIItem)uiNiagara).SetUIActive(true);
		uiNiagara.ActivateSystem(true);
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(12);
	}

	public void Appear()
	{
		IsActive = true;
		DestroyCloseTimer();
		if (!InAsyncLoading())
		{
			UUISprite? iconSprite = IconSprite;
			if (iconSprite != null)
			{
				((UUIItem)iconSprite).SetAlpha(1f);
			}
			UUISprite? throwSprite = ThrowSprite;
			if (throwSprite != null)
			{
				((UUIItem)throwSprite).SetAlpha(1f);
			}
			UUIItem? arrowItem = ArrowItem;
			if (arrowItem != null)
			{
				arrowItem.SetAlpha(1f);
			}
		}
	}

	public void PlayStartAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(7);
		}
	}

	public void PlayCompleteAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(9);
		}
	}

	public void PlayInterruptedAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(10);
		}
	}

	public void PlayProcessAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(8);
		}
	}

	public void StopProcessAnim()
	{
		if (IsActive)
		{
			StopTweenAnim(8);
		}
	}

	public void PlayCloseAnim(float delay)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		if (!IsActive)
		{
			return;
		}
		IsActive = false;
		DestroyCloseTimer();
		if (InAsyncLoading())
		{
			CloseAnimCallback?.Invoke();
		}
		else if (delay > 20f)
		{
			CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OnCloseTimerEnd();
			}), (float)(int)delay, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			OnCloseAnimTimerEnd();
		}
	}

	private void OnCloseTimerEnd()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnCloseAnimTimerEnd();
		}), 300f, (Stat)null, (string)null, true, 1f);
		UUIItem? processItem = ProcessItem;
		if (processItem != null)
		{
			processItem.SetUIActive(false);
		}
		PlayTweenAnim(12);
	}

	private void OnCloseAnimTimerEnd()
	{
		CloseTimer = null;
		CloseAnimCallback?.Invoke();
	}

	public void StopCloseAnim()
	{
		DestroyCloseTimer();
		UUIItem? processItem = ProcessItem;
		if (processItem != null)
		{
			processItem.SetUIActive(false);
		}
		StopTweenAnim(12);
	}

	private void DestroyCloseTimer()
	{
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
		}
	}

	public void SetCloseAnimCallback(Action closeAnimCallback)
	{
		CloseAnimCallback = closeAnimCallback;
	}

	public ManipulateCursorUnit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
