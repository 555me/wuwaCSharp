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
		BtnMain = 0,
		SprBg = 1,
		SprSlider = 2,
		PnlControlPoint = 3,
		PnlArea = 4,
		HotKey = 10
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteIntervalTapItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteIntervalTapItem commonQteIntervalTapItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0133;
					}
					UUIItem item = commonQteIntervalTapItem.GetItem(4);
					if (item == null)
					{
						goto IL_00a9;
					}
					commonQteIntervalTapItem.AreaPanel = new CommonQteIntervalTapAreaPanel();
					commonQteIntervalTapItem.AddChild(commonQteIntervalTapItem.AreaPanel);
					val2 = commonQteIntervalTapItem.AreaPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				goto IL_00a9;
				IL_0133:
				val.GetResult();
				goto end_IL_000e;
				IL_00a9:
				if (!commonQteIntervalTapItem.IsMobile)
				{
					UUIItem item2 = commonQteIntervalTapItem.GetItem(10);
					if (item2 != null)
					{
						commonQteIntervalTapItem.KeyItem = new InputMultiKeyItem();
						val2 = commonQteIntervalTapItem.KeyItem.CreateByActorAsync(((UActorComponent)item2).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
				}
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

	private const string RANGE_SEQUENCE = "Range";

	private const string RANGE_OUT_SEQUENCE = "RangeOut";

	private const string FAIL_SEQUENCE = "Error";

	private UUIButtonComponent? BtnMain;

	private InputMultiKeyItem? KeyItem;

	private UUISprite? SprBg;

	private UUISprite? SprSlider;

	private UUIItem? PnlControlPoint;

	private LevelSequencePlayer? LevelSequencePlayer;

	private CommonQteIntervalTapAreaPanel? AreaPanel;

	private float ProgressResponseStart;

	private float ProgressResponseEnd;

	private bool IsInSuccessRange;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		if (!IsMobile)
		{
			ComponentRegisterInfos.Add((10, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		BtnMain = GetButton(0);
		SprBg = GetSprite(1);
		SprSlider = GetSprite(2);
		PnlControlPoint = GetItem(3);
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			btnMain.OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
			}));
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		UpdateProgressVisual(0f);
		RefreshKeyVisibility();
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? btnMain = BtnMain;
		if (btnMain != null)
		{
			((FScriptDelegate)btnMain.OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		KeyItem?.Destroy();
		KeyItem = null;
		base.OnBeforeDestroy();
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

	protected override void OnRefreshActionUi(string action)
	{
		if (!IsMobile)
		{
			KeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = action
			});
			RefreshKeyVisibility();
		}
	}

	private void RefreshKeyVisibility()
	{
		if (!IsMobile && IsQteStart && !IsQteEnd && !IsQtePause && IsQteInteractive)
		{
			KeyItem?.Show();
		}
		else
		{
			KeyItem?.Hide();
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		AreaPanel?.Show();
		IsQteStart = true;
		IsQteInteractive = true;
		IsInSuccessRange = false;
		TryPlaySequence("Start");
		float elapsedProgress = GetElapsedProgress();
		UpdateProgressVisual(elapsedProgress);
		UpdateRangeSequence(elapsedProgress);
		RefreshKeyVisibility();
	}

	private bool TryPlaySequence(string sequenceName)
	{
		if (LevelSequencePlayer?.GetSequencePlayContext(sequenceName) == null)
		{
			return false;
		}
		LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
		return true;
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (!IsDestroyOrDestroying && IsQteEnd)
		{
			switch (sequenceName)
			{
			case "Success":
			case "Error":
			case "Close":
				Destroy();
				break;
			}
		}
	}

	protected override void OnInputPress()
	{
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if ((levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("Start")) || !IsQteStart || !IsValidInput() || IsDestroyOrDestroying)
		{
			return;
		}
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			float elapsedProgress = GetElapsedProgress();
			if (IsInSuccessInterval(elapsedProgress))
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
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying)
		{
			return;
		}
		RefreshKeyVisibility();
		LevelSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		bool flag = CommonQteContext?.IsFail() ?? false;
		if (flag)
		{
			UUISprite? sprBg = SprBg;
			if (sprBg != null)
			{
				Nullable val = ((UUIItem)SprBg).changeColor;
				((UUIItem)sprBg).SetChangeColor(true, ref val);
			}
			UUISprite? sprSlider = SprSlider;
			if (sprSlider != null)
			{
				Nullable val = ((UUIItem)SprSlider).changeColor;
				((UUIItem)sprSlider).SetChangeColor(true, ref val);
			}
		}
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		string sequenceName;
		if (commonQteContext != null && commonQteContext.IsSuccess())
		{
			sequenceName = "Success";
		}
		else
		{
			sequenceName = (flag ? "Error" : "Close");
		}
		if (!TryPlaySequence(sequenceName))
		{
			Destroy();
		}
	}

	protected override void OnTickQteItem(float delta)
	{
		if (!IsQteEnd && !IsDestroyOrDestroying)
		{
			float elapsedProgress = GetElapsedProgress();
			UpdateProgressVisual(elapsedProgress);
			UpdateRangeSequence(elapsedProgress);
		}
	}

	protected override void OnQtePause()
	{
		RefreshKeyVisibility();
		LevelSequencePlayer?.PauseSequence();
		base.OnQtePause();
	}

	protected override void OnQteResume()
	{
		if (!IsQteEnd && !IsDestroyOrDestroying && !IsQtePause)
		{
			LevelSequencePlayer?.ResumeSequence();
			base.OnQteResume();
			RefreshKeyVisibility();
		}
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

	private bool IsInSuccessInterval(float progress)
	{
		if (progress >= ProgressResponseStart)
		{
			return progress <= ProgressResponseEnd;
		}
		return false;
	}

	private void UpdateProgressVisual(float progress)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f - progress;
		UUISprite? sprSlider = SprSlider;
		if (sprSlider != null)
		{
			sprSlider.SetFillAmount(num);
		}
		UUIItem? pnlControlPoint = PnlControlPoint;
		if (pnlControlPoint != null)
		{
			FRotator val = new FRotator(0f, 360f * num, 0f);
			pnlControlPoint.SetUIRelativeRotation(ref val);
		}
		if (IsQteStart && !IsQteEnd)
		{
			AreaPanel?.UpdateProgress(progress);
		}
	}

	private void UpdateRangeSequence(float progress)
	{
		bool flag = IsInSuccessInterval(progress);
		if (IsInSuccessRange != flag)
		{
			IsInSuccessRange = flag;
			LevelSequencePlayer?.StopSequenceByKey("Start");
			LevelSequencePlayer?.StopSequenceByKey(flag ? "RangeOut" : "Range");
			TryPlaySequence(flag ? "Range" : "RangeOut");
		}
	}
}
