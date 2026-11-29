using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Qte.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteLongPressView : CommonQteViewBase<CommonQteLongPressContext>
{
	private enum EChildType
	{
		PanelItem
	}

	private enum EItemChildType
	{
		BtnMain,
		ProgressBar,
		Icon,
		KeyItem,
		TextPanel,
		Text
	}

	private enum EItemChildPadType
	{
		BtnMain,
		ProgressBar,
		Icon,
		TextPanel,
		Text
	}

	private class CommonQteLongPressPanelItem : UiPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public CommonQteLongPressPanelItem _003C_003E4__this;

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
				CommonQteLongPressPanelItem commonQteLongPressPanelItem = _003C_003E4__this;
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
					if (!commonQteLongPressPanelItem.IsMobile)
					{
						commonQteLongPressPanelItem.KeyItem = new InputMultiKeyItem();
						UUIItem item = commonQteLongPressPanelItem.GetItem(3);
						if (item != null)
						{
							UniTask val2 = commonQteLongPressPanelItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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

		private UUIButtonComponent? BtnMain;

		private UUITexture? ProgressBar;

		private UUISprite? IconItem;

		private InputMultiKeyItem? KeyItem;

		private CommonQteLongPressView? QteView;

		private bool IsMobile;

		protected override void OnRegisterComponent()
		{
			IsMobile = Info.Instance.IsInTouch();
			if (IsMobile)
			{
				int num = 5;
				List<(int, Type)> list = new List<(int, Type)>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
				int num2 = 0;
				span[num2] = (0, typeof(UUIButtonComponent));
				num2++;
				span[num2] = (1, typeof(UUITexture));
				num2++;
				span[num2] = (2, typeof(UUISprite));
				num2++;
				span[num2] = (3, typeof(UUIItem));
				num2++;
				span[num2] = (4, typeof(UUIText));
				ComponentRegisterInfos = list;
			}
			else
			{
				int num2 = 6;
				List<(int, Type)> list2 = new List<(int, Type)>(num2);
				CollectionsMarshal.SetCount(list2, num2);
				Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
				int num = 0;
				span[num] = (0, typeof(UUIButtonComponent));
				num++;
				span[num] = (1, typeof(UUITexture));
				num++;
				span[num] = (2, typeof(UUISprite));
				num++;
				span[num] = (3, typeof(UUIItem));
				num++;
				span[num] = (4, typeof(UUIItem));
				num++;
				span[num] = (5, typeof(UUIText));
				ComponentRegisterInfos = list2;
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
			if (IsMobile)
			{
				BtnMain = GetButton(0);
				ProgressBar = GetTexture(1);
				IconItem = GetSprite(2);
			}
			else
			{
				BtnMain = GetButton(0);
				ProgressBar = GetTexture(1);
				IconItem = GetSprite(2);
			}
			UUITexture? progressBar = ProgressBar;
			if (progressBar != null)
			{
				progressBar.SetFillAmount(0f);
			}
			UUIButtonComponent? btnMain = BtnMain;
			if (btnMain != null)
			{
				btnMain.OnPointDownCallBack.Bind((Action)OnPress);
			}
			UUIButtonComponent? btnMain2 = BtnMain;
			if (btnMain2 != null)
			{
				btnMain2.OnPointUpCallBack.Bind((Action)OnRelease);
			}
			UUIButtonComponent? btnMain3 = BtnMain;
			if (btnMain3 != null)
			{
				btnMain3.OnPointCancelCallBack.Bind((Action)OnRelease);
			}
			KeyItem?.Hide();
		}

		protected override void OnBeforeDestroy()
		{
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
			QteView = null;
		}

		public void SetQteView(UiViewBase? view)
		{
			if (view != null)
			{
				QteView = view as CommonQteLongPressView;
			}
			else
			{
				QteView = null;
			}
		}

		public void RefreshAction(string action)
		{
			if (!IsMobile)
			{
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = action
				};
				KeyItem?.RefreshByActionOrAxis(actionOrAxisKeyItem);
			}
		}

		public void RefreshIcon(ULGUITexturePackerSpriteData sprite)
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

		public void RefreshProgress(float progress)
		{
			UUITexture? progressBar = ProgressBar;
			if (progressBar != null)
			{
				progressBar.SetFillAmount(progress);
			}
		}

		public void ShowKeyItem()
		{
			KeyItem?.Show();
		}

		public void HideKeyItem()
		{
			KeyItem?.Hide();
		}

		public void SetQteText(string textId)
		{
			if (!string.IsNullOrEmpty(textId))
			{
				UUIText text = GetText(IsMobile ? 4 : 5);
				LguiUtil.Instance.SetLocalTextNew(text, textId);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				UUIItem? item = GetItem(IsMobile ? 3 : 4);
				if (item != null)
				{
					item.SetUIActive(true);
				}
			}
			else
			{
				UUIItem? item2 = GetItem(IsMobile ? 3 : 4);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
			}
		}

		private void OnPress()
		{
			QteView?.OnPress();
		}

		private void OnRelease()
		{
			QteView?.OnRelease();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteLongPressView _003C_003E4__this;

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
			CommonQteLongPressView commonQteLongPressView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				commonQteLongPressView.QteItem = new CommonQteLongPressPanelItem();
				UUIItem item = commonQteLongPressView.GetItem(0);
				if (item != null)
				{
					UniTask val2 = commonQteLongPressView.QteItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
				val.GetResult();
				commonQteLongPressView.QteItem.SetQteView(commonQteLongPressView);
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

	private CommonQteLongPressPanelItem? QteItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	public CommonQteLongPressView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		QteItem?.SetUiActive(visibility: false);
		LevelSequencePlayer = new LevelSequencePlayer(GetItem(0));
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		LevelSequencePlayer?.Clear();
		QteItem?.SetQteView(null);
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteLongPressContext;
	}

	protected override void OnRefreshActionUi(string action)
	{
		QteItem?.RefreshAction(action);
	}

	protected override void OnRefreshIcon(ULGUITexturePackerSpriteData sprite)
	{
		QteItem?.RefreshIcon(sprite);
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		string qteText = (uiConfig as SCommonQte_LongPress)?.UIConfig.TextId ?? "";
		QteItem?.SetQteText(qteText);
	}

	protected override void OnPlayQteStart()
	{
		QteItem?.SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		if (!IsMobile && IsQteInteractive)
		{
			QteItem?.ShowKeyItem();
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			if (!IsQteEnd)
			{
				if (!IsMobile)
				{
					QteItem?.ShowKeyItem();
				}
				IsQteStart = true;
				IsQteInteractive = true;
			}
		}
		else if (sequenceName == "Close")
		{
			UiManager.Instance.CloseView(EUiViewName.CommonQteLongPressView);
		}
	}

	public void OnPress()
	{
		OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
	}

	public void OnRelease()
	{
		OnInputCallback(QteAction, InputDistributeDefine.EActionType.Release, null);
	}

	protected override void OnInputPress()
	{
		CommonQteLongPressContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			CommonQteContext.Response();
		}
	}

	protected override void OnInputRelease()
	{
		CommonQteLongPressContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			CommonQteContext.ResponseEnd();
		}
	}

	protected override void OnHandleQteEnd()
	{
		QteItem?.HideKeyItem();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	protected override void OnTickQteView(float delta)
	{
		QteItem?.RefreshProgress(CommonQteContext?.GetProgress() ?? 0f);
	}

	protected override void RefreshUiOffset()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_LongPress sCommonQte_LongPress = CommonQteContext.GetUiConfig() as SCommonQte_LongPress;
		if ((UnrealScriptStructProxy)(object)sCommonQte_LongPress != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = sCommonQte_LongPress.UIConfig;
			UUIItem? obj = QteItem?.GetRootItem();
			if (obj != null)
			{
				obj.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
			}
			if (obj != null)
			{
				obj.SetAnchorOffset(uIConfig.AnchorOffset);
			}
		}
	}
}
