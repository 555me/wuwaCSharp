using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ToggleActionItem : UiPanelBase
{
	private class EToggleActionItemType
	{
		public const int ToggleText = 0;

		public const int Toggle = 1;

		public const int Texture = 2;

		public const int PanelItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayDisappearSequence_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ToggleActionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ToggleActionItem toggleActionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = toggleActionItem.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDisappearSequence_003Ed__33>(ref val2, ref this);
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
	private struct _003CPlayReleaseSequence_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ToggleActionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ToggleActionItem toggleActionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					toggleActionItem.IsPlayingReleaseSequence = true;
					toggleActionItem.SetRaycastTarget(bCheck: false);
					UniTask val = toggleActionItem.LevelSequencePlayer.PlaySequenceAsync("Select", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayReleaseSequence_003Ed__29>(ref val2, ref this);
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
				toggleActionItem.SetRaycastTarget(bCheck: true);
				toggleActionItem.IsPlayingReleaseSequence = false;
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

	private const int DELAY_REFRESH_TIME = 100;

	private const int FONT_SIZE = 38;

	private const float TRACKING_ICON_SIZE = 1.2f;

	protected UUIExtendToggle? Toggle;

	private UUIItem? ToggleItem;

	private UUIText? ToggleText;

	protected string? Text;

	protected int ToggleIndexInline;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private Action<bool?>? ToggleFunction;

	private float DefaultFontSize;

	public float DefaultToggleItemHeight;

	private UUISizeControlByOther? TextSizeControlByOther;

	private Ticker? Ticker;

	private Nullable CurrentViewportSize;

	private bool IsSingleRow = true;

	private TimerHandle? DelayRefreshTextHeightTimer;

	public bool IsPlayingReleaseSequence;

	public int ToggleIndex
	{
		get
		{
			return ToggleIndexInline;
		}
		set
		{
			ToggleIndexInline = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Toggle = GetExtendToggle(1);
		AActor owner = ((UActorComponent)Toggle).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		ToggleItem = val.GetUIItem();
		ToggleText = GetText(0);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		Toggle.SetToggleStateForce((EToggleState)0, false, true, false);
		UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		TextSizeControlByOther = (UUISizeControlByOther?)(object)((componentByClass is UUISizeControlByOther) ? componentByClass : null);
		UUIText text = GetText(0);
		DefaultFontSize = text.GetSize();
		DefaultToggleItemHeight = ToggleItem.GetHeight();
		Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "ToggleActionItemTick", (ETickingGroup)0, true, 0, true);
		CurrentViewportSize = GetViewportSize();
	}

	protected override void OnBeforeDestroy()
	{
		Toggle = null;
		Text = null;
		ToggleText = null;
		ToggleItem = null;
		IsPlayingReleaseSequence = false;
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
		}
		LevelSequencePlayer = null;
		TextSizeControlByOther = null;
		if (Ticker != null)
		{
			TickSystem.Instance.Remove(Ticker.Id);
			Ticker = null;
		}
		if (DelayRefreshTextHeightTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayRefreshTextHeightTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayRefreshTextHeightTimer);
			DelayRefreshTextHeightTimer = null;
		}
	}

	private void OnTick(float _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		FIntPoint viewportSize = GetViewportSize();
		if (CurrentViewportSize?.X != viewportSize.X || CurrentViewportSize?.Y != viewportSize.Y)
		{
			CurrentViewportSize = viewportSize;
			RefreshTextHeight();
		}
	}

	private FIntPoint GetViewportSize()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController? characterController = Global.CharacterController;
		int num = 0;
		int num2 = 0;
		((APlayerController)characterController).GetViewportSize(ref num, ref num2);
		return new FIntPoint(num, num2);
	}

	protected void ToggleClick(EToggleState toggleState)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (!IsPlayingReleaseSequence && ToggleFunction != null)
		{
			ToggleFunction((int)toggleState == 1);
		}
	}

	public void ShowSequenceOnBegin()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("show");
	}

	[AsyncStateMachine(typeof(_003CPlayReleaseSequence_003Ed__29))]
	public UniTask PlayReleaseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayReleaseSequence_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayReleaseSequence_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRaycastTarget(bool bCheck)
	{
		GetRootItem().SetRaycastTarget(bCheck);
	}

	public void PlayAppearSequence()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	public void SetPanelAlpha(float alpha)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetAlpha(alpha);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayDisappearSequence_003Ed__33))]
	public UniTask PlayDisappearSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDisappearSequence_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDisappearSequence_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetFunction(Action<bool?> toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public UUIExtendToggle GetToggleItem()
	{
		return Toggle;
	}

	public void SetToggleText(string inText)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		Text = inText;
		GetText(0).SetText(inText, true);
		if (ToggleText == null)
		{
			return;
		}
		ToggleText.SetText(inText, true);
		if (DelayRefreshTextHeightTimer == null)
		{
			DelayRefreshTextHeightTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				RefreshTextHeight();
				DelayRefreshTextHeightTimer = null;
			}), 100f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RefreshTextHeight()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (ToggleText == null || ToggleItem == null)
		{
			Log.Instance.Info((ELogModule)40, (ELogAuthor)27, "[RefreshTextHeight] Refresh Invalid", new ReadOnlySpan<(string, object)>(("text", (object)Text)));
			return;
		}
		ToggleText.SetFontSize(DefaultFontSize);
		ToggleText.GetRealSize();
		bool flag = ToggleText.GetRenderLineNum() < 2;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("isSingleRow", flag);
		buffer[1] = ("this.IsSingleRow", IsSingleRow);
		buffer[2] = ("text", Text);
		instance.Info((ELogModule)40, (ELogAuthor)27, "[RefreshTextHeight] IsSingleRow", (ReadOnlySpan<(string, object)>)buffer);
		if (IsSingleRow == flag)
		{
			return;
		}
		IsSingleRow = flag;
		if (IsSingleRow)
		{
			UUISizeControlByOther? textSizeControlByOther = TextSizeControlByOther;
			if (textSizeControlByOther != null)
			{
				textSizeControlByOther.SetControlHeight(false);
			}
			ToggleText.SetFontSize(DefaultFontSize);
			ToggleText.GetRealSize();
			if (ToggleText.GetRenderLineNum() >= 2)
			{
				ToggleText.SetFontSize(38f);
				Log.Instance.Info((ELogModule)40, (ELogAuthor)27, "[RefreshTextHeight] Enlarge fail", new ReadOnlySpan<(string, object)>(("text", (object)Text)));
			}
			UUIItem? toggleItem = ToggleItem;
			if (toggleItem != null)
			{
				toggleItem.SetHeight(DefaultToggleItemHeight);
			}
			Log.Instance.Info((ELogModule)40, (ELogAuthor)27, "[RefreshTextHeight] Single height set", new ReadOnlySpan<(string, object)>(("text", (object)Text)));
			return;
		}
		ToggleText.SetFontSize(38f);
		UUISizeControlByOther? textSizeControlByOther2 = TextSizeControlByOther;
		if (textSizeControlByOther2 != null)
		{
			textSizeControlByOther2.SetControlHeight(true);
		}
		ToggleText.SetFontSize(38f);
		ToggleText.GetRealSize();
		if (ToggleText.GetRenderLineNum() < 2)
		{
			UUISizeControlByOther? textSizeControlByOther3 = TextSizeControlByOther;
			if (textSizeControlByOther3 != null)
			{
				textSizeControlByOther3.SetControlHeight(false);
			}
			IsSingleRow = true;
			Log.Instance.Info((ELogModule)40, (ELogAuthor)27, "[RefreshTextHeight] Single after reduce size", new ReadOnlySpan<(string, object)>(("text", (object)Text)));
		}
		else
		{
			UUISizeControlByOther? textSizeControlByOther4 = TextSizeControlByOther;
			if (textSizeControlByOther4 != null)
			{
				textSizeControlByOther4.SetControlHeight(true);
			}
			Log.Instance.Info((ELogModule)40, (ELogAuthor)27, "[RefreshTextHeight] Not single after reduce size", new ReadOnlySpan<(string, object)>(("text", (object)Text)));
		}
	}

	public void SetToggleTexture(string path, bool isTracking = false)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UUITexture iconTexture = GetTexture(2);
		if (iconTexture == null)
		{
			return;
		}
		((UUIItem)iconTexture).SetUIItemScale(new FVector(isTracking ? 1.2f : 1f));
		AActor owner = ((UActorComponent)GetTexture(2)).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleTextureTransition.StaticClass())) : null);
		UUIExtendToggleTextureTransition transition = (UUIExtendToggleTextureTransition)(object)((obj is UUIExtendToggleTextureTransition) ? obj : null);
		Action<bool> callback = null;
		if (transition != null)
		{
			callback = (bool _) =>
			{
				UUIExtendToggleTextureTransition val = transition;
				if (val != null)
				{
					val.SetAllTransitionStateTexture(((UUITextureBase)iconTexture).GetTexture());
				}
			};
		}
		if (!string.IsNullOrEmpty(path))
		{
			SetTextureByPath(path, iconTexture, null, callback);
		}
	}

	public void SetToggleTextGray(bool flag)
	{
		((UUIBatchGeometryRenderable)GetText(0)).SetIsGray(flag);
	}

	public UUIText GetToggleText()
	{
		return GetText(0);
	}
}
