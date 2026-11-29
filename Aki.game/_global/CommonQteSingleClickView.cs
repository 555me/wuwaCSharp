using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Qte.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteSingleClickView : CommonQteViewBase<CommonQteSingleClickContext>
{
	private enum EPadChildType
	{
		AnimItem,
		BtnClick,
		Icon,
		BorderItem,
		ProgressBar
	}

	private enum EDesktopChildType
	{
		AnimItem,
		KeyItemContainer,
		KeyItem,
		Icon,
		BtnClick,
		BorderItem,
		ProgressBar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteSingleClickView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteSingleClickView commonQteSingleClickView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (!commonQteSingleClickView.IsMobile)
				{
					commonQteSingleClickView.KeyItem = new CombineKeyItem();
					UUIItem item = commonQteSingleClickView.GetItem(2);
					if (item != null)
					{
						UniTask val2 = commonQteSingleClickView.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0091;
					}
				}
				goto end_IL_000e;
				IL_0091:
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

	private const float LOOP_ANIM_START_OFFSET = 1.167f;

	private const string LOOP_SEQUENCE = "Loop2";

	private CombineKeyItem? KeyItem;

	private UUIItem? KeyItemContainer;

	private UUIItem? AnimItem;

	private UUIButtonComponent? BtnClick;

	private UUISprite? IconItem;

	private UUIItem? BorderItem;

	private UUITexture? ProgressBar;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? LevelSequencePlayerBorder;

	public CommonQteSingleClickView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (IsMobile)
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUITexture));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 7;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUISprite));
			num++;
			span[num] = (4, typeof(UUIButtonComponent));
			num++;
			span[num] = (5, typeof(UUIItem));
			num++;
			span[num] = (6, typeof(UUITexture));
			ComponentRegisterInfos = list2;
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
		if (IsMobile)
		{
			AnimItem = GetItem(0);
			BtnClick = GetButton(1);
			IconItem = GetSprite(2);
			BorderItem = GetItem(3);
			ProgressBar = GetTexture(4);
		}
		else
		{
			AnimItem = GetItem(0);
			BtnClick = GetButton(4);
			IconItem = GetSprite(3);
			KeyItemContainer = GetItem(1);
			UUIItem? keyItemContainer = KeyItemContainer;
			if (keyItemContainer != null)
			{
				keyItemContainer.SetUIActive(false);
			}
			BorderItem = GetItem(5);
			ProgressBar = GetTexture(6);
		}
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			btnClick.OnPointDownCallBack.Bind((Action)OnBtnClickPress);
		}
		LevelSequencePlayer = new LevelSequencePlayer(AnimItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		LevelSequencePlayerBorder = new LevelSequencePlayer(BorderItem);
		UUIItem? animItem = AnimItem;
		if (animItem != null)
		{
			animItem.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			((FScriptDelegate)btnClick.OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
		LevelSequencePlayerBorder?.Clear();
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteSingleClickContext;
	}

	protected override void OnRefreshActionUi(string action)
	{
		KeyItem?.RefreshAction(action);
		KeyItem?.Show();
	}

	protected override void OnRefreshIcon(ULGUITexturePackerSpriteData sprite)
	{
		UUISprite? iconItem = IconItem;
		if (iconItem != null)
		{
			((UUISpriteBase)iconItem).SetSprite((ULGUISpriteData_BaseObject)(object)sprite, false);
		}
		UUISprite? iconItem2 = IconItem;
		if (iconItem2 != null)
		{
			((UUIItem)iconItem2).SetUIActive(true);
		}
	}

	protected override void OnPlayQteStart()
	{
		UUIItem? animItem = AnimItem;
		if (animItem != null)
		{
			animItem.SetUIActive(true);
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		if (IsShowBorder)
		{
			UUIItem? borderItem = BorderItem;
			if (borderItem != null)
			{
				borderItem.SetUIActive(true);
			}
			LevelSequencePlayerBorder?.PlayLevelSequenceByName("Start");
		}
		if (!IsMobile && IsQteInteractive)
		{
			UUIItem? keyItemContainer = KeyItemContainer;
			if (keyItemContainer != null)
			{
				keyItemContainer.SetUIActive(true);
			}
		}
	}

	private void OnBtnClickPress()
	{
		OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
			if (IsQteEnd)
			{
				break;
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("Loop2");
			if (IsQtePause)
			{
				SetPlayRate("Loop2", 0f);
			}
			else if (LoopDuration > 0f)
			{
				SetPlayRate("Loop2", 1f / LoopDuration);
			}
			else
			{
				SetPlayRate("Loop2", 0f);
			}
			if (!IsMobile)
			{
				UUIItem? keyItemContainer = KeyItemContainer;
				if (keyItemContainer != null)
				{
					keyItemContainer.SetUIActive(true);
				}
			}
			IsQteStart = true;
			IsQteInteractive = true;
			break;
		case "Success":
		case "Fail":
			UiManager.Instance.CloseView(EUiViewName.CommonQteView);
			break;
		}
	}

	protected override void OnInputPress()
	{
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			CommonQteContext.Response();
		}
	}

	protected override void OnHandleQteEnd()
	{
		if (!IsMobile)
		{
			UUIItem? keyItemContainer = KeyItemContainer;
			if (keyItemContainer != null)
			{
				keyItemContainer.SetUIActive(false);
			}
		}
		LevelSequencePlayer?.StopCurrentSequence();
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsSuccess())
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Success");
		}
		else
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
		}
		if (IsShowBorder)
		{
			LevelSequencePlayerBorder?.StopCurrentSequence();
			LevelSequencePlayerBorder?.PlayLevelSequenceByName("Close");
		}
	}

	private void SetPlayRate(string sequenceName, float playRate)
	{
		UUIItem? animItem = AnimItem;
		AActor obj = ((animItem != null) ? ((UActorComponent)animItem).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj2).GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}

	private void FixLoopProgress()
	{
		UUIItem? animItem = AnimItem;
		AActor obj = ((animItem != null) ? ((UActorComponent)animItem).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (!(LoopDuration > 0f))
		{
			return;
		}
		float num = (float)((double)(CommonQteContext?.GetRemainingTime() ?? 0f) * TimeUtil.Instance.Millisecond);
		if (val == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = val.GetSequencePlayerByKey("Loop2");
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).JumpToSeconds(2.167f - num / LoopDuration);
			}
		}
	}

	protected override void OnQtePause()
	{
		base.OnQtePause();
		if (IsQtePlayStart && !IsQteStart)
		{
			SetPlayRate("Start", 0f);
		}
		else if (IsQteStart)
		{
			SetPlayRate("Loop2", 0f);
		}
	}

	protected override void OnQteResume()
	{
		base.OnQteResume();
		if (IsQtePlayStart)
		{
			if (!IsQteStart)
			{
				SetPlayRate("Start", 1f);
			}
			else if (LoopDuration > 0f)
			{
				FixLoopProgress();
				SetPlayRate("Loop2", 1f / LoopDuration);
			}
			else
			{
				SetPlayRate("Loop2", 0f);
			}
		}
	}

	protected override void OnTickQteView(float delta)
	{
		float fillAmount = 1f;
		if (LoopDuration > 0f)
		{
			fillAmount = (float)((double)(CommonQteContext?.GetRemainingTime() ?? 0f) * TimeUtil.Instance.Millisecond) / LoopDuration;
		}
		UUITexture? progressBar = ProgressBar;
		if (progressBar != null)
		{
			progressBar.SetFillAmount(fillAmount);
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_SingleClick sCommonQte_SingleClick = CommonQteContext.GetUiConfig() as SCommonQte_SingleClick;
		if ((UnrealScriptStructProxy)(object)sCommonQte_SingleClick != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = sCommonQte_SingleClick.UIConfig;
			UUIItem? animItem = AnimItem;
			if (animItem != null)
			{
				animItem.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
			}
			UUIItem? animItem2 = AnimItem;
			if (animItem2 != null)
			{
				animItem2.SetAnchorOffset(uIConfig.AnchorOffset);
			}
		}
	}
}
