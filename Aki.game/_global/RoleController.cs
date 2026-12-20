using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Map.UISceneLevel.UI_Scene.UI_BP;
using CSharpScript.Game;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.View;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[Controller(0)]
public class RoleController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleDevelopDataOnWorldDone_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleController roleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleController.RequestRoleDevelopConfig(),
						HandBookController.Instance.RoleIllustratedInfoRequest()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopDataOnWorldDone_003Ed__29>(ref val2, ref this);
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
				RoleDevelopModel.Instance.PrebuildNeedItemCaches();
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
	private struct _003CLoadUiSceneRoleActorByConfigIdAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TsUiSceneRoleActor> _003C_003Et__builder;

		public EUiModelUseWay uiModelUseWay;

		public int roleId;

		public int skinId;

		private TsUiSceneRoleActor _003CuiSceneRoleActor_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsUiSceneRoleActor result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CustomPromise promise = new CustomPromise();
					_003CuiSceneRoleActor_003E5__2 = UiSceneManager.Instance.InitRoleSystemRoleActor(uiModelUseWay);
					(_003CuiSceneRoleActor_003E5__2.Model?.CheckGetComponent<UiRoleLoadComponent>())?.LoadModelByRoleConfigId(roleId, skinId, waitMeshStreaming: true, () =>
					{
						promise.SetResult();
					});
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadUiSceneRoleActorByConfigIdAsync_003Ed__23>(ref val, ref this);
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
				result = _003CuiSceneRoleActor_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuiSceneRoleActor_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuiSceneRoleActor_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRefreshUiSceneRoleActorAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public RoleController _003C_003E4__this;

		public TsUiSceneRoleActor roleActor;

		public int roleId;

		public int roleSkinId;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleController roleController = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num != 0)
				{
					Action callback = this.callback;
					CustomPromise<object> promise = new CustomPromise<object>();
					roleController.RefreshUiSceneRoleActor(roleActor, roleId, roleSkinId, () =>
					{
						callback?.Invoke();
						promise.SetResult((object)null);
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CRefreshUiSceneRoleActorAsync_003Ed__19>(ref val, ref this);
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
	private struct _003CRequestPlayerRoleVoiceSet_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<RoleVoiceSetting> roleList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected Obj, but got Unknown
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				if (roleList.Count != 0)
				{
					PlayerRoleVoiceSetRequest val2 = PlayerRoleVoiceSetRequest.Create();
					val2.RoleVoices.AddRange((IEnumerable<RoleVoiceSetting>)roleList);
					val = Net.Instance.CallAsync((ERequestMessageId)24889, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPlayerRoleVoiceSet_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				result = true;
				goto end_IL_0007;
				IL_0098:
				PlayerRoleVoiceSetResponse val3 = (PlayerRoleVoiceSetResponse)val.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)20943);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRequestPlayerVoiceLanguage_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private PlayerVoiceLanguageResponse _003Cresponse_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Invalid comparison between Unknown and I4
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0102;
					}
					PlayerVoiceLanguageRequest val2 = PlayerVoiceLanguageRequest.Create();
					val3 = Net.Instance.CallAsync((ERequestMessageId)24655, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPlayerVoiceLanguage_003Ed__92>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val3.GetResult();
				_003Cresponse_003E5__2 = (PlayerVoiceLanguageResponse)result;
				if ((int)_003Cresponse_003E5__2.ErrorCode == 1900369)
				{
					UniTask val4 = RoleLangCustomModel.Instance.UploadAllPlayerVoiceLanguage();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestPlayerVoiceLanguage_003Ed__92>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				if (!ErrorCodeController.Instance.CheckErrorCode(_003Cresponse_003E5__2.ErrorCode, (EResponseMessageId)23971))
				{
					goto IL_0131;
				}
				result2 = false;
				goto end_IL_0007;
				IL_0102:
				val.GetResult();
				goto IL_0131;
				IL_0131:
				RoleLangCustomModel.Instance.GetServerVoiceData((IEnumerable<RoleVoice>)_003Cresponse_003E5__2.RoleVoices);
				result2 = true;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresponse_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresponse_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CRequestRoleDevelopConfig_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Invalid comparison between Unknown and I4
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleDevelopConfigRequest val = RoleDevelopConfigRequest.Create();
					val.Version = RoleDevelopModel.Instance.Version;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22622, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRoleDevelopConfig_003Ed__79>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleDevelopConfigResponse val3 = (RoleDevelopConfigResponse)val2.GetResult();
				if (val3 != null)
				{
					ErrorCode errorCode = val3.ErrorCode;
					if ((int)errorCode != 0)
					{
						if ((int)errorCode != 200675)
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(errorCode, (EResponseMessageId)16500);
						}
					}
					else
					{
						RoleDevelopConfigs configs = val3.Configs;
						if (configs == null)
						{
							Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "RoleDevelopConfig Configs为空", new ReadOnlySpan<(string, object)>(("response", (object)val3)));
						}
						else
						{
							RoleDevelopModel.Instance.UpdateRoleDevConfig(configs);
						}
					}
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
	private struct _003CRequestRoleDevelopDependentData_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleController roleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						HandBookController.Instance.RoleIllustratedInfoRequest(),
						roleController.RequestRoleDevelopConfig(),
						roleController.RequestTeamRecommendData(),
						HandBookController.Instance.SendIllustratedInfoRequestAsync(new List<EHandBookTabType> { EHandBookTabType.Phantom })
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestRoleDevelopDependentData_003Ed__80>(ref val2, ref this);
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
	private struct _003CRequestTeamRecommendData_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TeamRecommendRequest val = TeamRecommendRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)24257, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTeamRecommendData_003Ed__81>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TeamRecommendResponse val3 = (TeamRecommendResponse)val2.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "TeamRecommend请求无响应", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					RoleDevelopModel.Instance.UpdateTeamRecommendData(val3.TeamRecommendList);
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
	private struct _003CRobotRolePropRequest_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] idList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RolePropRequest val = RolePropRequest.Create();
					val.RoleIds.Add((IEnumerable<int>)idList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)16206, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRobotRolePropRequest_003Ed__59>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RolePropResponse val3 = (RolePropResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.Error == 0)
					{
						IEnumerator<RolePropInfo> enumerator = val3.RoleProps.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								RolePropInfo current = enumerator.Current;
								RoleAttributeData attributeData = RoleModel.Instance.GetRoleDataById(current.RoleId).GetAttributeData();
								IEnumerator<ArrayIntInt> enumerator2 = current.BaseProp.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										ArrayIntInt current2 = enumerator2.Current;
										attributeData.SetRoleBaseAttr(current2.Key, current2.Value);
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator2?.Dispose();
									}
								}
								enumerator2 = current.AddProp.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										ArrayIntInt current3 = enumerator2.Current;
										attributeData.SetRoleAddAttr(current3.Key, current3.Value);
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator2?.Dispose();
									}
								}
								if (current.PhantomProp != null)
								{
									PhantomBattleModel.Instance.UpdateRoleEquipmentPropData(current.PhantomProp);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Error, (EResponseMessageId)21978);
					}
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
	private struct _003CSendRoleFavorListRequestAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RoleFavorListRequest val = RoleFavorListRequest.Create();
					CustomPromise customPromise = new CustomPromise();
					Net.Instance.Call((ERequestMessageId)15873, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						//IL_0059: Unknown result type (might be due to invalid IL or missing references)
						RoleFavorListResponse val3 = (RoleFavorListResponse)msg;
						if (val3 == null)
						{
							customPromise.SetResult();
						}
						else if ((int)val3.ErrCode == 0)
						{
							RoleFavor[] array = new RoleFavor[val3.FavorList.Count];
							val3.FavorList.CopyTo(array, 0);
							RoleModel.Instance.UpdateRoleFavorData(array);
							customPromise.SetResult();
						}
						else
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, (EResponseMessageId)24604);
							customPromise.SetResult();
						}
					}), UiDefine.UI_REQUEST_TIMEOUT);
					UniTask promise = customPromise.Promise;
					val2 = promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendRoleFavorListRequestAsync_003Ed__50>(ref val2, ref this);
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

	private bool IsRoleDevelopDataInit;

	private readonly Action OpenRoleMainViewByInput = () =>
	{
		Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			UseMainViewSort = true
		});
	};

	private static RoleController? _Instance;

	public static RoleController Instance => _Instance;

	protected override bool OnInit()
	{
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.RoleRootView, OpenRoleMainViewByInput);
		IsRoleDevelopDataInit = false;
		return true;
	}

	protected override bool OnClear()
	{
		IsRoleDevelopDataInit = false;
		return true;
	}

	public bool CanOpenView(EUiViewName viewName, object? arg = null)
	{
		if (!FunctionModel.Instance.IsOpen(10001))
		{
			return false;
		}
		if (SceneTeamModel.Instance.IsPhantomTeam || SceneTeamModel.Instance.HasPhantomRole())
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterRoleTip");
			return false;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (SceneTeamModel.Instance.GetCurrentGroupLivingState(playerId) == ETeamLivingState.Dead && !CheckInDeadCanOpenInstanceDungeon())
		{
			return false;
		}
		return true;
	}

	private bool CheckInDeadCanOpenInstanceDungeon()
	{
		if (TowerModel.Instance.CheckInTower())
		{
			return true;
		}
		if (BossRushModel.Instance?.CheckInBossRush() == true)
		{
			return true;
		}
		if (ShipTowerModel.Instance?.CheckInBattleShipTower() == true)
		{
			return true;
		}
		if (BabelTowerModel.Instance?.CheckInBattleBabelTower() == true)
		{
			return true;
		}
		if (LordGymController.Instance.IsInLordGymDungeon())
		{
			return true;
		}
		if (BossPilingModel.Instance.CheckIsBossPiling())
		{
			return true;
		}
		if (AdamSmasherController.Instance.IsInAdamSmasherDungeon())
		{
			return true;
		}
		return false;
	}

	public void OpenRoleMainView(ERoleAgentType agentType, int selectRoleId = 0, List<int>? roleIdList = null, EUiTabViewName? openTabView = null, TOpenViewCallBack? finishCallback = null)
	{
		if (roleIdList == null)
		{
			roleIdList = new List<int>();
		}
		OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = agentType,
			SelectRoleId = selectRoleId,
			RoleIdList = roleIdList,
			OpenTabView = openTabView,
			FinishCallback = finishCallback,
			TeamPositionType = ETeamPositionType.Normal,
			Source = ERoleViewSource.Normal
		});
	}

	public void OpenRoleMainViewByParam(IOpenRoleMainViewData param)
	{
		int valueOrDefault = param.SelectRoleId.GetValueOrDefault();
		List<int> roleIdList = param.RoleIdList ?? new List<int>();
		RoleViewAgent roleViewAgent = RoleModel.Instance.GetRoleViewAgent(param.AgentType);
		ETeamPositionType valueOrDefault2 = param.TeamPositionType.GetValueOrDefault();
		roleViewAgent.Init(roleIdList, valueOrDefault, param.OpenTabView, param.Source.GetValueOrDefault(), param.UseMainViewSort);
		roleViewAgent.TeamPositionType = valueOrDefault2;
		UiManager.Instance.OpenView(EUiViewName.RoleRootView, roleViewAgent, param.FinishCallback);
	}

	public void OpenRoleViewByViewModel(EUiViewName viewName, RoleViewViewModel viewModel)
	{
		if (CheckRoleCanOpenView(viewModel.RoleId, viewName))
		{
			UiManager.Instance.OpenView(viewName, viewModel);
		}
	}

	public void CloseAndOpenRoleViewByViewModel(EUiViewName closeViewName, EUiViewName openViewName, RoleViewViewModel viewModel)
	{
		if (CheckRoleCanOpenView(viewModel.RoleId, openViewName))
		{
			UiManager.Instance.CloseAndOpenView(closeViewName, openViewName, viewModel);
		}
	}

	private bool CheckRoleCanOpenView(int roleId, EUiViewName viewName)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)79, $"角色不存在: {roleId}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		RoleLevelData levelData = roleInstanceById.GetLevelData();
		bool roleNeedBreakUp = levelData.GetRoleNeedBreakUp();
		bool result = !roleNeedBreakUp && !levelData.GetRoleIsMaxLevel();
		if (viewName == EUiViewName.RoleLevelUpView)
		{
			return result;
		}
		if (viewName == EUiViewName.RoleBreachView)
		{
			return roleNeedBreakUp;
		}
		if (viewName == EUiViewName.RoleBreachSuccessView || viewName == EUiViewName.WeaponReplaceView)
		{
			return true;
		}
		Log.Instance.Error((ELogModule)65, (ELogAuthor)79, $"无法通过该接口打开界面: {viewName}", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public void CloseAndOpenRoleMainView(EUiViewName closeViewName, ERoleAgentType agentType, int selectRoleId = 0, List<int>? roleIdList = null, EUiTabViewName? openTabView = null, Action<bool>? finishCallback = null)
	{
		if (roleIdList == null)
		{
			roleIdList = new List<int>();
		}
		RoleViewAgent roleViewAgent = RoleModel.Instance.GetRoleViewAgent(agentType);
		roleViewAgent.Init(roleIdList, selectRoleId, openTabView);
		UiManager.Instance.CloseAndOpenView(closeViewName, EUiViewName.RoleRootView, roleViewAgent, finishCallback);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoleRootView, CanOpenView, "RoleController.CanOpenView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoleDevelopRootView, CanOpenRoleDevelopView, "RoleController.CanOpenRoleDevelopView");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoleDevelopSelectTargetView, CanOpenRoleDevelopView, "RoleController.CanOpenRoleDevelopSelectTargetView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoleRootView, CanOpenView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoleDevelopRootView, CanOpenRoleDevelopView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoleDevelopSelectTargetView, CanOpenRoleDevelopView);
	}

	public bool CheckCharacterInBattleTag(bool useIgnoreList = false)
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (useIgnoreList && IsInIgnoreBattleTagInst())
		{
			return false;
		}
		if (baseCharacter == null)
		{
			return false;
		}
		return ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.CheckGetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
	}

	private static bool IsInIgnoreBattleTagInst()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> readOnlyList = ConfigCommonParamById.GetIntArrayConfig("IgnoreInBattleTagInstSubTypeList") ?? Array.Empty<int>();
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ignoreList", readOnlyList);
		buffer[1] = ("id", instanceId);
		instance.Info((ELogModule)65, (ELogAuthor)96, "检查无视战斗状态的副本列表", (ReadOnlySpan<(string, object)>)buffer);
		if (instanceId == 0)
		{
			return true;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		foreach (int item in readOnlyList)
		{
			InstanceDungeon value = config.Value;
			if (item == value.InstSubType)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCharacterInBattleTagAndShowTips(bool useIgnoreList = false)
	{
		if (Instance.CheckCharacterInBattleTag(useIgnoreList))
		{
			ScrollingTipsController.Instance.ShowTipsById("ForbiddenActionInFight");
			return true;
		}
		return false;
	}

	public void OnSelectedRoleChange(int roleId, int roleSkinId)
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		RefreshUiSceneRoleActor(roleSystemRoleActor, roleId, roleSkinId);
		EventSystem.Instance.Emit(EEventName.OnSelectedRoleChanged);
	}

	public void SetRoleMorphType(TsUiSceneRoleActor roleActor, EUiModelMorphType morphType)
	{
		UiRoleMorphComponent uiRoleMorphComponent = roleActor.Model?.GetComponent<UiRoleMorphComponent>();
		if (uiRoleMorphComponent != null && uiRoleMorphComponent.SetMorphType(morphType))
		{
			EventSystem.Instance.Emit(EEventName.OnRoleMorphTypeChanged);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshUiSceneRoleActorAsync_003Ed__19))]
	public UniTask RefreshUiSceneRoleActorAsync(TsUiSceneRoleActor roleActor, int roleId, int roleSkinId, Action callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshUiSceneRoleActorAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleActor = roleActor;
		obj.roleId = roleId;
		obj.roleSkinId = roleSkinId;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshUiSceneRoleActorAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshUiSceneRoleActor(TsUiSceneRoleActor roleActor, int roleId, int roleSkinId, Action callback = null)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		UiRoleDataComponent uiRoleDataComponent = roleActor.Model?.CheckGetComponent<UiRoleDataComponent>();
		if (uiRoleDataComponent == null || uiRoleDataComponent.RoleDataId != roleId || uiRoleDataComponent == null || uiRoleDataComponent.RoleSkinId != roleSkinId)
		{
			Action loadFinishCallBack = () =>
			{
				callback?.Invoke();
				UiRoleUtils.PlayRoleChangeEffect(roleActor);
			};
			(roleActor.Model?.CheckGetComponent<UiRoleLoadComponent>())?.LoadModelByRoleDataId(roleId, roleSkinId, waitMeshStreaming: true, loadFinishCallBack);
			if (UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("BP_UIShowRoom").Value, (ECollectActorType)1) is BP_UIShowRoom_C)
			{
				UiSceneManager.Instance.AddUiShowRoomShowActor((AActor?)(object)roleActor, includeFromChildActors: true);
			}
		}
	}

	public void OnSelectedRoleChangeByConfig(int roleId, int skinId, Action callback = null)
	{
		RefreshUiSceneRoleActorByConfigId(roleId, skinId, callback);
		EventSystem.Instance.Emit(EEventName.OnSelectedRoleChanged);
	}

	public void RefreshUiSceneRoleActorByConfigId(int roleId, int skinId, Action callback = null)
	{
		TsUiSceneRoleActor uiSceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		UiRoleDataComponent? uiRoleDataComponent = uiSceneRoleActor.Model?.CheckGetComponent<UiRoleDataComponent>();
		if (uiRoleDataComponent == null || uiRoleDataComponent.RoleConfigId != roleId)
		{
			Action loadFinishCallBack = () =>
			{
				callback?.Invoke();
				UiRoleUtils.PlayRoleChangeEffect(uiSceneRoleActor);
			};
			(uiSceneRoleActor.Model?.CheckGetComponent<UiRoleLoadComponent>())?.LoadModelByRoleConfigId(roleId, skinId, waitMeshStreaming: true, loadFinishCallBack);
			UiSceneManager.Instance.AddUiShowRoomShowActor((AActor?)(object)uiSceneRoleActor, includeFromChildActors: true);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadUiSceneRoleActorByConfigIdAsync_003Ed__23))]
	public UniTask<TsUiSceneRoleActor> LoadUiSceneRoleActorByConfigIdAsync(EUiModelUseWay uiModelUseWay, int roleId, int skinId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadUiSceneRoleActorByConfigIdAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<TsUiSceneRoleActor>.Create();
		obj.uiModelUseWay = uiModelUseWay;
		obj.roleId = roleId;
		obj.skinId = skinId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadUiSceneRoleActorByConfigIdAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowUiSceneActorAndShadow(bool isShow)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase uiModelBase = UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model;
		if (uiModelBase != null)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: true);
		}
		if (UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("BP_UIShowRoom").Value, (ECollectActorType)1) is BP_UIShowRoom_C bP_UIShowRoom_C)
		{
			((AActor)bP_UIShowRoom_C).SetActorHiddenInGame(!isShow);
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.RedDotStart, (Action)OnRedDotStartEvent);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)ResetRoleTrialState);
		EventSystem.Instance.Add(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnTextLanguageChange));
		EventSystem.Instance.Add(EEventName.OnResponseCommonItemFinished, (Action)OnResponseCommonItemFinished);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.RedDotStart, (Action)OnRedDotStartEvent);
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)ResetRoleTrialState);
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnTextLanguageChange));
		EventSystem.Instance.Remove(EEventName.OnResponseCommonItemFinished, (Action)OnResponseCommonItemFinished);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SendRoleFavorListRequest();
		UniTaskExtensions.Forget(RequestRoleDevelopDependentData());
	}

	private void OnWorldDone()
	{
		if (!IsRoleDevelopDataInit)
		{
			IsRoleDevelopDataInit = true;
			GameModeController.Instance.AddWorldDoneBlocker(InitRoleDevelopDataOnWorldDone);
		}
		else
		{
			RoleDevelopModel.Instance.PrebuildNeedItemCaches();
		}
	}

	[AsyncStateMachine(typeof(_003CInitRoleDevelopDataOnWorldDone_003Ed__29))]
	private UniTask InitRoleDevelopDataOnWorldDone()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleDevelopDataOnWorldDone_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleDevelopDataOnWorldDone_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnResponseCommonItemFinished()
	{
		RoleOrnamentModel instance = RoleOrnamentModel.Instance;
		instance.SetCommonItemFinished();
		int[] array = instance.TakePendingOrnamentIdsForInit();
		if (array != null)
		{
			InventoryController.Instance.InitOrnamentItemData(array);
		}
		List<int[]> list = instance.TakeAllPendingOrnamentUnlockBatches();
		foreach (int[] item in list)
		{
			ProcessOrnamentUnlock(item);
		}
		_ = list.Count;
		_ = 0;
	}

	private void OnRedDotStartEvent()
	{
		foreach (int roleId in RoleModel.Instance.GetRoleIdList())
		{
			EventSystem.Instance.Emit(EEventName.RedDotCreateRole, roleId);
		}
	}

	private void ResetRoleTrialState()
	{
		if (RoleModel.Instance.IsInRoleTrial)
		{
			Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "切换地图,重置进入试用角色状态", default(ReadOnlySpan<(string, object)>));
			RoleModel.Instance.RoleTrialIdList.Clear();
			RoleModel.Instance.RoleTrialShowMap.Clear();
			RoleModel.Instance.IsInRoleTrial = false;
		}
	}

	private void OnTextLanguageChange(string oldLang, string newLang)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, RoleInstance> roleMap = RoleModel.Instance.GetRoleMap();
		Dictionary<int, RoleRobotData> roleRobotMap = RoleModel.Instance.GetRoleRobotMap();
		foreach (KeyValuePair<int, RoleInstance> item in roleMap)
		{
			RoleInstance value = item.Value;
			if (!PlayerInfoModel.Instance.IsPlayerId(value.GetRoleId()))
			{
				RoleInfo roleConfig = value.GetRoleConfig();
				string roleName = RoleConfig.Instance.GetRoleName(roleConfig.Name);
				value.SetRoleName(roleName);
			}
		}
		foreach (KeyValuePair<int, RoleRobotData> item2 in roleRobotMap)
		{
			RoleRobotData value2 = item2.Value;
			RoleInfo roleConfig2 = value2.GetRoleConfig();
			string roleName2 = RoleConfig.Instance.GetRoleName(roleConfig2.Name);
			value2.SetName(roleName2);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17182, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PbGetRoleListNotify val = (PbGetRoleListNotify)msg;
			roleInfo[] array = new roleInfo[val.RoleList.Count];
			val.RoleList.CopyTo(array, 0);
			RoleModel.Instance.UpdateRoleInfoByServerData(array);
		}));
		Net.Instance.Register((ENotifyMessageId)27346, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PbRolePropsNotify val = (PbRolePropsNotify)msg;
			ArrayIntInt[] array = new ArrayIntInt[val.BaseProp.Count];
			val.BaseProp.CopyTo(array, 0);
			ArrayIntInt[] array2 = new ArrayIntInt[val.AddProp.Count];
			val.AddProp.CopyTo(array2, 0);
			RoleModel.Instance.RoleAttrUpdate(val.RoleId, array, array2);
		}));
		Net.Instance.Register((ENotifyMessageId)29549, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PbRoleActiveNotify val = (PbRoleActiveNotify)msg;
			int roleId = val.Role.RoleId;
			RoleModel.Instance.UpdateRoleInfo(val.Role);
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.RoleDataItem, roleId);
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.PersonalDataItem, roleId);
			PersonalModel.Instance.SetPersonalTipState(state: true);
			EventSystem.Instance.Emit(EEventName.RoleSelectionListUpdate);
			EventSystem.Instance.Emit(EEventName.ActiveRole, roleId);
		}));
		Net.Instance.Register((ENotifyMessageId)20088, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PbRoleExpNotify val = (PbRoleExpNotify)msg;
			RoleModel.Instance.RoleLevelUp(val.RoleId, val.Exp, val.Level);
		}));
		Net.Instance.Register((ENotifyMessageId)23325, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PbRoleResonLockFinishNotify val = (PbRoleResonLockFinishNotify)msg;
			if (val != null)
			{
				RoleModel.Instance.RoleResonanceLockFinish(val);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)20474, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PbRoleSkillLevelNotify val = (PbRoleSkillLevelNotify)msg;
			if (val != null)
			{
				RoleModel.Instance.RoleSkillLevelUp(val.RoleId, val.SkillInfo);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)25173, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleChangeNameNotify val = (RoleChangeNameNotify)msg;
			if (val != null)
			{
				RoleModel.Instance.RoleNameUpdate(val.RoleId, val.Name);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)29965, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleTrialOpenNotify val = (RoleTrialOpenNotify)msg;
			if (val.ShowTips && !RoleModel.Instance.IsInRoleTrial && !PlotModel.Instance.InSeamlessFormation && !PlotModel.Instance.InDigitalScreen && GameModeModel.Instance.WorldDone)
			{
				GenericPromptController.Instance.ShowPromptByCode("TrialRoleAdd");
			}
			TeleportModel.Instance.SetAllowTeleportByUi(val.EnableMapAndTeleport, "TrialRole");
			int[] array = new int[val.CanEnterDungeonList.Count];
			val.CanEnterDungeonList.CopyTo(array, 0);
			InstanceDungeonController.Instance.UpdateTrialRoleDungeonWhiteList(array);
			RoleModel.Instance.RoleTrialIdList.Clear();
			RoleModel.Instance.RoleTrialShowMap.Clear();
			foreach (TrialRoleItem trialRoleItem in val.TrialRoleItems)
			{
				RoleModel.Instance.RoleTrialIdList.Add(trialRoleItem.RoleId);
				RoleModel.Instance.RoleTrialShowMap[trialRoleItem.RoleId] = trialRoleItem.Show;
			}
			if (!RoleModel.Instance.IsInRoleTrial && RoleModel.Instance.RoleTrialIdList.Count > 0)
			{
				RoleModel.Instance.IsInRoleTrial = true;
				Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "进入角色试用状态", default(ReadOnlySpan<(string, object)>));
			}
		}));
		Net.Instance.Register((ENotifyMessageId)22196, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleTrialCloseNotify val = (RoleTrialCloseNotify)msg;
			if (val.ShowTips && RoleModel.Instance.IsInRoleTrial && !PlotModel.Instance.InSeamlessFormation && !PlotModel.Instance.InDigitalScreen && GameModeModel.Instance.WorldDone)
			{
				GenericPromptController.Instance.ShowPromptByCode("TrialRoleDetach");
			}
			TeleportModel.Instance.SetAllowTeleportByUi(val.EnableMapAndTeleport, "TrialRole");
			int[] array = new int[val.CanEnterDungeonList.Count];
			val.CanEnterDungeonList.CopyTo(array, 0);
			InstanceDungeonController.Instance.UpdateTrialRoleDungeonWhiteList(array);
			RoleModel.Instance.RoleTrialIdList.Clear();
			foreach (int roleId2 in val.RoleIds)
			{
				RoleModel.Instance.RoleTrialIdList.Add(roleId2);
			}
			foreach (int item in new List<int>(RoleModel.Instance.RoleTrialShowMap.Keys))
			{
				if (!RoleModel.Instance.RoleTrialIdList.Contains(item))
				{
					RoleModel.Instance.RoleTrialShowMap.Remove(item);
				}
			}
			if (RoleModel.Instance.IsInRoleTrial && RoleModel.Instance.RoleTrialIdList.Count <= 0)
			{
				RoleModel.Instance.IsInRoleTrial = false;
				Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "角色试用状态结束", default(ReadOnlySpan<(string, object)>));
			}
		}));
		Net.Instance.Register((ENotifyMessageId)19963, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleSkillNodeNotify val = (RoleSkillNodeNotify)msg;
			if (val != null)
			{
				ArraySkillNode[] array = new ArraySkillNode[val.SkillNodeState.Count];
				val.SkillNodeState.CopyTo(array, 0);
				RoleModel.Instance.UpdateRoleSkillNodeData(val.RoleId, array);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)21489, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleFavorListNotify val = (RoleFavorListNotify)msg;
			if (val != null)
			{
				Dictionary<int, ConditionInfo> dictionary = new Dictionary<int, ConditionInfo>();
				MapField<int, ConditionInfo> roleConditionInfoMap = val.RoleConditionInfoMap;
				foreach (int key2 in roleConditionInfoMap.Keys)
				{
					int key = key2;
					dictionary[key] = roleConditionInfoMap[key2];
				}
				RoleModel.Instance.UpdateRoleFavorCondition(dictionary);
				RoleFavor[] array = new RoleFavor[val.FavorList.Count];
				val.FavorList.CopyTo(array, 0);
				RoleModel.Instance.UpdateRoleFavorData(array);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)15569, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleFavorActiveNotify val = (RoleFavorActiveNotify)msg;
			if (val != null)
			{
				RoleModel.Instance.UpdateRoleFavorDataSingle(val.RoleFavorInfo);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)24175, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleFavorExpTipsNotify val = (RoleFavorExpTipsNotify)msg;
			if (val != null)
			{
				EventSystem.Instance.Emit(EEventName.OnAddFavorItem, new TItem
				{
					ItemData = new InventoryDefine.GetItemData(val.ItemId, 0),
					Count = val.Count
				});
			}
		}));
		Net.Instance.Register((ENotifyMessageId)28094, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleFavorFinishConditionNotify val = (RoleFavorFinishConditionNotify)msg;
			if (val != null)
			{
				Dictionary<int, ConditionInfo> dictionary = new Dictionary<int, ConditionInfo>();
				MapField<int, ConditionInfo> roleConditionInfoMap = val.RoleConditionInfoMap;
				foreach (int key3 in roleConditionInfoMap.Keys)
				{
					int key = key3;
					dictionary[key] = roleConditionInfoMap[key3];
				}
				RoleModel.Instance.UpdateRoleFavorCondition(dictionary);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)28500, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleFavorNewCanUnLockNotify val = (RoleFavorNewCanUnLockNotify)msg;
			if (val != null)
			{
				RoleModel.Instance.UpdateRoleFavorNewCanUnLockId(val);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)17332, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleFavorLevelUpdateNotify val = (RoleFavorLevelUpdateNotify)msg;
			if (val != null)
			{
				RoleModel.Instance.UpdateRoleFavorLevelAndExp(val);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)17891, (Action<IMessage, CallbackStatus>)OnRoleSkinChangeNotify);
		Net.Instance.Register((ENotifyMessageId)21082, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			foreach (RoleConfigInfo roleConfig in ((RoleConfigInfoNotify)msg).RoleConfigs)
			{
				UpdateRoleSkillBranch(roleConfig.RoleId, roleConfig.SkillBranch, notify: false);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)23308, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			foreach (RoleConfigInfo roleConfig2 in ((RoleConfigInfoUpdateNotify)msg).RoleConfigs)
			{
				UpdateRoleSkillBranch(roleConfig2.RoleId, roleConfig2.SkillBranch);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)18040, (Action<IMessage, CallbackStatus>)OnRoleUpdateDevelopTargetNotify);
		Net.Instance.Register((ENotifyMessageId)26497, (Action<IMessage, CallbackStatus>)OnRoleDevelopConfigUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19664, (Action<IMessage, CallbackStatus>)OnOrnamentInfoNotify);
		Net.Instance.Register((ENotifyMessageId)17025, (Action<IMessage, CallbackStatus>)OnOrnamentUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)16335, (Action<IMessage, CallbackStatus>)OnEntityDressOrnamentChangeNotify);
		Net.Instance.Register((ENotifyMessageId)21034, (Action<IMessage, CallbackStatus>)OnOrnamentDressInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17182);
		Net.Instance.UnRegister((ENotifyMessageId)27346);
		Net.Instance.UnRegister((ENotifyMessageId)29549);
		Net.Instance.UnRegister((ENotifyMessageId)20088);
		Net.Instance.UnRegister((ENotifyMessageId)23325);
		Net.Instance.UnRegister((ENotifyMessageId)20474);
		Net.Instance.UnRegister((ENotifyMessageId)25173);
		Net.Instance.UnRegister((ENotifyMessageId)29965);
		Net.Instance.UnRegister((ENotifyMessageId)22196);
		Net.Instance.UnRegister((ENotifyMessageId)19963);
		Net.Instance.UnRegister((ENotifyMessageId)21489);
		Net.Instance.UnRegister((ENotifyMessageId)15569);
		Net.Instance.UnRegister((ENotifyMessageId)24175);
		Net.Instance.UnRegister((ENotifyMessageId)28500);
		Net.Instance.UnRegister((ENotifyMessageId)17332);
		Net.Instance.UnRegister((ENotifyMessageId)17891);
		Net.Instance.UnRegister((ENotifyMessageId)21082);
		Net.Instance.UnRegister((ENotifyMessageId)23308);
		Net.Instance.UnRegister((ENotifyMessageId)19664);
		Net.Instance.UnRegister((ENotifyMessageId)17025);
		Net.Instance.UnRegister((ENotifyMessageId)16335);
		Net.Instance.UnRegister((ENotifyMessageId)21034);
		Net.Instance.UnRegister((ENotifyMessageId)18040);
		Net.Instance.UnRegister((ENotifyMessageId)26497);
	}

	public bool IsInRoleTrial()
	{
		return RoleModel.Instance.IsInRoleTrial;
	}

	public void SendPbUpLevelRoleRequest(int roleId, ArrayIntInt[] itemList, Action successCallback)
	{
		if (itemList == null || itemList.Length == 0)
		{
			return;
		}
		PbUpLevelRoleRequest val = PbUpLevelRoleRequest.Create();
		val.RoleId = roleId;
		val.ItemList.Add((IEnumerable<ArrayIntInt>)itemList);
		Net.Instance.Call((ERequestMessageId)22518, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			PbUpLevelRoleResponse val2 = (PbUpLevelRoleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Code == 0)
				{
					RoleModel.Instance.RoleLevelUpReceiveItem(new Dictionary<int, int>((IDictionary<int, int>)val2.ItemMap));
					RoleModel.Instance.RoleLevelUp(val2.RoleId, val2.Exp, val2.Level);
					successCallback();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)23120);
				}
			}
		}), 0);
	}

	public void SendPbOverRoleRequest(int roleId)
	{
		PbOverRoleRequest val = PbOverRoleRequest.Create();
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)19795, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			PbOverRoleResponse val2 = (PbOverRoleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Code == 0)
				{
					RoleModel.Instance.RoleBreakUp(val2.RoleId, val2.Breakthrough);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)18578);
				}
			}
		}), 0);
	}

	public void SendPbUpLevelSkillRequest(int roleId, int skillNodeId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (Instance.CheckCharacterInBattleTagAndShowTips() || RoleModel.Instance.GetRoleInstanceById(roleId).IsTrialRole())
		{
			return;
		}
		PbUpLevelSkillRequest val = PbUpLevelSkillRequest.Create();
		val.RoleId = roleId;
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId);
		SkillTree value = skillTreeNode.Value;
		val.SkillId = value.SkillId;
		int lastLevel = RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, skillNodeId);
		Net.Instance.Call((ERequestMessageId)19397, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			PbUpLevelSkillResponse val2 = (PbUpLevelSkillResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Code == 0)
				{
					ShowSkillTreeLevelUpSuccessView(skillNodeId, lastLevel, roleId);
					RoleModel.Instance.RoleSkillLevelUp(val2.RoleId, val2.SkillInfo);
					EventSystem.Instance.Emit(EEventName.SkillTreeNodeLevelUp, skillNodeId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)27981);
				}
			}
		}), 0);
	}

	public static void SendRoleSkillQuickLevelUpRequest(int roleId, int skillNodeId, int targetLevel)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (Instance.CheckCharacterInBattleTagAndShowTips() || RoleUtils.IsTrialRole(roleId))
		{
			return;
		}
		RoleSkillQuickLevelUpRequest val = RoleSkillQuickLevelUpRequest.Create();
		val.RoleId = roleId;
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId);
		SkillTree value = skillTreeNode.Value;
		val.SkillId = value.SkillId;
		val.TargetLevel = targetLevel;
		int lastLevel = RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, skillNodeId);
		Net.Instance.Call((ERequestMessageId)21741, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			RoleSkillQuickLevelUpResponse val2 = (RoleSkillQuickLevelUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					ShowSkillTreeLevelUpSuccessView(skillNodeId, lastLevel, roleId, targetLevel);
					if (val2.RoleInfo != null)
					{
						RoleModel.Instance.UpdateRoleInfo(val2.RoleInfo);
					}
					EventSystem.Instance.Emit(EEventName.SkillTreeNodeLevelUp, skillNodeId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)23241);
				}
			}
		}), 0);
	}

	public void SendResonanceUnlockRequest(int roleId)
	{
		if (CheckCharacterInBattleTagAndShowTips())
		{
			return;
		}
		RoleInstance roleInstance = RoleModel.Instance.GetRoleInstanceById(roleId);
		if (roleInstance.IsTrialRole())
		{
			return;
		}
		ResonantChainUnlockRequest val = ResonantChainUnlockRequest.Create();
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)15231, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			ResonantChainUnlockResponse val2 = (ResonantChainUnlockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode == 0)
				{
					roleInstance.GetResonanceData().SetResonantChainGroupIndex(val2.ResonantChainGroupIndex);
					int index = val2.ResonantChainGroupIndex - 1;
					List<ResonantChain> roleResonanceConfigList = RoleModel.Instance.GetRoleResonanceConfigList(roleInstance);
					LevelUpSuccessEffectData levelUpSuccessEffectData = new LevelUpSuccessEffectData
					{
						Title = "Text_ResonanceUnlockSuccess_Text"
					};
					List<SingleText> list = new List<SingleText>();
					SingleText singleText = new SingleText();
					ResonantChain val3 = roleResonanceConfigList[index];
					singleText.TextId = val3.AttributesDescription;
					val3 = roleResonanceConfigList[index];
					singleText.Params = val3.AttributesDescriptionParams();
					list.Add(singleText);
					levelUpSuccessEffectData.TextList = list;
					LevelUpSuccessEffectData data = levelUpSuccessEffectData;
					RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data);
					EventSystem.Instance.Emit(EEventName.UpdateRoleResonanceDetailView);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)28622);
				}
			}
		}), 0);
	}

	public void SendRoleSkillViewRequest(int roleId, int skillId, Action callBack = null)
	{
		if (RoleModel.Instance.GetRoleInstanceById(roleId) == null)
		{
			RoleModel.Instance.GetRoleDataById(roleId);
		}
		SkillEffect curRoleSkillViewDataLocal = RoleModel.Instance.GetCurRoleSkillViewDataLocal(roleId, skillId);
		SkillEffect nextRoleSkillViewDataLocal = RoleModel.Instance.GetNextRoleSkillViewDataLocal(roleId, skillId);
		RoleModel.Instance.UpdateRoleSkillViewData(curRoleSkillViewDataLocal, nextRoleSkillViewDataLocal, skillId);
		callBack?.Invoke();
	}

	public void OpenTeamRoleSelectView(TeamRoleSelectViewData data)
	{
		UiManager.Instance.OpenView(EUiViewName.TeamRoleSelectView, data);
	}

	public UiRoleNatureAudioRequest? PlayRoleNature(string source, bool reLoopFromLoopToStart = false)
	{
		UiModelBase? uiModelBase = UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model;
		UiRoleNatureAudioRequest result = (uiModelBase?.CheckGetComponent<UiRoleNatureAudioComponent>())?.Request(source);
		uiModelBase?.CheckGetComponent<UiRoleStateMachineComponent>()?.SetState(EPerformanceRoleState.Attribute_Perform, reLoop: false, reLoopFromLoopToStart);
		return result;
	}

	public void PlayRoleMontage(EPerformanceRoleState roleState, bool reLoop = false, bool reLoopFromLoopToStart = false, bool waitLaseStateEnd = false)
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetState(roleState, reLoop, reLoopFromLoopToStart, waitLaseStateEnd);
	}

	public void SetInstantAttributeBlend(bool instantAttributeBlend)
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetInstantAttributeBlend(instantAttributeBlend);
	}

	public void SetTriggerElementEnd(bool triggerElementEnd)
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetTriggerElementEnd(triggerElementEnd);
	}

	public void SendRoleActivateSkillRequest(int roleId, int skillNodeId)
	{
		if (CheckCharacterInBattleTagAndShowTips() || RoleModel.Instance.GetRoleInstanceById(roleId).IsTrialRole())
		{
			return;
		}
		RoleActivateSkillRequest val = RoleActivateSkillRequest.Create();
		val.RoleId = roleId;
		val.SkillNodeId = skillNodeId;
		Net.Instance.Call((ERequestMessageId)21550, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			RoleActivateSkillResponse val2 = (RoleActivateSkillResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Code == 0)
				{
					ShowSkillTreeLevelUpSuccessView(skillNodeId, 0, roleId);
					EventSystem.Instance.Emit(EEventName.SkillTreeNodeActive, skillNodeId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)15009);
				}
			}
		}), 0);
	}

	public void SendRoleFavorListRequest()
	{
		RoleFavorListRequest val = RoleFavorListRequest.Create();
		Net.Instance.Call((ERequestMessageId)15873, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			RoleFavorListResponse val2 = (RoleFavorListResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode == 0)
				{
					RoleFavor[] array = new RoleFavor[val2.FavorList.Count];
					val2.FavorList.CopyTo(array, 0);
					RoleModel.Instance.UpdateRoleFavorData(array);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)24604);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendRoleFavorListRequestAsync_003Ed__50))]
	public UniTask SendRoleFavorListRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSendRoleFavorListRequestAsync_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendRoleFavorListRequestAsync_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendRoleFavorUnLockRequest(FavorItemType favorItemType, int roleId, int unLockId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RoleFavorUnLockRequest val = RoleFavorUnLockRequest.Create();
		val.ItemType = favorItemType;
		val.RoleId = roleId;
		val.UnLockId = unLockId;
		Net.Instance.Call((ERequestMessageId)25709, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			RoleFavorUnLockResponse val2 = (RoleFavorUnLockResponse)msg;
			if (val2 != null)
			{
				RoleFavorData favorData = RoleModel.Instance.GetRoleInstanceById(val2.RoleId).GetFavorData();
				if ((int)val2.ErrCode == 0)
				{
					favorData.UpdateUnlockId(val2.ItemType, roleId, val2.UnLockId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)24406);
				}
			}
		}), 0);
	}

	public void SendRoleActiveRequest(int roleId)
	{
	}

	public bool CheckRoleTargetLevel(int level)
	{
		RoleInstance[] allRoleList = RoleModel.Instance.GetAllRoleList();
		if (allRoleList == null)
		{
			return false;
		}
		int num = allRoleList.Length;
		for (int i = 0; i < num; i++)
		{
			RoleLevelData levelData = allRoleList[i].GetLevelData();
			if (levelData != null && levelData.GetLevel() > level)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckRoleSkillTargetLevel(int level)
	{
		RoleInstance[] allRoleList = RoleModel.Instance.GetAllRoleList();
		if (allRoleList == null)
		{
			return false;
		}
		int num = allRoleList.Length;
		for (int i = 0; i < num; i++)
		{
			RoleSkillData skillData = allRoleList[i].GetSkillData();
			if (skillData == null)
			{
				continue;
			}
			int[] allSkillLevel = skillData.GetAllSkillLevel();
			int num2 = allSkillLevel.Length;
			for (int j = 0; j < num2; j++)
			{
				if (allSkillLevel[j] >= level)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void ShowSkillTreeLevelUpSuccessView(int skillNodeId, int lastLevel, int roleDataId, int? targetLevel = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId).Value;
		int nodeType = value.NodeType;
		int value2 = targetLevel ?? (lastLevel + 1);
		switch ((ESkillTreeNodeType)nodeType)
		{
		case ESkillTreeNodeType.OuterAttribute:
			Instance.ShowAttributeNodeLevelUpSuccessView(skillNodeId);
			break;
		case ESkillTreeNodeType.OuterPassiveSkill:
			Instance.ShowOuterSkillNodeLevelUpSuccessView(skillNodeId, roleDataId);
			break;
		case ESkillTreeNodeType.InnerPassiveSkill:
			Instance.ShowInnerSkillNodeLevelUpSuccessView(skillNodeId, lastLevel, value2);
			break;
		case ESkillTreeNodeType.InnerSkill:
			Instance.ShowInnerSkillNodeLevelUpSuccessView(skillNodeId, lastLevel, value2);
			break;
		}
	}

	public void ShowAttributeNodeLevelUpSuccessView(int skillNodeId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId);
		LevelUpSuccessEffectData levelUpSuccessEffectData = new LevelUpSuccessEffectData
		{
			Title = "Text_ResonanceUnlockSuccess_Text"
		};
		List<SingleText> list = new List<SingleText>();
		SingleText singleText = new SingleText();
		SkillTree value = skillTreeNode.Value;
		singleText.TextId = value.PropertyNodeDescribe;
		value = skillTreeNode.Value;
		singleText.Params = value.PropertyNodeParam();
		list.Add(singleText);
		levelUpSuccessEffectData.TextList = list;
		LevelUpSuccessEffectData data = levelUpSuccessEffectData;
		RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data);
	}

	public void ShowOuterSkillNodeLevelUpSuccessView(int skillNodeId, int roleDataId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId).Value;
		int skillId = value.SkillId;
		int upgradeSkillIdIfUpgraded = RoleModel.Instance.GetUpgradeSkillIdIfUpgraded(skillId, roleDataId);
		int skillId2 = ((upgradeSkillIdIfUpgraded > 0) ? upgradeSkillIdIfUpgraded : skillId);
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId2);
		LevelUpSuccessEffectData levelUpSuccessEffectData = new LevelUpSuccessEffectData
		{
			Title = "Text_ResonanceUnlockSuccess_Text"
		};
		List<SingleText> list = new List<SingleText>();
		SingleText singleText = new SingleText();
		Skill value2 = skillConfigById.Value;
		singleText.TextId = value2.SkillDescribe;
		value2 = skillConfigById.Value;
		singleText.Params = value2.SkillDetailNum();
		list.Add(singleText);
		levelUpSuccessEffectData.TextList = list;
		LevelUpSuccessEffectData data = levelUpSuccessEffectData;
		RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data);
	}

	public void ShowInnerSkillNodeLevelUpSuccessView(int skillNodeId, int lastLevel, int? targetLevel = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId).Value;
		int skillId = value.SkillId;
		Skill value2 = RoleSkillConfig.Instance.GetSkillConfigById(skillId).Value;
		int maxSkillLevel = value2.MaxSkillLevel;
		int num = targetLevel ?? (lastLevel + 1);
		List<OneSkillEffect> list2 = RoleModel.Instance.GetRoleSkillEffect(skillId, lastLevel)?.EffectDescList;
		List<OneSkillEffect> list3 = RoleModel.Instance.GetRoleSkillEffect(skillId, num)?.EffectDescList;
		if (list2 != null && list3 != null)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				OneSkillEffect effect = list2[i];
				OneSkillEffect effect2 = list3[i];
				string skillAttributeNameByOneSkillEffect = RoleModel.Instance.GetSkillAttributeNameByOneSkillEffect(effect);
				string skillAttributeDescriptionByOneSkillEffect = RoleModel.Instance.GetSkillAttributeDescriptionByOneSkillEffect(effect);
				string skillAttributeDescriptionByOneSkillEffect2 = RoleModel.Instance.GetSkillAttributeDescriptionByOneSkillEffect(effect2);
				if (skillAttributeDescriptionByOneSkillEffect != skillAttributeDescriptionByOneSkillEffect2)
				{
					AttributeInfo item = new AttributeInfo
					{
						Name = skillAttributeNameByOneSkillEffect,
						ShowArrow = true,
						PreText = skillAttributeDescriptionByOneSkillEffect,
						CurText = skillAttributeDescriptionByOneSkillEffect2
					};
					list.Add(item);
				}
			}
		}
		bool value3 = num == maxSkillLevel;
		LevelUpSuccessAttributeData data = new LevelUpSuccessAttributeData
		{
			LevelInfo = new LevelInfo
			{
				PreUpgradeLv = lastLevel,
				UpgradeLv = num,
				FormatStringId = "Text_LevelShow_Text",
				IsMaxLevel = value3
			},
			WiderScrollView = true,
			AttributeInfo = list
		};
		RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
	}

	[AsyncStateMachine(typeof(_003CRobotRolePropRequest_003Ed__59))]
	public UniTask RobotRolePropRequest(int[] idList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRobotRolePropRequest_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.idList = idList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRobotRolePropRequest_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RoleSkinChangeRequest(int roleId, int skinId, bool signatureWeapon, Action<int, bool> roleSkinChangeCallBack)
	{
		RoleSkinChangeRequest val = RoleSkinChangeRequest.Create();
		val.RoleId = roleId;
		val.SkinId = skinId;
		val.SignatureWeapon = signatureWeapon;
		Net.Instance.Call((ERequestMessageId)15511, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoleSkinChangeResponse val2 = (RoleSkinChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)16387);
				}
				else
				{
					if (signatureWeapon)
					{
						RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(skinId);
						WeaponSkinModel.Instance.UpdateWeaponSkinData(roleId, roleSkinData.GetSuitWeaponSkinId());
					}
					RoleModel.Instance.UpdateRoleSkinInfo(roleId, skinId);
					ScrollingTipsController.Instance.ShowTipsById("RoleSkinReplaceTip");
					roleSkinChangeCallBack(skinId, signatureWeapon);
					EventSystem.Instance.Emit(EEventName.OnRoleSkinChange, roleId);
				}
			}
		}), 0);
	}

	private void OnRoleSkinChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinChangeNotify val = (RoleSkinChangeNotify)msg;
		int roleId = val.RoleId;
		int skinId = val.SkinId;
		RoleModel.Instance.UpdateRoleSkinInfo(roleId, skinId);
		EventSystem.Instance.Emit(EEventName.OnRoleSkinChange, roleId);
	}

	public void RoleOperateSelfBgmRequest(int roleId, bool enabled, Action successCallback = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		RoleOperateSelfBgmRequest val = new RoleOperateSelfBgmRequest();
		val.RoleId = roleId;
		val.IsOpen = enabled;
		Net.Instance.Call((ERequestMessageId)29441, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoleOperateSelfBgmResponse val2 = (RoleOperateSelfBgmResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)19750);
				}
				else
				{
					RoleModel.Instance.UpdateRoleBackgroundMusicEnabled(roleId, enabled);
					EventSystem.Instance.Emit(EEventName.OnRoleBackgroundMusicEnabledChanged, roleId, enabled);
					successCallback?.Invoke();
				}
			}
		}), 0);
	}

	private void UpdateRoleSkillBranch(int roleId, int skillBranch, bool notify = true)
	{
		RoleModel.Instance.SetRoleBranch(roleId, skillBranch);
		RoleModel.Instance.AddRoleSkillBranchChangeRequestRecord(roleId);
		if (notify)
		{
			EventSystem.Instance.Emit(EEventName.OnRoleSkillBranchChanged, roleId);
		}
	}

	public void RequestRoleSkillBranchModify(int roleId, int skillBranch)
	{
		RoleSkillBranchModifyRequest val = RoleSkillBranchModifyRequest.Create();
		val.RoleId = roleId;
		val.SkillBranch = skillBranch;
		Net.Instance.Call((ERequestMessageId)18270, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			RoleSkillBranchModifyResponse val2 = (RoleSkillBranchModifyResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20001);
			}
			else
			{
				UpdateRoleSkillBranch(roleId, skillBranch);
				SkillBranch value = RoleConfig.Instance.GetSkillBranchConfigById(skillBranch).Value;
				TableTextArgNew tableTextArgNew = new TableTextArgNew(value.Name);
				ScrollingTipsController.Instance.ShowTipsByTextId(RoleConfig.Instance.GetSkillBranchSwitchSuccessKey(), tableTextArgNew);
				if (RoleModel.Instance.IsInGamePlayRoleEdit)
				{
					ModifyRoleSkillBranchInCurrentGamePlay(roleId, skillBranch, needTips: false);
				}
				if (InstanceDungeonModel.Instance.GetMatchTeamInfo() != null)
				{
					List<int> item = BattleTeamModel.Instance.OwnRoleConfigIdList.Item1;
					UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.MatchChangeRoleRequest(item));
				}
			}
		}), 0);
	}

	public void SynRoleSkillBranchNormalToGamePlay(int roleId, ESkillBranchCacheType type)
	{
		RoleModel instance = RoleModel.Instance;
		int roleCurrentBranchId = instance.GetRoleCurrentBranchId(roleId);
		instance.SetRoleSkillBranchGamePlayCache(roleId, roleCurrentBranchId, type);
	}

	public void ModifyRoleSkillBranchInCurrentGamePlay(int roleId, int skillBranch, bool needTips = true)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		RoleModel.Instance.SetRoleSkillBranchGamePlayCache(roleId, skillBranch, RoleModel.Instance.RoleSkillBranchCacheType);
		if (needTips)
		{
			SkillBranch value = RoleConfig.Instance.GetSkillBranchConfigById(skillBranch).Value;
			TableTextArgNew tableTextArgNew = new TableTextArgNew(value.Name);
			ScrollingTipsController.Instance.ShowTipsByTextId("SkillBranch_Change_Temporary_Text", tableTextArgNew);
		}
		EventSystem.Instance.Emit(EEventName.OnRoleSkillBranchInGamePlayChanged, roleId);
	}

	private void OnOrnamentInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OrnamentInfo ornamentInfo = ((OrnamentInfoNotify)msg).OrnamentInfo;
		if (ornamentInfo != null)
		{
			RepeatedField<int> unlockOrnamentIds = ornamentInfo.UnlockOrnamentIds;
			RepeatedField<OrnamentDressInfo> ornamentDressInfos = ornamentInfo.OrnamentDressInfos;
			RepeatedField<int> redPointOrnamentIds = ornamentInfo.RedPointOrnamentIds;
			int[] array = new int[unlockOrnamentIds.Count];
			unlockOrnamentIds.CopyTo(array, 0);
			RoleOrnamentModel.Instance.UpdateOwnOrnament(array);
			RoleOrnamentModel.Instance.UpdateWearOrnament((IEnumerable<OrnamentDressInfo>)ornamentDressInfos);
			int[] array2 = new int[redPointOrnamentIds.Count];
			redPointOrnamentIds.CopyTo(array2, 0);
			RoleOrnamentModel.Instance.UpdateNewlyAddedOrnament(array2);
			if (RoleOrnamentModel.Instance.GetIsCommonItemFinished())
			{
				int[] array3 = new int[unlockOrnamentIds.Count];
				unlockOrnamentIds.CopyTo(array3, 0);
				InventoryController.Instance.InitOrnamentItemData(array3);
			}
			else
			{
				int[] array4 = new int[unlockOrnamentIds.Count];
				unlockOrnamentIds.CopyTo(array4, 0);
				RoleOrnamentModel.Instance.SetPendingOrnamentIdsForInit(array4);
			}
		}
	}

	private void OnOrnamentUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> unlockOrnamentIds = ((OrnamentUnlockNotify)msg).UnlockOrnamentIds;
		if (RoleOrnamentModel.Instance.GetIsCommonItemFinished())
		{
			int[] array = new int[unlockOrnamentIds.Count];
			unlockOrnamentIds.CopyTo(array, 0);
			ProcessOrnamentUnlock(array);
		}
		else
		{
			int[] array2 = new int[unlockOrnamentIds.Count];
			unlockOrnamentIds.CopyTo(array2, 0);
			RoleOrnamentModel.Instance.AddPendingOrnamentUnlockBatch(array2);
		}
	}

	private static void ProcessOrnamentUnlock(int[] ids)
	{
		RoleOrnamentModel.Instance.UpdateOwnOrnament(ids);
		List<TItem> list = new List<TItem>();
		foreach (int num in ids)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(num, 0);
			list.Add(new TItem(itemData, 1));
			EventSystem.Instance.Emit(EEventName.OnOrnamentUnlock, num);
			RoleOrnamentModel.Instance.SetOrnamentNewlyAcquired(num, value: true);
		}
		InventoryController.Instance.AddOrnamentItemData(ids);
		EventSystem.Instance.Emit(EEventName.OnAddOrnamentItemList, list.ToArray());
	}

	private void OnOrnamentDressInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<OrnamentDressInfo> ornamentDressInfos = ((OrnamentDressInfoUpdateNotify)msg).OrnamentDressInfos;
		RoleOrnamentModel.Instance.UpdateWearOrnament((IEnumerable<OrnamentDressInfo>)ornamentDressInfos);
		EventSystem.Instance.Emit(EEventName.OnOrnamentChange);
	}

	private void OnEntityDressOrnamentChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityDressOrnamentChangeNotify val = (EntityDressOrnamentChangeNotify)msg;
		long creatureDataId = MathUtils.Instance.LongToNumber(val.EntityId);
		EntityHandle? entity = CreatureModel.Instance.GetEntity(creatureDataId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterOutlookComponent>() : null);
		}
		((CharacterOutlookComponent)obj)?.OnEntityDressOrnamentChangeNotify(val);
	}

	public void RequestChangeOrnamentRequest(int roleSkinId, int ornamentId, bool isDress)
	{
		int normalizedOrnamentSkinId = RoleOrnamentModel.Instance.GetNormalizedOrnamentSkinId(roleSkinId);
		ChangeOrnamentRequest val = ChangeOrnamentRequest.Create();
		val.RoleSkinId = normalizedOrnamentSkinId;
		val.OrnamentId = ornamentId;
		val.IsDress = isDress;
		Net.Instance.Call((ERequestMessageId)25185, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ChangeOrnamentResponse val2 = (ChangeOrnamentResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21483);
			}
			else
			{
				string textId = (isDress ? "OrnamentUiText_05" : "OrnamentUiText_06");
				ScrollingTipsController.Instance.ShowTipsByTextId(textId);
			}
		}), 0);
	}

	public bool CheckCanWearOrnamentAndShowTip()
	{
		BaseTagComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInFight_Text");
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常游泳"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInSwimming_Text");
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInClimbing_Text");
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionMidair_Text");
			return false;
		}
		return true;
	}

	public void OpenOrnamentPreviewView(int ornamentId, int? skinId)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.RoleOrnamentShowView))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("OrnamentUiText_08");
			return;
		}
		RoleOrnamentShowViewParams param = new RoleOrnamentShowViewParams
		{
			OrnamentId = ornamentId,
			SkinId = skinId
		};
		UiManager.Instance.OpenView(EUiViewName.RoleOrnamentShowView, param);
	}

	public void SkipToRoleOrnamentViewByItemId(int itemId, bool skipCameraBlend = true)
	{
		if (!RoleConfig.Instance.GetOrnamentConfig(itemId).HasValue)
		{
			return;
		}
		int[] roleSkinIds = RoleOrnamentModel.Instance.GetRoleOrnamentData(itemId).GetRoleSkinIds();
		int? skinId = null;
		int? num = null;
		int[] array = roleSkinIds;
		foreach (int num2 in array)
		{
			int roleId = RoleSkinModel.Instance.GetRoleSkinData(num2).GetRoleId();
			if (!RoleModel.Instance.IsMainRole(roleId) || roleId == RoleModel.Instance.GetCurSelectMainRoleId())
			{
				RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(roleId);
				if (roleInstanceById != null && num2 == roleInstanceById.GetRoleSkinId())
				{
					skinId = num2;
					num = roleId;
					break;
				}
			}
		}
		if (!num.HasValue || !skinId.HasValue || !RoleModel.Instance.IsRoleOwned(num.Value))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ConfirmBox_233_Content");
		}
		else
		{
			OpenRoleOrnamentView(num.Value, skinId, itemId, null, skipCameraBlend);
		}
	}

	public void OpenRoleOrnamentView(int roleId, int? skinId = null, int? ornamentId = null, TOpenViewCallBack? finishCallback = null, bool? skipCameraBlend = null)
	{
		WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(roleId);
		if (weaponDataByRoleDataId is WeaponInstance)
		{
			ISkinViewData param = new SkinViewData
			{
				RoleId = roleId,
				TabViewName = EUiTabViewName.RoleOrnamentTabView,
				WeaponId = ((WeaponInstance)weaponDataByRoleDataId).GetIncId().Value,
				NeedLoadRole = true,
				OrnamentSkinId = skinId,
				OrnamentId = ornamentId,
				SkipOrnamentCameraBlend = skipCameraBlend
			};
			UiManager.Instance.OpenView(EUiViewName.SkinRootView, param, finishCallback);
		}
	}

	private void OnRoleUpdateDevelopTargetNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleUpdateDevelopTargetNotify val = (RoleUpdateDevelopTargetNotify)msg;
		RoleDevelopModel.Instance.SelectPlanId = val.PlanId;
		RoleDevelopModel.Instance.SelectFirstVisionMonsterId = val.FirstPhantomId;
		int roleId = val.RoleId;
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		if (roleId != 0 && devTargetRoleId != roleId)
		{
			RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
			if (roleDevelopData != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RoleProject_Tips14", roleDevelopData.GetDevelopRoleData().GetName());
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RoleProject_Tips11");
			}
		}
		else if (roleId == 0 && devTargetRoleId != 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleProject_Tips15");
		}
		RoleDevelopModel.Instance.UpdateDevTargetRoleId(roleId);
		EventSystem.Instance.Emit(EEventName.RoleDevTargetRoleIdChange);
	}

	private void OnRoleDevelopConfigUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopConfigs configs = ((RoleDevelopConfigUpdateNotify)msg).Configs;
		if (configs == null)
		{
			Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "RoleDevelopConfigUpdateNotify Configs为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			RoleDevelopModel.Instance.UpdateRoleDevConfig(configs);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestRoleDevelopConfig_003Ed__79))]
	public UniTask RequestRoleDevelopConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRoleDevelopConfig_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRoleDevelopConfig_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRoleDevelopDependentData_003Ed__80))]
	public UniTask RequestRoleDevelopDependentData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRoleDevelopDependentData_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRoleDevelopDependentData_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTeamRecommendData_003Ed__81))]
	public UniTask RequestTeamRecommendData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTeamRecommendData_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTeamRecommendData_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestRoleDevelopVisionRecommendData()
	{
		foreach (RoleDevelopData normalRoleDevelopDatum in RoleDevelopModel.Instance.GetNormalRoleDevelopData())
		{
			int id = normalRoleDevelopDatum.GetId();
			VisionRecommendController.Instance.RequestRoleVisionRecommendData(id);
			VisionRecommendController.Instance.RequestRoleVisionRecommendAttr(id);
		}
	}

	public void RequestUpdateDevelopTarget(int roleId, ERoleDevelopUpdateTargetSource source, int? fetterGroupId = null, int? firstPhantomId = null)
	{
		RoleUpdateDevelopTargetRequest val = RoleUpdateDevelopTargetRequest.Create();
		val.RoleId = roleId;
		val.Source = (int)source;
		val.PlanId = fetterGroupId.GetValueOrDefault();
		val.FirstPhantomId = firstPhantomId.GetValueOrDefault();
		int roleId2 = ((roleId != 0) ? roleId : RoleDevelopModel.Instance.DevTargetRoleId);
		val.Core = (RoleDevelopUtil.IsKeyPropertyReached(roleId2) ? 1 : 0);
		Net.Instance.Call((ERequestMessageId)22269, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			RoleUpdateDevelopTargetResponse val2 = (RoleUpdateDevelopTargetResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)292, (ELogAuthor)89, "RoleUpdateDevelopTarget请求无响应", new ReadOnlySpan<(string, object)>(("response", (object)val2)));
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22269);
			}
		}), 0);
	}

	public static void OpenRoleDevelopView(int? roleId)
	{
		RoleDevelopRootViewData roleDevelopRootViewData = new RoleDevelopRootViewData();
		roleDevelopRootViewData.RoleId = roleId;
		UiManager.Instance.OpenView(EUiViewName.RoleDevelopRootView, roleDevelopRootViewData);
	}

	public static void OpenRoleDevelopSelectTargetView(ERoleDevelopUpdateTargetSource source, int? roleId = null)
	{
		RoleDevelopSelectTargetViewData roleDevelopSelectTargetViewData = new RoleDevelopSelectTargetViewData();
		roleDevelopSelectTargetViewData.RoleId = roleId;
		roleDevelopSelectTargetViewData.Source = source;
		UiManager.Instance.OpenView(EUiViewName.RoleDevelopSelectTargetView, roleDevelopSelectTargetViewData);
	}

	public void LogRoleDevelopClick(int roleId, ERoleDevelopCategoryType mainPage, ERoleDevelopLogSubPage subPage, ERoleDevelopLogItemState? itemState = null)
	{
		PushRoleDevLog(roleId, mainPage, (int)subPage, itemState);
	}

	public void LogRoleDevelopSwitchPage(int roleId, ERoleDevelopCategoryType mainPage)
	{
		PushRoleDevLog(roleId, mainPage, 0, null);
	}

	private void PushRoleDevLog(int roleId, ERoleDevelopCategoryType mainPage, int subPage, ERoleDevelopLogItemState? itemState)
	{
		RoleDevLogEvent roleDevLogEvent = new RoleDevLogEvent();
		roleDevLogEvent.i_role_id = roleId;
		roleDevLogEvent.i_role_type = (RoleModel.Instance.IsRoleOwned(roleId) ? 1 : 0);
		roleDevLogEvent.i_main_page = (int)mainPage;
		roleDevLogEvent.i_sub_page = subPage;
		roleDevLogEvent.i_type = (int)(itemState.HasValue ? itemState.Value : ERoleDevelopLogItemState.Normal);
		roleDevLogEvent.i_status = GetRoleDevelopLogStatus(RoleDevelopUtil.GetCategoryHintType(roleId, mainPage));
		roleDevLogEvent.i_core = (RoleDevelopUtil.IsKeyPropertyReached(roleId) ? 1 : 0);
		LogController.Instance.LogRoleDevPush(roleDevLogEvent);
	}

	private static int GetRoleDevelopLogStatus(ERoleDevelopCategoryHintType hintType)
	{
		return hintType switch
		{
			ERoleDevelopCategoryHintType.Finish => 1, 
			ERoleDevelopCategoryHintType.CanImprove => 2, 
			ERoleDevelopCategoryHintType.Upgrade => 3, 
			_ => 0, 
		};
	}

	public void LogRoleDevelopSkillRecommendClick(int roleId, bool isActive)
	{
		RoleDevelopSkillRecommendClickLogEvent roleDevelopSkillRecommendClickLogEvent = new RoleDevelopSkillRecommendClickLogEvent();
		roleDevelopSkillRecommendClickLogEvent.i_role_id = roleId;
		roleDevelopSkillRecommendClickLogEvent.i_operation = (isActive ? 1 : 0);
		LogReportController.Instance.LogReport(roleDevelopSkillRecommendClickLogEvent);
	}

	public bool CanOpenRoleDevelopView(EUiViewName viewName, object arg = null)
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.RoleDev))
		{
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CRequestPlayerVoiceLanguage_003Ed__92))]
	public UniTask<bool> RequestPlayerVoiceLanguage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPlayerVoiceLanguage_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPlayerVoiceLanguage_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestPlayerRoleVoiceSet_003Ed__93))]
	public UniTask<bool> RequestPlayerRoleVoiceSet(List<RoleVoiceSetting> roleList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPlayerRoleVoiceSet_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.roleList = roleList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPlayerRoleVoiceSet_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static RoleController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
