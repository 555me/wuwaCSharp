using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerRolePropertyView : UiViewBase
{
	private static class EChildType
	{
		public const int UiItemCaption = 0;

		public const int SpineRolePix = 1;

		public const int PnlLeft = 2;

		public const int PnlRight = 3;

		public const int TogBriefDesc = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRolePropertyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRolePropertyView roleTowerRolePropertyView = _003C_003E4__this;
			try
			{
				UniTask val;
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						if (roleTowerRolePropertyView.NeedRequestRoleAttrs)
						{
							roleTowerRolePropertyView.NeedRequestRoleAttrs = false;
							if (roleTowerRolePropertyView.CurRoleId > 0)
							{
								val = RoleTowerController.Instance.AttributeQueryRequest(RoleTowerModel.Instance.CurSelectLevel, roleTowerRolePropertyView.CurRoleId, roleTowerRolePropertyView.OpenParam?.UseInitInstData ?? false);
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__17>(ref val2, ref this);
									return;
								}
								goto IL_00b6;
							}
						}
						goto IL_00bd;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014d;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b6;
				IL_00bd:
				roleTowerRolePropertyView.RefreshRolePix();
				roleTowerRolePropertyView.LeftPanel?.Refresh(roleTowerRolePropertyView.CurTab, roleTowerRolePropertyView.CurRoleId);
				if (roleTowerRolePropertyView.RightPanel != null)
				{
					val = roleTowerRolePropertyView.RightPanel.RefreshAsync(roleTowerRolePropertyView.CurTab, roleTowerRolePropertyView.CurRoleId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__17>(ref val2, ref this);
						return;
					}
					goto IL_014d;
				}
				goto end_IL_000e;
				IL_00b6:
				val2.GetResult();
				goto IL_00bd;
				IL_014d:
				val2.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRolePropertyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRolePropertyView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				bool isShowBriefDesc;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals20.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals20.GetItem(0));
					CS_0024_003C_003E8__locals20.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals20.CloseMe();
					});
					CS_0024_003C_003E8__locals20.BriefDescToggle = new PopupCaptionToggleItem();
					val2 = CS_0024_003C_003E8__locals20.BriefDescToggle.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0180:
					val.GetResult();
					CS_0024_003C_003E8__locals20.LeftPanel.SetCallbacks(CS_0024_003C_003E8__locals20.OnSwitchTab, CS_0024_003C_003E8__locals20.OnSwitchRole);
					CS_0024_003C_003E8__locals20.RightPanel = new RoleTowerPropRightPanel();
					val2 = CS_0024_003C_003E8__locals20.RightPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_00bf:
					val.GetResult();
					CS_0024_003C_003E8__locals20.BriefDescToggle.SetClickToggleCallback(CS_0024_003C_003E8__locals20.OnBriefDescToggleChanged);
					CS_0024_003C_003E8__locals20.BriefDescToggle.SetNameText("SkillBriefDescription_text");
					isShowBriefDesc = RoleTowerModel.Instance.IsShowBriefDesc;
					CS_0024_003C_003E8__locals20.BriefDescToggle.InitToggleState((EToggleState)(isShowBriefDesc ? 1 : 0));
					CS_0024_003C_003E8__locals20.LeftPanel = new RoleTowerPropLeftPanel();
					val2 = CS_0024_003C_003E8__locals20.LeftPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0180;
				}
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
	private struct _003CRequestRoleAttrsAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public RoleTowerRolePropertyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRolePropertyView roleTowerRolePropertyView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (roleId > 0)
				{
					UniTask val2 = RoleTowerController.Instance.AttributeQueryRequest(RoleTowerModel.Instance.CurSelectLevel, roleId, roleTowerRolePropertyView.OpenParam?.UseInitInstData ?? false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestRoleAttrsAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_009c:
				val.GetResult();
				if (!roleTowerRolePropertyView.IsDestroyOrDestroying && roleTowerRolePropertyView.CurRoleId == roleId)
				{
					roleTowerRolePropertyView.RightPanel?.Refresh(roleTowerRolePropertyView.CurTab, roleTowerRolePropertyView.CurRoleId);
				}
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

	private PopupCaptionItem? Caption;

	private PopupCaptionToggleItem? BriefDescToggle;

	private RoleTowerPropLeftPanel? LeftPanel;

	private RoleTowerPropRightPanel? RightPanel;

	private ERoleTowerStarEchoTab CurTab;

	private int CurRoleId;

	private bool NeedRequestRoleAttrs;

	private int RolePixRefreshToken;

	private int RolePixRoleId;

	private new RoleTowerRolePropertyViewParams? OpenParam => base.OpenParam as RoleTowerRolePropertyViewParams;

	public RoleTowerRolePropertyView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(USpineSkeletonAnimationComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CurTab = OpenParam?.Tab ?? ERoleTowerStarEchoTab.Star;
		RoleTowerRolePropertyViewParams? openParam = OpenParam;
		CurRoleId = ((openParam != null && openParam.RoleId == 0) ? RoleTowerModel.Instance.GetDefaultSelectSlotRoleId() : (OpenParam?.RoleId ?? 0));
		NeedRequestRoleAttrs = true;
	}

	protected override void OnBeforeShow()
	{
		RefreshAll();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__17))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAll()
	{
		RefreshRolePix();
		LeftPanel?.Refresh(CurTab, CurRoleId);
		RightPanel?.Refresh(CurTab, CurRoleId);
	}

	private void RefreshRolePix()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		if (CurRoleId <= 0)
		{
			return;
		}
		USpineSkeletonAnimationComponent spine = GetSpine(1);
		USpineSkeletonAnimationComponent val = spine;
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		UUIItem roleItem = (UUIItem)((obj is UUIItem) ? obj : null);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurRoleId);
		if (spine == null || roleItem == null || !roleConfig.HasValue || CurRoleId == RolePixRoleId)
		{
			return;
		}
		RolePixRoleId = CurRoleId;
		int refreshToken = ++RolePixRefreshToken;
		SkinConfig instance = SkinConfig.Instance;
		RoleInfo value = roleConfig.Value;
		Nullable roleSkinConfig = instance.GetRoleSkinConfig(value.SkinId);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin value2 = roleSkinConfig.Value;
			if (!string.IsNullOrEmpty(value2.FormationSpineAtlas))
			{
				value2 = roleSkinConfig.Value;
				if (!string.IsNullOrEmpty(value2.FormationSpineSkeletonData))
				{
					value2 = roleSkinConfig.Value;
					float[] param = value2.GetSpineParamArray();
					roleItem.SetUIActive(false);
					value2 = roleSkinConfig.Value;
					string formationSpineAtlas = value2.FormationSpineAtlas;
					value2 = roleSkinConfig.Value;
					UniTaskExtensions.ContinueWith(SetSpineAssetByPath(formationSpineAtlas, value2.FormationSpineSkeletonData, spine), (Action)(() =>
					{
						//IL_0063: Unknown result type (might be due to invalid IL or missing references)
						if (refreshToken == RolePixRefreshToken)
						{
							if (param.Length >= 3)
							{
								roleItem.SetAnchorOffsetX(param[0]);
								roleItem.SetAnchorOffsetY(param[1]);
								roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
							}
							roleItem.SetUIActive(true);
							spine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
						}
					}));
					return;
				}
			}
		}
		roleItem.SetUIActive(false);
	}

	private void OnBriefDescToggleChanged(EToggleState state)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		RoleTowerModel.Instance.IsShowBriefDesc = (int)state == 1;
		LeftPanel?.Refresh(CurTab, CurRoleId);
	}

	private void OnSwitchTab(ERoleTowerStarEchoTab tab)
	{
		bool flag = CurTab != tab;
		CurTab = tab;
		RefreshAll();
		if (flag)
		{
			PlaySequence("SwitchA");
			if (tab == ERoleTowerStarEchoTab.Echo)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoleTowerRolePropertyViewPhantomTab");
			}
		}
	}

	private void OnSwitchRole(int roleId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurRoleId != roleId;
		CurRoleId = roleId;
		RefreshAll();
		if (flag)
		{
			PlaySequence("Switch");
		}
		RequestRoleAttrsAsync(roleId);
	}

	[AsyncStateMachine(typeof(_003CRequestRoleAttrsAsync_003Ed__23))]
	private UniTask RequestRoleAttrsAsync(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRoleAttrsAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRoleAttrsAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
