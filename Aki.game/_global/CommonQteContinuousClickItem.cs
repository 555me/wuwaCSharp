using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteContinuousClickItem : CommonQteItemBase<CommonQteContinuousClickContext>
{
	private enum EChildType
	{
		BtnMain,
		ProgressBar,
		DescText,
		DurationPanel,
		DurationBar,
		AnimItem,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteContinuousClickItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteContinuousClickItem commonQteContinuousClickItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (!commonQteContinuousClickItem.IsMobile)
				{
					commonQteContinuousClickItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteContinuousClickItem.GetItem(6);
					if (item != null)
					{
						UniTask val2 = commonQteContinuousClickItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_0097;
					}
				}
				goto end_IL_000e;
				IL_0097:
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private Number CurrentProgress = Number.op_Implicit(0);

	private SCommonQte_ContinuousClick? ContinuousClickConfig;

	private UUIButtonComponent? BtnMain;

	private UUITexture? ProgressBar;

	private UUISliderComponent? DurationBar;

	private InputMultiKeyItem? KeyItem;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISliderComponent))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((5, typeof(UUIItem)));
			ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		BtnMain = GetButton(0);
		ProgressBar = GetTexture(1);
		DurationBar = GetSlider(4);
		UUISliderComponent? durationBar = DurationBar;
		if (durationBar != null)
		{
			durationBar.SetValue(1f, true);
		}
		UUISliderComponent? durationBar2 = DurationBar;
		if (durationBar2 != null)
		{
			((UUISelectableComponent)durationBar2).SetSelfInteractive(false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			btnMain.OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
			}));
		}
		if (KeyItem != null)
		{
			KeyItem?.Hide();
		}
		else
		{
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		SetUiActive(visibility: false);
		if (Info.Instance.IsInTouch())
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
		else
		{
			UUIItem item3 = GetItem(5);
			LevelSequencePlayer = new LevelSequencePlayer(item3);
			SetAttachRootItem(item3);
		}
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			((FScriptDelegate)btnMain.OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteContinuousClickContext;
	}

	protected override void OnRefreshActionUi(string action)
	{
		if (!IsMobile)
		{
			InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = action
			};
			KeyItem?.RefreshByActionOrAxis(actionOrAxisKeyItem);
			KeyItem?.Show();
		}
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		ContinuousClickConfig = uiConfig as SCommonQte_ContinuousClick;
		SCommonQte_ContinuousClick? continuousClickConfig = ContinuousClickConfig;
		if (continuousClickConfig != null && continuousClickConfig.HideProgressBar)
		{
			GetItem(1).SetUIActive(false);
		}
		string text = ContinuousClickConfig?.UIConfig.TextId;
		UUIText text2 = GetText(2);
		if (!StringUtils.IsEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(text2, text);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(CommonQteContext != null && !CommonQteContext.IsPermanent);
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		if (IsQteInteractive && !IsMobile)
		{
			KeyItem?.Show();
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
			if (!IsQteEnd)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Tips");
				if (!IsMobile)
				{
					KeyItem?.Show();
				}
				IsQteStart = true;
				IsQteInteractive = true;
			}
			break;
		case "Close":
		case "Fail":
			Destroy();
			break;
		}
	}

	protected override void OnInputPress()
	{
		CommonQteContinuousClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			CommonQteContext.Response();
			RefreshProgress();
		}
	}

	protected override void OnHandleQteEnd()
	{
		LevelSequencePlayer?.StopCurrentSequence();
		SCommonQte_ContinuousClick? continuousClickConfig = ContinuousClickConfig;
		if (continuousClickConfig == null || !continuousClickConfig.EnableForceFailMode)
		{
			CommonQteContinuousClickContext? commonQteContext = CommonQteContext;
			if (commonQteContext == null || !commonQteContext.IsFail())
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Close");
				return;
			}
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
	}

	protected override void OnTickQteItem(float delta)
	{
		CommonQteContinuousClickContext commonQteContext = CommonQteContext;
		SCommonQte_ContinuousClick? continuousClickConfig = ContinuousClickConfig;
		if (continuousClickConfig != null && continuousClickConfig.EnableForceFailMode && commonQteContext != null && commonQteContext.IsResponsible())
		{
			ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
			int? num;
			if (curLevelSeqActor == null)
			{
				num = null;
			}
			else
			{
				ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
				num = ((sequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
			}
			int? num2 = num;
			if (num2.HasValue && num2.Value > ContinuousClickConfig.ForceFailUiAnimationTriggerFrame)
			{
				commonQteContext.QteFail();
				return;
			}
		}
		if (!CommonQteContext.IsPermanent)
		{
			UUISliderComponent? durationBar = DurationBar;
			if (durationBar != null)
			{
				durationBar.SetValue(CommonQteContext.GetRemainingTimeProgress(), true);
			}
		}
		RefreshProgress();
	}

	private void RefreshProgress()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext != null)
		{
			CurrentProgress = Number.op_Implicit(CommonQteContext.CurrentEnergyPercent * 0.01f);
		}
		UUITexture? progressBar = ProgressBar;
		if (progressBar != null)
		{
			progressBar.SetFillAmount(Number.op_Implicit(CurrentProgress));
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_ContinuousClick continuousClickConfig = ContinuousClickConfig;
		if ((UnrealScriptStructProxy)(object)continuousClickConfig != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = continuousClickConfig.UIConfig;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
			}
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetAnchorOffset(uIConfig.AnchorOffset);
			}
			if (IsAttaching)
			{
				Reattach(CommonQteContext);
			}
		}
	}

	public CommonQteContinuousClickItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
	}
}
