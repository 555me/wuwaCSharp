using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteIntervalTapItem : CommonQteItemBase<CommonQteSingleClickContext>
{
	private enum EChildType
	{
		BtnMain,
		TexBg,
		TexSlider,
		PnlControlPoint,
		PnlArea
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteIntervalTapItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteIntervalTapItem commonQteIntervalTapItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				UUIItem item = commonQteIntervalTapItem.GetItem(4);
				if (item != null)
				{
					commonQteIntervalTapItem.AreaPanel = new CommonQteIntervalTapAreaPanel();
					commonQteIntervalTapItem.AddChild(commonQteIntervalTapItem.AreaPanel);
					UniTask val2 = commonQteIntervalTapItem.AreaPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				goto end_IL_000e;
				IL_0098:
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

	private UUIButtonComponent? BtnMain;

	private UUITexture? TexSlider;

	private UUIItem? PnlControlPoint;

	private CommonQteIntervalTapAreaPanel? AreaPanel;

	private float ProgressResponseStart;

	private float ProgressResponseEnd;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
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
		TexSlider = GetTexture(2);
		PnlControlPoint = GetItem(3);
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			btnMain.OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
			}));
		}
		UpdateProgressVisual(0f);
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			((FScriptDelegate)btnMain.OnPointDownCallBack).Unbind();
		}
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteSingleClickContext;
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		if (uiConfig is SCommonQte_SingleClick sCommonQte_SingleClick)
		{
			ProgressResponseStart = sCommonQte_SingleClick.ProgressResponseStart;
			ProgressResponseEnd = sCommonQte_SingleClick.ProgressResponseEnd;
			AreaPanel?.SetSuccessInterval(ProgressResponseStart, ProgressResponseEnd);
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		IsQteStart = true;
		IsQteInteractive = true;
		UpdateProgressVisual(GetElapsedProgress());
	}

	protected override void OnInputPress()
	{
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			UUIButtonComponent? btnMain = BtnMain;
			if (btnMain != null)
			{
				((UUISelectableComponent)btnMain).SetSelectionState((EUISelectableSelectionState)2);
			}
			float elapsedProgress = GetElapsedProgress();
			if (elapsedProgress >= ProgressResponseStart && elapsedProgress <= ProgressResponseEnd)
			{
				CommonQteContext.Response();
			}
			else
			{
				CommonQteContext.QteFail();
			}
		}
	}

	protected override void OnHandleQteEnd()
	{
		Destroy();
	}

	protected override void OnTickQteItem(float delta)
	{
		UpdateProgressVisual(GetElapsedProgress());
	}

	protected override void RefreshUiOffset()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext?.GetUiConfig() is SCommonQte_SingleClick sCommonQte_SingleClick)
		{
			SCommonQteButton uIConfig = sCommonQte_SingleClick.UIConfig;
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
			UUIItem? rootItem3 = RootItem;
			if (rootItem3 != null)
			{
				FRotator anchorRotation = uIConfig.AnchorRotation;
				rootItem3.SetUIRelativeRotation(ref anchorRotation);
			}
			if (IsAttaching)
			{
				Reattach(CommonQteContext);
			}
		}
	}

	private float GetElapsedProgress()
	{
		if (CommonQteContext == null || CommonQteContext.Duration <= 0f)
		{
			return 0f;
		}
		return Math.Clamp(CommonQteContext.PassTime / CommonQteContext.Duration, 0f, 1f);
	}

	private void UpdateProgressVisual(float progress)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f - progress;
		UUITexture? texSlider = TexSlider;
		if (texSlider != null)
		{
			texSlider.SetFillAmount(num);
		}
		UUIItem? pnlControlPoint = PnlControlPoint;
		if (pnlControlPoint != null)
		{
			FRotator val = new FRotator(0f, 360f * num, 0f);
			pnlControlPoint.SetUIRelativeRotation(ref val);
		}
	}
}
