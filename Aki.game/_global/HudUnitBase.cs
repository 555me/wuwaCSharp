using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HudUnitBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HudUnitBase _003C_003E4__this;

		public string resourceId;

		public bool needSafeZone;

		public bool showAfterCreate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HudUnitBase hudUnitBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (num != 1)
				{
					hudUnitBase.ResourceId = resourceId;
					UUIItem battleViewUnit = UiLayer.Instance.GetBattleViewUnit((!needSafeZone) ? 1 : 3);
					UniTask val2;
					if (!showAfterCreate)
					{
						val2 = hudUnitBase.CreateByResourceIdAsync(resourceId, battleViewUnit, usePool: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_00a3;
					}
					val2 = hudUnitBase.CreateThenShowByResourceIdAsync(resourceId, battleViewUnit, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__5>(ref val, ref this);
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
				goto end_IL_000e;
				IL_00a3:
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

	public string? ResourceId;

	protected int VisibleState;

	protected Dictionary<int, ULGUIPlayTweenComponent[]>? TweenAnimMap;

	protected Dictionary<int, Action> TweenCallbackMap = new Dictionary<int, Action>();

	protected Dictionary<ULGUIPlayTween, FLGUIDelegateHandleWrapper> TweenDelegateWrapperMap = new Dictionary<ULGUIPlayTween, FLGUIDelegateHandleWrapper>();

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__5))]
	public UniTask Initialize(string resourceId, bool showAfterCreate, bool needSafeZone)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.showAfterCreate = showAfterCreate;
		obj.needSafeZone = needSafeZone;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Tick(float delta)
	{
	}

	public virtual void AfterTick(float delta)
	{
	}

	public void SetVisible(bool bVisible, int type = 0)
	{
		bool visible = GetVisible();
		VisibleState = VisibleStateUtil.SetVisible(VisibleState, bVisible, type);
		bool visible2 = GetVisible();
		if (visible != visible2 || GetActive() != visible2)
		{
			SetActive(bVisible);
		}
	}

	public bool GetVisible()
	{
		return VisibleStateUtil.GetVisible(VisibleState);
	}

	protected override void OnBeforeDestroy()
	{
		if (TweenAnimMap != null)
		{
			TweenAnimMap.Clear();
		}
		foreach (KeyValuePair<ULGUIPlayTween, FLGUIDelegateHandleWrapper> item in TweenDelegateWrapperMap)
		{
			var (val3, val4) = item;
			val3.UnregisterOnComplete(ref val4);
		}
		foreach (Action value in TweenCallbackMap.Values)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)value);
		}
		TweenDelegateWrapperMap.Clear();
		TweenCallbackMap.Clear();
	}

	public void SetAnchorOffset(float x, float y)
	{
		if (RootItem != null)
		{
			RootItem.SetAnchorOffsetX(x);
			RootItem.SetAnchorOffsetY(y);
		}
	}

	protected void InitTweenAnim(int componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			list.Add((ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null));
		}
		if (TweenAnimMap == null)
		{
			TweenAnimMap = new Dictionary<int, ULGUIPlayTweenComponent[]>();
		}
		TweenAnimMap[componentType] = list.ToArray();
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value);
		if (value != null)
		{
			ULGUIPlayTweenComponent[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play();
			}
		}
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value);
		if (value != null)
		{
			ULGUIPlayTweenComponent[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Stop();
			}
		}
	}

	public void RegisterOnComplete(int componentType, Action callback)
	{
		if (TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value) && value.Length != 0)
		{
			ULGUIPlayTween playTween = value[0].GetPlayTween();
			if (playTween != null)
			{
				FLGUIPlayTweenCompleteDynamicDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)callback);
				FLGUIDelegateHandleWrapper value2 = playTween.RegisterOnComplete(ref val);
				TweenCallbackMap.Add(componentType, callback);
				TweenDelegateWrapperMap.Add(playTween, value2);
			}
		}
	}

	public void ForceCompleteTweenAnim(int componentType)
	{
		if (TweenAnimMap == null || !TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value))
		{
			return;
		}
		for (int num = value.Length - 1; num >= 0; num--)
		{
			ULGUIPlayTween playTween = value[num].GetPlayTween();
			if (playTween != null)
			{
				ULTweener tweener = playTween.GetTweener();
				if (tweener != null)
				{
					tweener.ForceComplete();
				}
			}
		}
	}

	public bool CheckIsPlaying(int componentType)
	{
		if (TweenAnimMap == null)
		{
			return false;
		}
		if (TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value))
		{
			ULGUIPlayTweenComponent[] array = value;
			foreach (ULGUIPlayTweenComponent val in array)
			{
				UWorld? world = GlobalData.World;
				ULGUIPlayTween playTween = val.GetPlayTween();
				if (ULTweenBPLibrary.IsTweening((UObject)(object)world, (playTween != null) ? playTween.GetTweener() : null))
				{
					return true;
				}
			}
		}
		return false;
	}
}
