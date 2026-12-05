using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionNewRecommendBranchFetterItem : GridProxyAbstract<VisionFetterRecommendInfo>
{
	private enum EComp
	{
		Toggle,
		SkillBranchRoot,
		SkillBranchItem,
		SkillBranchText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendBranchFetterItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendBranchFetterItem visionNewRecommendBranchFetterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionNewRecommendBranchFetterItem.SkillBranchItem = new RecommendSkillBranchItem();
					UniTask val = visionNewRecommendBranchFetterItem.SkillBranchItem.CreateByActorAsync(((UActorComponent)visionNewRecommendBranchFetterItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				visionNewRecommendBranchFetterItem.SkillBranchItem.SetUiActive(visibility: true);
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

	private VisionNewRecommendFetterItem? FetterItem;

	private RecommendSkillBranchItem? SkillBranchItem;

	private int RoleId;

	private VisionFetterRecommendInfo? Data;

	public Action<int>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		extendToggle.bLockStateOnSelect = true;
		FetterItem = new VisionNewRecommendFetterItem();
		FetterItem.CreateThenShowByActor(((UActorComponent)GetExtendToggle(0)).GetOwner());
	}

	public override void Refresh(VisionFetterRecommendInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		FetterItem.Refresh(data, isSelected, gridIndex);
		RefreshSkillBranchItem();
	}

	public void RefreshSkillBranchItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomRecommendByRoleId.GetConfig(RoleId, true);
		PhantomRecommend val;
		int num;
		if (config.HasValue)
		{
			val = config.GetValueOrDefault();
			if (val.PhantomPlanParamIdLength >= 1)
			{
				num = (RoleModel.Instance.IsRoleHasBranch(RoleId) ? 1 : 0);
				goto IL_003c;
			}
		}
		num = 0;
		goto IL_003c;
		IL_003c:
		int? num2;
		if (!config.HasValue)
		{
			num2 = null;
		}
		else
		{
			val = config.GetValueOrDefault();
			num2 = ListExtensions.IndexOf<int>((IReadOnlyList<int>)val.GetRecommendFetterGroupsArray(), Data.GetRecommendFetterGroupId());
		}
		int? num3 = num2;
		int num6;
		if (num != 0 && num3 >= 0)
		{
			int? num4 = num3;
			int? num5;
			if (!config.HasValue)
			{
				num5 = null;
			}
			else
			{
				val = config.GetValueOrDefault();
				num5 = val.PhantomPlanParamIdLength;
			}
			num6 = ((num4 < num5) ? 1 : 0);
		}
		else
		{
			num6 = 0;
		}
		bool flag = (byte)num6 != 0;
		GetItem(1).SetUIActive(flag);
		if (flag)
		{
			val = config.Value;
			Nullable config2 = ConfigPhantomPlanParamById.GetConfig(val.PhantomPlanParamId(num3.Value), true);
			PhantomPlanParam value = config2.Value;
			int skillBranchId = value.SkillBranchId;
			int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(RoleId, skillBranchId);
			if (skillBranchId <= 0 || roleBranchIndexById < 0)
			{
				GetItem(1).SetUIActive(false);
				return;
			}
			SkillBranchItem?.SetActiveBranchIndex(roleBranchIndexById);
			SkillBranchItem?.RefreshIcon(RefreshSkillBranchIconHandler);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = config2.Value;
			instance.SetLocalTextNew(text, value.SkillBranchText);
		}
	}

	public void SetRoldId(int roleId)
	{
		RoleId = roleId;
	}

	private string RefreshSkillBranchIconHandler(int index)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, index);
		Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
		if (!skillBranchConfigById.HasValue)
		{
			return string.Empty;
		}
		SkillBranch value = skillBranchConfigById.Value;
		return value.Icon;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSelectedCallback?.Invoke(GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelected: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelected: false, fireEvent);
	}

	private void SetToggleState(bool isSelected, bool fireEvent = false)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}

	public override object GetKey(VisionFetterRecommendInfo data, int displayIndex)
	{
		return data.GetPlanId();
	}
}
