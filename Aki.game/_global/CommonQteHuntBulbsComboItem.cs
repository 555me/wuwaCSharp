using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteHuntBulbsComboItem : CommonQteItemBase<CommonQteContinuousInputContext>
{
	private enum EChildType
	{
		BtnClick,
		PnlOffset,
		PnlFull,
		HotKey
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteHuntBulbsComboItem _003C_003E4__this;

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
			CommonQteHuntBulbsComboItem commonQteHuntBulbsComboItem = _003C_003E4__this;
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
				if (!commonQteHuntBulbsComboItem.IsMobile)
				{
					UUIItem item = commonQteHuntBulbsComboItem.GetItem(3);
					if (item != null)
					{
						commonQteHuntBulbsComboItem.KeyItem = new InputMultiKeyItem();
						UniTask val2 = commonQteHuntBulbsComboItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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

	private const string UP_SEQUENCE = "Up";

	private UUIButtonComponent? BtnClick;

	private UUIItem? OffsetItem;

	private UUIItem? FullItem;

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? PnlFullItemSequencePlayer;

	private bool IsPressed;

	private bool IsHuntBulbsDestroying;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!IsMobile)
		{
			ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		BtnClick = GetButton(0);
		OffsetItem = GetItem(1);
		SetAttachRootItem(OffsetItem);
		FullItem = GetItem(2);
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			btnClick.OnPointDownCallBack.Bind((Action)OnButtonDown);
		}
		UUIButtonComponent? btnClick2 = BtnClick;
		if (btnClick2 != null)
		{
			btnClick2.OnPointUpCallBack.Bind((Action)OnButtonUp);
		}
		UUIButtonComponent? btnClick3 = BtnClick;
		if (btnClick3 != null)
		{
			btnClick3.OnPointCancelCallBack.Bind((Action)OnButtonUp);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		PnlFullItemSequencePlayer = new LevelSequencePlayer(FullItem);
		KeyItem?.Hide();
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		IsHuntBulbsDestroying = true;
		ResetInput();
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			((FScriptDelegate)btnClick.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? btnClick2 = BtnClick;
		if (btnClick2 != null)
		{
			((FScriptDelegate)btnClick2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? btnClick3 = BtnClick;
		if (btnClick3 != null)
		{
			((FScriptDelegate)btnClick3.OnPointCancelCallBack).Unbind();
		}
		LevelSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		PnlFullItemSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		PnlFullItemSequencePlayer?.Clear();
		PnlFullItemSequencePlayer = null;
		KeyItem?.Destroy();
		KeyItem = null;
		base.OnBeforeDestroy();
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (uiConfig is SCommonQte_ContinuousInput sCommonQte_ContinuousInput)
		{
			IsQteInteractive = sCommonQte_ContinuousInput.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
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
			KeyItem?.Show();
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		if (!TryPlaySequence("Start"))
		{
			CompleteStart();
		}
	}

	private bool TryPlaySequence(string sequenceName, float? playRate = null)
	{
		if (LevelSequencePlayer?.GetSequencePlayContext(sequenceName) != null)
		{
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName, blockClick: false, playRate);
			return true;
		}
		if (PnlFullItemSequencePlayer?.GetSequencePlayContext(sequenceName) != null)
		{
			PnlFullItemSequencePlayer.PlayLevelSequenceByName(sequenceName, blockClick: false, playRate);
			return true;
		}
		return false;
	}

	private void CompleteStart()
	{
		if (!IsQteEnd && !IsHuntBulbsDestroying)
		{
			IsQteStart = true;
			IsQteInteractive = true;
			CommonQteContinuousInputContext? commonQteContext = CommonQteContext;
			if (commonQteContext != null && commonQteContext.Duration > 0f)
			{
				TryPlaySequence("Up", (float)TimeUtil.Instance.InverseMillisecond / CommonQteContext.Duration);
			}
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (!IsHuntBulbsDestroying)
		{
			if (sequenceName == "Start")
			{
				CompleteStart();
			}
			else if (sequenceName == "Close" && IsQteEnd)
			{
				Destroy();
			}
		}
	}

	private void OnButtonDown()
	{
		OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
	}

	private void OnButtonUp()
	{
		ResetInput();
	}

	protected override void OnInputPress()
	{
		if (!IsPressed)
		{
			CommonQteContinuousInputContext? commonQteContext = CommonQteContext;
			if (commonQteContext != null && commonQteContext.IsResponsible())
			{
				IsPressed = true;
				CommonQteContext.Response();
				PlayClickSequence();
			}
		}
	}

	private void PlayClickSequence()
	{
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer == null || !levelSequencePlayer.IsPlayingSequence("Click"))
		{
			TryPlaySequence("Click");
		}
	}

	protected override void OnInputRelease()
	{
		ResetInput();
	}

	private void ResetInput()
	{
		if (IsPressed)
		{
			IsPressed = false;
			CommonQteContext?.ResponseEnd();
		}
	}

	protected override void OnBindAction()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnUnbindAction()
	{
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		ResetInput();
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		ResetInput();
	}

	protected override void OnHandleQteEnd()
	{
		ResetInput();
		LevelSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		PnlFullItemSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		if (!IsHuntBulbsDestroying && !TryPlaySequence("Close"))
		{
			Destroy();
		}
	}

	protected override void OnQtePause()
	{
		ResetInput();
		SetSequencesPaused(paused: true);
		base.OnQtePause();
	}

	protected override void OnQteResume()
	{
		ResetInput();
		SetSequencesPaused(paused: false);
		base.OnQteResume();
	}

	private void SetSequencesPaused(bool paused)
	{
		string[] array = new string[2] { "Start", "Click" };
		foreach (string text in array)
		{
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer == null || !levelSequencePlayer.IsPlayingSequence(text))
			{
				continue;
			}
			UUIItem? rootItem = RootItem;
			AActor obj = ((rootItem != null) ? ((UActorComponent)rootItem).GetOwner() : null);
			AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
			ALevelSequenceActor val = ((obj2 != null) ? ((AUIBaseActor)obj2).GetSequencePlayerByKey(text) : null);
			if (paused)
			{
				if (val != null)
				{
					ULevelSequencePlayer sequencePlayer = val.SequencePlayer;
					if (sequencePlayer != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer).Pause();
					}
				}
			}
			else if (val != null)
			{
				ULevelSequencePlayer sequencePlayer2 = val.SequencePlayer;
				if (sequencePlayer2 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer2).Play();
				}
			}
		}
		LevelSequencePlayer? pnlFullItemSequencePlayer = PnlFullItemSequencePlayer;
		if (pnlFullItemSequencePlayer == null || !pnlFullItemSequencePlayer.IsPlayingSequence("Up"))
		{
			return;
		}
		UUIItem? fullItem = FullItem;
		AActor obj3 = ((fullItem != null) ? ((UActorComponent)fullItem).GetOwner() : null);
		AActor obj4 = ((obj3 is AUIBaseActor) ? obj3 : null);
		ALevelSequenceActor val2 = ((obj4 != null) ? ((AUIBaseActor)obj4).GetSequencePlayerByKey("Up") : null);
		if (paused)
		{
			if (val2 != null)
			{
				ULevelSequencePlayer sequencePlayer3 = val2.SequencePlayer;
				if (sequencePlayer3 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer3).Pause();
				}
			}
		}
		else if (val2 != null)
		{
			ULevelSequencePlayer sequencePlayer4 = val2.SequencePlayer;
			if (sequencePlayer4 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer4).Play();
			}
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		SCommonQteButton sCommonQteButton = CommonQteContext?.Config?.BaseConfig.ContinuousInputConfig.UIConfig;
		if (!((UnrealScriptStructProxy)(object)sCommonQteButton == (UnrealScriptStructProxy)null))
		{
			UUIItem? offsetItem = OffsetItem;
			if (offsetItem != null)
			{
				offsetItem.SetAnchorAlign(sCommonQteButton.AnchorHAlign, sCommonQteButton.AnchorVAlign);
			}
			UUIItem? offsetItem2 = OffsetItem;
			if (offsetItem2 != null)
			{
				offsetItem2.SetAnchorOffset(sCommonQteButton.AnchorOffset);
			}
			UUIItem? offsetItem3 = OffsetItem;
			if (offsetItem3 != null)
			{
				FRotator anchorRotation = sCommonQteButton.AnchorRotation;
				offsetItem3.SetUIRelativeRotation(ref anchorRotation);
			}
			if (IsAttaching && CommonQteContext != null)
			{
				Reattach(CommonQteContext);
			}
		}
	}
}
