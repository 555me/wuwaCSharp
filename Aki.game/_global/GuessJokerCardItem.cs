using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuessJokerCardItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int Texture = 1;

		public const int NumberText = 2;

		public const int BackItem = 3;

		public const int FrontPanel = 4;

		public const int NumberText2 = 5;

		public const int GhostTipItem = 6;

		public const int BlankTipItem = 7;

		public const int BlankTipSprite = 8;

		public const int BlankNumberText = 9;

		public const int ChooseItem = 10;

		public const int SelectItem = 11;

		public const int CheckItem = 12;

		public const int ChangeTexture = 13;

		public const int DisableTexture = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitScaleCurve_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerCardItem _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerCardItem guessJokerCardItem = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_Scale"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitScaleCurve_003Ed__70>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				guessJokerCardItem.ScaleCurve = result;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitXCurve_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerCardItem _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerCardItem guessJokerCardItem = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_MoveX"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitXCurve_003Ed__68>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				guessJokerCardItem.XCurve = result;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitYCurve_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerCardItem _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerCardItem guessJokerCardItem = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_MoveY"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitYCurve_003Ed__69>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				guessJokerCardItem.YCurve = result;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerCardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerCardItem guessJokerCardItem = _003C_003E4__this;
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
						goto IL_011b;
					}
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						guessJokerCardItem.InitXCurve(),
						guessJokerCardItem.InitYCurve(),
						guessJokerCardItem.InitScaleCurve()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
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
				guessJokerCardItem.BackItem = new GuessJokerCardBackItem();
				AActor owner = ((UActorComponent)guessJokerCardItem.GetItem(3)).GetOwner();
				val2 = guessJokerCardItem.BackItem.CreateByActorAsync(owner);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
					return;
				}
				goto IL_011b;
				IL_011b:
				val.GetResult();
				guessJokerCardItem.SequencePlayer = new LevelSequencePlayer(guessJokerCardItem.RootItem);
				guessJokerCardItem.SequencePlayer.BindSequenceCloseEvent(guessJokerCardItem.SequenceFinishEvent);
				guessJokerCardItem.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)guessJokerCardItem.OnEventSequence);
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

	private GuessJokerCardData? CardData;

	private bool IsCardShow;

	private bool IsChoose;

	private bool IsClickEnable;

	private bool IsChecking;

	private Action<GuessJokerCardItem> ClickCallback = (GuessJokerCardItem _) =>
	{
	};

	private int IndexInPanel;

	private ECardPositionType PositionType = ECardPositionType.Middle;

	private float Size = 1f;

	private float Rotation;

	protected readonly Transform ItemWorldTrans = Transform.Create();

	protected readonly Vector TempWorldPos = Vector.Create();

	private Action? MoveCompleteCallback;

	protected FLTweenFloatSetterDynamic? Delegate;

	private ULTweener? MoveTween;

	private bool IsMoving;

	private UCurveFloat? XCurve;

	private UCurveFloat? YCurve;

	private UCurveFloat? ScaleCurve;

	private FVector2D StartPosition = new FVector2D();

	private FVector2D TargetPosition = new FVector2D();

	private float StartSize = 1f;

	private float TargetSize = 1f;

	private float StartRotation;

	private float TargetRotation;

	private GuessJokerCardBackItem? BackItem;

	private LevelSequencePlayer? SequencePlayer;

	private readonly Dictionary<string, Action?> SequenceFinishCallbackMap = new Dictionary<string, Action>();

	public GuessJokerCardData? Data
	{
		get
		{
			if (CardData == null)
			{
				Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "CardData is undefined", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return CardData;
		}
	}

	public GuessJokerCardItem(GuessJokerCardData cardData)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		CardData = cardData;
	}

	public GuessJokerCardItem()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(13, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(14, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggle)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(UpdateMoveProgress));
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		if (CardData != null)
		{
			RefreshCardItem();
			CardFlip(CardData.GetBelongPlayerType() != EGuessJokerPlayerType.Ai, isNeedAim: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CardData = null;
		if (Delegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(UpdateMoveProgress));
			Delegate = null;
		}
		StopMove();
		XCurve = null;
		YCurve = null;
		ScaleCurve = null;
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "Change" && eventName == "Change")
		{
			RefreshBlankCard();
		}
	}

	private void SequenceFinishEvent(string sequenceName)
	{
		if (SequenceFinishCallbackMap.TryGetValue(sequenceName, out Action value) && value != null)
		{
			value();
			SequenceFinishCallbackMap.Remove(sequenceName);
		}
	}

	public void RefreshCardItem()
	{
		if (CardData == null)
		{
			return;
		}
		int value = CardData.Value;
		if (CardData.IsBlank())
		{
			RefreshBlankCard();
		}
		else
		{
			if (CardData.IsJoker())
			{
				GetText(2).SetText("", true);
				GetText(5).SetText("", true);
			}
			else
			{
				GetText(2).SetText($"{value}", true);
				GetText(5).SetText($"{value}", true);
			}
			SetTextureByPath(CardData.TexturePath, GetTexture(1));
		}
		GetItem(7).SetUIActive(CardData.IsBlank());
	}

	private void RefreshBlankCard()
	{
		if (CardData != null && CardData.IsBlank())
		{
			int value = CardData.Value;
			if (CardData.HasChanged() && !CardData.IsChangedToJoker())
			{
				GetText(9).SetText($"{value}", true);
				GetText(5).SetText($"{value}", true);
			}
			else
			{
				GetText(9).SetText("", true);
				GetText(5).SetText("", true);
			}
			GetText(2).SetText("", true);
			SetTextureByPath(CardData.TexturePath, GetTexture(1));
		}
	}

	public void RefreshCardChangeTexture()
	{
		if (CardData != null && CardData.IsBlank())
		{
			SetTextureByPath(CardData.TexturePath, GetTexture(13));
		}
	}

	private void SetCardShow(bool isCardShow)
	{
		IsCardShow = isCardShow;
		GetItem(3).SetUIActive(!IsCardShow && !GuessJokerGamePlayModel.Instance.IsShowAiCards);
		GetItem(4).SetUIActive(IsCardShow || GuessJokerGamePlayModel.Instance.IsShowAiCards);
	}

	public void BindClickCallback(Action<GuessJokerCardItem> callback)
	{
		ClickCallback = callback;
	}

	protected void OnToggle(EToggleState state)
	{
		if (IsClickEnable)
		{
			ClickCallback?.Invoke(this);
		}
	}

	public void ToggleStateChange(bool isSelect)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(!isSelect);
		}
	}

	public void SetToggleState(bool isSelect)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
		}
	}

	public void CardFlip(bool isCardShow, bool isNeedAim = true)
	{
		if (isNeedAim && isCardShow != IsCardShow)
		{
			string sequenceName = (isCardShow ? "BackToFront" : "FrontToBack");
			PlayCardSequence(sequenceName, () =>
			{
				SetCardShow(isCardShow);
			});
		}
		else
		{
			SetCardShow(isCardShow);
		}
	}

	public void CardUp(bool isUp, Action? onComplete = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		ICardPositionConfig cardPositionConfig = GuessJokerDefine.GetCardPositionConfig(PositionType);
		FVector2D currentPosition = GetCurrentPosition();
		Vector2D targetPosition = new Vector2D((double)currentPosition.X, (double)currentPosition.Y + (double)(isUp ? cardPositionConfig.UpOffset : (0f - cardPositionConfig.UpOffset)).Value);
		if (isUp)
		{
			AudioSystem.Instance.PostEvent("play_ui_springfestival_ghostcard_card_friction");
		}
		int jokerParamConfig = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCardUpTime.ToString());
		SmoothMoveTo(targetPosition, onComplete, null, null, jokerParamConfig);
	}

	public void SetDark(bool isDark)
	{
		if (isDark)
		{
			PlayCardSequence("CardDark");
		}
		else
		{
			PlayCardSequence("CardBright");
		}
	}

	public void SetClickEnable(bool enable)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IsClickEnable = enable;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)((!enable) ? 2 : (IsChoose ? 1 : 0)), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(enable);
		}
	}

	public void SetChooseCardItem(bool isChoose)
	{
		if (isChoose)
		{
			PlayCardSequence("Sle");
		}
		else
		{
			PlayCardSequence("Unsle");
		}
	}

	public void SetSelectCardItem(Action? finishCallback = null)
	{
		PlayCardSequence("Press", finishCallback);
	}

	public void SetCheckCardItem(bool isCheck)
	{
		if (IsCardShow)
		{
			GetItem(12).SetUIActive(isCheck);
		}
		else
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "只有ai能使用SetCheckCardItem", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void PlayCardSequence(string sequenceName, Action? finishCallback = null)
	{
		SequencePlayer?.PlaySequencePurely(sequenceName);
		if (finishCallback != null)
		{
			SequenceFinishCallbackMap[sequenceName] = finishCallback;
		}
	}

	public void SetBlankCardDisable()
	{
		((UUIItem)GetTexture(14)).SetUIActive(true);
		SetAlpha(0.3f);
	}

	public void UpdateCardData(GuessJokerCardData newCardData)
	{
		CardData = newCardData;
	}

	public void SetUiParent(UUIItem parentItem)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Vector tempWorldPos = TempWorldPos;
		FVectorDouble val = ((USceneComponent)RootItem).D_K2_GetComponentLocation();
		tempWorldPos.FromUeVector(ref val);
		Transform itemWorldTrans = ItemWorldTrans;
		FTransform val2 = ((USceneComponent)parentItem).K2_GetComponentToWorld();
		itemWorldTrans.FromUeTransform(ref val2);
		ItemWorldTrans.InverseTransformPosition(TempWorldPos, TempWorldPos);
		GetOriginalItem().SetUIParent(parentItem, false);
		ParentUiItem = parentItem;
		RootItem.SetUIRelativeLocation(TempWorldPos.ToUeVectorOld());
	}

	public void SetPosition(Vector2D position)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			RootItem.SetAnchorOffset(position.ToUeVector2D(false));
		}
	}

	public void SetSize(float size)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			UUIItem? rootItem = RootItem;
			FVector val = new FVector(size, size, 1f);
			rootItem.SetUIRelativeScale3D(ref val);
			Size = size;
		}
	}

	public void SetRotation(float angle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			FRotator val = new FRotator(0f, angle, 0f);
			RootItem.SetUIRelativeRotation(ref val);
			Rotation = angle;
		}
	}

	public void SetAlpha(float alpha)
	{
		if (RootItem != null)
		{
			RootItem.SetUIItemAlpha(alpha);
		}
	}

	public void SmoothMoveTo(Vector2D targetPosition, Action? onComplete = null, float? targetSize = null, float? targetRotation = null, float duration = -1f)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (duration < 0f)
		{
			duration = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCardMoveTime.ToString());
		}
		if (IsMoving)
		{
			StopMove();
		}
		MoveCompleteCallback = onComplete;
		IsMoving = true;
		FVector2D currentPosition = GetCurrentPosition();
		FVector2D val = targetPosition.ToUeVector2D(false);
		float size = Size;
		float num = targetSize ?? size;
		float rotation = Rotation;
		float num2 = targetRotation ?? rotation;
		if (MathF.Abs(currentPosition.X - val.X) < 0.01f && MathF.Abs(currentPosition.Y - val.Y) < 0.01f && size == num && MathF.Abs(rotation - num2) < 0.01f)
		{
			OnMoveComplete();
			return;
		}
		StartPosition.X = currentPosition.X;
		StartPosition.Y = currentPosition.Y;
		TargetPosition.X = val.X;
		TargetPosition.Y = val.Y;
		StartSize = size;
		TargetSize = num;
		StartRotation = rotation;
		TargetRotation = num2;
		MoveTween = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, 0f, 1f, duration / 1000f, 0f, (LTweenEase)5);
		if (MoveTween != null)
		{
			MoveTween.OnCompleteCallBack.Bind((Action)OnMoveComplete);
			return;
		}
		Log.Instance.Warn((ELogModule)322, (ELogAuthor)79, "SmoothMoveTo: MoveTween 创建失败，直接完成", default(ReadOnlySpan<(string, object)>));
		OnMoveComplete();
	}

	public void StopMove()
	{
		if (MoveTween != null)
		{
			MoveTween.Kill(false);
			((FScriptDelegate)MoveTween.OnCompleteCallBack).Unbind();
			MoveTween = null;
		}
		IsMoving = false;
		MoveCompleteCallback?.Invoke();
		MoveCompleteCallback = null;
	}

	public FVector2D GetCurrentPosition()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			return RootItem.GetAnchorOffset();
		}
		return new FVector2D(0f, 0f);
	}

	private void UpdateMoveProgress(float progress)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			float num = ((XCurve != null) ? XCurve.GetFloatValue(progress) : progress);
			float num2 = ((YCurve != null) ? YCurve.GetFloatValue(progress) : progress);
			float num3 = ((ScaleCurve != null) ? ScaleCurve.GetFloatValue(progress) : progress);
			float num4 = StartPosition.X + (TargetPosition.X - StartPosition.X) * num;
			float num5 = StartPosition.Y + (TargetPosition.Y - StartPosition.Y) * num2;
			RootItem.SetAnchorOffset(new FVector2D(num4, num5));
			float num6 = StartSize + (TargetSize - StartSize) * num3;
			UUIItem? rootItem = RootItem;
			FVector val = new FVector(num6, num6, 1f);
			rootItem.SetUIRelativeScale3D(ref val);
			Size = num6;
			float num7 = StartRotation + (TargetRotation - StartRotation) * progress;
			FRotator val2 = new FRotator(0f, num7, 0f);
			RootItem.SetUIRelativeRotation(ref val2);
			Rotation = num7;
		}
	}

	private void OnMoveComplete()
	{
		IsMoving = false;
		MoveCompleteCallback?.Invoke();
	}

	[AsyncStateMachine(typeof(_003CInitXCurve_003Ed__68))]
	private UniTask InitXCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitXCurve_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitXCurve_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitYCurve_003Ed__69))]
	private UniTask InitYCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitYCurve_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitYCurve_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitScaleCurve_003Ed__70))]
	private UniTask InitScaleCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitScaleCurve_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitScaleCurve_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetChoose(bool isChoose, bool isPlayAnim)
	{
		if (IsChoose != isChoose)
		{
			IsChoose = isChoose;
			if (isPlayAnim)
			{
				SetChooseCardItem(isChoose);
			}
			if (isChoose)
			{
				ToggleStateChange(isSelect: true);
			}
			else
			{
				ToggleStateChange(isSelect: false);
			}
		}
	}

	public bool GetChoose()
	{
		return IsChoose;
	}

	public ECardPositionType GetPositionType()
	{
		return PositionType;
	}

	public void SetPositionType(ECardPositionType position)
	{
		PositionType = position;
	}

	public void SetIndexInPanel(int index)
	{
		IndexInPanel = (int)PositionType * 100 + index;
	}

	public void SetHierarchyIndex(int index)
	{
		UUIItem val = GetOriginalItem() ?? RootItem;
		if (val != null)
		{
			val.SetHierarchyIndex(index);
		}
	}

	public int GetGlobalIndex()
	{
		return IndexInPanel;
	}

	public void SetChecking()
	{
		IsChecking = true;
	}

	public void ClearCheckingSign()
	{
		if (IsChecking)
		{
			IsChecking = false;
			PlayCardSequence("EvilPressUnsle");
		}
	}
}
