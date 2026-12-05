using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleGiftSplashView : UiViewBase
{
	private enum ENode
	{
		ItemRoleDesc,
		BtnConfirm
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleGiftSplashView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleGiftSplashView roleGiftSplashView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a0;
				}
				int num2 = 0;
				int result;
				if (roleGiftSplashView.OpenParam is int num3)
				{
					num2 = num3;
				}
				else if (roleGiftSplashView.OpenParam is long num4)
				{
					num2 = (int)num4;
				}
				else if (roleGiftSplashView.OpenParam != null && int.TryParse(roleGiftSplashView.OpenParam.ToString(), out result))
				{
					num2 = result;
				}
				if (num2 <= 0)
				{
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("reason", "bad_open_param");
					buffer[1] = ("raw", roleGiftSplashView.OpenParam?.ToString() ?? "");
					RoleGiftUtil.Debug("RoleGiftSplashView", buffer);
					ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
					roleGiftSplashView.FinishRoleGiftSplashScreenTask();
					roleGiftSplashView.CloseMe();
				}
				else
				{
					roleGiftSplashView.ActivityIdCached = num2;
					if (!(ActivityModel.Instance.GetActivityById(num2) is RoleGiftData roleGiftData))
					{
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("reason", "not_role_gift");
						buffer2[1] = ("activityId", num2);
						RoleGiftUtil.Debug("RoleGiftSplashView", buffer2);
						ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
						roleGiftSplashView.FinishRoleGiftSplashScreenTask();
						roleGiftSplashView.CloseMe();
					}
					else
					{
						if (roleGiftData.CheckIfInShowTime())
						{
							roleGiftSplashView.RoleGiftDataCached = roleGiftData;
							roleGiftSplashView.DescComponent = new RoleDescribeComponent();
							UniTask val2 = roleGiftSplashView.DescComponent.CreateThenShowByActorAsync(((UActorComponent)roleGiftSplashView.GetItem(0)).GetOwner());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_02a0;
						}
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("reason", "not_in_show_time");
						buffer3[1] = ("activityId", num2);
						RoleGiftUtil.Debug("RoleGiftSplashView", buffer3);
						ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
						roleGiftSplashView.FinishRoleGiftSplashScreenTask();
						roleGiftSplashView.CloseMe();
					}
				}
				goto end_IL_000e;
				IL_02a0:
				val.GetResult();
				roleGiftSplashView.DescComponent.SetUiActive(visibility: true);
				roleGiftSplashView.DescComponent.SetLookBtnActive(active: true);
				roleGiftSplashView.DescComponent.OnClickLookCallback = roleGiftSplashView.OnClickLook;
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

	private int ActivityIdCached;

	private RoleGiftData? RoleGiftDataCached;

	private RoleDescribeComponent? DescComponent;

	private bool SplashScreenTaskFinished;

	public RoleGiftSplashView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		FinishRoleGiftSplashScreenTask();
	}

	private void FinishRoleGiftSplashScreenTask()
	{
		if (!SplashScreenTaskFinished)
		{
			SplashScreenTaskFinished = true;
			SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.RoleGiftActivity);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshRoleDesc();
	}

	private void RefreshRoleDesc()
	{
		RoleGiftData roleGiftDataCached = RoleGiftDataCached;
		if (roleGiftDataCached == null)
		{
			return;
		}
		int roleId = roleGiftDataCached.GetRoleId();
		if (roleId > 0)
		{
			DescComponent?.Update(roleId);
			return;
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", "invalid_role_id");
		buffer[1] = ("activityId", ActivityIdCached);
		RoleGiftUtil.Debug("RoleGiftSplashView", buffer);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnClickLook()
	{
		RoleGiftData roleGiftDataCached = RoleGiftDataCached;
		if (roleGiftDataCached == null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", "no_gift_data");
			buffer[1] = ("activityId", ActivityIdCached);
			RoleGiftUtil.Debug("RoleGiftSplashView OnClickLook", buffer);
			return;
		}
		int roleTrialId = roleGiftDataCached.GetRoleTrialId();
		if (roleTrialId == 0)
		{
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("reason", "no_role_trial_id");
			buffer2[1] = ("activityId", roleGiftDataCached.Id);
			buffer2[2] = ("roleId", roleGiftDataCached.GetRoleId());
			RoleGiftUtil.Debug("RoleGiftSplashView OnClickLook", buffer2);
		}
		else
		{
			RoleController instance = RoleController.Instance;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = roleTrialId;
			instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
		}
	}

	private void OnBtnConfirmClick()
	{
		int activityIdCached = ActivityIdCached;
		if (activityIdCached > 0)
		{
			FinishRoleGiftSplashScreenTask();
			SkipTaskManager.Run(ESkipName.SkipToActivity, activityIdCached);
			CloseMe();
		}
	}
}
