using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleElementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ERoleElementViewDefine
	{
		CaptionItem,
		SwitchButton,
		ElementIconTexture,
		ElementNameText,
		DraggablePanel,
		ElementItemContainer,
		ElementItem1,
		ElementItem2,
		ElementItem3,
		ElementItem4,
		ElementItem5,
		ElementItem6,
		AttachItem,
		MainLineItem,
		LineNiagara
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass60_0
	{
		public string colorHex;

		public RoleElementView _003C_003E4__this;

		public bool isNeedSetIcon;

		public UTexture texObj;

		public USceneComponent parentComponent;

		public Nullable socketName;

		public CustomPromise<int> cPromise;

		internal void _003CCreateRoleElementEffect_003Eb__0(ELoadEffectResult result, int handle)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			if (result != ELoadEffectResult.Fail)
			{
				if (!string.IsNullOrEmpty(colorHex))
				{
					FColor val = FColor.FromHex(colorHex);
					FLinearColor lColor = FLinearColor.FromSRGBColor(ref val);
					_003C_003E4__this.UpdetaColorAndIcon(handle, lColor, isNeedSetIcon, texObj);
				}
				if (parentComponent != null && socketName.HasValue)
				{
					EffectSystem.Instance.GetEffectActor(handle).K2_AttachToComponent(parentComponent, socketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
				}
				cPromise.SetResult(handle);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRoleElementEffect_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public string colorHex;

		public RoleElementView _003C_003E4__this;

		public USceneComponent parentComponent;

		public Nullable socketName;

		public string iconPath;

		private _003C_003Ec__DisplayClass60_0 _003C_003E8__1;

		public string effectPathKey;

		public Nullable relativeTransform;

		private Awaiter<UTexture> _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int result2;
			try
			{
				Awaiter<int> val;
				Awaiter<UTexture> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0204;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass60_0();
					_003C_003E8__1.colorHex = colorHex;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.parentComponent = parentComponent;
					_003C_003E8__1.socketName = socketName;
					_003C_003E8__1.isNeedSetIcon = false;
					_003C_003E8__1.texObj = null;
					_003C_003E8__1.cPromise = new CustomPromise<int>();
					if (string.IsNullOrEmpty(iconPath))
					{
						goto IL_0122;
					}
					val2 = new LoadAsyncPromise<UTexture>(iconPath, (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CCreateRoleElementEffect_003Ed__60>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UTexture result = val2.GetResult();
				_003C_003E8__1.texObj = result;
				_003C_003E8__1.isNeedSetIcon = true;
				goto IL_0122;
				IL_0204:
				result2 = val.GetResult();
				goto end_IL_0007;
				IL_0122:
				string effectPath = EffectUtil.GetEffectPath(effectPathKey);
				EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(relativeTransform ?? MathUtils.Instance.DefaultTransformDouble), effectPath, "[RoleAnimStateEffectManager.PlayEffect]", new EffectContext(null, (UObject?)(object)_003C_003E8__1.parentComponent), EEffectType.UiScene3D, null, (ELoadEffectResult eLoadEffectResult, int handle) =>
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Unknown result type (might be due to invalid IL or missing references)
					if (eLoadEffectResult != ELoadEffectResult.Fail)
					{
						if (!string.IsNullOrEmpty(_003C_003E8__1.colorHex))
						{
							FColor val3 = FColor.FromHex(_003C_003E8__1.colorHex);
							FLinearColor lColor = FLinearColor.FromSRGBColor(ref val3);
							_003C_003E8__1._003C_003E4__this.UpdetaColorAndIcon(handle, lColor, _003C_003E8__1.isNeedSetIcon, _003C_003E8__1.texObj);
						}
						if (_003C_003E8__1.parentComponent != null && _003C_003E8__1.socketName.HasValue)
						{
							EffectSystem.Instance.GetEffectActor(handle).K2_AttachToComponent(_003C_003E8__1.parentComponent, _003C_003E8__1.socketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
						}
						_003C_003E8__1.cPromise.SetResult(handle);
					}
				}, null, prepare: false, forceCreateActor: true);
				val = _003C_003E8__1.cPromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCreateRoleElementEffect_003Ed__60>(ref val, ref this);
					return;
				}
				goto IL_0204;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CEnsureDissipateEffectAsync_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleElementView _003C_003E4__this;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleElementView roleElementView = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				if (roleElementView.IsEffectAssetReady && !roleElementView.IsDissipateEffectSpawning && roleElementView.RoleSwitchDissipateHandEffectHandle == 0)
				{
					UiModelActorComponent uiModelActorComponent = roleElementView.SceneRoleActor?.Model?.CheckGetComponent<UiModelActorComponent>();
					if (uiModelActorComponent != null)
					{
						roleElementView.IsDissipateEffectSpawning = true;
						Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(roleElementView.DissipateElementId);
						USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
						Nullable socketName = CharacterNameDefines.Instance.ELEMENT_EFFECT_SOCKET_NAME;
						Nullable relativeTransform = roleElementView.GetPreviewEffectTransform();
						object colorHex;
						ElementInfo valueOrDefault;
						if (!elementInfo.HasValue)
						{
							colorHex = null;
						}
						else
						{
							valueOrDefault = elementInfo.GetValueOrDefault();
							colorHex = valueOrDefault.ElementEffectColor;
						}
						object iconPath;
						if (!elementInfo.HasValue)
						{
							iconPath = null;
						}
						else
						{
							valueOrDefault = elementInfo.GetValueOrDefault();
							iconPath = valueOrDefault.Icon3;
						}
						val = roleElementView.CreateRoleElementEffect("AttributePreviewDissipateHandEffect", (USceneComponent?)(object)mainMeshComponent, socketName, relativeTransform, (string?)colorHex, (string?)iconPath).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CEnsureDissipateEffectAsync_003Ed__66>(ref val, ref this);
							return;
						}
						goto IL_0128;
					}
				}
				goto end_IL_000e;
				IL_0128:
				int result = val.GetResult();
				roleElementView.IsDissipateEffectSpawning = false;
				if (roleElementView.IsDestroyOrDestroying)
				{
					roleElementView.StopEffectHandle(result);
				}
				else
				{
					roleElementView.RoleSwitchDissipateHandEffectHandle = result;
					roleElementView.SetDissipateEffectHidden(roleElementView.IsDissipateEffectHidden);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsurePreviewEffectsAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleElementView _003C_003E4__this;

		private int _003ChandHandle_003E5__2;

		private int _003CbackHandle_003E5__3;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleElementView roleElementView = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0143;
				}
				if (num == 1)
				{
					goto IL_015c;
				}
				if (roleElementView.IsEffectAssetReady && !roleElementView.IsPreviewEffectSpawning && roleElementView.RoleSwitchPreviewHandEffectHandle == 0)
				{
					UiModelActorComponent uiModelActorComponent = roleElementView.SceneRoleActor?.Model?.CheckGetComponent<UiModelActorComponent>();
					if (uiModelActorComponent != null)
					{
						roleElementView.IsPreviewEffectSpawning = true;
						if (roleElementView.PreviewElementId == 0)
						{
							roleElementView.PreviewElementId = roleElementView.GetCurRoleElementId();
						}
						Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(roleElementView.PreviewElementId);
						USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
						Nullable socketName = CharacterNameDefines.Instance.ELEMENT_EFFECT_SOCKET_NAME;
						Nullable relativeTransform = roleElementView.GetPreviewEffectTransform();
						object colorHex;
						ElementInfo valueOrDefault;
						if (!elementInfo.HasValue)
						{
							colorHex = null;
						}
						else
						{
							valueOrDefault = elementInfo.GetValueOrDefault();
							colorHex = valueOrDefault.ElementEffectColor;
						}
						object iconPath;
						if (!elementInfo.HasValue)
						{
							iconPath = null;
						}
						else
						{
							valueOrDefault = elementInfo.GetValueOrDefault();
							iconPath = valueOrDefault.Icon3;
						}
						val = roleElementView.CreateRoleElementEffect("AttributePreviewHandEffect", (USceneComponent?)(object)mainMeshComponent, socketName, relativeTransform, (string?)colorHex, (string?)iconPath).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CEnsurePreviewEffectsAsync_003Ed__65>(ref val, ref this);
							return;
						}
						goto IL_0143;
					}
				}
				goto end_IL_000e;
				IL_015c:
				int result;
				try
				{
					if (num != 1)
					{
						AActor actorByTag = UiSceneManager.Instance.GetActorByTag(ConfigCommonParamById.GetStringConfig("RoleElementPreviewEffectCase"));
						val = roleElementView.CreateRoleElementEffect("AttributePreviewBodyEffect", null, null, actorByTag.D_GetTransform()).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CEnsurePreviewEffectsAsync_003Ed__65>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
					_003CbackHandle_003E5__3 = result;
				}
				catch (Exception)
				{
					Log.Instance.Error((ELogModule)63, (ELogAuthor)98, "给角色属性切换预览特效寻找坐标参考case点失败，中断后续流程", default(ReadOnlySpan<(string, object)>));
				}
				roleElementView.IsPreviewEffectSpawning = false;
				if (roleElementView.IsDestroyOrDestroying)
				{
					roleElementView.StopEffectHandle(_003ChandHandle_003E5__2);
					roleElementView.StopEffectHandle(_003CbackHandle_003E5__3);
				}
				else
				{
					roleElementView.RoleSwitchPreviewHandEffectHandle = _003ChandHandle_003E5__2;
					roleElementView.RoleSwitchPreviewBackEffectHandle = _003CbackHandle_003E5__3;
					roleElementView.SetPreviewEffectHidden(roleElementView.IsPreviewEffectHidden);
				}
				goto end_IL_000e;
				IL_0143:
				result = val.GetResult();
				_003ChandHandle_003E5__2 = result;
				_003CbackHandle_003E5__3 = 0;
				goto IL_015c;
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleElementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleElementView roleElementView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				roleElementView.RoleViewAgent = roleElementView.OpenParam as RoleViewAgent;
				UniTask val2;
				if (roleElementView.RoleViewAgent != null)
				{
					roleElementView.SceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
					roleElementView.InitCaptionItem();
					val2 = roleElementView.RefreshAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleElementView")));
				goto end_IL_000e;
				IL_012d:
				val.GetResult();
				roleElementView.InitDragger();
				roleElementView.AttachDefaultRole();
				RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.RoleElement);
				goto end_IL_000e;
				IL_00d1:
				val.GetResult();
				val2 = roleElementView.PreloadEffectsAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_012d;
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
	private struct _003CPreloadEffectsAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleElementView _003C_003E4__this;

		private Awaiter<UEffectModelBase[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleElementView roleElementView = _003C_003E4__this;
			try
			{
				Awaiter<UEffectModelBase[]> val;
				if (num != 0)
				{
					List<UniTask<UEffectModelBase>> list = new List<UniTask<UEffectModelBase>>();
					string[] rOLE_ELEMENT_PRELOAD_EFFECT_KEYS = RoleDefine.ROLE_ELEMENT_PRELOAD_EFFECT_KEYS;
					for (int i = 0; i < rOLE_ELEMENT_PRELOAD_EFFECT_KEYS.Length; i++)
					{
						string effectPath = EffectUtil.GetEffectPath(rOLE_ELEMENT_PRELOAD_EFFECT_KEYS[i]);
						if (!string.IsNullOrEmpty(effectPath))
						{
							list.Add(new LoadAsyncPromise<UEffectModelBase>(effectPath, (EResourceLoadPriority)100).Promise);
						}
					}
					val = UniTask.WhenAll<UEffectModelBase>((IEnumerable<UniTask<UEffectModelBase>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UEffectModelBase[]>, _003CPreloadEffectsAsync_003Ed__64>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UEffectModelBase[] result = val.GetResult();
				if (!roleElementView.IsDestroyOrDestroying)
				{
					UEffectModelBase[] array = result;
					foreach (UEffectModelBase val2 in array)
					{
						if (val2 != null && ((UnrealObject)val2).IsValid())
						{
							roleElementView.PreloadedEffectAssets.Add(val2);
						}
					}
					roleElementView.IsEffectAssetReady = true;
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
	private struct _003CRefreshAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleElementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleElementView roleElementView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int sex = WorldLevelModel.Instance.Sex;
					IReadOnlyList<MainRoleConfig> mainRoleByGender = RoleConfig.Instance.GetMainRoleByGender((LoginDefine.ELoginSex)sex);
					int count = mainRoleByGender.Count;
					List<MainRoleConfig> list = new List<MainRoleConfig>();
					for (int i = 0; i < count; i++)
					{
						MainRoleConfig item = mainRoleByGender[i];
						if (MainRoleController.Instance.IsCanChangeRole(item.Id))
						{
							list.Add(item);
						}
					}
					roleElementView.DataList = list;
					UniTask val = roleElementView.RefreshElementItemsAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__35>(ref val2, ref this);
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
	private struct _003CRefreshElementItemsAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleElementView _003C_003E4__this;

		private int _003Ci_003E5__2;

		private RoleElementItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleElementView roleElementView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ci_003E5__2 = 0;
					goto IL_0182;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0135;
				IL_0170:
				_003Ci_003E5__2++;
				goto IL_0182;
				IL_0135:
				val.GetResult();
				roleElementView.ElementItems.Add(_003Citem_003E5__3);
				goto IL_014d;
				IL_0182:
				if (_003Ci_003E5__2 < 6)
				{
					UUIItem item = roleElementView.GetItem(roleElementView.GetElementItemDefine(_003Ci_003E5__2));
					if (item != null)
					{
						bool flag = _003Ci_003E5__2 < roleElementView.DataList.Count;
						item.SetUIActive(flag);
						if (flag)
						{
							if (_003Ci_003E5__2 < roleElementView.ElementItems.Count)
							{
								_003Citem_003E5__3 = roleElementView.ElementItems[_003Ci_003E5__2];
								goto IL_014d;
							}
							_003Citem_003E5__3 = new RoleElementItem();
							_003Citem_003E5__3.SetRoleViewAgent(roleElementView.RoleViewAgent);
							_003Citem_003E5__3.SetIndex(_003Ci_003E5__2);
							_003Citem_003E5__3.OnClickAttach = roleElementView.AttachElementByIndex;
							UniTask val2 = _003Citem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshElementItemsAsync_003Ed__36>(ref val, ref this);
								return;
							}
							goto IL_0135;
						}
					}
					goto IL_0170;
				}
				goto end_IL_000e;
				IL_014d:
				_003Citem_003E5__3.Update(roleElementView.DataList[_003Ci_003E5__2]);
				_003Citem_003E5__3 = null;
				goto IL_0170;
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

	private const int ELEMENT_ITEM_COUNT = 6;

	private List<MainRoleConfig>? DataList;

	private readonly List<RoleElementItem> ElementItems = new List<RoleElementItem>();

	private RoleElementDragger? Dragger;

	private PopupCaptionItem? CaptionItem;

	private int CurSelectRoleId;

	private int LastPreviewRoleId;

	private bool IsFirstSnap = true;

	private RoleViewAgent? RoleViewAgent;

	private int RoleSwitchPreviewHandEffectHandle;

	private int RoleSwitchPreviewBackEffectHandle;

	private int RoleSwitchDissipateHandEffectHandle;

	private readonly List<UEffectModelBase> PreloadedEffectAssets = new List<UEffectModelBase>();

	private bool IsEffectAssetReady;

	private bool IsPreviewEffectSpawning;

	private bool IsDissipateEffectSpawning;

	private bool IsPreviewEffectHidden = true;

	private bool IsDissipateEffectHidden = true;

	private int PreviewElementId;

	private int DissipateElementId;

	private bool IsFirstPreviewShow = true;

	private bool IsPlayingChangeSuccessEffect;

	private TsUiSceneRoleActor? SceneRoleActor;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIDraggableComponent)),
			(5, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUINiagara))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickSwitch)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		UiViewSequence?.PlaySequencePurely("StartZ");
		UiViewSequence?.PauseSequence();
	}

	private void AttachDefaultRole()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (DataList == null || DataList.Count == 0)
		{
			return;
		}
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		int index = 0;
		for (int i = 0; i < DataList.Count; i++)
		{
			MainRoleConfig val = DataList[i];
			if (val.Id == curSelectRoleId)
			{
				index = i;
				break;
			}
		}
		Dragger?.AttachByIndex(index, animate: false);
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetTitleLocalText("FunctionCondition_10052_Title");
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
	}

	private int GetElementItemDefine(int index)
	{
		return 6 + index;
	}

	private void InitDragger()
	{
		UUIItem item = GetItem(12);
		UUIDraggableComponent draggable = GetDraggable(4);
		if (item == null || draggable == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)98, "拖拽组件或吸附点为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleElementView")));
			return;
		}
		UUIItem item2 = GetItem(5);
		if (item2 == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)98, "内容容器UUIItem为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleElementView")));
			return;
		}
		List<UUIItem> list = new List<UUIItem>();
		int num = Math.Min(6, DataList?.Count ?? 0);
		for (int i = 0; i < num; i++)
		{
			UUIItem item3 = GetItem(GetElementItemDefine(i));
			if (item3 != null)
			{
				list.Add(item3);
			}
		}
		Dragger = new RoleElementDragger(draggable, item2, item, list);
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("MainRoleElementChangeEaseDuration");
		if (floatConfig.HasValue)
		{
			Dragger.SetEaseDuration(floatConfig.Value);
		}
		float? floatConfig2 = ConfigCommonParamById.GetFloatConfig("MainRoleElementChangeAttachThreshold");
		if (floatConfig2.HasValue)
		{
			Dragger.SetAttachThreshold(floatConfig2.Value);
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("MainRoleElementItemChangeSpeed");
		if (intConfig.HasValue)
		{
			Dragger.SetChangeSpeed(intConfig.Value);
		}
		string stringConfig = ConfigCommonParamById.GetStringConfig("MainRoleElementItemCurvePath");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			Dragger.SetTrajectoryCurve(stringConfig);
		}
		string stringConfig2 = ConfigCommonParamById.GetStringConfig("MainRoleElementItemAlphaCurvePath");
		if (!string.IsNullOrEmpty(stringConfig2))
		{
			Dragger.SetAlphaCurve(stringConfig2);
		}
		string stringConfig3 = ConfigCommonParamById.GetStringConfig("MainRoleElementItemScaleCurvePath");
		if (!string.IsNullOrEmpty(stringConfig3))
		{
			Dragger.SetScaleCurve(stringConfig3);
		}
		Dragger.OnCurrentItemUndock = OnCurrentItemUndock;
		Dragger.OnCandidateEnter = OnCandidateEnter;
		Dragger.OnCandidateExit = OnCandidateExit;
		Dragger.OnSnapped = OnSnapped;
		Dragger.OnItemAlphaChange = OnItemAlphaChange;
		Dragger.CanNavigate = () => !IsPlayingChangeSuccessEffect;
	}

	private void SetAttachPointVisible(bool visible)
	{
		PlaySequence(visible ? "PointIn" : "PointOut");
	}

	private RoleElementItem? GetElementItem(int index)
	{
		if (index < 0 || index >= ElementItems.Count)
		{
			return null;
		}
		return ElementItems[index];
	}

	private void SetElementItemVisible(int index, bool visible)
	{
		if (index >= 0 && !(index >= DataList?.Count))
		{
			if (visible)
			{
				GetElementItem(index)?.PlayShow();
			}
			else
			{
				GetElementItem(index)?.PlayClose();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__35))]
	protected UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshElementItemsAsync_003Ed__36))]
	private UniTask RefreshElementItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshElementItemsAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshElementItemsAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCurrentItemUndock(int index)
	{
		SetElementItemVisible(index, visible: true);
		SetElementItemHighlight(index, isHighlight: false);
		DeactivateElementItem(index);
		SetAttachPointVisible(visible: true);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		PlaySceneExitEffect();
	}

	private void OnCandidateEnter(int index)
	{
		SetElementItemHighlight(index, isHighlight: true);
		ActivateElementItem(index);
		RefreshElementInfo(index);
	}

	private void OnCandidateExit(int index)
	{
		SetElementItemHighlight(index, isHighlight: false);
		DeactivateElementItem(index);
	}

	private void OnItemAlphaChange(int index, float alpha)
	{
		GetElementItem(index)?.SetIconBgAlpha(alpha);
	}

	private void OnSnapped(int index)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (DataList != null && index >= 0 && index < DataList.Count)
		{
			MainRoleConfig val = DataList[index];
			CurSelectRoleId = val.Id;
			SetElementItemVisible(index, visible: false);
			SetAttachPointVisible(visible: false);
			RefreshElementInfo(index);
			if (IsFirstSnap)
			{
				IsFirstSnap = false;
				LastPreviewRoleId = CurSelectRoleId;
			}
			else if (CurSelectRoleId != LastPreviewRoleId)
			{
				LastPreviewRoleId = CurSelectRoleId;
				ShowElementPreviewEffect();
				PlaySequence("Switch");
			}
			else
			{
				ShowPreviewEffectVisual();
			}
			RefreshButtonState();
		}
	}

	private void RefreshElementInfo(int index)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (DataList == null || index < 0 || index >= DataList.Count)
		{
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		MainRoleConfig val = DataList[index];
		Nullable roleConfig = instance.GetRoleConfig(val.Id);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo value = roleConfig.Value;
		int elementId = value.ElementId;
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(elementId);
		if (elementInfo.HasValue)
		{
			ElementInfo value2 = elementInfo.Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(3), value2.Name);
			SetTextureByPath(value2.Icon, GetTexture(2));
			UUIItem? item = GetItem(13);
			if (item != null)
			{
				item.SetColor(FColor.FromHex(value2.ElementChangeMainLineColor));
			}
			UUINiagara? uiNiagara = GetUiNiagara(14);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetColor(FColor.FromHex(value2.ElementChangeLineColor));
			}
		}
	}

	private void PlaySceneExitEffect()
	{
		HidePreviewEffectVisual();
		PlayDissipateHandEffect();
	}

	private void SetElementItemHighlight(int index, bool isHighlight)
	{
		for (int i = 0; i < ElementItems.Count; i++)
		{
			ElementItems[i].SetHighlight((i == index) & isHighlight);
		}
	}

	private void ActivateElementItem(int index)
	{
		GetElementItem(index)?.PlayActivate();
	}

	private void DeactivateElementItem(int index)
	{
		GetElementItem(index)?.PlayActivateOut();
	}

	public void AttachElementByIndex(int index)
	{
		Dragger?.AttachByIndex(index);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.ShowRoleElementChangePreviewEffect, OnShowRoleElementChangePreviewEffect);
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleSystemChangeRole);
	}

	private void RefreshButtonState()
	{
		bool flag = RoleViewAgent.GetCurSelectRoleId() == CurSelectRoleId || CurSelectRoleId == 0;
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!flag);
		}
	}

	protected override void OnBeforeHide()
	{
		RoleController.Instance.SetTriggerElementEnd(triggerElementEnd: false);
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(OnRoleSystemChangeRole));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ShowRoleElementChangePreviewEffect, (Delegate)new Action<bool>(OnShowRoleElementChangePreviewEffect));
	}

	protected override void OnBeforeDestroy()
	{
		Dragger?.Dispose();
		Dragger = null;
		HideElementPreviewEffect();
		IsEffectAssetReady = false;
		PreloadedEffectAssets.Clear();
	}

	protected void OnClickSwitch()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (((baseCharacter == null) ? ((bool?)null) : ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"])) == true)
		{
			ScrollingTipsController.Instance.ShowTipsByText(TextConfig.Instance.GetTextById("CanNotTransferInFight"));
		}
		else if (CurSelectRoleId != 0)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurSelectRoleId);
			if (roleConfig.HasValue)
			{
				MainRoleController instance = MainRoleController.Instance;
				RoleInfo value = roleConfig.Value;
				instance.SendRoleElementChangeRequest(value.ElementId);
			}
		}
	}

	private void OnRoleSystemChangeRole(int roleId)
	{
		MainRoleModel.Instance.MarkElementChanged();
		IsPlayingChangeSuccessEffect = true;
		UiLayer.Instance.SetShowMaskLayer("RoleElementView", show: true);
		RoleViewAgent.SetCurSelectRoleId(roleId);
		RoleViewAgent.CheckMainRoleToIdList(roleId);
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		(SceneRoleActor?.Model?.CheckGetComponent<UiRoleDataComponent>())?.SetRoleDataId(roleId, curSelectRoleData.GetRoleSkinId());
		RoleChangeShow(roleId);
		RefreshButtonState();
	}

	private void OnShowRoleElementChangePreviewEffect(bool isShow)
	{
		if (isShow)
		{
			ShowElementPreviewEffect();
			if (IsFirstPreviewShow)
			{
				IsFirstPreviewShow = false;
				UiViewSequence?.StopSequenceByKey("StartZ");
				PlaySequence("StartZ");
			}
		}
		else
		{
			HidePreviewEffectVisual();
		}
	}

	private void RoleChangeShowSuccess()
	{
		UiLayer.Instance.SetShowMaskLayer("RoleElementView", show: false);
		IsPlayingChangeSuccessEffect = false;
		ScrollingTipsController.Instance.ShowTipsById("ElementTransferSuccess");
	}

	private void ShowElementPreviewEffect()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPlayingChangeSuccessEffect)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurSelectRoleId);
			RoleInfo value = roleConfig.Value;
			ShowElementPreviewEffectById(value.ElementId);
		}
	}

	private void RoleChangeShow(int roleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		ElementInfoConfig instance = ElementInfoConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable elementInfo = instance.GetElementInfo(value.ElementId);
			if (!elementInfo.HasValue)
			{
				obj = null;
			}
			else
			{
				ElementInfo valueOrDefault = elementInfo.GetValueOrDefault();
				obj = valueOrDefault.AudioEvent;
			}
		}
		string text = (string)obj;
		if (text != null)
		{
			AudioSystem.Instance.PostEvent(text);
		}
		RoleController.Instance.SetTriggerElementEnd(triggerElementEnd: true);
		PlaySequence("CloseZ");
		int? roleElementSwitchDelayTime = RoleConfig.Instance.GetRoleElementSwitchDelayTime();
		ShowElementSuccessEffectById(value.ElementId);
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RoleChangeShowSuccess();
			PlaySequence("StartZ");
			RoleController.Instance.SetTriggerElementEnd(triggerElementEnd: false);
		}), (float)roleElementSwitchDelayTime.Value, (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003CCreateRoleElementEffect_003Ed__60))]
	private UniTask<int> CreateRoleElementEffect(string effectPathKey, USceneComponent? parentComponent, Nullable socketName, Nullable relativeTransform, string? colorHex = null, string? iconPath = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleElementEffect_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj.effectPathKey = effectPathKey;
		obj.parentComponent = parentComponent;
		obj.socketName = socketName;
		obj.relativeTransform = relativeTransform;
		obj.colorHex = colorHex;
		obj.iconPath = iconPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleElementEffect_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdetaColorAndIcon(int handle, FLinearColor lColor, bool isNeedSetIcon, UTexture texObj)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(handle);
		if (niagaraComponent.IsT2)
		{
			UNiagaraComponent asT = niagaraComponent.AsT2;
			UNiagaraSystem asset = asT.Asset;
			asT.SetAsset((UNiagaraSystem)null, true);
			asT.SetAsset(asset, true);
		}
		if (niagaraComponent.HasValue)
		{
			niagaraComponent.SetNiagaraVariableLinearColor("Color", in lColor);
			if (isNeedSetIcon)
			{
				niagaraComponent.SetKuroNiagaraEmitterCustomTexture("Icon", "Mask", texObj);
			}
		}
	}

	public void ShowElementSuccessEffectById(int elementId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(elementId);
		if (elementInfo.HasValue)
		{
			TsUiSceneRoleActor sceneRoleActor = SceneRoleActor;
			USkeletalMeshComponent val = (sceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.MainMeshComponent;
			if (val != null)
			{
				USceneComponent parentComponent = ((AActor)sceneRoleActor).K2_GetRootComponent();
				Nullable socketName = CharacterNameDefines.Instance.ROOT;
				ElementInfo value = elementInfo.Value;
				UniTaskExtensions.Forget<int>(CreateRoleElementEffect("AttributeSwitchBodyEffect", parentComponent, socketName, null, value.ElementEffectColor));
				Nullable socketName2 = CharacterNameDefines.Instance.ELEMENT_EFFECT_SOCKET_NAME;
				value = elementInfo.Value;
				string elementEffectColor = value.ElementEffectColor;
				value = elementInfo.Value;
				UniTaskExtensions.Forget<int>(CreateRoleElementEffect("AttributeSwitchHandEffect", (USceneComponent?)(object)val, socketName2, null, elementEffectColor, value.Icon3));
			}
		}
	}

	private void CreateRoleElementEffectFail()
	{
	}

	[AsyncStateMachine(typeof(_003CPreloadEffectsAsync_003Ed__64))]
	private UniTask PreloadEffectsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadEffectsAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadEffectsAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsurePreviewEffectsAsync_003Ed__65))]
	private UniTask EnsurePreviewEffectsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsurePreviewEffectsAsync_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsurePreviewEffectsAsync_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureDissipateEffectAsync_003Ed__66))]
	private UniTask EnsureDissipateEffectAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureDissipateEffectAsync_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureDissipateEffectAsync_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetCurRoleElementId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurSelectRoleId);
		if (!roleConfig.HasValue)
		{
			return 0;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		return valueOrDefault.ElementId;
	}

	private FTransformDouble GetPreviewEffectTransform()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = new FRotator(0f, 0f, 0f);
		FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
		FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		return new FTransformDouble(ref val, ref val2, ref val4);
	}

	private void ApplyElementColorAndIcon(int handle, int elementId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (handle == 0)
		{
			return;
		}
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(elementId);
		if (!elementInfo.HasValue)
		{
			return;
		}
		ElementInfo value = elementInfo.Value;
		FColor val = FColor.FromHex(value.ElementEffectColor);
		FLinearColor lColor = FLinearColor.FromSRGBColor(ref val);
		ResourceSystem instance = ResourceSystem.Instance;
		value = elementInfo.Value;
		instance.LoadAsync<UTexture>(value.Icon3, (Action<UTexture, string>)((UTexture? textureObject, string _) =>
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (EffectSystem.Instance.IsValid(handle))
			{
				UpdetaColorAndIcon(handle, lColor, isNeedSetIcon: true, textureObject);
			}
		}), 100, MemoryTag);
	}

	private void StopEffectHandle(int handle)
	{
		if (handle != 0 && EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.StopEffectById(handle, "HideElementPreviewEffect", immediately: true, true);
		}
	}

	private void SetPreviewEffectHidden(bool hidden)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		bool num = IsPreviewEffectHidden && !hidden;
		IsPreviewEffectHidden = hidden;
		if (!hidden)
		{
			UniTaskExtensions.Forget(EnsurePreviewEffectsAsync());
		}
		if (RoleSwitchPreviewHandEffectHandle != 0)
		{
			EffectSystem.Instance.SetEffectHidden(RoleSwitchPreviewHandEffectHandle, hidden, "RoleElementPreview");
		}
		if (num)
		{
			AudioSystem.Instance.PostEvent("play_ui_switchelement_buttorn_click");
		}
	}

	public void ShowElementPreviewEffectById(int elementId)
	{
		if (IsEffectAssetReady && !IsPlayingChangeSuccessEffect)
		{
			PreviewElementId = elementId;
			ApplyElementColorAndIcon(RoleSwitchPreviewHandEffectHandle, elementId);
			SetPreviewEffectHidden(hidden: false);
		}
	}

	private void HidePreviewEffectVisual()
	{
		SetPreviewEffectHidden(hidden: true);
	}

	private void ShowPreviewEffectVisual()
	{
		if (IsEffectAssetReady && !IsPlayingChangeSuccessEffect)
		{
			SetPreviewEffectHidden(hidden: false);
		}
	}

	private void SetDissipateEffectHidden(bool hidden)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IsDissipateEffectHidden = hidden;
		if (!hidden)
		{
			UniTaskExtensions.Forget(EnsureDissipateEffectAsync());
		}
		if (RoleSwitchDissipateHandEffectHandle != 0)
		{
			EffectSystem.Instance.SetEffectHidden(RoleSwitchDissipateHandEffectHandle, hidden, "RoleElementPreview");
		}
	}

	private void PlayDissipateHandEffect()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEffectAssetReady)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurSelectRoleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			DissipateElementId = value.ElementId;
			ApplyElementColorAndIcon(RoleSwitchDissipateHandEffectHandle, DissipateElementId);
			int roleSwitchDissipateHandEffectHandle = RoleSwitchDissipateHandEffectHandle;
			SetDissipateEffectHidden(hidden: false);
			if (roleSwitchDissipateHandEffectHandle != 0 && EffectSystem.Instance.IsValid(roleSwitchDissipateHandEffectHandle))
			{
				EffectSystem.Instance.ReplayEffect(roleSwitchDissipateHandEffectHandle, "RoleElementDissipateReplay", (Nullable)null);
			}
		}
	}

	private void HideElementPreviewEffect()
	{
		IsPreviewEffectHidden = true;
		IsDissipateEffectHidden = true;
		StopEffectHandle(RoleSwitchPreviewHandEffectHandle);
		RoleSwitchPreviewHandEffectHandle = 0;
		StopEffectHandle(RoleSwitchPreviewBackEffectHandle);
		RoleSwitchPreviewBackEffectHandle = 0;
		StopEffectHandle(RoleSwitchDissipateHandEffectHandle);
		RoleSwitchDissipateHandEffectHandle = 0;
	}
}
