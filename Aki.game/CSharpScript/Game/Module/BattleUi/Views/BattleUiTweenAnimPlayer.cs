using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleUiTweenAnimPlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTweenAnimAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleUiTweenAnimPlayer _003C_003E4__this;

		public int componentType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected Obj, but got Unknown
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiTweenAnimPlayer battleUiTweenAnimPlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					float duration = battleUiTweenAnimPlayer.GetDuration(componentType);
					battleUiTweenAnimPlayer.PlayTweenAnim(componentType);
					CustomPromise promise = new CustomPromise();
					TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						promise.SetResult();
					}), duration * 1000f, (Stat)null, (string)null, true, 1f);
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTweenAnimAsync_003Ed__7>(ref val, ref this);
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

	protected Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	protected Dictionary<int, Action> TweenCallbackMap = new Dictionary<int, Action>();

	protected Dictionary<ULGUIPlayTween, FLGUIDelegateHandleWrapper> TweenDelegateWrapperMap = new Dictionary<ULGUIPlayTween, FLGUIDelegateHandleWrapper>();

	private const bool TsDebugLog = false;

	public void Clear(bool stopAll = false)
	{
		if (stopAll)
		{
			StopAll();
		}
		TweenAnimMap.Clear();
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

	public void InitTweenAnim(int componentType, UUIItem item, bool stopOnInited = false)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "BattleUiTweenAnimPlayer.InitTweenAnim : 参数item不能为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)item).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			list.Add((ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null));
		}
		TweenAnimMap[componentType] = list;
		if (stopOnInited)
		{
			StopTweenAnim(componentType);
		}
	}

	public void PlayTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTweenAnimAsync_003Ed__7))]
	public UniTask PlayTweenAnimAsync(int componentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTweenAnimAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentType = componentType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTweenAnimAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}

	public void ForceCompleteTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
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

	public void StopAll()
	{
		foreach (List<ULGUIPlayTweenComponent> value in TweenAnimMap.Values)
		{
			foreach (ULGUIPlayTweenComponent item in value)
			{
				item.Stop();
			}
		}
	}

	public void StopAllBut(List<int> exception)
	{
		foreach (KeyValuePair<int, List<ULGUIPlayTweenComponent>> item in TweenAnimMap)
		{
			if (exception != null && exception.Contains(item.Key))
			{
				continue;
			}
			foreach (ULGUIPlayTweenComponent item2 in item.Value)
			{
				item2.Stop();
			}
		}
	}

	public void Active(int componentType, bool bPlay)
	{
		if (bPlay)
		{
			PlayTweenAnim(componentType);
		}
		else
		{
			StopTweenAnim(componentType);
		}
	}

	public bool CheckIsPlaying(int componentType)
	{
		if (TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			foreach (ULGUIPlayTweenComponent item in value)
			{
				UWorld? world = GlobalData.World;
				ULGUIPlayTween playTween = item.GetPlayTween();
				if (ULTweenBPLibrary.IsTweening((UObject)(object)world, (playTween != null) ? playTween.GetTweener() : null))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasTweenAnim(int componentType)
	{
		if (TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return NoLinq.Any<ULGUIPlayTweenComponent>((IEnumerable<ULGUIPlayTweenComponent>)value, (Func<ULGUIPlayTweenComponent, bool>)((ULGUIPlayTweenComponent animation) => animation.GetPlayTween() != null));
		}
		return false;
	}

	public float GetDuration(int componentType)
	{
		float num = 0f;
		if (TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			foreach (ULGUIPlayTweenComponent item in value)
			{
				ULGUIPlayTween playTween = item.playTween;
				num = Math.Max((playTween != null) ? playTween.duration : 0f, num);
			}
		}
		return num;
	}

	public void SetTweenTimeScale(int componentType, float timeScale)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			ULGUIPlayTween playTween = item.GetPlayTween();
			ULTweener obj = ((playTween != null) ? playTween.GetTweener() : null);
			if (obj != null)
			{
				obj.SetSpeed(timeScale);
			}
		}
	}

	public void RegisterOnComplete(int componentType, Action callback)
	{
		if (TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value) && value.Count > 0)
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
}
