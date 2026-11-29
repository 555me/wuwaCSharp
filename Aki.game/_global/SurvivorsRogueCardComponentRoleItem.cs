using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueCardComponentRoleItem : SurvivorsRogueCardComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardComponentRoleItem _003C_003E4__this;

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
			SurvivorsRogueCardComponentRoleItem survivorsRogueCardComponentRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueCardComponentRoleItem.AttributeItem = new SurvivorsRogueCardAttributeItem();
					UniTask val = survivorsRogueCardComponentRoleItem.AttributeItem.CreateByActorAsync(((UActorComponent)survivorsRogueCardComponentRoleItem.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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
				survivorsRogueCardComponentRoleItem.AttributeItem.SetIsUp(bUp: false);
				((UUIItem)survivorsRogueCardComponentRoleItem.GetTexture(0)).SetUIActive(false);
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

	private SurvivorsRogueCardAttributeItem? AttributeItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override string? OnGetResourceId()
	{
		return "UiItem_SurvivorsCardRole";
	}

	public override ECardMountPos GetLayoutLevel()
	{
		return ECardMountPos.Center;
	}

	protected override void OnRefresh(params object?[] params_)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		int roleId = ((params_.Length != 0 && params_[0] != null) ? ((int)params_[0]) : 0);
		int? num = ((params_.Length > 1 && params_[1] != null) ? ((int?)params_[1]) : ((int?)null));
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(roleId);
		if (!survivorsRole.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		RoleModel instance = RoleModel.Instance;
		SurvivorsRole value = survivorsRole.Value;
		Nullable val = instance.GetRoleDataById(value.TrialRoleId)?.GetRoleConfig();
		if (!val.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		RoleInfo value2 = val.Value;
		SetRoleIcon(value2.RoleHeadIconCircle, GetTexture(0), roleId);
		((UUIItem)GetTexture(0)).SetUIActive(true);
		if (num.HasValue)
		{
			Nullable propertyConfig = SurvivorsRogueConfig.Instance.GetPropertyConfig(num.Value);
			SurvivorsRogueCardAttributeItem? attributeItem = AttributeItem;
			object textureIcon;
			if (!propertyConfig.HasValue)
			{
				textureIcon = null;
			}
			else
			{
				SurvivorsProperty valueOrDefault = propertyConfig.GetValueOrDefault();
				textureIcon = valueOrDefault.Icon;
			}
			attributeItem.SetTextureIcon((string?)textureIcon);
		}
		AttributeItem.SetActive(num.HasValue);
		SetActive(visibility: true);
	}
}
