using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RhythmShipGameEndTipView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EViewComponent
	{
		BtnMask,
		TxtTitle,
		TxtAchieve,
		TexLevelBg,
		TexLevelIcon,
		TxtLevel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipGameEndTipView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipGameEndTipView rhythmShipGameEndTipView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiViewBase)rhythmShipGameEndTipView).OnPlayingStartSequenceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__10>(ref val2, ref this);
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
				if (!(rhythmShipGameEndTipView.OpenParam is RhythmShipGameEndTipViewOpenParam rhythmShipGameEndTipViewOpenParam))
				{
					Log.Instance.Error((ELogModule)328, (ELogAuthor)32, "RhythmShipGameEndTipView OpenParam is undefined", default(ReadOnlySpan<(string, object)>));
				}
				else if (rhythmShipGameEndTipViewOpenParam.Level < 1)
				{
					Log.Instance.Error((ELogModule)328, (ELogAuthor)32, "RhythmShipGameEndTipView Level is less than 1", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					string text = ((rhythmShipGameEndTipViewOpenParam.Level == 1) ? "play_ui_rhythmship_success_sss" : "play_ui_rhythmship_success_normal");
					AudioSystem.Instance.PostEvent(text);
				}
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

	private readonly string FcTextKey = "RhythmStageClear_02";

	private readonly string FpTextKey = "RhythmStageClear_03";

	private readonly string FinishTextKey = "RhythmStageClear_01";

	private readonly string AccuracyTextKey = "PrefabTextItem_1492520868_Text";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnBeforeShow()
	{
		if (!(OpenParam is RhythmShipGameEndTipViewOpenParam rhythmShipGameEndTipViewOpenParam))
		{
			Log.Instance.Error((ELogModule)328, (ELogAuthor)32, "RhythmShipGameEndTipView OpenParam is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (rhythmShipGameEndTipViewOpenParam.Level < 1)
		{
			Log.Instance.Error((ELogModule)328, (ELogAuthor)32, "RhythmShipGameEndTipView Level is less than 1", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(RhythmShipDefine.rhythmShipLevelRatingBgTexture[rhythmShipGameEndTipViewOpenParam.Level]);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(RhythmShipDefine.rhythmShipLevelRatingSettlementTexture[rhythmShipGameEndTipViewOpenParam.Level]);
		SetTextureByPath(resourcePath, GetTexture(3));
		SetTextureByPath(resourcePath2, GetTexture(4));
		if (rhythmShipGameEndTipViewOpenParam.IsFp)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), FpTextKey);
		}
		else if (rhythmShipGameEndTipViewOpenParam.IsFc)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), FcTextKey);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), FinishTextKey);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), AccuracyTextKey, new _003C_003Ez__ReadOnlySingleElementList<object>(rhythmShipGameEndTipViewOpenParam.Accuracy.ToString()));
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CloseMe();
		}), 500f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforePlayCloseSequence()
	{
		if (OpenParam is RhythmShipGameEndTipViewOpenParam { Callback: not null } rhythmShipGameEndTipViewOpenParam)
		{
			rhythmShipGameEndTipViewOpenParam.Callback();
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__10))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
