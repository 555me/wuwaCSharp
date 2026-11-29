using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AudioEventPool
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAudioEvent_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UAkAudioEvent> _003C_003Et__builder;

		public string @event;

		public AudioEventPool _003C_003E4__this;

		private Awaiter<UAkAudioEvent?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AudioEventPool audioEventPool = _003C_003E4__this;
			UAkAudioEvent result;
			try
			{
				Awaiter<UAkAudioEvent> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				}
				string @event = this.@event;
				AudioEventPool audioEventPool2 = _003C_003E4__this;
				AudioEventPoolItem item = null;
				audioEventPool.AudioEventMap.TryGetValue(@event, out item);
				if (item?.AudioEvent == null || !((UnrealObject)item.AudioEvent).IsValid())
				{
					string path = "/Game/Aki/WwiseAudio/Events/" + @event + "." + @event;
					UniTaskCompletionSource<UAkAudioEvent?> tcs = new UniTaskCompletionSource<UAkAudioEvent>();
					ResourceSystem.Instance.LoadAsync<UAkAudioEvent>(path, (Action<UAkAudioEvent?, string>?)((UAkAudioEvent? audioEvent, string _) =>
					{
						if (audioEvent == null || !((UnrealObject)audioEvent).IsValid())
						{
							Log.Instance.Error((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] AudioEvent 加载失败", ("Event", (object)@event));
							tcs.TrySetResult((UAkAudioEvent)null);
						}
						else
						{
							if (item != null)
							{
								item.UpdateEvent(audioEvent);
							}
							else
							{
								AudioEventPoolItem value = new AudioEventPoolItem(audioEvent);
								audioEventPool2.AudioEventMap[@event] = value;
								audioEventPool2.AudioEventList.Add(@event);
							}
							tcs.TrySetResult(audioEvent);
						}
					}), 100, "js_undefined");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAkAudioEvent>, _003CGetAudioEvent_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0142;
				}
				item.LastActiveTime = Time.Instance.Now;
				result = item.AudioEvent;
				goto end_IL_000e;
				IL_0142:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private float ElapsedTime;

	private readonly int CheckInterval = 10000;

	private readonly int CacheLifeTime = 60000;

	private readonly Dictionary<string, AudioEventPoolItem> AudioEventMap = new Dictionary<string, AudioEventPoolItem>();

	private readonly Dictionary<string, UAkAudioEvent> PreloadAudioEventMap = new Dictionary<string, UAkAudioEvent>();

	private readonly List<string> AudioEventList = new List<string>();

	private bool IsInCacheClear;

	private int CurrentClearIndex;

	public void PreloadAudioEvent(string @event)
	{
		if (string.IsNullOrEmpty(@event) || PreloadAudioEventMap.ContainsKey(@event))
		{
			return;
		}
		string path = "/Game/Aki/WwiseAudio/Events/" + @event + "." + @event;
		ResourceSystem.Instance.LoadAsync<UAkAudioEvent>(path, (Action<UAkAudioEvent?, string>?)((UAkAudioEvent? audioEvent, string _) =>
		{
			if (audioEvent == null || !((UnrealObject)audioEvent).IsValid())
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[Core.AudioEventPool] AudioEvent 加载失败", ("Event", (object)@event));
			}
			else if (!PreloadAudioEventMap.ContainsKey(@event))
			{
				PreloadAudioEventMap[@event] = audioEvent;
			}
		}), 100, "js_undefined");
	}

	public void ReleaseAudioEvent(string @event)
	{
		if (!string.IsNullOrEmpty(@event))
		{
			PreloadAudioEventMap.Remove(@event);
		}
	}

	[AsyncStateMachine(typeof(_003CGetAudioEvent_003Ed__10))]
	public UniTask<UAkAudioEvent?> GetAudioEvent(string @event)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAudioEvent_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UAkAudioEvent>.Create();
		obj._003C_003E4__this = this;
		obj.@event = @event;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAudioEvent_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Tick(float delta)
	{
		if (IsInCacheClear)
		{
			int num = CurrentClearIndex;
			while (num >= 0 && num > CurrentClearIndex - 5)
			{
				string key = AudioEventList[num];
				AudioEventPoolItem value = null;
				AudioEventMap.TryGetValue(key, out value);
				if (value?.AudioEvent == null || !((UnrealObject)value.AudioEvent).IsValid())
				{
					AudioEventMap.Remove(key);
					AudioEventList.RemoveAt(num);
				}
				else if (UAkGameplayStatics.IsAudioEventActive(value.AudioEvent))
				{
					value.LastActiveTime = Time.Instance.Now;
				}
				else if (Time.Instance.Now - value.LastActiveTime >= (double)CacheLifeTime)
				{
					value.Destroy();
					AudioEventMap.Remove(key);
					AudioEventList.RemoveAt(num);
				}
				num--;
			}
			if (num < 0)
			{
				IsInCacheClear = false;
			}
			else
			{
				CurrentClearIndex = num;
			}
		}
		else
		{
			ElapsedTime += delta;
			if (ElapsedTime > (float)CheckInterval)
			{
				IsInCacheClear = true;
				CurrentClearIndex = AudioEventList.Count - 1;
				ElapsedTime = 0f;
			}
		}
	}
}
