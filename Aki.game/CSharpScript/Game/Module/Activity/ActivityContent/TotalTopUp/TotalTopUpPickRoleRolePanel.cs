using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPickRoleRolePanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPickRoleRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPickRoleRolePanel CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals8.DescComponent = new RoleDescribeComponent();
					UniTask item = CS_0024_003C_003E8__locals8.DescComponent.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(1)).GetOwner());
					list.Add(item);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				CS_0024_003C_003E8__locals8.DescComponent?.SetUiActive(visibility: true);
				CS_0024_003C_003E8__locals8.DescComponent?.SetLookBtnActive(active: true);
				if (CS_0024_003C_003E8__locals8.DescComponent != null)
				{
					CS_0024_003C_003E8__locals8.DescComponent.OnClickLookCallback = () =>
					{
						CS_0024_003C_003E8__locals8.PreviewRoleCallback?.Invoke();
					};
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRoleSpineItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPickRoleRolePanel _003C_003E4__this;

		public int roleId;

		private SpineRoleGachaPoolItem _003CnewSpineItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPickRoleRolePanel totalTopUpPickRoleRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0196;
				}
				if (totalTopUpPickRoleRolePanel.SpineItemMap.TryGetValue(roleId, out SpineRoleGachaPoolItem _))
				{
					goto IL_01d3;
				}
				Nullable val2 = TotalTopUpConfig.Instance?.GetRoleViewConfigByRoleIdOrItemId(roleId);
				if (!val2.HasValue)
				{
					TotalTopUpUtil.Error("TotalTopUpPickRoleRolePanel.RefreshRoleSpineItem 找不到角色卡池配置", ("RoleId", (object)roleId));
				}
				else
				{
					TotalTopUpRoleViewConfig value2 = val2.Value;
					string spinePrefabResource = value2.SpinePrefabResource;
					if (!string.IsNullOrEmpty(spinePrefabResource))
					{
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("RoleId", roleId);
						buffer[1] = ("Resource", spinePrefabResource);
						TotalTopUpUtil.Debug("TotalTopUpPickRoleRolePanel.RefreshRoleSpineItem 创建Spine角色", buffer);
						_003CnewSpineItem_003E5__2 = new SpineRoleGachaPoolItem(GachaDefine.EGachaViewType.RoleCommon);
						UniTask val3 = _003CnewSpineItem_003E5__2.CreateByResourceIdAsync(spinePrefabResource, totalTopUpPickRoleRolePanel.GetItem(0));
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpineItem_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_0196;
					}
					TotalTopUpUtil.Error("TotalTopUpPickRoleRolePanel.RefreshRoleSpineItem 角色卡池配置缺少SpinePrefabResource", ("RoleId", (object)roleId));
				}
				goto end_IL_000e;
				IL_0196:
				val.GetResult();
				_003CnewSpineItem_003E5__2.SetUiActive(visibility: true);
				_003CnewSpineItem_003E5__2.SetDescUiActive(bActive: false);
				totalTopUpPickRoleRolePanel.SpineItemMap[roleId] = _003CnewSpineItem_003E5__2;
				_003CnewSpineItem_003E5__2 = null;
				goto IL_01d3;
				IL_01d3:
				totalTopUpPickRoleRolePanel.ShowCurrentRole(totalTopUpPickRoleRolePanel.CurrentRoleId);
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

	private readonly Dictionary<int, SpineRoleGachaPoolItem> SpineItemMap = new Dictionary<int, SpineRoleGachaPoolItem>();

	private RoleDescribeComponent? DescComponent;

	private int CurrentRoleId;

	private Action? PreviewRoleCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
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

	public void Refresh(TotalTopUpPickRoleViewModel viewModel)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (viewModel.CurrentRoleId > 0)
		{
			CurrentRoleId = viewModel.CurrentRoleId;
			PreviewRoleCallback = viewModel.PreviewAllRoles;
			RefreshRoleSpineItem(viewModel.CurrentRoleId);
			DescComponent?.Update(viewModel.CurrentRoleId);
			int currentRoleChainNum = viewModel.CurrentRoleChainNum;
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(!viewModel.CurrentRoleOwned);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(viewModel.CurrentRoleOwned);
			}
			ApplyFullChainChangeColor(viewModel.CurrentIsFullChain);
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(currentRoleChainNum.ToString(), true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpineItem_003Ed__7))]
	private UniTask RefreshRoleSpineItem(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpineItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpineItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowCurrentRole(int currentRoleId)
	{
		foreach (KeyValuePair<int, SpineRoleGachaPoolItem> item in SpineItemMap)
		{
			int key = item.Key;
			SpineRoleGachaPoolItem value = item.Value;
			bool flag = key == currentRoleId;
			value.SetUiActive(flag);
			if (flag)
			{
				value.RefreshAnimation();
			}
		}
	}

	private void ApplyFullChainChangeColor(bool isChange)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(3);
		if (text != null)
		{
			bool flag = isChange;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			bool flag2 = isChange;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		UUIText text2 = GetText(5);
		if (text2 != null)
		{
			bool flag3 = isChange;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag3, ref val);
		}
	}
}
