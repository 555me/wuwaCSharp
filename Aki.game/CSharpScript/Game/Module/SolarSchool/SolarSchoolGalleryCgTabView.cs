using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryCgTabView : UiTabViewBase
{
	private class EComponents
	{
		public const int LoopScroll = 0;

		public const int ScrollItem = 1;

		public const int ConsumText = 2;

		public const int ConsumValueText = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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

	private LoopScrollView<SolarSchoolGalleryCgTabItem, SolarSchoolGalleryData>? ScrollView;

	private SolarSchoolActivityData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ScrollView = new LoopScrollView<SolarSchoolGalleryCgTabItem, SolarSchoolGalleryData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitScrollItem);
		ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshView);
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryViewedUpdate, (Action)RefreshView);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshView);
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryViewedUpdate, (Action)RefreshView);
	}

	private SolarSchoolGalleryCgTabItem InitScrollItem()
	{
		return new SolarSchoolGalleryCgTabItem();
	}

	private void RefreshView()
	{
		List<SolarSchoolGalleryData> galleryDataList = ActivityData.GetGalleryDataList(SolarSchoolGalleryType.Cg);
		ScrollView.RefreshByData(galleryDataList);
		int num = 0;
		foreach (SolarSchoolGalleryData item in galleryDataList)
		{
			if (item.IsUnlock)
			{
				num++;
			}
		}
		UUIText text = GetText(3);
		LguiUtil.Instance.TrySetLocalTextNew(text, "SolarSchoolRewardCounting", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, galleryDataList.Count }));
	}
}
