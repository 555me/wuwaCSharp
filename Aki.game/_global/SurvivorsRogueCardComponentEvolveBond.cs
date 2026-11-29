using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueCardComponentEvolveBond : SurvivorsRogueCardComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardComponentEvolveBond _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardComponentEvolveBond survivorsRogueCardComponentEvolveBond = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					survivorsRogueCardComponentEvolveBond.AttributeItemCurrent = new SurvivorsRogueCardAttributeItem();
					list.Add(survivorsRogueCardComponentEvolveBond.AttributeItemCurrent.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueCardComponentEvolveBond.GetItem(0)).GetOwner()));
					survivorsRogueCardComponentEvolveBond.AttributeItemBind = new SurvivorsRogueCardAttributeItem();
					list.Add(survivorsRogueCardComponentEvolveBond.AttributeItemBind.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueCardComponentEvolveBond.GetItem(1)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				survivorsRogueCardComponentEvolveBond.AttributeItemCurrent.SetIsUp(bUp: false);
				survivorsRogueCardComponentEvolveBond.AttributeItemBind.SetIsUp(bUp: true);
				TermExplanationRegistryParam param = new TermExplanationRegistryParam
				{
					UiText = survivorsRogueCardComponentEvolveBond.GetText(2),
					ViewType = ETermExplanationViewType.Center,
					ReportType = ETermExplanationReportType.SurvivorsRogue
				};
				TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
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

	private SurvivorsRogueCardAttributeItem? AttributeItemCurrent;

	private SurvivorsRogueCardAttributeItem? AttributeItemBind;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override string? OnGetResourceId()
	{
		return "UiItem_SurvivorsCardBind";
	}

	public override ECardMountPos GetLayoutLevel()
	{
		return ECardMountPos.Bottom;
	}

	protected override void OnRefresh(params object?[] params_)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		int num = ((params_.Length != 0 && params_[0] != null) ? ((int)params_[0]) : 0);
		if (num == 0)
		{
			SetActive(visibility: false);
			return;
		}
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(num);
		if (!survivorsWeapon.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		AttributeItemCurrent.SetIsUp(bUp: false);
		SurvivorsRogueCardAttributeItem? attributeItemCurrent = AttributeItemCurrent;
		SurvivorsWeapon value = survivorsWeapon.Value;
		attributeItemCurrent.SetTextureIcon(value.Icon);
		int weaponBondOwnedWeaponId = SurvivorsRogueModel.Instance.GainData.GetWeaponBondOwnedWeaponId(num);
		if (weaponBondOwnedWeaponId != 0)
		{
			Nullable survivorsWeapon2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponBondOwnedWeaponId);
			AttributeItemBind.SetIsUp(bUp: true);
			SurvivorsRogueCardAttributeItem? attributeItemBind = AttributeItemBind;
			value = survivorsWeapon2.Value;
			attributeItemBind.SetTextureIcon(value.Icon);
			SurvivorsRogueCardAttributeItem? attributeItemBind2 = AttributeItemBind;
			value = survivorsWeapon2.Value;
			attributeItemBind2.SetTextureIcon(value.Icon);
			SetActive(visibility: true);
		}
		else
		{
			SetActive(visibility: false);
		}
	}
}
