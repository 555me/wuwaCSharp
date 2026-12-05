using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteLongPressItem : CommonQteItemBase<CommonQteLongPressContext>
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteLongPressItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteLongPressItem commonQteLongPressItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				if (!Info.Instance.IsInTouch())
				{
					commonQteLongPressItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteLongPressItem.GetItem(6);
					if (item != null)
					{
						UniTask val2 = commonQteLongPressItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_009b;
					}
				}
				goto end_IL_000e;
				IL_009b:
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

	private float CurrentProgress;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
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
		UUIButtonComponent? btnMain2 = BtnMain;
		if (btnMain2 != null)
		{
			btnMain2.OnPointUpCallBack.Bind((Action)(() =>
			{
				OnInputCallback(QteAction, InputDistributeDefine.EActionType.Release, null);
			}));
		}
		UUIButtonComponent? btnMain3 = BtnMain;
		if (btnMain3 != null)
		{
			btnMain3.OnPointCancelCallBack.Bind((Action)(() =>
			{
				OnInputCallback(QteAction, InputDistributeDefine.EActionType.Release, null);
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
		UUIButtonComponent? btnMain2 = BtnMain;
		if (btnMain2 != null)
		{
			((FScriptDelegate)btnMain2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? btnMain3 = BtnMain;
		if (btnMain3 != null)
		{
			((FScriptDelegate)btnMain3.OnPointCancelCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteLongPressContext;
	}

	protected override void OnRefreshActionUi(string action)
	{
		if (!Info.Instance.IsInTouch())
		{
			InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = action
			};
			KeyItem?.RefreshByActionOrAxis(actionOrAxisKeyItem);
		}
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		string text = (uiConfig as SCommonQte_LongPress)?.UIConfig.TextId;
		UUIText text2 = GetText(2);
		if (!string.IsNullOrEmpty(text))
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
		if (sequenceName == "Start")
		{
			if (!IsQteEnd)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
				if (!IsMobile)
				{
					KeyItem?.Show();
				}
				IsQteStart = true;
				IsQteInteractive = true;
			}
		}
		else if (sequenceName == "Close")
		{
			Destroy();
		}
	}

	protected override void OnInputPress()
	{
		CommonQteLongPressContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			CommonQteContext.Response();
		}
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			((UUISelectableComponent)btnMain).SetSelectionState((EUISelectableSelectionState)2);
		}
	}

	protected override void OnInputRelease()
	{
		CommonQteLongPressContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			CommonQteContext.ResponseEnd();
		}
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			((UUISelectableComponent)btnMain).SetSelectionState((EUISelectableSelectionState)0);
		}
	}

	protected override void OnHandleQteEnd()
	{
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	protected override void OnTickQteItem(float delta)
	{
		if (!CommonQteContext.IsPermanent)
		{
			UUISliderComponent? durationBar = DurationBar;
			if (durationBar != null)
			{
				durationBar.SetValue(CommonQteContext.GetRemainingTimeProgress(), true);
			}
		}
		CurrentProgress = CommonQteContext.GetProgress();
		UUITexture? progressBar = ProgressBar;
		if (progressBar != null)
		{
			progressBar.SetFillAmount(CurrentProgress);
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_LongPress sCommonQte_LongPress = CommonQteContext.GetUiConfig() as SCommonQte_LongPress;
		if ((UnrealScriptStructProxy)(object)sCommonQte_LongPress != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = sCommonQte_LongPress.UIConfig;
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
}
