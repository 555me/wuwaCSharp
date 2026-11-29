using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FetterItemContent : GridProxyAbstract<FetterGroupContentData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FetterItemContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FetterItemContent fetterItemContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fetterItemContent.VisionElementItem = new VisionFetterSuitItem(fetterItemContent.GetItem(1));
					UniTask val = fetterItemContent.VisionElementItem.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private FetterGroupContentData? CurrentData;

	private VisionFetterSuitItem? VisionElementItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(FetterGroupContentData data, bool isSelected, int gridIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		RefreshVisionElement(data);
		RefreshName(data);
		RefreshNum(data);
		bool flag = data.Index == data.CurrentSelectIndex;
		GetExtendToggle(0).SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
	}

	private void RefreshVisionElement(FetterGroupContentData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (data.VisionFetterRecommendInfo != null)
		{
			int recommendFetterGroupId = data.VisionFetterRecommendInfo.GetRecommendFetterGroupId();
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(recommendFetterGroupId);
			VisionElementItem?.Update(fetterGroupById);
			VisionElementItem?.SetUiActive(visibility: true);
		}
	}

	private void RefreshName(FetterGroupContentData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (data.VisionFetterRecommendInfo != null)
		{
			int recommendFetterGroupId = data.VisionFetterRecommendInfo.GetRecommendFetterGroupId();
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(recommendFetterGroupId);
			string fetterGroupName = fetterGroupById.FetterGroupName;
			GetText(2).ShowTextNew(fetterGroupName);
		}
	}

	private void RefreshNum(FetterGroupContentData data)
	{
		if (data.VisionFetterRecommendInfo != null)
		{
			string usageText = data.VisionFetterRecommendInfo.GetUsageText();
			GetText(3).SetText(usageText, true);
		}
	}

	private void OnClickButton(EToggleState toggleState)
	{
		CurrentData?.ClickCallBack?.Invoke(CurrentData);
	}
}
