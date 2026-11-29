using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Phantom.Vision.View;

public class VisionDetailDescComponent : UiPanelBase
{
	private enum EComponent
	{
		AttributeLayout,
		DescItem1,
		DescItem2,
		Layout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailDescComponent _003C_003E4__this;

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
			VisionDetailDescComponent visionDetailDescComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionDetailDescComponent.CreateByActorAsync(((UActorComponent)visionDetailDescComponent.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailDescComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionDetailDescComponent visionDetailDescComponent = _003C_003E4__this;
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
						goto IL_0107;
					}
					visionDetailDescComponent.SkillDesc = new VisionDetailDescItem(visionDetailDescComponent.GetItem(1));
					val2 = visionDetailDescComponent.SkillDesc.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				visionDetailDescComponent.SkillDesc.SetActive(visibility: true);
				visionDetailDescComponent.VisionDesc = new VisionDetailDescItem(visionDetailDescComponent.GetItem(2));
				val2 = visionDetailDescComponent.VisionDesc.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0107;
				IL_0107:
				val.GetResult();
				visionDetailDescComponent.VisionDesc.SetActive(visibility: true);
				UUIVerticalLayout? verticalLayout = visionDetailDescComponent.GetVerticalLayout(3);
				if (verticalLayout != null)
				{
					((UUILayoutBase)verticalLayout).OnRebuildLayoutDelegate.Bind((Action<UUILayoutBase>)visionDetailDescComponent.OnLayoutRebuild);
				}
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

	private readonly UUIItem? SourceItem;

	private List<VisionDetailDesc>? CurrentData;

	private VisionDetailDescItem? SkillDesc;

	private VisionDetailDescItem? VisionDesc;

	private bool FocusVision;

	public VisionDetailDescComponent(UUIItem actor)
	{
		SourceItem = actor;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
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

	private void OnLayoutRebuild(UUILayoutBase _)
	{
		if (FocusVision)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollTo(GetItem(2), false);
			}
		}
	}

	protected override void OnStart()
	{
		AddEvent();
	}

	public UUIItem? GetTxtItemByIndex(int index)
	{
		switch (index)
		{
		case 0:
			return GetItem(1);
		case 1:
			FocusVision = true;
			return GetItem(2);
		default:
			return null;
		}
	}

	private void AddEvent()
	{
		EventSystem.Instance.Add(EEventName.ChangeVisionSimplyState, (Action)OnChangeVisionSimplyState);
		EventSystem.Instance.Add<int>(EEventName.GuideGroupFinished, OnGuideDone);
	}

	private void RemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.ChangeVisionSimplyState, (Action)OnChangeVisionSimplyState);
		EventSystem.Instance.Remove(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideDone));
	}

	private void OnChangeVisionSimplyState()
	{
		if (CurrentData == null)
		{
			return;
		}
		foreach (VisionDetailDesc currentDatum in CurrentData)
		{
			currentDatum.NeedSimplyStateChangeAnimation = true;
		}
		Refresh(CurrentData, fromSimplyStateChange: true);
	}

	private void OnGuideDone(int groupId)
	{
		FocusVision = false;
	}

	public void Refresh(List<VisionDetailDesc> data, bool fromSimplyStateChange = false)
	{
		CurrentData = data;
		List<VisionDetailDesc> list = new List<VisionDetailDesc>();
		List<VisionDetailDesc> list2 = new List<VisionDetailDesc>();
		foreach (VisionDetailDesc datum in data)
		{
			if (datum.SkillConfig.HasValue || (datum.TitleItemShowState && datum.TitleType == 0))
			{
				list.Add(datum);
			}
			if (datum.FetterId > 0 || (datum.TitleItemShowState && datum.TitleType == 1) || datum.GetNeedWarn())
			{
				list2.Add(datum);
			}
		}
		SkillDesc?.Update(list);
		VisionDesc?.Update(list2);
		foreach (VisionDetailDesc datum2 in data)
		{
			datum2.NeedSimplyStateChangeAnimation = false;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvent();
	}
}
