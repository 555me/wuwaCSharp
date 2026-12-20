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

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressMedalView : UiViewBase, IUiViewResource
{
	private enum EComponents
	{
		CaptionItem,
		PnlSize,
		PnlContent,
		MedalBackgroundItem,
		MedalItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainLineProgressMedalView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainLineProgressMedalView mainLineProgressMedalView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mainLineProgressMedalView.CaptionItem = new PopupCaptionItem(mainLineProgressMedalView.GetItem(0));
					mainLineProgressMedalView.CaptionItem.SetCloseCallBack(mainLineProgressMedalView.OnCloseBtnClick);
					mainLineProgressMedalView.CaptionItem.SetHelpBtnActive(state: false);
					mainLineProgressMedalView.MedalItem = new MainLineProgressMedalItem();
					UniTask val = mainLineProgressMedalView.MedalItem.CreateThenShowByActorAsync(((UActorComponent)mainLineProgressMedalView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				MainLineProgressMedalViewParams mainLineProgressMedalViewParams = mainLineProgressMedalView.OpenParam as MainLineProgressMedalViewParams;
				mainLineProgressMedalView.MedalItem.Refresh(mainLineProgressMedalViewParams?.RegionId ?? 0, mainLineProgressMedalViewParams?.NeedChangeStateColor ?? true);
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

	private const string MengZhouMedalResourceId = "UiView_TravelogueMedalMengzhou";

	private const string NewUnionMedalResourceId = "UiView_TravelogueMedalNewUnion";

	private PopupCaptionItem? CaptionItem;

	private MainLineProgressMedalItem? MedalItem;

	public MainLineProgressMedalView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	public string GetExtraResourceId(object? param = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int regionId = (param as MainLineProgressMedalViewParams)?.RegionId ?? 0;
		Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(regionId);
		if (!regionById.HasValue)
		{
			return string.Empty;
		}
		MainLineRegion value = regionById.Value;
		return (EMainLineProgressRegionType)value.Type switch
		{
			EMainLineProgressRegionType.MengZhou => "UiView_TravelogueMedalMengzhou", 
			EMainLineProgressRegionType.NewUnion => "UiView_TravelogueMedalNewUnion", 
			_ => string.Empty, 
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		int regionId = (OpenParam as MainLineProgressMedalViewParams)?.RegionId ?? 0;
		MainLineProgressController.Instance.MarkRegionBadgeRedDotRead(regionId);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
