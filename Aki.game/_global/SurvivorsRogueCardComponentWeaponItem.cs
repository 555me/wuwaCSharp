using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueCardComponentWeaponItem : SurvivorsRogueCardComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardComponentWeaponItem _003C_003E4__this;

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
			SurvivorsRogueCardComponentWeaponItem survivorsRogueCardComponentWeaponItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueCardComponentWeaponItem.AttributeItem = new SurvivorsRogueCardAttributeItem();
					UniTask val = survivorsRogueCardComponentWeaponItem.AttributeItem.CreateByActorAsync(((UActorComponent)survivorsRogueCardComponentWeaponItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				survivorsRogueCardComponentWeaponItem.AttributeItem.SetIsUp(bUp: false);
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
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem))
		};
	}

	protected override string? OnGetResourceId()
	{
		return "UiItem_SurvivorsCardWeapon";
	}

	public override ECardMountPos GetLayoutLevel()
	{
		return ECardMountPos.Center;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefresh(params object?[] params_)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		int weaponId = ((params_.Length != 0 && params_[0] != null) ? ((int)params_[0]) : 0);
		int qualityId = ((params_.Length > 1 && params_[1] != null) ? ((int)params_[1]) : 0);
		int? num = ((params_.Length > 2 && params_[2] != null) ? ((int?)params_[2]) : ((int?)null));
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponId);
		if (!survivorsWeapon.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		Nullable qualityConfig = SurvivorsRogueConfig.Instance.GetQualityConfig(qualityId);
		SurvivorsQuality value = qualityConfig.Value;
		SetTextureByPath(value.WeaponBasePath, GetTexture(0));
		SurvivorsWeapon value2 = survivorsWeapon.Value;
		SetTextureShowUntilLoaded(value2.Icon, GetTexture(1));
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
