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

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectPhantomSuitItem : GridProxyAbstract<RoleDevelopPhantomSuitData>
{
	private enum EComponentType
	{
		PanelElementIcon,
		TxtSuitName,
		TxtUseRate,
		PanelVisionSuitLayout,
		ButtonFetter
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomSuitItem roleDevelopProjectPhantomSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					((UUIItem)roleDevelopProjectPhantomSuitItem.GetText(2)).SetUIActive(false);
					roleDevelopProjectPhantomSuitItem.SuitItem = new VisionFetterSuitItem(roleDevelopProjectPhantomSuitItem.GetItem(0));
					UniTask val = roleDevelopProjectPhantomSuitItem.SuitItem.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				roleDevelopProjectPhantomSuitItem.VisionSuitLayout = new GenericLayout<RoleDevelopProjectPhantomVisionSuitItem, RoleDevelopPhantomVisionSuitItemData>((UUILayoutBase)(object)roleDevelopProjectPhantomSuitItem.GetVerticalLayout(3), roleDevelopProjectPhantomSuitItem.CreateVisionSuitItem);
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

	private RoleDevelopPhantomSuitData? Data;

	private VisionFetterSuitItem SuitItem;

	private GenericLayout<RoleDevelopProjectPhantomVisionSuitItem, RoleDevelopPhantomVisionSuitItemData> VisionSuitLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickFetter));
		BtnBindInfo = list2;
	}

	private void OnClickFetter()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		bool showFastFilter = RoleModel.Instance.IsRoleOwned(Data.DevelopRoleId);
		UniTaskExtensions.Forget(PhantomBattleController.Instance.OpenPhantomBattleFetterView(Data.FetterGroupId, Data.DevelopRoleId, showFastFilter, Data.VisionFetterRecommendInfo.BuildFetterList()));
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

	public override void Refresh(RoleDevelopPhantomSuitData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data.FetterGroupId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), fetterGroupById.FetterGroupName);
		bool flag = !string.IsNullOrEmpty(fetterGroupById.FetterElementPath);
		SuitItem.SetUiActive(flag);
		if (flag)
		{
			SuitItem.Update(fetterGroupById);
		}
		List<RoleDevelopPhantomVisionSuitItemData> list = new List<RoleDevelopPhantomVisionSuitItemData>();
		if (data.FirstVisionMonsterId.HasValue)
		{
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(data.FirstVisionMonsterId.Value);
			if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count > 0)
			{
				PhantomItem val = phantomItemByMonsterId[0];
				if (Array.IndexOf(val.FetterGroup(), data.FetterGroupId) >= 0)
				{
					RoleDevelopPhantomVisionSuitItemData item = RoleDevelopUtil.CreateFetterGroupVisionSuitItem(data.FetterGroupId, data.DevelopRoleId, data.FirstVisionMonsterId.Value);
					list.Add(item);
				}
			}
		}
		Nullable phantomJumpGroupConfig = RoleDevConfig.Instance.GetPhantomJumpGroupConfig(data.FetterGroupId);
		if (phantomJumpGroupConfig.HasValue)
		{
			RoleDevPhantomJumpGroup value = phantomJumpGroupConfig.Value;
			Span<int> phantomJumpIdBytes = value.GetPhantomJumpIdBytes();
			for (int i = 0; i < phantomJumpIdBytes.Length; i++)
			{
				RoleDevelopPhantomVisionSuitItemData roleDevelopPhantomVisionSuitItemData = RoleDevelopUtil.CreateDungeonVisionSuitItem(phantomJumpIdBytes[i], data.DevelopRoleId);
				if (roleDevelopPhantomVisionSuitItemData != null)
				{
					list.Add(roleDevelopPhantomVisionSuitItemData);
				}
			}
		}
		VisionSuitLayout.RefreshByData(list);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(data.IsNeedFetterButton == true);
	}

	public override object GetKey(RoleDevelopPhantomSuitData data, int gridIndex)
	{
		return data.FetterGroupId;
	}

	private RoleDevelopProjectPhantomVisionSuitItem CreateVisionSuitItem()
	{
		return new RoleDevelopProjectPhantomVisionSuitItem();
	}
}
