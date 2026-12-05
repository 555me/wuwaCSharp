using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevPhantomSuitItem : GridProxyAbstract<RoleDevPhantomSuitItemData>
{
	private enum EComponent
	{
		PanelElementIcon,
		TxtSuitName,
		TxtUseRate,
		PanelVisionSuitLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItems_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomSuitItem roleDevPhantomSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevPhantomSuitItem.ElementSuitItem = new VisionFetterSuitItem(roleDevPhantomSuitItem.GetItem(0));
					roleDevPhantomSuitItem.VisionSuitItemLayout = new GenericLayout<RoleDevPhantomVisionSuitItem, RoleDevPhantomVisionSuitItemData>(roleDevPhantomSuitItem.GetLayoutBase(3), roleDevPhantomSuitItem.CreateVisionSuitItem);
					UniTask val = roleDevPhantomSuitItem.ElementSuitItem.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItems_003Ed__6>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevPhantomSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevPhantomSuitItem roleDevPhantomSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleDevPhantomSuitItem.InitItems();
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

	private GenericLayout<RoleDevPhantomVisionSuitItem, RoleDevPhantomVisionSuitItemData>? VisionSuitItemLayout;

	private VisionFetterSuitItem? ElementSuitItem;

	private int CurrentRoleId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUILayoutBase))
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

	[AsyncStateMachine(typeof(_003CInitItems_003Ed__6))]
	private UniTask InitItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItems_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItems_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RoleDevPhantomSuitItemData data, bool isSelected, int gridIndex)
	{
		CurrentRoleId = data.RoleId;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.SuitName);
		if (data.UseRate > 0)
		{
			((UUIItem)GetText(2)).SetUIActive(true);
			GetText(2).SetText(data.UseRateText, true);
		}
		else
		{
			((UUIItem)GetText(2)).SetUIActive(false);
		}
		RefreshElementIcon(data);
		RefreshVisionSuitItems(data);
	}

	private void RefreshElementIcon(RoleDevPhantomSuitItemData data)
	{
		UUIItem item = GetItem(0);
		if (item != null && ElementSuitItem != null)
		{
			item.SetUIActive(data.HasElementIcon);
			if (data.HasElementIcon && data.FetterGroupConfig.HasValue)
			{
				ElementSuitItem.Update(data.FetterGroupConfig);
				ElementSuitItem.SetUiActive(visibility: true);
			}
		}
	}

	private void RefreshVisionSuitItems(RoleDevPhantomSuitItemData data)
	{
		List<RoleDevPhantomVisionSuitItemData> list = new List<RoleDevPhantomVisionSuitItemData>();
		RoleDevPhantomFetterGroupData roleDevPhantomFetterGroupData = new RoleDevPhantomFetterGroupData();
		roleDevPhantomFetterGroupData.InitByFetterGroup(data.SuitId, CurrentRoleId, data.RecommendGroupIds);
		list.Add(roleDevPhantomFetterGroupData);
		foreach (int dungeonId in data.DungeonIdList)
		{
			RoleDevPhantomDungeonData roleDevPhantomDungeonData = new RoleDevPhantomDungeonData();
			roleDevPhantomDungeonData.InitByDungeon(dungeonId);
			list.Add(roleDevPhantomDungeonData);
		}
		VisionSuitItemLayout?.RefreshByData(list);
	}

	public override object GetKey(RoleDevPhantomSuitItemData data, int gridIndex)
	{
		return data.SuitId;
	}

	private RoleDevPhantomVisionSuitItem CreateVisionSuitItem()
	{
		return new RoleDevPhantomVisionSuitItem();
	}
}
