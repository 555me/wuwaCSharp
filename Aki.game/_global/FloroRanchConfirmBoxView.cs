using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchConfirmBoxView : UiViewBase
{
	private class EConfirmBoxViewDefine
	{
		public const int BtnMask = 0;

		public const int ItemContentRoot = 1;

		public const int BtnClose = 2;

		public const int ItemCost = 3;

		public const int TextTitle = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchConfirmBoxView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchConfirmBoxView floroRanchConfirmBoxView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ConfirmBoxDataNew confirmBoxDataNew = (floroRanchConfirmBoxView.ConfirmBoxData = floroRanchConfirmBoxView.OpenParam as ConfirmBoxDataNew);
					floroRanchConfirmBoxView.Config = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId);
					string title;
					if (!StringUtils.IsBlank(confirmBoxDataNew.GetTitle()))
					{
						title = confirmBoxDataNew.GetTitle();
					}
					else
					{
						ConfirmBoxConfig instance = ConfirmBoxConfig.Instance;
						ConfirmBox value = floroRanchConfirmBoxView.Config.Value;
						title = instance.GetTitle(value.Title);
					}
					string text = title;
					floroRanchConfirmBoxView.GetText(4).SetText(text, true);
					floroRanchConfirmBoxView.ContentPanel = new FloroRanchConfirmBoxContentPanel(confirmBoxDataNew, floroRanchConfirmBoxView.CloseFunc);
					UUIItem item = floroRanchConfirmBoxView.GetItem(1);
					UniTask val = floroRanchConfirmBoxView.ContentPanel.CreateThenShowByResourceIdAsync("UiItem_PastureTipsInfo", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private ConfirmBoxDataNew? ConfirmBoxData;

	private Nullable Config;

	private FloroRanchConfirmBoxContentPanel? ContentPanel;

	public FloroRanchConfirmBoxView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnCloseClicked));
		num++;
		span2[num] = (0, new Action(OnBtnCloseClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (OpenParam as ConfirmBoxDataNew).AttachView?.GetRootItem();
		if (val != null)
		{
			UActorComponent componentByClass = ChildPopView.GetPopViewOriginalActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIParent(val, false);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		IUiPopFrameInterface? childPopView = ChildPopView;
		ConfirmBox value;
		if (childPopView != null)
		{
			value = Config.Value;
			childPopView.SetBackBtnShowState(value.NeedClose);
		}
		IUiPopFrameInterface? childPopView2 = ChildPopView;
		if (childPopView2 != null)
		{
			CommonPopViewBase? popItem = childPopView2.PopItem;
			value = Config.Value;
			popItem.SetMaskResponsibleState(value.NeedMaskClose);
		}
		ChildPopView?.PopItem.OverrideBackBtnCallBack(ContentPanel.OnClose);
	}

	protected override void OnAfterShow()
	{
		ConfirmBoxData.GetAfterShowFunction()?.Invoke();
	}

	protected override void OnBeforeHide()
	{
		if (LastHide)
		{
			ConfirmBoxData?.BeforePlayCloseFunction?.Invoke();
		}
	}

	protected override float OnGetTimeDilation()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew confirmBoxDataNew = OpenParam as ConfirmBoxDataNew;
		ConfirmBox value = ConfirmBoxConfig.Instance.GetConfirmBoxConfig((int)confirmBoxDataNew.ConfigId).Value;
		return value.TimeDilation;
	}

	private void OnBtnCloseClicked()
	{
		CloseMe();
	}

	private void CloseFunc(Action<bool>? callback = null)
	{
		CloseMe(callback);
	}
}
