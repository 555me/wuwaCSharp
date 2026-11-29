using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapSecondaryUi : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUi _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUi worldMapSecondaryUi = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (worldMapSecondaryUi.UiBgItem != null)
				{
					UniTask val2 = worldMapSecondaryUi.UiBgItem.CreateByResourceIdAsync("UiView_PopupR", worldMapSecondaryUi.ParentUiItem, worldMapSecondaryUi.UsePool);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
				val.GetResult();
				AActor? originalActor = worldMapSecondaryUi.GetOriginalActor();
				UActorComponent obj = ((originalActor != null) ? originalActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
				UUIItem item = (UUIItem)(object)((obj is UUIItem) ? obj : null);
				worldMapSecondaryUi.UiBgItem.AttachItem(item, worldMapSecondaryUi.GetRootItem());
				worldMapSecondaryUi.UiBgItem.SetPopupViewBase();
				worldMapSecondaryUi.UiBgItem.OverrideBackBtnCallBack(worldMapSecondaryUi.Close);
				worldMapSecondaryUi.AddChild(worldMapSecondaryUi.UiBgItem);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowPanel_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUi _003C_003E4__this;

		public BaseMap map;

		public object[] parameters;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUi worldMapSecondaryUi = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (worldMapSecondaryUi.IsUiOpen)
				{
					worldMapSecondaryUi.Map = map;
					worldMapSecondaryUi.SetupWorldMapSecondaryUiLayout();
					UniTask val2 = worldMapSecondaryUi.OnBeforeShowWorldMapSecondaryUiAsync(parameters);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPanel_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				if (!worldMapSecondaryUi.IsUiOpen)
				{
					worldMapSecondaryUi.HandleClose(bIsForce: true);
				}
				else
				{
					UUIItem? rootItem = worldMapSecondaryUi.RootItem;
					if (rootItem != null)
					{
						rootItem.SetAlpha(1f);
					}
					worldMapSecondaryUi.OnShowWorldMapSecondaryUi(parameters);
					worldMapSecondaryUi.SetActive(visibility: true);
					worldMapSecondaryUi.LevelSequencePlayer.PlayLevelSequenceByName("Start");
					EventSystem.Instance.Emit(EEventName.WorldMapSecondaryUiOpened);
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

	protected PopupTypeRightItem? UiBgItem;

	private LevelSequencePlayer? InterLevelSequencePlayer;

	private ESecondaryPanelState SecondaryUiState;

	protected BaseMap? Map;

	private Action? CurrentCloseCall;

	public bool IsUiOpen => SecondaryUiState == ESecondaryPanelState.Open;

	public bool IsUiCloseComplete => SecondaryUiState == ESecondaryPanelState.CloseComplete;

	public bool IsUiClose => SecondaryUiState == ESecondaryPanelState.Close;

	private LevelSequencePlayer LevelSequencePlayer
	{
		get
		{
			if (InterLevelSequencePlayer == null)
			{
				UUIItem uiItem = UiBgItem?.GetRootItem() ?? GetRootItem();
				InterLevelSequencePlayer = new LevelSequencePlayer(uiItem);
				InterLevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
			}
			return InterLevelSequencePlayer;
		}
	}

	protected override void OnBeforeCreate()
	{
		if (GetNeedBgItem())
		{
			UiBgItem = GetPopupRightItem();
		}
	}

	protected virtual PopupTypeRightItem GetPopupRightItem()
	{
		return new PopupTypeRightItem();
	}

	protected virtual void OnBeforeDestroyImplementImplement()
	{
	}

	protected override void OnBeforeDestroyImplement()
	{
		OnBeforeDestroyImplementImplement();
		InterLevelSequencePlayer?.Clear();
		InterLevelSequencePlayer = null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			HandleClose();
		}
	}

	private void HandleClose(bool bIsForce = false)
	{
		SetActive(visibility: false);
		OnClose(bIsForce);
	}

	private void OnClose(bool bIsForce = false)
	{
		OnCloseWorldMapSecondaryUi();
		SecondaryUiState = ESecondaryPanelState.CloseComplete;
		EventSystem.Instance.Emit(EEventName.WorldMapSecondaryUiClosed, bIsForce);
		CurrentCloseCall?.Invoke();
	}

	protected override void OnBeforeHide()
	{
		if (LevelSequencePlayer.IsPlayingSequence("Close"))
		{
			LevelSequencePlayer.StopCurrentSequence();
			OnClose();
		}
	}

	public void MarkForOpen()
	{
		SecondaryUiState = ESecondaryPanelState.Open;
	}

	[AsyncStateMachine(typeof(_003CShowPanel_003Ed__23))]
	public UniTask ShowPanel(BaseMap map, params object[] parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPanel_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.map = map;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPanel_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		OnAfterShowWorldMapSecondaryUi();
	}

	public void UpdateMap(BaseMap map)
	{
		Map = map;
	}

	public void CloseWithCallBack(Action? callback, bool playSequence = true)
	{
		CurrentCloseCall = callback;
		SecondaryUiState = ESecondaryPanelState.Close;
		if (playSequence)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
		}
		else
		{
			HandleClose();
		}
	}

	public void Close()
	{
		CloseWithCallBack(null);
	}

	protected virtual UniTask OnBeforeShowWorldMapSecondaryUiAsync(params object[] parameters)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void SetupWorldMapSecondaryUiLayout()
	{
	}

	protected virtual void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
	}

	protected virtual void OnCloseWorldMapSecondaryUi()
	{
	}

	public virtual string GetResourceId()
	{
		return "";
	}

	public virtual UUIItem? GetGuideFocusUiItem()
	{
		return null;
	}

	protected virtual bool GetNeedBgItem()
	{
		return true;
	}

	protected void CheckAndShowCrossMapTips(MarkItem markItem)
	{
		if (!markItem.IsTracked)
		{
			MapHelper.CheckAndShowCrossMapTips(markItem.MarkId, markItem.MarkType, markItem.TrackAreaId, markItem.WorldPosition);
		}
	}

	protected virtual void OnAfterShowWorldMapSecondaryUi()
	{
	}
}
