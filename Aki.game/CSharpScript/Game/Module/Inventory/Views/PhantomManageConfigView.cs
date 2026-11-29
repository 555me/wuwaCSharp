using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Inventory.Views;

public class PhantomManageConfigView : UiTabViewBase
{
	private class EComponent
	{
		public const int LayoutType = 0;

		public const int ScrollConfig = 1;

		public const int ItemConfig = 2;

		public const int PanelMask = 3;

		public const int TextName = 4;

		public const int BtnRename = 5;

		public const int ItemSwitch = 6;

		public const int ScrollSetting = 7;

		public const int ItemSetting = 8;

		public const int BtnDelete = 9;

		public const int BtnPreview = 10;

		public const int BtnEdit = 11;

		public const int TextureSwitch = 12;

		public const int BtnQuitEdit = 13;

		public const int BtnRecommend = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageConfigView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageConfigView phantomManageConfigView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					phantomManageConfigView.BtnEdit = new ButtonItem();
					list.Add(phantomManageConfigView.BtnEdit.CreateThenShowByActorAsync(((UActorComponent)phantomManageConfigView.GetItem(11)).GetOwner()));
					phantomManageConfigView.BtnEdit.SetFunction(phantomManageConfigView.OnClickedBtnEdit);
					phantomManageConfigView.BtnEdit.SetLocalTextNew("PhantomProject_EditButton");
					phantomManageConfigView.BtnPreview = new ButtonItem();
					list.Add(phantomManageConfigView.BtnPreview.CreateThenShowByActorAsync(((UActorComponent)phantomManageConfigView.GetItem(10)).GetOwner()));
					phantomManageConfigView.BtnPreview.SetFunction(phantomManageConfigView.OnClickedBtnPreview);
					phantomManageConfigView.BtnPreview.SetLocalTextNew("PhantomProject_SiftButton");
					phantomManageConfigView.BtnSwitch = new ToggleSwitch();
					list.Add(phantomManageConfigView.BtnSwitch.CreateThenShowByActorAsync(((UActorComponent)phantomManageConfigView.GetItem(6)).GetOwner()));
					phantomManageConfigView.BtnSwitch.OnClickedSwitch = phantomManageConfigView.OnClickedToggleSwitch;
					phantomManageConfigView.BtnSwitch.OnCheckCanChange = phantomManageConfigView.OnCheckToggleCanChange;
					if (InventoryModel.Instance.GetPhantomManageConfigClear())
					{
						list.Add(InventoryController.Instance.PhantomManageConfigRequestAsync());
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003COnConfirmRename_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public PhantomManageConfigView _003C_003E4__this;

		public string input;

		private PhantomManageConfigData _003Cconfig_003E5__2;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageConfigView phantomManageConfigView = _003C_003E4__this;
			ErrorCode result2;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					_003Cconfig_003E5__2 = phantomManageConfigView.ViewModel.GetSelectConfig();
					PhantomManageConfigData phantomManageConfigData = _003Cconfig_003E5__2.Clone();
					phantomManageConfigData.SetName(input);
					val = InventoryController.Instance.PhantomManageConfigUpdateRequest(_003Cconfig_003E5__2.GetType(), phantomManageConfigData.Integrate()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003COnConfirmRename_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ErrorCode result = val.GetResult();
				if ((int)result == 0)
				{
					phantomManageConfigView.SelectConfig(enableScroll: false, _003Cconfig_003E5__2);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003COnConfirmSwitch_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageConfigView _003C_003E4__this;

		public EToggleState state;

		private PhantomManageConfigData _003Cconfig_003E5__2;

		private bool _003CnewStateIsOn_003E5__3;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageConfigView phantomManageConfigView = _003C_003E4__this;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("ManageConfigSwitchClick", show: true);
					_003Cconfig_003E5__2 = phantomManageConfigView.ViewModel.GetSelectConfig();
					_003CnewStateIsOn_003E5__3 = (int)state == 1;
					PhantomManageConfigData phantomManageConfigData = _003Cconfig_003E5__2.Clone();
					phantomManageConfigData.SetIsOn(_003CnewStateIsOn_003E5__3);
					val = InventoryController.Instance.PhantomManageConfigUpdateRequest(_003Cconfig_003E5__2.GetType(), phantomManageConfigData.Integrate()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003COnConfirmSwitch_003Ed__51>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if ((int)val.GetResult() == 0)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId(_003CnewStateIsOn_003E5__3 ? "PhantomProject_Warning09" : "PhantomProject_Warning10");
					phantomManageConfigView.SelectConfig(enableScroll: false, _003Cconfig_003E5__2);
				}
				else
				{
					phantomManageConfigView.BtnSwitch.SetConfigState(!_003CnewStateIsOn_003E5__3);
					UUITexture texture = phantomManageConfigView.GetTexture(12);
					bool flag = !_003CnewStateIsOn_003E5__3;
					Nullable val2 = ((UUIItem)texture).changeColor;
					((UUIItem)texture).SetChangeColor(flag, ref val2);
				}
				UiLayer.Instance.SetShowMaskLayer("ManageConfigSwitchClick", show: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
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
	private struct _003CRefreshConfig_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageConfigView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageConfigView phantomManageConfigView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PhantomSettingType selectType = phantomManageConfigView.ViewModel.GetSelectType();
					List<PhantomManageConfigData> phantomManageConfigByType = InventoryModel.Instance.GetPhantomManageConfigByType(selectType);
					if (phantomManageConfigView.ScrollConfig == null)
					{
						goto IL_009b;
					}
					UniTask val = phantomManageConfigView.ScrollConfig.RefreshByDataAsync(phantomManageConfigByType);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshConfig_003Ed__19>(ref val2, ref this);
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
				goto IL_009b;
				IL_009b:
				PhantomManageConfigData selectConfig = phantomManageConfigView.ViewModel.GetSelectConfig();
				if (phantomManageConfigView.IsChangeByClick)
				{
					if (!Info.Instance.IsInGamepad())
					{
						phantomManageConfigView.ScrollConfig?.ScrollToDisplayingIndex(selectConfig.GetDisplayIndex());
					}
					phantomManageConfigView.IsChangeByClick = false;
				}
				else if (phantomManageConfigView.EnableConfigScroll)
				{
					phantomManageConfigView.ScrollConfig?.ScrollToGridIndex(selectConfig.GetIndex(), playGridAnim: false);
				}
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
	private struct _003CRequestSaveDataAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageConfigData config;

		public bool? forceOn;

		public PhantomSettingType type;

		public Action<bool> callback;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Invalid comparison between Unknown and I4
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<ErrorCode> val2;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("ManageConfigRequestUpdate", show: true);
					OnePhantomSetting val = config.Integrate();
					if (forceOn.HasValue)
					{
						val.On = forceOn.Value;
					}
					val2 = InventoryController.Instance.PhantomManageConfigUpdateRequest(type, val).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CRequestSaveDataAsync_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ErrorCode result = val2.GetResult();
				if (callback != null)
				{
					callback((int)result == 0);
				}
				UiLayer.Instance.SetShowMaskLayer("ManageConfigRequestUpdate", show: false);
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

	private PhantomManageConfigViewModel? ViewModel;

	private GenericLayout<PhantomManageConfigTypeItem, InventoryDefine.IManageConfigTypeItemData>? LayoutType;

	private LoopScrollView<PhantomManageConfigItem, PhantomManageConfigData>? ScrollConfig;

	private GenericScrollViewNew<PhantomManageSettingTitleItem, InventoryDefine.IManageConfigTitleItemData>? ScrollSetting;

	private UUIInturnAnimController? InturnAniConfig;

	private UUIInturnAnimController? InturnAniSetting;

	private ButtonItem? BtnEdit;

	private ButtonItem? BtnPreview;

	private ToggleSwitch? BtnSwitch;

	private bool IsChangeByClick;

	private bool EnableConfigScroll = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUITexture)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickedBtnRename)),
			(9, new Action(OnClickedBtnDelete)),
			(13, new Action(OnClickedBtnQuitEdit)),
			(14, new Action(OnClickedBtnRecommend))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		ViewModel = new PhantomManageConfigViewModel();
		ViewModel.Bind(OnViewModelUpdate);
		LayoutType = new GenericLayout<PhantomManageConfigTypeItem, InventoryDefine.IManageConfigTypeItemData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateTypeItem);
		PhantomManageConfigTypeItem.ViewModel = ViewModel;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ScrollConfig = new LoopScrollView<PhantomManageConfigItem, PhantomManageConfigData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateConfigItem);
		PhantomManageConfigItem.CallbackBtnSelect = OnClickedBtnConfig;
		PhantomManageConfigItem.ViewModel = ViewModel;
		ScrollSetting = new GenericScrollViewNew<PhantomManageSettingTitleItem, InventoryDefine.IManageConfigTitleItemData>(GetScrollViewWithScrollbar(7), CreateSettingTitleItem, null, isRefreshAsync: true);
		PhantomManageSettingTitleItem.ViewModel = ViewModel;
		InturnAniConfig = ScrollConfig.GetUiAnimController();
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(7)).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		InturnAniSetting = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		ViewModel.SetSelectType((PhantomSettingType)0);
		UiViewSequence?.AddSequenceFinishEvent("Start", OnPlayingStartSequenceAsync);
		UiViewSequence?.AddSequenceFinishEvent("UnSelect", (string _) =>
		{
			if (!ViewModel.GetEditState())
			{
				GetItem(3).SetUIActive(false);
			}
		});
	}

	protected void OnPlayingStartSequenceAsync(string _)
	{
		UUIInturnAnimController? inturnAniConfig = InturnAniConfig;
		if (inturnAniConfig != null)
		{
			inturnAniConfig.Play("", -1, false);
		}
		UUIInturnAnimController? inturnAniSetting = InturnAniSetting;
		if (inturnAniSetting != null)
		{
			inturnAniSetting.Play("", -1, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
	}

	private void OnViewModelUpdate(EPhantomManageConfigViewData data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		switch (data)
		{
		case EPhantomManageConfigViewData.SelectType:
		{
			RefreshType();
			PhantomSettingType selectType = ViewModel.GetSelectType();
			int selectIndex = ViewModel.GetSelectIndex(selectType);
			PhantomManageConfigData phantomManageConfigByTypeAndIndex = InventoryModel.Instance.GetPhantomManageConfigByTypeAndIndex(selectType, selectIndex);
			SelectConfig(enableScroll: true, phantomManageConfigByTypeAndIndex);
			break;
		}
		case EPhantomManageConfigViewData.SelectConfig:
			RefreshConfig();
			RefreshTitle();
			RefreshSetting();
			break;
		case EPhantomManageConfigViewData.EditState:
			RefreshMask();
			RefreshRecommendBtnState();
			RefreshButtons();
			RefreshEditData();
			RefreshSetting();
			RefreshConfig();
			if (!ViewModel.GetEditState())
			{
				RefreshTitle();
			}
			break;
		case EPhantomManageConfigViewData.EditSwitch:
			RefreshTitle();
			break;
		}
	}

	private void RefreshType()
	{
		List<InventoryDefine.IManageConfigTypeItemData> list = new List<InventoryDefine.IManageConfigTypeItemData>();
		InventoryDefine.ManageConfigTypeItemData item = new InventoryDefine.ManageConfigTypeItemData
		{
			Type = (PhantomSettingType)0,
			Name = "PhantomProject_LockProject"
		};
		InventoryDefine.ManageConfigTypeItemData item2 = new InventoryDefine.ManageConfigTypeItemData
		{
			Type = (PhantomSettingType)1,
			Name = "PhantomProject_DiscardProject"
		};
		list.Add(item);
		list.Add(item2);
		LayoutType.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CRefreshConfig_003Ed__19))]
	private UniTask RefreshConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshConfig_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshConfig_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTitle()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		PhantomSettingType selectType = ViewModel.GetSelectType();
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		BtnSwitch.SetConfigType(selectType);
		bool flag = (ViewModel.GetEditState() ? ViewModel.GetEditSwitch() : selectConfig.GetIsOn());
		BtnSwitch.SetConfigState(flag);
		UUITexture texture = GetTexture(12);
		bool flag2 = flag;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
		GetText(4).SetText(selectConfig.GetName(), true);
	}

	private void RefreshSetting()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		List<InventoryDefine.IManageConfigTitleItemData> settingTitleItemDataList = InventoryModel.Instance.GetSettingTitleItemDataList();
		ScrollSetting.RefreshByDataAsync(settingTitleItemDataList);
	}

	private void RefreshButtons()
	{
		string textId = (ViewModel.GetEditState() ? "PhantomProject_SaveButton02" : "PhantomProject_EditButton");
		BtnEdit.SetLocalTextNew(textId);
	}

	private void RefreshMask()
	{
		bool editState = ViewModel.GetEditState();
		if (editState)
		{
			GetItem(3).SetUIActive(true);
		}
		SetButtonUiActive(13, editState);
		string sequenceName = (editState ? "Select" : "UnSelect");
		UiViewSequence?.PlaySequence(sequenceName);
	}

	private void RefreshRecommendBtnState()
	{
		bool editState = ViewModel.GetEditState();
		SetButtonUiActive(14, !editState);
	}

	private void RefreshEditData()
	{
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		if (ViewModel.GetEditState())
		{
			ViewModel.InitEditDataSwitch(selectConfig);
		}
	}

	private void SelectConfig(bool enableScroll, PhantomManageConfigData? data = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		PhantomSettingType selectType = ViewModel.GetSelectType();
		if (data != null)
		{
			ViewModel.SetSelectConfig(data);
			ViewModel.SetSelectIndex(selectType, data.GetIndex());
		}
		else
		{
			List<PhantomManageConfigData> phantomManageConfigByType = InventoryModel.Instance.GetPhantomManageConfigByType(selectType);
			ViewModel.SetSelectConfig(phantomManageConfigByType[0]);
			ViewModel.SetSelectIndex(selectType, 0);
		}
		EnableConfigScroll = enableScroll;
	}

	private void OnClickedBtnConfig(PhantomManageConfigData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		if (selectConfig.GetIndex() != data.GetIndex() || data.GetType() != selectConfig.GetType())
		{
			IsChangeByClick = true;
			SelectConfig(enableScroll: false, data);
		}
	}

	private void OnClickedBtnRename()
	{
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		CommonInputViewController.Instance.OpenSetPhantomManageConfigName(selectConfig.GetName(), OnConfirmRename);
	}

	private void OnClickedBtnDelete()
	{
		if (ViewModel.GetEditState())
		{
			OnEditDelete();
		}
		else
		{
			OnDelete();
		}
	}

	private void OnEditDelete()
	{
		PhantomManageConfigData config = ViewModel.GetSelectConfig();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomManageConfigEditReset);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			config.Reset();
			ViewModel.InitEditDataSwitch(config);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnDelete()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PhantomSettingType type = ViewModel.GetSelectType();
		PhantomManageConfigData config = ViewModel.GetSelectConfig();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomManageConfigReset);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			config.Reset(indexReset: false, nameReset: true);
			RequestSaveDataAsync(type, config, false, (bool result) =>
			{
				OnSaveSuccess(result);
			});
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private bool OnCheckToggleCanChange(EToggleState state)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		bool editState = ViewModel.GetEditState();
		bool flag = ViewModel.GetSelectConfig().IsEmpty();
		if (editState)
		{
			Dictionary<int, int[]> editData = ViewModel.GetEditData();
			flag = CheckIsEmptyData(editData);
		}
		if (((int)state == 0) & flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Tips02");
			return false;
		}
		return true;
	}

	private void OnClickedToggleSwitch(EToggleState state)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (ViewModel.GetEditState())
		{
			Dictionary<int, int[]> editData = ViewModel.GetEditData();
			if ((int)state == 1 && CheckIsEmptyData(editData))
			{
				SetToggleSwitchEmpty();
				return;
			}
			bool isOn = (int)state == 1;
			ViewModel.SetEditSwitch(isOn);
		}
		else
		{
			PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
			if ((int)state == 1 && selectConfig.IsEmpty())
			{
				SetToggleSwitchEmpty();
			}
			else
			{
				OnConfirmSwitch(state);
			}
		}
	}

	private void SetToggleSwitchEmpty()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BtnSwitch.SetConfigState(isOn: false);
		UUITexture texture = GetTexture(12);
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(false, ref val);
		ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Tips02");
	}

	private void OnClickedBtnEdit(int _)
	{
		if (ViewModel.GetEditState())
		{
			TrySaveEditData();
		}
		else
		{
			ViewModel.SetEditState(state: true);
		}
	}

	private void TrySaveEditData()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		bool editIsOn = ViewModel.GetEditSwitch();
		Dictionary<int, int[]> editData = ViewModel.GetEditData();
		PhantomSettingType type = ViewModel.GetSelectType();
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		bool flag = CheckIsEmptyData(editData);
		_003C_003Ef__AnonymousDelegate6<bool, bool?> callbackSave = OnSaveSuccess;
		PhantomManageConfigData newConfig = selectConfig.Clone();
		newConfig.SetRuleIdMapValueList(editData);
		if (flag)
		{
			RequestSaveDataAsync(type, newConfig, false, (bool result) =>
			{
				callbackSave(result);
			});
			return;
		}
		if (!flag & editIsOn)
		{
			RequestSaveDataAsync(type, newConfig, editIsOn, (bool result) =>
			{
				callbackSave(result);
			});
		}
		if (flag || editIsOn)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomManageConfigSaveOn);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			RequestSaveDataAsync(type, newConfig, true, (bool result) =>
			{
				callbackSave(result);
			});
		});
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			RequestSaveDataAsync(type, newConfig, editIsOn, (bool result) =>
			{
				callbackSave(result);
			});
		});
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CRequestSaveDataAsync_003Ed__37))]
	private UniTask RequestSaveDataAsync(PhantomSettingType type, PhantomManageConfigData config, bool? forceOn = null, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSaveDataAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.type = type;
		obj.config = config;
		obj.forceOn = forceOn;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSaveDataAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSaveSuccess(bool success, bool? goCheck = null)
	{
		if (success)
		{
			ViewModel.SetEditState(state: false);
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Warning11");
			if (goCheck == true)
			{
				OpenManageView();
			}
		}
	}

	private bool CheckIsEmptyData(Dictionary<int, int[]> dataList)
	{
		foreach (int[] value in dataList.Values)
		{
			if (value.Length != 0)
			{
				return false;
			}
		}
		return true;
	}

	private Dictionary<FilterDefine.EFilterType, List<int>> ConvertFilterConfigForSave()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		bool editState = ViewModel.GetEditState();
		Dictionary<FilterDefine.EFilterType, List<int>> dictionary = new Dictionary<FilterDefine.EFilterType, List<int>>();
		Dictionary<int, int[]> dictionary2 = ViewModel.GetSelectConfig().GetRuleIdMapValueList();
		if (editState)
		{
			dictionary2 = ViewModel.GetEditData();
		}
		foreach (KeyValuePair<int, int[]> item in dictionary2)
		{
			FilterRule value = FilterConfig.Instance.GetFilterRuleConfig(item.Key).Value;
			int filterType = value.FilterType;
			dictionary.Add((FilterDefine.EFilterType)filterType, new List<int>(item.Value));
		}
		return dictionary;
	}

	private void OnClickedBtnPreview(int _)
	{
		if (ViewModel.GetEditState())
		{
			OnEditPreview();
		}
		else
		{
			OnPreview();
		}
	}

	private void OnEditPreview()
	{
		Dictionary<int, int[]> editData = ViewModel.GetEditData();
		if (CheckIsEmptyData(editData))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Tips02");
			return;
		}
		SaveFilterConfigData();
		OpenManageView();
	}

	private void OnPreview()
	{
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		if (CheckIsEmptyData(selectConfig.GetRuleIdMapValueList()))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Tips02");
			return;
		}
		SaveFilterConfigData();
		OpenManageView();
	}

	private void SaveFilterConfigData()
	{
		int filterIdConst = InventoryModel.Instance.GetFilterIdConst();
		FilterStorageData data = new FilterStorageData
		{
			ConfigId = filterIdConst,
			SelectRuleMap = ConvertFilterConfigForSave()
		};
		FilterModel.Instance.SetFilterConfigData(EFilterSortConfigId.PhantomManage, 43, data, "");
	}

	private void QuitEditState()
	{
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		ViewModel.InitEditDataSwitch(selectConfig, notNotify: true);
		ViewModel.SetEditState(state: false);
	}

	private void OpenManageView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomManageView) || UiManager.Instance.IsViewHide(EUiViewName.PhantomManageView))
		{
			UiManager.Instance.CloseView(EUiViewName.PhantomManageView, OnCloseManageView);
		}
		else
		{
			OnCloseManageView(success: true);
		}
	}

	private void OnCloseManageView(bool success)
	{
		if (success)
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomManageView);
		}
	}

	private void OnClickedBtnQuitEdit()
	{
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		Dictionary<int, int[]> editData = ViewModel.GetEditData();
		bool editSwitch = ViewModel.GetEditSwitch();
		if (selectConfig.IsEqual(editSwitch, editData))
		{
			QuitEditState();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomManageConfigQuitEdit);
		confirmBoxDataNew.FunctionMap.Add(2, QuitEditState);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedBtnRecommend()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.UsePhantomManagePlanConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			IReadOnlyList<PhantomManagePlanConfig> configList = ConfigPhantomManagePlanConfigAll.GetConfigList(true);
			List<PhantomSettingInfo> list = new List<PhantomSettingInfo>();
			foreach (PhantomManagePlanConfig item in configList)
			{
				PhantomManagePlanConfig current = item;
				PhantomSettingInfo val = PhantomSettingInfo.Create();
				val.SettingType = (PhantomSettingType)current.Type;
				List<OneItemFilterRule> list2 = new List<OneItemFilterRule>();
				foreach (KeyValuePair<int, IntArray> item2 in current.RuleMap())
				{
					OneItemFilterRule val2 = OneItemFilterRule.Create();
					val2.FilterRuleId = item2.Key;
					RepeatedField<int> idList = val2.IdList;
					IntArray value = item2.Value;
					idList.AddRange((IEnumerable<int>)value.GetArrayIntArray());
					list2.Add(val2);
				}
				OnePhantomSetting val3 = OnePhantomSetting.Create();
				val3.Index = current.SlotIndex;
				val3.On = current.IsEnable;
				val3.Name = ConfigMultiTextLang.GetLocalTextNew(current.Name, (string)null);
				val3.RuleList.AddRange((IEnumerable<OneItemFilterRule>)list2);
				val.Setting = val3;
				list.Add(val);
			}
			UniTaskExtensions.ContinueWith<bool>(InventoryController.Instance.PhantomSettingBatchUpdateRequestAsync(list.ToArray()), (Action<bool>)((bool result) =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				if (result)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Warning12");
					RefreshConfig();
					RefreshTitle();
					RefreshSetting();
					SelectConfig(enableScroll: true);
				}
			}));
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003COnConfirmRename_003Ed__50))]
	private UniTask<ErrorCode> OnConfirmRename(string input)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfirmRename_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj._003C_003E4__this = this;
		obj.input = input;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfirmRename_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnConfirmSwitch_003Ed__51))]
	private UniTask OnConfirmSwitch(EToggleState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfirmSwitch_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfirmSwitch_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PhantomManageConfigTypeItem CreateTypeItem()
	{
		return new PhantomManageConfigTypeItem();
	}

	private PhantomManageConfigItem CreateConfigItem()
	{
		return new PhantomManageConfigItem();
	}

	private PhantomManageSettingTitleItem CreateSettingTitleItem()
	{
		return new PhantomManageSettingTitleItem();
	}
}
