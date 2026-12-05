using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Phantom.Vision.View;

public class VisionDetailDescItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailDescItem _003C_003E4__this;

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
			VisionDetailDescItem visionDetailDescItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionDetailDescItem.CreateByActorAsync(((UActorComponent)visionDetailDescItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val2, ref this);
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
				visionDetailDescItem.SetUiActive(visibility: true);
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

	protected VisionDetailDesc? CurrentData;

	private VisionDetailDesc? Data;

	private GenericLayout<VisionDetailDescContentItem, VisionDetailDesc>? Layout;

	public void Clear()
	{
	}

	public VisionDetailDescItem(UUIItem actor)
	{
		SourceItem = actor;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickJumpButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<VisionDetailDescContentItem, VisionDetailDesc>((UUILayoutBase)(object)GetVerticalLayout(7), InitItem);
		GetItem(3).SetUIActive(false);
	}

	private VisionDetailDescContentItem InitItem()
	{
		return new VisionDetailDescContentItem();
	}

	private void OnClickJumpButton()
	{
		if (Data != null && Data.JumpCallBack != null)
		{
			Data.JumpCallBack();
		}
	}

	public void Update(List<VisionDetailDesc> dataList)
	{
		VisionDetailDesc visionDetailDesc = null;
		List<VisionDetailDesc> list = new List<VisionDetailDesc>();
		foreach (VisionDetailDesc data in dataList)
		{
			if (data.SkillConfig.HasValue || (data.TitleItemShowState && data.TitleType == 0))
			{
				visionDetailDesc = data;
				if (data.SkillConfig.HasValue)
				{
					list.Add(visionDetailDesc);
				}
			}
			if (data.FetterId > 0 || (data.TitleItemShowState && data.TitleType == 1) || data.GetNeedWarn())
			{
				if (data.TitleItemShowState)
				{
					visionDetailDesc = data;
				}
				if (data.FetterId > 0 || data.GetNeedWarn())
				{
					list.Add(data);
				}
			}
		}
		Data = visionDetailDesc;
		if (visionDetailDesc != null)
		{
			RefreshTitle(visionDetailDesc);
			RefreshJumpButton(visionDetailDesc);
			RefreshEmpty(visionDetailDesc);
			RefreshTitleItem(visionDetailDesc);
			RefreshEmptyContentItem(visionDetailDesc);
			RefreshDesc(list);
		}
	}

	private void RefreshDesc(List<VisionDetailDesc> data)
	{
		Layout?.RefreshByData(data);
	}

	private void RefreshTitle(VisionDetailDesc data)
	{
		GetText(0).SetText(data.Title, true);
	}

	private void RefreshJumpButton(VisionDetailDesc data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(data.JumpCallBack != null && !data.CompareState);
	}

	private void RefreshEmpty(VisionDetailDesc data)
	{
		GetItem(2).SetUIActive(data.EmptyState);
		if (data.EmptyState)
		{
			GetItem(8).SetUIActive(data.TitleType == 0);
		}
	}

	private void RefreshEmptyContentItem(VisionDetailDesc data)
	{
		GetText(5).SetText(data.EmptyText, true);
	}

	private void RefreshTitleItem(VisionDetailDesc data)
	{
		GetItem(4).SetUIActive(data.TitleItemShowState);
	}
}
