using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerVisionDetailInfoPanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailInfoPanel roleTowerVisionDetailInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTowerVisionDetailInfoPanel.Content = new ItemTipsComponentContentComponent();
					UniTask val = roleTowerVisionDetailInfoPanel.Content.CreateByActorAsync(((UActorComponent)roleTowerVisionDetailInfoPanel.Host).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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
	private struct _003CRefreshAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomBattleData phantom;

		public int roleId;

		public RoleTowerVisionDetailInfoPanel _003C_003E4__this;

		private ItemTipsData _003Cdata_003E5__2;

		private TipsBaseSubComponent _003Csub_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailInfoPanel roleTowerVisionDetailInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				_003Cdata_003E5__2 = BuildTipsData(phantom, roleId);
				if (_003Cdata_003E5__2 != null && roleTowerVisionDetailInfoPanel.Content != null)
				{
					roleTowerVisionDetailInfoPanel.Content.Refresh(_003Cdata_003E5__2);
					_003Csub_003E5__3 = roleTowerVisionDetailInfoPanel.Content.GetComponentByType(_003Cdata_003E5__2.ItemType);
					goto IL_00cc;
				}
				goto end_IL_000e;
				IL_00c5:
				val.GetResult();
				goto IL_00cc;
				IL_00cc:
				if (_003Csub_003E5__3 != null && _003Csub_003E5__3.InAsyncLoading())
				{
					YieldAwaitable val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00c5;
				}
				roleTowerVisionDetailInfoPanel.Content.Refresh(_003Cdata_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003Csub_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
			_003Csub_003E5__3 = null;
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

	private readonly UUIItem Host;

	private ItemTipsComponentContentComponent? Content;

	public RoleTowerVisionDetailInfoPanel(UUIItem actor)
	{
		Host = actor;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetActive(bool active)
	{
		Content?.SetActive(active);
	}

	public void Refresh(PhantomBattleData phantom, int roleId)
	{
		ItemTipsData itemTipsData = BuildTipsData(phantom, roleId);
		if (itemTipsData != null)
		{
			Content?.Refresh(itemTipsData);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__6))]
	public UniTask RefreshAsync(PhantomBattleData phantom, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.phantom = phantom;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static ItemTipsData? BuildTipsData(PhantomBattleData phantom, int roleId)
	{
		int uniqueId = phantom.GetUniqueId();
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(phantom.GetConfigId(), (uniqueId > 0) ? new int?(uniqueId) : ((int?)null));
		if (!(tipsDataById is TipsVisionData { AttributeData: not null } tipsVisionData))
		{
			return tipsDataById;
		}
		int querySubPropExtraRate = RoleTowerModel.Instance.GetQuerySubPropExtraRate(roleId);
		if (querySubPropExtraRate != 0)
		{
			ITipsAttributeItemData[] attributeData = tipsVisionData.AttributeData;
			foreach (ITipsAttributeItemData tipsAttributeItemData in attributeData)
			{
				if (!tipsAttributeItemData.IsMainAttribute)
				{
					tipsAttributeItemData.Value = tipsAttributeItemData.Value * (double)(10000 + querySubPropExtraRate) / 10000.0;
				}
			}
		}
		ClearAttrHighlight(tipsVisionData.AttributeData);
		return tipsVisionData;
	}

	private static void ClearAttrHighlight(ITipsAttributeItemData[] attrs)
	{
		for (int i = 0; i < attrs.Length; i++)
		{
			attrs[i].IsMainAttribute = false;
		}
	}
}
