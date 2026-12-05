using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int InfoItem = 0;

		public const int ProgressText = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LineCrossSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LineCrossSubView lineCrossSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					lineCrossSubView.InfoComponent = new ActivitySubViewGeneralInfo();
					lineCrossSubView.InfoComponent.SetData(lineCrossSubView.ActivityBaseData);
					lineCrossSubView.InfoComponent.SetClickFunc(lineCrossSubView.FunctionExecute);
					UniTask val = lineCrossSubView.InfoComponent.CreateThenShowByActorAsync(((UActorComponent)lineCrossSubView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private LineCrossActivityData? LineCrossActivityData;

	private ActivitySubViewGeneralInfo? InfoComponent;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FunctionExecute(ActivityBaseData data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			if (unFinishPreGuideQuestId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
				LineCrossActivity value = LineCrossConfig.Instance.GetLineCrossActivityById(ActivityBaseData.Id).Value;
				worldMapViewOpenParams.MarkId = value.MarkId;
				worldMapViewOpenParams.MarkType = EMarkType.None;
				worldMapViewOpenParams.OpenFogId = 0;
				WorldMapViewOpenParams data2 = worldMapViewOpenParams;
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
			}
		});
	}

	protected override void OnStart()
	{
		LineCrossActivityData = (LineCrossActivityData)ActivityBaseData;
	}

	protected override void OnBeforeShow()
	{
		if (ActivityBaseData.GetUnFinishPreGuideQuestId() > 0)
		{
			InfoComponent.SetBtnText("LineCrossQuestUnFinish");
		}
		else
		{
			InfoComponent.SetBtnText("LineCrossQuestFinish");
		}
		RefreshProgressText();
		UpdateRedDotActivity();
	}

	public void RefreshProgressText()
	{
		string progressByActivityId = LineCrossModel.Instance.GetProgressByActivityId(LineCrossActivityData.Id, "LineCross_Finish_Progress_Activity");
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(progressByActivityId, true);
		}
	}

	private void UpdateRedDotActivity()
	{
		bool redPointShowState = LineCrossActivityData.RedPointShowState;
		InfoComponent?.SetFunctionRedDotVisible(redPointShowState);
	}
}
