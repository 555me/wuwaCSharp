using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayAudioPlayer : UiPanelBase
{
	private class EInfoDisplayAudioPlayerComponents
	{
		public const int PlayToggle = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayAudioPlayer _003C_003E4__this;

		public string param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayAudioPlayer infoDisplayAudioPlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				}
				if (infoDisplayAudioPlayer.AudioPlayer != null)
				{
					UniTask val2 = infoDisplayAudioPlayer.AudioPlayer.SetAudioClipPathAndLoadAudio(param);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_007d;
				}
				goto end_IL_000e;
				IL_007d:
				val.GetResult();
				infoDisplayAudioPlayer.AudioPlayer.Start();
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

	private InfoDisplayAudioPlayerImpl? AudioPlayer;

	private UUIText? TextComponent;

	public void Initialize(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (RootActor != null && extendToggle != null)
		{
			AudioPlayer = new InfoDisplayAudioPlayerImpl((AActor)(object)RootActor, extendToggle);
		}
	}

	public void SetShowTextComponent(UUIText textComponent)
	{
		TextComponent = textComponent;
		TextComponent.SetText("00:00/00:00", true);
	}

	public void SetSpectrumCallBack(Action<TArray<float>, float> spectrumCall)
	{
		if (AudioPlayer != null)
		{
			AudioPlayer.SetSpectrumCallBack(spectrumCall);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		index = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickPlayAudioBtn));
		BtnBindInfo = list2;
	}

	public void OnTick(float deltaTime)
	{
		if (AudioPlayer == null)
		{
			return;
		}
		AudioPlayer.OnTick(deltaTime);
		if (AudioPlayer.IsPlaying())
		{
			string text = InfoDisplayModel.Instance.ConvertToHourMinuteString(AudioPlayer.GetCurrentRunningTimeInSecond());
			string text2 = InfoDisplayModel.Instance.ConvertToHourMinuteString(AudioPlayer.GetMaxDurationInSecond());
			if (TextComponent != null)
			{
				TextComponent.SetText(text + "/" + text2, true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__8))]
	public UniTask Refresh(string param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (AudioPlayer != null)
		{
			AudioPlayer.Release();
		}
	}

	private void OnClickPlayAudioBtn(EToggleState toggleState)
	{
		AudioPlayer?.OnClickPlayAudioBtn();
	}
}
