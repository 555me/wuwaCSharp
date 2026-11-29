using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;

public class MapLifeEventDispatcher
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnWorldMapBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapLifeEventDispatcher _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapLifeEventDispatcher mapLifeEventDispatcher = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					Dictionary<EMapLifeEventListenerType, MapLifeEventListener>.Enumerator enumerator = mapLifeEventDispatcher.Listeners.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<EMapLifeEventListenerType, MapLifeEventListener> current = enumerator.Current;
							EMapLifeEventListenerType key = current.Key;
							MapLifeEventListener value = current.Value;
							Dictionary<EMapLifeEventListenerType, IMapLifeEventTriggerParam>? mapLifeEventListenerTriggerMap = MapModel.Instance.MapLifeEventListenerTriggerMap;
							if (mapLifeEventListenerTriggerMap != null && mapLifeEventListenerTriggerMap.TryGetValue(key, out IMapLifeEventTriggerParam value2) && value2.State)
							{
								list.Add(value.OnWorldMapBeforeStartAsync());
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnWorldMapBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private readonly BaseMap? TargetExpressionMap;

	private readonly Dictionary<EMapLifeEventListenerType, MapLifeEventListener> Listeners;

	public MapLifeEventDispatcher(BaseMap map)
	{
		TargetExpressionMap = map;
		Listeners = new Dictionary<EMapLifeEventListenerType, MapLifeEventListener> { [EMapLifeEventListenerType.SceneGameplayUnlock] = new MapSceneGameplayUnlock(TargetExpressionMap) };
	}

	[AsyncStateMachine(typeof(_003COnWorldMapBeforeStartAsync_003Ed__3))]
	public UniTask OnWorldMapBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnWorldMapBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnWorldMapBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnWorldMapBeforeShow()
	{
		foreach (KeyValuePair<EMapLifeEventListenerType, MapLifeEventListener> listener in Listeners)
		{
			EMapLifeEventListenerType key = listener.Key;
			MapLifeEventListener value = listener.Value;
			Dictionary<EMapLifeEventListenerType, IMapLifeEventTriggerParam>? mapLifeEventListenerTriggerMap = MapModel.Instance.MapLifeEventListenerTriggerMap;
			if (mapLifeEventListenerTriggerMap != null && mapLifeEventListenerTriggerMap.TryGetValue(key, out IMapLifeEventTriggerParam value2) && value2.State)
			{
				value.OnWorldMapBeforeShow();
			}
		}
	}

	public void OnWorldMapAfterShow()
	{
		foreach (KeyValuePair<EMapLifeEventListenerType, MapLifeEventListener> listener in Listeners)
		{
			EMapLifeEventListenerType key = listener.Key;
			MapLifeEventListener value = listener.Value;
			Dictionary<EMapLifeEventListenerType, IMapLifeEventTriggerParam>? mapLifeEventListenerTriggerMap = MapModel.Instance.MapLifeEventListenerTriggerMap;
			if (mapLifeEventListenerTriggerMap != null && mapLifeEventListenerTriggerMap.TryGetValue(key, out IMapLifeEventTriggerParam value2) && value2.State)
			{
				value.OnWorldMapAfterShow();
			}
		}
	}

	public void OnWorldBeforeDestroy()
	{
	}
}
