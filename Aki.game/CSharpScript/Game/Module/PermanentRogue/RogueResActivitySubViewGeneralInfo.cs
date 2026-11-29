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

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResActivitySubViewGeneralInfo : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResActivitySubViewGeneralInfo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResActivitySubViewGeneralInfo rogueResActivitySubViewGeneralInfo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = rogueResActivitySubViewGeneralInfo.GetItem(0);
					rogueResActivitySubViewGeneralInfo.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = rogueResActivitySubViewGeneralInfo.GetItem(1);
					rogueResActivitySubViewGeneralInfo.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = rogueResActivitySubViewGeneralInfo.GetItem(2);
					rogueResActivitySubViewGeneralInfo.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = rogueResActivitySubViewGeneralInfo.GetItem(3);
					rogueResActivitySubViewGeneralInfo.FunctionalComponent = new ActivityFunctionalTypeA(rogueResActivitySubViewGeneralInfo.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						rogueResActivitySubViewGeneralInfo.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						rogueResActivitySubViewGeneralInfo.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						rogueResActivitySubViewGeneralInfo.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						rogueResActivitySubViewGeneralInfo.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	protected ActivityBaseData? ActivityBaseData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private Action<ActivityBaseData?>? ClickFunc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (!localConfig.HasValue)
		{
			return;
		}
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		TitleComponent.SetSubTitleVisible(flag);
		TitleComponent.SetTimeTextVisible(bVisible: false);
		if (flag)
		{
			value = localConfig.Value;
			string descThemeIcon = value.DescThemeIcon;
			TitleComponent.SetSubTitleByTextId(descTheme);
			if (!string.IsNullOrEmpty(descThemeIcon))
			{
				TitleComponent?.SetSubTitleIconByPath(descThemeIcon);
			}
		}
		value = localConfig.Value;
		string desc = value.Desc;
		DescriptionComponent.SetContentByTextId(desc);
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("CollectActivity_reward");
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
		FunctionalComponent.FunctionButton.SetFunction(FunctionExecute);
		FunctionalComponent.FunctionButton.SetLocalTextNew("CollectActivity_reward");
		OnRefreshView();
	}

	public void OnRefreshView()
	{
		RefreshFunction();
	}

	public void RefreshFunction()
	{
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent?.FunctionButton?.SetUiActive(flag);
		FunctionalComponent?.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
	}

	public void SetData(ActivityBaseData data)
	{
		ActivityBaseData = data;
	}

	public void SetBtnText(string textId, params object[] args)
	{
		FunctionalComponent?.FunctionButton?.SetLocalTextNew(textId, args);
	}

	public void SetClickFunc(Action<ActivityBaseData?> clickFunc)
	{
		ClickFunc = clickFunc;
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ClickFunc?.Invoke(ActivityBaseData);
		});
	}

	public void SetFunctionRedDotVisible(bool bVisible)
	{
		FunctionalComponent?.SetFunctionRedDotVisible(bVisible);
	}

	public void SetRewardButtonFunction(Action buttonFunction)
	{
		FunctionalComponent?.SetRewardButtonFunction(buttonFunction);
	}

	public void SetSubTitleTextById(string textId)
	{
		TitleComponent.SetSubTitleVisible(bVisible: true);
		TitleComponent.SetSubTitleByTextId(textId);
	}

	public ActivityFunctionalTypeA? GetFunctional()
	{
		return FunctionalComponent;
	}
}
