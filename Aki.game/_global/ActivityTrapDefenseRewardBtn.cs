using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityTrapDefenseRewardBtn : UiPanelBase
{
	private static class EChildType
	{
		public const int BtnSelf = 0;

		public const int TextTitle = 1;

		public const int TextProgress = 2;

		public const int ItemRedDot = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTrapDefenseRewardBtn _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTrapDefenseRewardBtn activityTrapDefenseRewardBtn = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activityTrapDefenseRewardBtn.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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

	public ERedDotName? RedDotName;

	public Action? OnClickBtnCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreate()
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtnSelf)) };
	}

	protected override void OnStart()
	{
		SetRedDotVisible(visible: false);
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	public void SetEnableClick(bool state)
	{
		((UUISelectableComponent)GetBtn()).SetSelfInteractive(state);
	}

	public void SetRedDotVisible(bool visible)
	{
		GetRedDotItem().SetUIActive(visible);
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UnBindRedDot();
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(redDotName, GetRedDotItem(), null, uId);
		}
	}

	public void BindGivenUid(ERedDotName redDotName, int uId)
	{
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(redDotName, GetRedDotItem(), null, uId);
		}
	}

	public void UnBindGivenUid(int uId)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetRedDotItem(), uId);
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	public UUIButtonComponent GetBtn()
	{
		return GetButton(0);
	}

	public UUIItem GetRedDotItem()
	{
		return GetItem(3);
	}

	public UUIText GetTitleText()
	{
		return GetText(1);
	}

	public UUIText GetProgressText()
	{
		return GetText(2);
	}

	private void OnClickBtnSelf()
	{
		OnClickBtnCallback?.Invoke();
	}
}
