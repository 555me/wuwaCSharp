using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballRoleGainView : UiViewBase
{
	private enum EComponent
	{
		SpineRoleShadow,
		SpineRole,
		RoleName,
		BtnMask
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleGainView _003C_003E4__this;

		private Nullable _003Cconfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleGainView pinballRoleGainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				}
				_003Cconfig_003E5__2 = PinballConfig.Instance.GetPinballRoleConfigById(pinballRoleGainView.OpenParam.RoleId);
				PinballRoleConfig value;
				UniTask val2;
				if (_003Cconfig_003E5__2.HasValue)
				{
					value = _003Cconfig_003E5__2.Value;
					string spineAtlasPath = value.SpineAtlasPath;
					value = _003Cconfig_003E5__2.Value;
					val2 = pinballRoleGainView.SetSpineAssetByPath(spineAtlasPath, value.SpineSkeletonDataPath, pinballRoleGainView.GetSpine(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)pinballRoleGainView.OpenParam.RoleId)));
				goto end_IL_000e;
				IL_0195:
				val.GetResult();
				USpineSkeletonAnimationComponent? spine = pinballRoleGainView.GetSpine(1);
				if (spine != null)
				{
					spine.SetAnimation(0, "Idle_Fight", true);
				}
				USpineSkeletonAnimationComponent? spine2 = pinballRoleGainView.GetSpine(0);
				if (spine2 != null)
				{
					spine2.SetAnimation(0, "Idle_Fight", true);
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				value = _003Cconfig_003E5__2.Value;
				string spineAtlasPath2 = value.SpineAtlasPath;
				value = _003Cconfig_003E5__2.Value;
				val2 = pinballRoleGainView.SetSpineAssetByPath(spineAtlasPath2, value.SpineSkeletonDataPath, pinballRoleGainView.GetSpine(1));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0195;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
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

	public new PinballRoleGainViewParam? OpenParam => base.OpenParam as PinballRoleGainViewParam;

	public PinballRoleGainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickBtnMask));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(OpenParam.RoleId);
		if (!pinballRoleConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)OpenParam.RoleId)));
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		PinballRoleConfig value = pinballRoleConfigById.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		if (!roleConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			value = pinballRoleConfigById.Value;
			(string, object) reference = ("RoleId", value.RoleId);
			instance2.Error((ELogModule)332, (ELogAuthor)88, "角色表角色配置不存在", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			RoleInfo value2 = roleConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "Pinball_Character_unlock", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
		}
	}

	private void OnClickBtnMask()
	{
		CloseMe();
	}
}
