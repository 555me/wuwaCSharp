using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewMapTravel : ActivitySubViewBase
{
	private class EViewDefine
	{
		public const int CommonActivityInfo = 0;

		public const int ProgressItem = 1;

		public const int PanelMale = 2;

		public const int PanelFemale = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewMapTravel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewMapTravel activitySubViewMapTravel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					activitySubViewMapTravel.GeneralActivityInfo = new ActivitySubViewGeneralInfo();
					activitySubViewMapTravel.GeneralActivityInfo.SetData(activitySubViewMapTravel.ActivityData);
					activitySubViewMapTravel.GeneralActivityInfo.SetClickFunc(activitySubViewMapTravel.OnBtnClick);
					list.Add(activitySubViewMapTravel.GeneralActivityInfo.CreateThenShowByActorAsync(((UActorComponent)activitySubViewMapTravel.GetItem(0)).GetOwner()));
					activitySubViewMapTravel.ExpComponent = new MapTravelExpComponent();
					list.Add(activitySubViewMapTravel.ExpComponent.CreateThenShowByActorAsync(((UActorComponent)activitySubViewMapTravel.GetItem(1)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				activitySubViewMapTravel.GeneralActivityInfo.SetBtnText("MapTravelEnterName_Text");
				bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
				activitySubViewMapTravel.GetItem(2).SetUIActive(!flag);
				activitySubViewMapTravel.GetItem(3).SetUIActive(flag);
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

	protected ActivityMapTravelData? ActivityData { get; set; }

	protected ActivitySubViewGeneralInfo? GeneralActivityInfo { get; set; }

	private MapTravelExpComponent? ExpComponent { get; set; }

	protected override void OnSetData()
	{
		ActivityData = (ActivityMapTravelData)ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		RefreshExpComponent();
		RefreshButton();
	}

	private void OnBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.MapTravelMainView, ActivityData);
		});
	}

	private void RefreshExpComponent()
	{
		ExpComponent.SetProgress(ActivityData.GetCurrentExp(), ActivityData.GetCurrentTargetExp(), ActivityData.TravelLevel == ActivityData.MaxTravelLevel);
		ExpComponent.SetLevel(ActivityData.TravelLevel);
	}

	private void RefreshButton()
	{
		GeneralActivityInfo.SetFunctionRedDotVisible(ActivityData.RedPointShowState);
	}
}
