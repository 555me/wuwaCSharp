using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;

public class ActivityDirectTrainProView : UiViewBase
{
	private enum EProComponents
	{
		ItemCaption,
		Content,
		SubItemPrefab
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDirectTrainProView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDirectTrainProView activityDirectTrainProView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					activityDirectTrainProView.CaptionItem = new PopupCaptionItem(activityDirectTrainProView.GetItem(0));
					activityDirectTrainProView.CaptionItem.SetCloseCallBack(activityDirectTrainProView.OnCloseView);
					activityDirectTrainProView.CaptionItem.SetHelpCallBack(activityDirectTrainProView.OnClickHelp);
					activityDirectTrainProView.CaptionItem.SetTitleLocalText("Activity_Title");
					UUIHorizontalLayout horizontalLayout = activityDirectTrainProView.GetHorizontalLayout(1);
					if (horizontalLayout != null)
					{
						activityDirectTrainProView.ItemLayout = new GenericLayout<DirectTrainSubActivityItem, DirectTrainSubActivityViewModel>((UUILayoutBase)(object)horizontalLayout, activityDirectTrainProView.CreateSubActivityItem);
						UActorComponent componentByClass = ((UActorComponent)horizontalLayout).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
						activityDirectTrainProView.AnimController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<DirectTrainSubActivityItem, DirectTrainSubActivityViewModel>? ItemLayout;

	private UUIInturnAnimController? AnimController;

	public ActivityDirectTrainProView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		RefreshList();
		UUIInturnAnimController? animController = AnimController;
		if (animController != null)
		{
			animController.Play("Start", -1, false);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshList();
	}

	private void RefreshList()
	{
		if (ItemLayout != null)
		{
			DirectTrainModel instance = DirectTrainModel.Instance;
			if (instance != null)
			{
				IReadOnlyDictionary<int, IDirectTrainSubActivityCache> allProSubActivityCaches = instance.GetAllProSubActivityCaches();
				IReadOnlyList<DirectTrainSubActivityViewModel> data = instance.BuildSubActivityViewModels(instance.GetProSubActivityIds(), allProSubActivityCaches, instance.GetProMainActivityId());
				ItemLayout.RefreshByData(data);
			}
		}
	}

	private DirectTrainSubActivityItem CreateSubActivityItem()
	{
		return new DirectTrainSubActivityItem();
	}

	private void OnClickHelp()
	{
		int proMainActivityHelpId = DirectTrainModel.Instance.GetProMainActivityHelpId();
		if (proMainActivityHelpId > 0)
		{
			HelpController.Instance.OpenHelpById(proMainActivityHelpId);
		}
	}

	private void OnCloseView()
	{
		CloseMe();
	}
}
