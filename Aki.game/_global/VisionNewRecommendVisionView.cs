using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionNewRecommendVisionView : GridProxyAbstract<VisionNewRecommendVisionItemData>
{
	private enum EComp
	{
		VisionItem,
		PnlNoHave,
		PnlUsage,
		UsageText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendVisionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendVisionView visionNewRecommendVisionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionNewRecommendVisionView.VisionItem = new VisionNewRecommendVisionItem();
					visionNewRecommendVisionView.VisionItem.OnSelectedCallback = visionNewRecommendVisionView.SelectedCallback;
					UniTask val = visionNewRecommendVisionView.VisionItem.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendVisionView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private VisionNewRecommendVisionItem? VisionItem;

	private VisionNewRecommendVisionItemData? CurrentData;

	public Action<int, VisionNewRecommendVisionItemData>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectedCallback()
	{
		OnSelectedCallback?.Invoke(GridIndex, CurrentData);
	}

	public override void Refresh(VisionNewRecommendVisionItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		VisionItem?.SetData(data);
		RefreshUsageText(data.Usage);
		RefreshNotObtainedPanel(data.Obtained);
		VisionItem?.SetToggleState((EToggleState)(isSelected ? 1 : 0), fireEvent: false);
	}

	private void RefreshUsageText(int usage)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(usage > 0);
		}
		if (usage > 0)
		{
			float num = (float)(usage - usage % 10) / 100f;
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(num.ToString("F1") + "%", true);
			}
		}
	}

	private void RefreshNotObtainedPanel(bool obtained)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!obtained);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		VisionItem?.SetToggleState((EToggleState)1, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		VisionItem?.SetToggleState((EToggleState)0, fireEvent);
	}

	public override object GetKey(VisionNewRecommendVisionItemData data, int displayIndex)
	{
		return data.VisionMonsterId;
	}
}
