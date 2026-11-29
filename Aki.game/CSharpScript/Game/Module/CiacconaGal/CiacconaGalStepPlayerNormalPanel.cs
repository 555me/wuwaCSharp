using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepPlayerNormalPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ScrollView = 0;

		public const int LayoutContent = 1;

		public const int ItemBtnFinish = 2;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public CiacconaGalStepPlayerNormalPanel _003C_003E4__this;

		public CiacconaGalStepData[] dataList;

		internal void _003CRefreshImp_003Eb__0(float _)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)_003C_003E4__this.ScrollComponent).ContentUIItem.Get()).RelativeLocation;
			FVector2D val = new FVector2D(ref relativeLocation);
			UUIItem itemByIndex = _003C_003E4__this.ScrollView.GetItemByIndex(dataList.Length - 1);
			if (itemByIndex != null && ((UnrealObject)itemByIndex).IsValid())
			{
				_003C_003E4__this.ScrollComponent.ScrollToBottom(ref val, itemByIndex, true);
				if (((UUIScrollViewComponent)_003C_003E4__this.ScrollComponent).Tweener != null)
				{
					((FScriptDelegate)((UUIScrollViewComponent)_003C_003E4__this.ScrollComponent).Tweener.OnStartCallBack).Unbind();
					((FScriptDelegate)((UUIScrollViewComponent)_003C_003E4__this.ScrollComponent).Tweener.OnCompleteCallBack).Unbind();
					((UUIScrollViewComponent)_003C_003E4__this.ScrollComponent).Tweener.OnStartCallBack.Bind((Action)_003C_003E4__this.OnScrollTweenStart);
					((UUIScrollViewComponent)_003C_003E4__this.ScrollComponent).Tweener.OnCompleteCallBack.Bind((Action)_003C_003E4__this.OnScrollTweenEnd);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepPlayerNormalPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalStepPlayerNormalPanel ciacconaGalStepPlayerNormalPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaGalStepPlayerNormalPanel.BtnFinish = new CiacconaGalFinishBtnItem();
					UniTask val = ciacconaGalStepPlayerNormalPanel.BtnFinish.CreateByActorAsync(((UActorComponent)ciacconaGalStepPlayerNormalPanel.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				ciacconaGalStepPlayerNormalPanel.BtnFinish.SetLocalText("XKAVG_SystemTitle_18");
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
	private struct _003CPlayCloseAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepPlayerNormalPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalStepPlayerNormalPanel ciacconaGalStepPlayerNormalPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (ciacconaGalStepPlayerNormalPanel.SeqPlayer == null)
					{
						goto IL_0090;
					}
					UniTask val = ciacconaGalStepPlayerNormalPanel.SeqPlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__12>(ref val2, ref this);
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
				goto IL_0090;
				IL_0090:
				ciacconaGalStepPlayerNormalPanel.SetActive(visibility: false);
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
	private struct _003CRefreshImp_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepPlayerNormalPanel _003C_003E4__this;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			CiacconaGalStepPlayerNormalPanel ciacconaGalStepPlayerNormalPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.dataList = CiacconaGalModel.Instance.GetCurStepDataList();
					UniTask val = ciacconaGalStepPlayerNormalPanel.ScrollView.RefreshByDataAsync(_003C_003E8__1.dataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshImp_003Ed__13>(ref val2, ref this);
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
				if (ciacconaGalStepPlayerNormalPanel.ScrollDelayTimerHandle != null && TimerSystem.Instance.Has(ciacconaGalStepPlayerNormalPanel.ScrollDelayTimerHandle))
				{
					TimerSystem.Instance.Remove(ciacconaGalStepPlayerNormalPanel.ScrollDelayTimerHandle);
					ciacconaGalStepPlayerNormalPanel.ScrollDelayTimerHandle = null;
				}
				ciacconaGalStepPlayerNormalPanel.ScrollDelayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)_003C_003E8__1._003C_003E4__this.ScrollComponent).ContentUIItem.Get()).RelativeLocation;
					FVector2D val3 = new FVector2D(ref relativeLocation);
					UUIItem itemByIndex = _003C_003E8__1._003C_003E4__this.ScrollView.GetItemByIndex(_003C_003E8__1.dataList.Length - 1);
					if (itemByIndex != null && ((UnrealObject)itemByIndex).IsValid())
					{
						_003C_003E8__1._003C_003E4__this.ScrollComponent.ScrollToBottom(ref val3, itemByIndex, true);
						if (((UUIScrollViewComponent)_003C_003E8__1._003C_003E4__this.ScrollComponent).Tweener != null)
						{
							((FScriptDelegate)((UUIScrollViewComponent)_003C_003E8__1._003C_003E4__this.ScrollComponent).Tweener.OnStartCallBack).Unbind();
							((FScriptDelegate)((UUIScrollViewComponent)_003C_003E8__1._003C_003E4__this.ScrollComponent).Tweener.OnCompleteCallBack).Unbind();
							((UUIScrollViewComponent)_003C_003E8__1._003C_003E4__this.ScrollComponent).Tweener.OnStartCallBack.Bind((Action)_003C_003E8__1._003C_003E4__this.OnScrollTweenStart);
							((UUIScrollViewComponent)_003C_003E8__1._003C_003E4__this.ScrollComponent).Tweener.OnCompleteCallBack.Bind((Action)_003C_003E8__1._003C_003E4__this.OnScrollTweenEnd);
						}
					}
				}), 200f, (Stat)null, (string)null, true, 1f);
				int curHandlingStepId = CiacconaGalController.Instance.GalPlayer.CurHandlingStepId;
				CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(curHandlingStepId);
				ciacconaGalStepPlayerNormalPanel.BtnFinish.SetActive(stepDataById.Type == ECiacconaGalStepType.End && CiacconaGalController.Instance.GalPlayer.GetCurState() == ECiacconaGalPlayerState.SubEnding);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private GenericScrollViewNew<CiacconaGalStepItemContainer, CiacconaGalStepData>? ScrollView;

	private UUIScrollViewWithScrollbarComponent? ScrollComponent;

	private CiacconaGalFinishBtnItem? BtnFinish;

	private TimerHandle? ScrollDelayTimerHandle;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ScrollComponent = GetScrollViewWithScrollbar(0);
		ScrollView = new GenericScrollViewNew<CiacconaGalStepItemContainer, CiacconaGalStepData>(ScrollComponent, GetStepItemContainer);
		((UUIScrollViewComponent)ScrollComponent).OnScrollViewDownUpCallback.Bind((Action<ULGUIPointerEventData>)OnScrollViewPointerUp);
		SeqPlayer = new LevelSequencePlayer(RootItem);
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

	protected override void OnBeforeDestroy()
	{
		if (ScrollComponent != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)ScrollComponent).OnScrollViewDownUpCallback).Unbind();
			if (((UUIScrollViewComponent)ScrollComponent).Tweener != null)
			{
				((FScriptDelegate)((UUIScrollViewComponent)ScrollComponent).Tweener.OnStartCallBack).Unbind();
				((FScriptDelegate)((UUIScrollViewComponent)ScrollComponent).Tweener.OnCompleteCallBack).Unbind();
			}
		}
		if (ScrollDelayTimerHandle != null && TimerSystem.Instance.Has(ScrollDelayTimerHandle))
		{
			TimerSystem.Instance.Remove(ScrollDelayTimerHandle);
			ScrollDelayTimerHandle = null;
		}
	}

	public void Refresh()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshImp());
	}

	public void PlayStart()
	{
		SeqPlayer?.PlayLevelSequenceByName("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__12))]
	public UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshImp_003Ed__13))]
	private UniTask RefreshImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshImp_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshImp_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CiacconaGalStepItemContainer GetStepItemContainer()
	{
		return new CiacconaGalStepItemContainer();
	}

	private void OnScrollViewPointerUp(ULGUIPointerEventData? eventData)
	{
		if (eventData != null && eventData.dragComponent == null)
		{
			CiacconaGalController.Instance.GalPlayer.OnClick();
		}
	}

	private void OnScrollTweenStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollComponent = ScrollComponent;
		if (scrollComponent != null)
		{
			((UUIScrollViewComponent)scrollComponent).ContentUIItem.Get().SetBubbleUpToParent(false);
		}
	}

	private void OnScrollTweenEnd()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollComponent = ScrollComponent;
		if (scrollComponent != null)
		{
			((UUIScrollViewComponent)scrollComponent).ContentUIItem.Get().SetBubbleUpToParent(true);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "ChoicesSelect" || text == "FirstChoice")
		{
			foreach (CiacconaGalStepItemContainer scrollItem in ScrollView.GetScrollItemList())
			{
				UUIItem[] guideUiItemAndUiItemForShowEx = scrollItem.GetGuideUiItemAndUiItemForShowEx(configParams);
				if (guideUiItemAndUiItemForShowEx != null)
				{
					return guideUiItemAndUiItemForShowEx;
				}
			}
		}
		return null;
	}
}
