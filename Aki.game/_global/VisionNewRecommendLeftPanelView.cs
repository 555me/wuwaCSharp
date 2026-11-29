using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionNewRecommendLeftPanelView : UiPanelBase
{
	private enum EComp
	{
		RoleIcon,
		RoleName,
		UsageRecommendLayout,
		UsageRecommendItem,
		SystemRecommendLayout,
		SystemRecommendItem,
		PnlUsageRecommend,
		PnlSystemRecommend
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAllLayouts_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendLeftPanelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendLeftPanelView visionNewRecommendLeftPanelView = _003C_003E4__this;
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
						goto IL_01de;
					}
					UUILayoutBase? layoutBase = visionNewRecommendLeftPanelView.GetLayoutBase(4);
					Func<VisionNewRecommendBranchFetterItem> gridProxyCreateFunction = visionNewRecommendLeftPanelView.InitSystemRecommendItem;
					UUIItem? item = visionNewRecommendLeftPanelView.GetItem(5);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					visionNewRecommendLeftPanelView.SystemRecommendLayout = new GenericLayout<VisionNewRecommendBranchFetterItem, VisionFetterRecommendInfo>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
					UUILayoutBase? layoutBase2 = visionNewRecommendLeftPanelView.GetLayoutBase(2);
					Func<VisionNewRecommendBranchFetterItem> gridProxyCreateFunction2 = visionNewRecommendLeftPanelView.InitUsageRecommendItem;
					UUIItem? item2 = visionNewRecommendLeftPanelView.GetItem(3);
					AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
					visionNewRecommendLeftPanelView.UsageRecommendLayout = new GenericLayout<VisionNewRecommendBranchFetterItem, VisionFetterRecommendInfo>(layoutBase2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((obj2 is AUIBaseActor) ? obj2 : null));
					List<VisionFetterRecommendInfo> systemRecommendInfoList = visionNewRecommendLeftPanelView.Proxy.GetSystemRecommendInfoList();
					if (systemRecommendInfoList == null || systemRecommendInfoList.Count <= 0)
					{
						UUIItem? item3 = visionNewRecommendLeftPanelView.GetItem(7);
						if (item3 != null)
						{
							item3.SetUIActive(false);
						}
						goto IL_0144;
					}
					UUIItem? item4 = visionNewRecommendLeftPanelView.GetItem(7);
					if (item4 != null)
					{
						item4.SetUIActive(true);
					}
					val2 = visionNewRecommendLeftPanelView.SystemRecommendLayout.RefreshByDataAsync(systemRecommendInfoList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAllLayouts_003Ed__8>(ref val, ref this);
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
				goto IL_0144;
				IL_0144:
				List<VisionFetterRecommendInfo> usageRecommendInfoList = visionNewRecommendLeftPanelView.Proxy.GetUsageRecommendInfoList();
				if (usageRecommendInfoList != null && usageRecommendInfoList.Count > 0)
				{
					UUIItem? item5 = visionNewRecommendLeftPanelView.GetItem(6);
					if (item5 != null)
					{
						item5.SetUIActive(true);
					}
					val2 = visionNewRecommendLeftPanelView.UsageRecommendLayout.RefreshByDataAsync(usageRecommendInfoList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAllLayouts_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01de;
				}
				UUIItem? item6 = visionNewRecommendLeftPanelView.GetItem(6);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_01de:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendLeftPanelView _003C_003E4__this;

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
			VisionNewRecommendLeftPanelView visionNewRecommendLeftPanelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionNewRecommendLeftPanelView.InitAllLayouts();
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

	private readonly VisionNewRecommendProxy Proxy;

	private GenericLayout<VisionNewRecommendBranchFetterItem, VisionFetterRecommendInfo>? SystemRecommendLayout;

	private GenericLayout<VisionNewRecommendBranchFetterItem, VisionFetterRecommendInfo>? UsageRecommendLayout;

	public VisionNewRecommendLeftPanelView(VisionNewRecommendProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUILayoutBase)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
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

	protected override void OnStart()
	{
		RefreshRoleInfo();
		SelectDefaultFetterItem();
	}

	[AsyncStateMachine(typeof(_003CInitAllLayouts_003Ed__8))]
	private UniTask InitAllLayouts()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAllLayouts_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAllLayouts_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisionNewRecommendBranchFetterItem InitSystemRecommendItem()
	{
		VisionNewRecommendBranchFetterItem visionNewRecommendBranchFetterItem = new VisionNewRecommendBranchFetterItem();
		visionNewRecommendBranchFetterItem.OnSelectedCallback = OnSystemRecommendItemSelected;
		visionNewRecommendBranchFetterItem.SetRoldId(Proxy.CurrentSelectRoleId);
		return visionNewRecommendBranchFetterItem;
	}

	private VisionNewRecommendBranchFetterItem InitUsageRecommendItem()
	{
		VisionNewRecommendBranchFetterItem visionNewRecommendBranchFetterItem = new VisionNewRecommendBranchFetterItem();
		visionNewRecommendBranchFetterItem.OnSelectedCallback = OnUsageRecommendItemSelected;
		visionNewRecommendBranchFetterItem.SetRoldId(Proxy.CurrentSelectRoleId);
		return visionNewRecommendBranchFetterItem;
	}

	private void OnSystemRecommendItemSelected(int index)
	{
		if (index != SystemRecommendLayout?.GetSelectedGridIndex())
		{
			List<VisionFetterRecommendInfo> systemRecommendInfoList = Proxy.GetSystemRecommendInfoList();
			VisionFetterRecommendInfo visionFetterRecommendInfo = ((systemRecommendInfoList != null && index >= 0 && index < systemRecommendInfoList.Count) ? systemRecommendInfoList[index] : null);
			if (visionFetterRecommendInfo != null)
			{
				UsageRecommendLayout?.DeselectCurrentGridProxy();
				SystemRecommendLayout?.SelectGridProxy(index);
				Proxy.CurrentSelectFetterRecommendInfo = visionFetterRecommendInfo;
				Proxy.RefreshSelectedRecommendDetail?.Invoke(null);
				Proxy.MainViewSequence?.PlayOrReplaySequenceByName("Switch");
			}
		}
	}

	private void OnUsageRecommendItemSelected(int index)
	{
		if (index != UsageRecommendLayout?.GetSelectedGridIndex())
		{
			List<VisionFetterRecommendInfo> usageRecommendInfoList = Proxy.GetUsageRecommendInfoList();
			VisionFetterRecommendInfo visionFetterRecommendInfo = ((usageRecommendInfoList != null && index >= 0 && index < usageRecommendInfoList.Count) ? usageRecommendInfoList[index] : null);
			if (visionFetterRecommendInfo != null)
			{
				SystemRecommendLayout?.DeselectCurrentGridProxy();
				UsageRecommendLayout?.SelectGridProxy(index);
				Proxy.CurrentSelectFetterRecommendInfo = visionFetterRecommendInfo;
				Proxy.RefreshSelectedRecommendDetail?.Invoke(null);
				Proxy.MainViewSequence?.PlayOrReplaySequenceByName("Switch");
			}
		}
	}

	public void SelectDefaultFetterItem()
	{
		if (Proxy.IsFromRoleDev)
		{
			Proxy.IsFromRoleDevFirstSelect = true;
			int num = Proxy.GetSelectedPlanIdCallBack(Proxy.CurrentSelectRoleId);
			if (UsageRecommendLayout?.GetLayoutItemByKey(num) != null)
			{
				UsageRecommendLayout?.SelectGridProxyByKey(num, fireEvent: true);
			}
			else if (SystemRecommendLayout?.GetLayoutItemByKey(num) != null)
			{
				SystemRecommendLayout?.SelectGridProxyByKey(num, fireEvent: true);
			}
		}
		else
		{
			List<VisionFetterRecommendInfo> usageRecommendInfoList = Proxy.GetUsageRecommendInfoList();
			if (usageRecommendInfoList != null && usageRecommendInfoList.Count > 0)
			{
				UsageRecommendLayout?.SelectGridProxy(0, fireEvent: true);
			}
			else
			{
				SystemRecommendLayout?.SelectGridProxy(0, fireEvent: true);
			}
		}
	}

	public void RefreshRoleInfo()
	{
		RefreshRoleIcon();
		RefreshRoleName();
	}

	private Nullable GetRoleSkinConfig()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinData roleSkinData = RoleSkinModel.Instance?.GetRoleSkinDataByRoleId(Proxy.CurrentSelectRoleId);
		if (roleSkinData != null)
		{
			return roleSkinData.GetRoleSkinConfig();
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(Proxy.CurrentSelectRoleId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		SkinConfig instance = SkinConfig.Instance;
		RoleInfo value = roleConfig.Value;
		return instance.GetRoleSkinConfig(value.SkinId);
	}

	private void RefreshRoleIcon()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = GetRoleSkinConfig();
		if (roleSkinConfig.HasValue)
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			string tag = "RoleIcon1";
			string roleSkinConfigParam = ComponentConfig.Instance.GetRoleSkinConfigParam(tag);
			string path = default;
			if (roleSkinConfigParam != null && roleSkinConfigParam != "" && valueOrDefault.TryGetMember(roleSkinConfigParam, ref path))
			{
				SetTextureByPath(path, GetTexture(0));
			}
		}
	}

	private void RefreshRoleName()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = GetRoleSkinConfig();
		if (roleSkinConfig.HasValue)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				RoleConfig instance = RoleConfig.Instance;
				RoleSkin value = roleSkinConfig.Value;
				text.SetText(instance.GetRoleName(value.Name), true);
			}
		}
	}
}
