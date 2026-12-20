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

public class ActivityTagInfoHelpView : UiViewBase, IExtraUiPopFrameType
{
	private enum EComponents
	{
		ScrollView,
		Content,
		ExplanationItem1,
		ExplanationItem2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTagInfoHelpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTagInfoHelpView activityTagInfoHelpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityTagInfoHelpView.InfoItem1 = new ActivityTagInfoItem();
					activityTagInfoHelpView.InfoItem2 = new ActivityTagInfoItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						activityTagInfoHelpView.InfoItem1.CreateByActorAsync(((UActorComponent)activityTagInfoHelpView.GetItem(2)).GetOwner()),
						activityTagInfoHelpView.InfoItem2.CreateByActorAsync(((UActorComponent)activityTagInfoHelpView.GetItem(3)).GetOwner())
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

	private ActivityTagInfoItem? InfoItem1;

	private ActivityTagInfoItem? InfoItem2;

	private new int[] OpenParam => base.OpenParam as int[];

	public ActivityTagInfoHelpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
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
		Init();
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param)
	{
		return EUiBehaviourPopType.Middle;
	}

	private void Init()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		int[] openParam = OpenParam;
		if (openParam == null || openParam.Length != 2)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "ActivityTagInfoHelpView.Init.OpenParams.Length != 2", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = openParam[0];
		int num2 = openParam[1];
		if (num <= 0)
		{
			GetItem(2).SetUIActive(false);
			goto IL_00a5;
		}
		Nullable activityTitleTags = ActivityConfig.Instance.GetActivityTitleTags(num);
		ActivityTitleTags value;
		if (activityTitleTags.HasValue)
		{
			value = activityTitleTags.Value;
			if (!string.IsNullOrEmpty(value.DescInTip))
			{
				GetItem(2).SetUIActive(true);
				InfoItem1.SetView(activityTitleTags.Value);
				goto IL_00a5;
			}
		}
		GetItem(2).SetUIActive(false);
		return;
		IL_00a5:
		if (num2 <= 0)
		{
			GetItem(3).SetUIActive(false);
			return;
		}
		Nullable activityTitleTags2 = ActivityConfig.Instance.GetActivityTitleTags(num2);
		if (activityTitleTags2.HasValue)
		{
			value = activityTitleTags2.Value;
			if (!string.IsNullOrEmpty(value.DescInTip))
			{
				GetItem(3).SetUIActive(true);
				InfoItem2.SetView(activityTitleTags2.Value);
				return;
			}
		}
		GetItem(3).SetUIActive(false);
	}
}
