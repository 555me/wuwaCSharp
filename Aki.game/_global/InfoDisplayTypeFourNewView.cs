using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayTypeFourNewView : UiTickViewBase
{
	private class EInfoDisplayTypeFourNewView
	{
		public const int TextContent = 0;

		public const int TextTimer = 1;

		public const int AudioItem = 2;

		public const int BtnClose = 3;

		public const int TextTitle = 4;

		public const int NiagaraSoundWave = 5;

		public const int NiagaraSoundWaveRe = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAudioPlayer_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayTypeFourNewView _003C_003E4__this;

		public int configId;

		private string _003CaudioClipPath_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayTypeFourNewView infoDisplayTypeFourNewView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				UniTask val2;
				if (infoDisplayTypeFourNewView.AudioPlayer != null)
				{
					_003CaudioClipPath_003E5__2 = InfoDisplayModuleConfig.Instance.GetInfoDisplayAudio(configId);
					UUIItem item = infoDisplayTypeFourNewView.GetItem(2);
					if (((item != null) ? ((UActorComponent)item).GetOwner() : null) != null)
					{
						val2 = infoDisplayTypeFourNewView.AudioPlayer.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAudioPlayer_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
				}
				goto end_IL_000e;
				IL_0128:
				val.GetResult();
				infoDisplayTypeFourNewView.SetNiagaraActive(isActive: true);
				infoDisplayTypeFourNewView.AudioPlayer.SetOnAudioEnd(infoDisplayTypeFourNewView.OnAudioEnd);
				infoDisplayTypeFourNewView.AudioPlayer.SetOnPlay(infoDisplayTypeFourNewView.OnAudioPlay);
				infoDisplayTypeFourNewView.AudioPlayer.SetOnPause(infoDisplayTypeFourNewView.OnAudioPause);
				goto end_IL_000e;
				IL_00be:
				val.GetResult();
				val2 = infoDisplayTypeFourNewView.AudioPlayer.InitAudioPlayer(_003CaudioClipPath_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAudioPlayer_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0128;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CaudioClipPath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CaudioClipPath_003E5__2 = null;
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

	private const string NIAGARA_PARAM_WPO_KEY = "WPO";

	private const float NIAGARA_PARAM_WPO_ACTIVE = 3f;

	private const float NIAGARA_PARAM_WPO_INACTIVE = 0f;

	private const string NIAGARA_PARAM_DISSOLVE_KEY = "Dissolve";

	private const float NIAGARA_PARAM_DISSOLVE_ACTIVE = 1f;

	private const float NIAGARA_PARAM_DISSOLVE_INACTIVE = 0f;

	private const float NIAGARA_INTERP_TIME = 100f;

	private InfoDisplayAudioPlayerWithProgress? AudioPlayer;

	private UUINiagara? NiagaraSoundWave;

	private bool NeedInterpNiagara;

	private float InterpTime;

	private bool ReverseInterp;

	public InfoDisplayTypeFourNewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		int configId = InfoDisplayModel.Instance.CurrentInformationId();
		AudioPlayer = new InfoDisplayAudioPlayerWithProgress();
		NiagaraSoundWave = GetUiNiagara(5);
		InitView(configId);
		InitAudioPlayer(configId);
	}

	protected override void OnTick(float delta)
	{
		AudioPlayer?.Tick(delta);
		TickNiagaraInterp(delta);
	}

	[AsyncStateMachine(typeof(_003CInitAudioPlayer_003Ed__14))]
	private UniTask InitAudioPlayer(int configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAudioPlayer_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAudioPlayer_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitView(int configId)
	{
		string infoDisplayTitle = InfoDisplayModuleConfig.Instance.GetInfoDisplayTitle(configId);
		UUIText text = GetText(4);
		if (text != null)
		{
			text.SetText(infoDisplayTitle, true);
		}
		string infoDisplayDesc = InfoDisplayModuleConfig.Instance.GetInfoDisplayDesc(configId);
		UUIText text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(infoDisplayDesc, true);
		}
	}

	private void InternalClose()
	{
		AudioPlayer?.Stop();
		CloseMe();
	}

	private void SetNiagaraActive(bool isActive)
	{
		NeedInterpNiagara = true;
		InterpTime = 0f;
		ReverseInterp = !isActive;
	}

	private void NiagaraInterpImp(UUINiagara? niagara, float t)
	{
		if (niagara != null)
		{
			float num = (ReverseInterp ? (3f - t * 3f) : (0f + t * 3f));
			niagara.SetNiagaraVarFloat("WPO", num);
			float num2 = (ReverseInterp ? (1f - t * 1f) : (0f + t * 1f));
			niagara.SetNiagaraVarFloat("Dissolve", num2);
		}
	}

	private void TickNiagaraInterp(float deltaTime)
	{
		if (NeedInterpNiagara)
		{
			InterpTime += deltaTime;
			float num = InterpTime / 100f;
			if (num >= 1f)
			{
				NeedInterpNiagara = false;
				InterpTime = 0f;
				num = 1f;
			}
			NiagaraInterpImp(NiagaraSoundWave, num);
		}
	}

	private void OnClickClose()
	{
		InternalClose();
	}

	private void OnAudioEnd()
	{
		InternalClose();
	}

	private void OnAudioPlay()
	{
		SetNiagaraActive(isActive: true);
	}

	private void OnAudioPause()
	{
		SetNiagaraActive(isActive: false);
	}
}
