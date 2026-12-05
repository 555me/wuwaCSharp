using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueViewBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueViewBase _003C_003E4__this;

		private int _003CcurrencyItemId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueViewBase survivorsRogueViewBase = _003C_003E4__this;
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
						goto IL_0196;
					}
					List<UniTask> list = new List<UniTask>();
					survivorsRogueViewBase.CaptionItem = new PopupCaptionItem();
					list.Add(survivorsRogueViewBase.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueViewBase.GetItem(0)).GetOwner()));
					survivorsRogueViewBase.CaptionItem.SetHelpCallBack(survivorsRogueViewBase.OnBtnHelp);
					survivorsRogueViewBase.WaveTips = new SurvivorsRogueResidentWaveTipsPanel();
					list.Add(survivorsRogueViewBase.WaveTips.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueViewBase.GetItem(2)).GetOwner()));
					survivorsRogueViewBase.RoleStatePanel = new SurvivorsRogueRoleStatePanel();
					list.Add(survivorsRogueViewBase.RoleStatePanel.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueViewBase.GetItem(5)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				survivorsRogueViewBase.CurrencyItem = new SurvivorsRogueCurrencyItem();
				UUIItem costContent = survivorsRogueViewBase.CaptionItem.GetCostContent();
				_003CcurrencyItemId_003E5__2 = SurvivorsRogueModel.Instance.GetRogueCurrencyItemId();
				val2 = survivorsRogueViewBase.CurrencyItem.Init(costContent);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0196;
				IL_0196:
				val.GetResult();
				survivorsRogueViewBase.CurrencyItem.ShowWithoutText(_003CcurrencyItemId_003E5__2);
				survivorsRogueViewBase.CaptionItem.SetHelpBtnActive(state: true);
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

	public PopupCaptionItem? CaptionItem;

	private SurvivorsRogueResidentWaveTipsPanel? WaveTips;

	public SurvivorsRogueRoleStatePanel? RoleStatePanel;

	private SurvivorsRogueCurrencyItem? CurrencyItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnBackBtnClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnHelp()
	{
		SurvivorsRogueController.Instance.OpenRogueHelp();
	}

	private void OnBackBtnClick()
	{
		SurvivorsRogueController.Instance.OpenLeaveInstanceView();
	}

	public void SetMainTitle(string txtId, params string[] args)
	{
		object[] array = new object[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = args[i];
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), txtId, array);
	}

	public void SetMainTitleVisible(bool bVisible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}
}
