using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;

public class BasicGraphicSettingView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class EComponentDefine
	{
		public const int TexLeft = 0;

		public const int TexMid = 1;

		public const int TexRight = 2;

		public const int ItemCaption = 3;

		public const int BtnReset = 4;

		public const int BtnConfirm = 5;

		public const int VLayoutSlideBars = 6;

		public const int SlideBar = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BasicGraphicSettingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BasicGraphicSettingView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals17.GetItem(3);
					CS_0024_003C_003E8__locals17.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals17.ResetBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals17.ConfirmBtnItem = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals17.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						CS_0024_003C_003E8__locals17.ResetBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals17.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals17.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals17.CloseMe();
				});
				CS_0024_003C_003E8__locals17.ResetBtnItem.SetFunction(CS_0024_003C_003E8__locals17.OnReset);
				CS_0024_003C_003E8__locals17.ResetBtnItem.SetLocalTextNew("ImageColorSettingBtn_Text1");
				CS_0024_003C_003E8__locals17.ConfirmBtnItem.SetFunction(CS_0024_003C_003E8__locals17.OnConfirm);
				CS_0024_003C_003E8__locals17.ConfirmBtnItem.SetLocalTextNew("ImageColorSettingBtn_Text2");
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

	private GenericLayout<BasicGraphicSettingSliderItem, BasicGraphicSettingSliderData>? LayoutSlideBars;

	private List<BasicGraphicSettingSliderData> SliderBarDataList = new List<BasicGraphicSettingSliderData>();

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ResetBtnItem;

	private ButtonItem? ConfirmBtnItem;

	private bool HasConfirmed;

	private MenuData? SettingData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIVerticalLayout)),
			(7, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LayoutSlideBars = new GenericLayout<BasicGraphicSettingSliderItem, BasicGraphicSettingSliderData>((UUILayoutBase)(object)GetVerticalLayout(6), CreateSliderBar);
		SliderBarDataList = BasicGraphicSettingData.GetBasicGraphicSettingSliderDataList();
		LayoutSlideBars.RefreshByData(SliderBarDataList);
		SettingData = MenuModel.Instance.GetMenuDataByFunctionId(20203);
		CaptionItem.SetTitleByTextIdAndArgNew(SettingData.FunctionName);
		CaptionItem.SetHelpBtnActive(state: false);
		LayoutSlideBars.SetActive(bActive: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeDestroy()
	{
		if (!HasConfirmed)
		{
			return;
		}
		foreach (BasicGraphicSettingSliderData sliderBarData in SliderBarDataList)
		{
			sliderBarData.OnApplyValue();
		}
	}

	private void PlayAnim(string name)
	{
		UUIInturnAnimController? uiAnimController = LayoutSlideBars.GetUiAnimController();
		if (uiAnimController != null)
		{
			uiAnimController.Play(name, -1, false);
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		LayoutSlideBars.SetActive(bActive: true);
		PlayAnim(param);
	}

	private void OnReset(int _)
	{
		foreach (BasicGraphicSettingSliderData sliderBarData in SliderBarDataList)
		{
			sliderBarData.OnChangeValue(sliderBarData.DefaultCurValue);
		}
		LayoutSlideBars.RefreshByData(SliderBarDataList);
	}

	private void OnConfirm(int _)
	{
		GenericPromptController.Instance.ShowPromptByCode("ImageColorSetting");
		HasConfirmed = true;
		CloseMe();
	}

	private BasicGraphicSettingSliderItem CreateSliderBar()
	{
		return new BasicGraphicSettingSliderItem();
	}
}
