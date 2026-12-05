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

public class CommonQteFullScreenLongPress : CommonQteItemBase<CommonQteLongPressContext>
{
	private enum EChildType
	{
		Prefab,
		Button,
		Offset,
		Bar,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteFullScreenLongPress _003C_003E4__this;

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
			CommonQteFullScreenLongPress commonQteFullScreenLongPress = _003C_003E4__this;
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
					commonQteFullScreenLongPress.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteFullScreenLongPress.GetItem(4);
					if (item != null)
					{
						UniTask val2 = commonQteFullScreenLongPress.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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

	private InputMultiKeyItem? KeyItem;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		BtnMain = GetButton(1);
		ProgressBar = GetTexture(3);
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
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		SetUiActive(visibility: false);
		UUIItem item2 = GetItem(0);
		LevelSequencePlayer = new LevelSequencePlayer(item2);
		SetAttachRootItem(item2);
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

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
		if (!IsMobile)
		{
			KeyItem?.Show();
		}
		IsQteStart = true;
		IsQteInteractive = true;
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "Close2")
		{
			Destroy();
		}
		else if (sequenceName == "Close")
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
		}
	}

	protected override void OnInputPress()
	{
		CommonQteLongPressContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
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
			LevelSequencePlayer?.PlayLevelSequenceByName("Close");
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
		LevelSequencePlayer?.PlayLevelSequenceByName("Close2");
	}

	protected override void OnTickQteItem(float delta)
	{
		if (CommonQteContext != null)
		{
			CurrentProgress = CommonQteContext.GetProgress();
		}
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
