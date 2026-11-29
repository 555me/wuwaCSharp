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

public class DangoAbyssAttributeParentItem : UiPanelBase, IDynamicScrollItem<DangoAbyssDefine.EquipViewAttributeData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssAttributeParentItem _003C_003E4__this;

		public UUIItem actor;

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
			DangoAbyssAttributeParentItem dangoAbyssAttributeParentItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoAbyssAttributeParentItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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

	public DangoAbyssDefine.EquipViewAttributeData? Data;

	public DangoAbyssAttributeTitleItem? ItemTitle;

	public DangoAbyssAttributeItem? ItemAttribute;

	public DangoAbyssAttributeTagItem? ItemTag;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	public AUIBaseActor GetUsingItem(DangoAbyssDefine.EquipViewAttributeData data)
	{
		if (data.Attribute != null)
		{
			AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		if (data.Tag != null)
		{
			AActor owner2 = ((UActorComponent)GetItem(2)).GetOwner();
			return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
		}
		AActor owner3 = ((UActorComponent)GetItem(0)).GetOwner();
		return (AUIBaseActor)(object)((owner3 is AUIBaseActor) ? owner3 : null);
	}

	protected override void OnStart()
	{
		ItemTitle = new DangoAbyssAttributeTitleItem();
		ItemTitle.Initialize(GetItem(0));
		ItemAttribute = new DangoAbyssAttributeItem();
		ItemAttribute.Initialize(GetItem(1));
		ItemTag = new DangoAbyssAttributeTagItem();
		ItemTag.Initialize(GetItem(2));
	}

	public void Update(DangoAbyssDefine.EquipViewAttributeData data, int index)
	{
		Data = data;
		ItemAttribute.SetUiActive(visibility: false);
		ItemTag.SetUiActive(visibility: false);
		ItemTitle.SetUiActive(visibility: false);
		if (data.Attribute != null)
		{
			ItemAttribute.Refresh(data);
		}
		else if (data.Tag != null)
		{
			ItemTag.Refresh(data);
		}
		else
		{
			ItemTitle.Refresh(data);
		}
	}

	public void ClearItem()
	{
		Data = null;
		ItemTitle?.Destroy();
		ItemTitle = null;
		ItemAttribute?.Destroy();
		ItemAttribute = null;
		ItemTag?.Destroy();
		ItemTag = null;
	}
}
