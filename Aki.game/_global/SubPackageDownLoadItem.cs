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

public class SubPackageDownLoadItem : UiPanelBase, IDynamicScrollItem<SubPackageDownLoadDynamicData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageDownLoadItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageDownLoadItem subPackageDownLoadItem = _003C_003E4__this;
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
						goto IL_00d7;
					}
					val2 = subPackageDownLoadItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val, ref this);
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
				val2 = subPackageDownLoadItem.InitChildItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_00d7:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitChildItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageDownLoadItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageDownLoadItem subPackageDownLoadItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					subPackageDownLoadItem.SubPackageDownLoadTitleItem = new SubPackageDownLoadTitleItem();
					subPackageDownLoadItem.AddChild(subPackageDownLoadItem.SubPackageDownLoadTitleItem);
					subPackageDownLoadItem.SubPackageDownLoadVersionItem = new SubPackageDownLoadVersionItem();
					subPackageDownLoadItem.AddChild(subPackageDownLoadItem.SubPackageDownLoadVersionItem);
					subPackageDownLoadItem.SubPackageDownLoadSubPackageItem = new SubPackageDownLoadSubPackageItem();
					subPackageDownLoadItem.AddChild(subPackageDownLoadItem.SubPackageDownLoadSubPackageItem);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						subPackageDownLoadItem.SubPackageDownLoadTitleItem.CreateByActorAsync(((UActorComponent)subPackageDownLoadItem.GetItem(0)).GetOwner()),
						subPackageDownLoadItem.SubPackageDownLoadVersionItem.CreateByActorAsync(((UActorComponent)subPackageDownLoadItem.GetItem(1)).GetOwner()),
						subPackageDownLoadItem.SubPackageDownLoadSubPackageItem.CreateByActorAsync(((UActorComponent)subPackageDownLoadItem.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildItem_003Ed__11>(ref val2, ref this);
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
				subPackageDownLoadItem.SubPackageDownLoadVersionItem.OnClickCallBack = subPackageDownLoadItem.OnClickCallBack;
				subPackageDownLoadItem.SubPackageDownLoadVersionItem.OnClickHelpBtnCallBack = subPackageDownLoadItem.OnClickHelpBtnCallBack;
				subPackageDownLoadItem.SubPackageDownLoadVersionItem.OnClickBtn = subPackageDownLoadItem.OnChildItemClickBtn;
				subPackageDownLoadItem.SubPackageDownLoadSubPackageItem.OnClickBtn = subPackageDownLoadItem.OnChildItemClickBtn;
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

	protected SubPackageDownLoadDynamicData? Data;

	public Action<SubPackageDownLoadDynamicData>? OnClickBtnCallBack;

	public Action<int, bool>? OnClickCallBack;

	public Action<int, UUIItem>? OnClickHelpBtnCallBack;

	private SubPackageDownLoadTitleItem? SubPackageDownLoadTitleItem;

	private SubPackageDownLoadVersionItem? SubPackageDownLoadVersionItem;

	private SubPackageDownLoadSubPackageItem? SubPackageDownLoadSubPackageItem;

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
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

	public AUIBaseActor? GetUsingItem(SubPackageDownLoadDynamicData data)
	{
		if (data.Type.HasValue && data.Type.Value != 0)
		{
			AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
			return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		}
		if (data.VersionId.HasValue && data.VersionId.Value != 0)
		{
			AActor owner2 = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
		}
		AActor owner3 = ((UActorComponent)GetItem(2)).GetOwner();
		return (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null);
	}

	public void Update(SubPackageDownLoadDynamicData data, int index)
	{
		Data = data;
		SubPackageDownLoadTitleItem?.SetUiActive(visibility: false);
		SubPackageDownLoadVersionItem?.SetUiActive(visibility: false);
		SubPackageDownLoadSubPackageItem?.SetUiActive(visibility: false);
		if (data.Type.HasValue && data.Type.Value != 0)
		{
			SubPackageDownLoadTitleItem?.SetUiActive(visibility: true);
			SubPackageDownLoadTitleItem?.RefreshItem(data.Type.Value);
		}
		else if (data.VersionId.HasValue && data.VersionId.Value != 0)
		{
			SubPackageDownLoadVersionItem?.SetUiActive(visibility: true);
			SubPackageDownLoadVersionItem?.RefreshItem(data.VersionId.Value, data.IsShowItem);
		}
		else if (data.SubPackageId.HasValue && data.SubPackageId.Value != 0)
		{
			SubPackageDownLoadSubPackageItem?.SetUiActive(visibility: true);
			SubPackageDownLoadSubPackageItem?.RefreshItem(data.SubPackageId.Value, data.IsDynamicRecall);
		}
	}

	[AsyncStateMachine(typeof(_003CInitChildItem_003Ed__11))]
	private UniTask InitChildItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshDownLoadState()
	{
		SubPackageDownLoadVersionItem?.RefreshDownLoadStateByTime();
		SubPackageDownLoadSubPackageItem?.RefreshDownLoadStateByTime();
	}

	public void ClearItem()
	{
		Destroy();
	}

	public SubPackageDownLoadDynamicData? GetData()
	{
		return Data;
	}

	public UUIItem GetInteractItem()
	{
		SubPackageDownLoadDynamicData? data = Data;
		if (data != null && data.VersionId.HasValue && Data.VersionId.Value != 0)
		{
			return SubPackageDownLoadVersionItem.GetToggleItem();
		}
		return SubPackageDownLoadSubPackageItem.GetBtnItem();
	}

	protected void OnChildItemClickBtn()
	{
		if (Data != null)
		{
			OnClickBtnCallBack?.Invoke(Data);
		}
	}
}
