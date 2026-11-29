using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class CommonQteModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadQteCameraShake_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public CommonQteModel _003C_003E4__this;

		public int qteId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string path = this.path;
					CommonQteModel commonQteModel = _003C_003E4__this;
					int qteId = this.qteId;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? cameraShake, string p) =>
					{
						if (cameraShake == null)
						{
							Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "QTE震屏效果加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
							promise.SetResult(false);
						}
						else
						{
							IQteResource qteResource = commonQteModel.GetQteResource(qteId, init: true);
							if (qteResource != null)
							{
								qteResource.CameraShake = cameraShake;
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadQteCameraShake_003Ed__36>(ref val, ref this);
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
	private struct _003CLoadQteGamepadShake_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public CommonQteModel _003C_003E4__this;

		public int qteId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string path = this.path;
					CommonQteModel commonQteModel = _003C_003E4__this;
					int qteId = this.qteId;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UKuroForceFeedbackEffect>(path, (Action<UKuroForceFeedbackEffect, string>)((UKuroForceFeedbackEffect? gamepadShake, string p) =>
					{
						if (gamepadShake == null)
						{
							Log.Instance.Error((ELogModule)200, (ELogAuthor)19, "QTE手柄震动效果加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
							promise.SetResult(false);
						}
						else
						{
							IQteResource qteResource = commonQteModel.GetQteResource(qteId, init: true);
							if (qteResource != null)
							{
								qteResource.GamepadShake = gamepadShake;
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadQteGamepadShake_003Ed__37>(ref val, ref this);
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
	private struct _003CLoadQteIcon_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string iconPath;

		public CommonQteModel _003C_003E4__this;

		public int qteId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string iconPath = this.iconPath;
					CommonQteModel commonQteModel = _003C_003E4__this;
					int qteId = this.qteId;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<ULGUITexturePackerSpriteData>(iconPath, (Action<ULGUITexturePackerSpriteData, string>)((ULGUITexturePackerSpriteData? sprite, string path) =>
					{
						if (sprite == null)
						{
							Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "QTE加载图标失败", new ReadOnlySpan<(string, object)>(("iconPath", (object)iconPath)));
							promise.SetResult(false);
						}
						else
						{
							IQteResource qteResource = commonQteModel.GetQteResource(qteId, init: true);
							if (qteResource != null)
							{
								qteResource.Icon = sprite;
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadQteIcon_003Ed__33>(ref val, ref this);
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
	private struct _003CLoadQteScaleCurve_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public CommonQteModel _003C_003E4__this;

		public int qteId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string path = this.path;
					CommonQteModel commonQteModel = _003C_003E4__this;
					int qteId = this.qteId;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(path, (Action<UCurveFloat, string>)((UCurveFloat? curve, string p) =>
					{
						if (curve == null)
						{
							Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "QTE缩放曲线加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
							promise.SetResult(false);
						}
						else
						{
							IQteResource qteResource = commonQteModel.GetQteResource(qteId, init: true);
							if (qteResource != null)
							{
								qteResource.ScaleCurve = curve;
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadQteScaleCurve_003Ed__38>(ref val, ref this);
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
	private struct _003CLoadQteScreenEffectType1_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public CommonQteModel _003C_003E4__this;

		public int qteId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string path = this.path;
					CommonQteModel commonQteModel = _003C_003E4__this;
					int qteId = this.qteId;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<EffectScreenPlayData_C>(path, (Action<EffectScreenPlayData_C, string>)((EffectScreenPlayData_C? effect, string p) =>
					{
						if (effect == null)
						{
							Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "QTE屏幕特效加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
							promise.SetResult(false);
						}
						else
						{
							IQteResource qteResource = commonQteModel.GetQteResource(qteId, init: true);
							if (qteResource != null)
							{
								qteResource.ScreenEffect1 = effect;
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadQteScreenEffectType1_003Ed__34>(ref val, ref this);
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
	private struct _003CLoadQteScreenEffectType2_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public CommonQteModel _003C_003E4__this;

		public int qteId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				string path;
				CommonQteModel commonQteModel;
				int qteId;
				CustomPromise<bool> promise;
				Awaiter<bool> val;
				if (num != 0)
				{
					path = this.path;
					commonQteModel = _003C_003E4__this;
					qteId = this.qteId;
					promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)17), (Action)LoadEffect, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadQteScreenEffectType2_003Ed__35>(ref val, ref this);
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
				void LoadEffect()
				{
					ResourceSystem.Instance.LoadAsync<EffectModelPostProcess>(path, (Action<EffectModelPostProcess, string>)((EffectModelPostProcess? effect, string p) =>
					{
						if (effect == null)
						{
							Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "QTE屏幕特效加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
							promise.SetResult(false);
						}
						else
						{
							IQteResource qteResource = commonQteModel.GetQteResource(qteId, init: true);
							if (qteResource != null)
							{
								qteResource.ScreenEffect2 = effect;
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
				}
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

	private const string DT_COMMON_QTE_PATH = "/Game/Aki/Data/Qte/DT_CommonQte.DT_CommonQte";

	private const string DT_COMMON_QTE_GROUP_PATH = "/Game/Aki/Data/Qte/DT_CommonQteGroup.DT_CommonQteGroup";

	private const string UI_EDITOR_PATH = "UIEditor";

	private const string UI_RESOURCES_PATH = "UIResources";

	private const byte RING_TAP_SINGLE_BUTTON_VIEW_TYPE = 4;

	private const byte RING_MATCH_TAP_SINGLE_BUTTON_VIEW_TYPE = 5;

	private int HandleId = -1;

	private int HandleIdCounter;

	private UDataTable? CommonQteDt;

	private UDataTable? CommonQteGroupDt;

	private Dictionary<int, CommonQteContextBase>? Contexts;

	private Dictionary<int, IQteResource>? QteResources;

	private Dictionary<int, SCommonQte>? QteConfigCache;

	public bool IsRefreshMode;

	private static CommonQteModel? _Instance;

	public static CommonQteModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		ClearPreloadCache();
		Contexts?.Clear();
		CommonQteDt = null;
		CommonQteGroupDt = null;
		return true;
	}

	public CommonQteContextBase? CreateQteContext(int qteId, TCommonQteCallback? onSuccess = null, TCommonQteCallback? onFail = null, EQteSource source = EQteSource.Battle, IQteExtraParams? extraParams = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(qteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		CommonQteContextBase commonQteContextBase = null;
		switch (TEnumAsByte<ECommonQteType>.op_Implicit(commonQteConfig.BaseConfig.QteType))
		{
		case 0:
			commonQteContextBase = new CommonQteSingleClickContext();
			break;
		case 1:
			commonQteContextBase = new CommonQteContinuousClickContext();
			break;
		case 5:
			commonQteContextBase = new CommonQteContinuousInputContext();
			break;
		case 3:
			commonQteContextBase = new CommonQteLongPressContext();
			break;
		case 2:
			commonQteContextBase = new CommonQteDragContext();
			break;
		case 4:
			commonQteContextBase = new CommonQteSelectOptionContext();
			break;
		default:
			return null;
		}
		commonQteContextBase.QteId = qteId;
		commonQteContextBase.Source = source;
		commonQteContextBase.HandleId = HandleIdCounter++;
		commonQteContextBase.SetConfig(commonQteConfig);
		commonQteContextBase.SuccessCallback = onSuccess;
		commonQteContextBase.FailCallback = onFail;
		commonQteContextBase.ExtraParams = extraParams;
		return commonQteContextBase;
	}

	public CommonQteGroupContext? CreateQteGroupContext(int qteGroupId, TCommonQteCallback? onSuccess = null, TCommonQteCallback? onFail = null, EQteSource source = EQteSource.Battle, IQteExtraParams? extraParams = null)
	{
		SCommonQteGroup commonQteGroupConfig = GetCommonQteGroupConfig(qteGroupId);
		if ((UnrealScriptStructProxy)(object)commonQteGroupConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		CommonQteGroupContext commonQteGroupContext = new CommonQteGroupContext();
		commonQteGroupContext.QteGroupId = qteGroupId;
		commonQteGroupContext.Source = source;
		commonQteGroupContext.HandleId = HandleIdCounter++;
		commonQteGroupContext.SetGroupConfig(commonQteGroupConfig);
		commonQteGroupContext.SuccessCallback = onSuccess;
		commonQteGroupContext.FailCallback = onFail;
		commonQteGroupContext.ExtraParams = extraParams;
		for (int i = 0; i < commonQteGroupConfig.CommonQteIdSet.Num(); i++)
		{
			int element = commonQteGroupConfig.CommonQteIdSet.GetElement(i);
			CommonQteContextBase commonQteContextBase = CreateQteContext(element, null, commonQteGroupContext.OnContextFail, source, extraParams);
			if (commonQteContextBase != null)
			{
				commonQteContextBase.QteGroupId = qteGroupId;
				commonQteContextBase.GroupHandleId = commonQteGroupContext.HandleId;
				commonQteContextBase.GroupContext = commonQteGroupContext;
				commonQteContextBase.SetGroupConfig(commonQteGroupConfig);
				commonQteGroupContext.AddContext(element, commonQteContextBase, element == commonQteGroupConfig.MainQteId);
			}
		}
		return commonQteGroupContext;
	}

	public void SetCurrentCommonQte(CommonQteContextBase context)
	{
		HandleId = context.HandleId;
		if (Contexts == null)
		{
			Contexts = new Dictionary<int, CommonQteContextBase>();
		}
		Contexts[context.HandleId] = context;
	}

	public SCommonQte? GetCommonQteConfig(int commonQteId)
	{
		if (QteConfigCache != null && QteConfigCache.TryGetValue(commonQteId, out SCommonQte value))
		{
			return value;
		}
		if (CommonQteDt == null)
		{
			UDataTable loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Qte/DT_CommonQte.DT_CommonQte");
			if (loadedAsset == null || !((UnrealObject)loadedAsset).IsValid())
			{
				Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "通用QTE配置加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Data/Qte/DT_CommonQte.DT_CommonQte")));
				return null;
			}
			CommonQteDt = loadedAsset;
		}
		SCommonQte dataTableRow = DataTableUtil.GetDataTableRow<SCommonQte>(CommonQteDt, commonQteId.ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
		{
			if (QteConfigCache == null)
			{
				QteConfigCache = new Dictionary<int, SCommonQte>();
			}
			QteConfigCache[commonQteId] = dataTableRow;
		}
		else
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "找不到通用QTE配置", new ReadOnlySpan<(string, object)>(("QteId", (object)commonQteId)));
		}
		return dataTableRow;
	}

	public SCommonQteGroup? GetCommonQteGroupConfig(int commonQteGroupId)
	{
		if (CommonQteGroupDt == null)
		{
			UDataTable val = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/Qte/DT_CommonQteGroup.DT_CommonQteGroup", "js_undefined");
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "通用QTE配置加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Data/Qte/DT_CommonQteGroup.DT_CommonQteGroup")));
				return null;
			}
			CommonQteGroupDt = val;
		}
		SCommonQteGroup? dataTableRow = DataTableUtil.GetDataTableRow<SCommonQteGroup>(CommonQteGroupDt, commonQteGroupId.ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "找不到通用QTE组配置", new ReadOnlySpan<(string, object)>(("QteGroupId", (object)commonQteGroupId)));
		}
		return dataTableRow;
	}

	public EUiViewName? GetCommonQteViewName(int commonQteId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(commonQteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮点击型))
		{
			SCommonQte_SingleClick singleClickConfig = commonQteConfig.BaseConfig.SingleClickConfig;
			if (singleClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(ECommonQteViewType_SingleButton.单按钮通用界面))
			{
				return EUiViewName.CommonQteView;
			}
			if (singleClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(ECommonQteViewType_SingleButton.单按钮无图标快启动界面))
			{
				return EUiViewName.CommonQteNoIconView;
			}
		}
		else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮连击型))
		{
			SCommonQte_ContinuousClick continuousClickConfig = commonQteConfig.BaseConfig.ContinuousClickConfig;
			if (continuousClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonContinuousClick>.op_Implicit(ECommonQteViewType_SingleButtonContinuousClick.单按钮连击通用界面) || continuousClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonContinuousClick>.op_Implicit(ECommonQteViewType_SingleButtonContinuousClick.单按钮连击快启动界面))
			{
				return EUiViewName.CommonQteContinuousClickView;
			}
		}
		else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮长按型))
		{
			SCommonQte_LongPress longPressConfig = commonQteConfig.BaseConfig.LongPressConfig;
			if (longPressConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonLongPress>.op_Implicit(ECommonQteViewType_SingleButtonLongPress.单按钮长按通用界面))
			{
				return EUiViewName.CommonQteLongPressView;
			}
			if (longPressConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonLongPress>.op_Implicit(ECommonQteViewType_SingleButtonLongPress.单按钮长按无图标快启动界面))
			{
				return EUiViewName.CommonQteNoIconLongPressView;
			}
		}
		else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮滑动型) && commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.锚定仪界面))
		{
			return EUiViewName.AnchorGameplayView;
		}
		return null;
	}

	public string? GetCommonQteItemName(int commonQteId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(commonQteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮点击型))
		{
			if (commonQteConfig.BaseConfig.SingleClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(ECommonQteViewType_SingleButton.单按钮点击3D界面))
			{
				return EQteItem.SingleClickItem.ToEnumString();
			}
			if (commonQteConfig.BaseConfig.SingleClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(ECommonQteViewType_SingleButton.聚焦点击按钮))
			{
				return EQteItem.FocusSingleButtonItem.ToEnumString();
			}
			if (TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(commonQteConfig.BaseConfig.SingleClickConfig.ViewType) == 4)
			{
				return EQteItem.RingTapItem.ToEnumString();
			}
			if (TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(commonQteConfig.BaseConfig.SingleClickConfig.ViewType) == 5)
			{
				return EQteItem.RingMatchTapItem.ToEnumString();
			}
			if (commonQteConfig.BaseConfig.SingleClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(ECommonQteViewType_SingleButton.区间点击界面))
			{
				return EQteItem.IntervalTapItem.ToEnumString();
			}
			if (commonQteConfig.BaseConfig.SingleClickConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButton>.op_Implicit(ECommonQteViewType_SingleButton.HuntBulbs缩圈点击))
			{
				return EQteItem.HuntBulbsItem.ToEnumString();
			}
		}
		else
		{
			if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮连击型))
			{
				return EQteItem.ContinuousClickItem.ToEnumString();
			}
			if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮连续输入型))
			{
				if (commonQteConfig.BaseConfig.ContinuousInputConfig.ViewType == TEnumAsByte<ECommonQteViewType_ContinuousInput>.op_Implicit(ECommonQteViewType_ContinuousInput.HuntBulbs连击))
				{
					return EQteItem.HuntBulbsComboItem.ToEnumString();
				}
			}
			else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮长按型))
			{
				if (commonQteConfig.BaseConfig.LongPressConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonLongPress>.op_Implicit(ECommonQteViewType_SingleButtonLongPress.单按钮长按3D界面))
				{
					return EQteItem.LongPressItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.LongPressConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonLongPress>.op_Implicit(ECommonQteViewType_SingleButtonLongPress.单按钮全屏长按界面))
				{
					return EQteItem.FullScreenLongPressItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.LongPressConfig.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonLongPress>.op_Implicit(ECommonQteViewType_SingleButtonLongPress.沙盘圆盘长按按钮))
				{
					return EQteItem.SingleTap37Item.ToEnumString();
				}
			}
			else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮滑动型))
			{
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.滑动通用界面))
				{
					return EQteItem.DragItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.全屏上拉界面))
				{
					return EQteItem.PullUpItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.全屏下拉界面))
				{
					return EQteItem.PullDownItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.莉莉左滑界面))
				{
					return EQteItem.PullLeftItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.罗盘旋转界面))
				{
					return EQteItem.CompassRotateItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.右半屏拖动界面))
				{
					return EQteItem.RightScreenDragItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
				{
					return EQteItem.SuisuiSlideItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗右滑界面))
				{
					return EQteItem.SuisuiRight.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗下滑界面))
				{
					return EQteItem.SuisuiDown.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.沙盘滑动界面))
				{
					return EQteItem.PlotQteDragItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.HuntBulbs缩圈方向滑动))
				{
					return EQteItem.HuntBulbsItem.ToEnumString();
				}
			}
			else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.多按钮选项型))
			{
				if (commonQteConfig.BaseConfig.SelectOptionConfig.ViewType == TEnumAsByte<ECommonQteViewType_SelectOption>.op_Implicit(ECommonQteViewType_SelectOption.一体式单选界面))
				{
					return EQteItem.SelectOptionItem.ToEnumString();
				}
				if (commonQteConfig.BaseConfig.SelectOptionConfig.ViewType == TEnumAsByte<ECommonQteViewType_SelectOption>.op_Implicit(ECommonQteViewType_SelectOption.分体式单选界面))
				{
					return EQteItem.CustomOptionItem.ToEnumString();
				}
			}
		}
		return null;
	}

	public CommonQteItemBase? CreateCommonQteItem(string itemName)
	{
		if (itemName == EQteItem.SingleClickItem.ToEnumString())
		{
			return new CommonQteSingleClickItem();
		}
		if (itemName == EQteItem.ContinuousClickItem.ToEnumString())
		{
			return new CommonQteContinuousClickItem();
		}
		if (itemName == EQteItem.DragItem.ToEnumString())
		{
			return new CommonQteDragItem();
		}
		if (itemName == EQteItem.LongPressItem.ToEnumString())
		{
			return new CommonQteLongPressItem();
		}
		if (itemName == EQteItem.SelectOptionItem.ToEnumString())
		{
			return new CommonQteSelectOptionPanel();
		}
		if (itemName == EQteItem.CustomOptionItem.ToEnumString())
		{
			return new CommonQteCustomOptionPanel();
		}
		if (itemName == EQteItem.PullUpItem.ToEnumString())
		{
			return new CommonQteFullScreenPullItem();
		}
		if (itemName == EQteItem.PullDownItem.ToEnumString())
		{
			return new CommonQteFullScreenPullItem();
		}
		if (itemName == EQteItem.PullLeftItem.ToEnumString())
		{
			return new CommonQteFullScreenPullItem();
		}
		if (itemName == EQteItem.SuisuiRight.ToEnumString())
		{
			return new CommonQteFullScreenPullItem();
		}
		if (itemName == EQteItem.SuisuiDown.ToEnumString())
		{
			return new CommonQteFullScreenPullItem();
		}
		if (itemName == EQteItem.FocusSingleButtonItem.ToEnumString())
		{
			return new CommonQteFocusSingleButton();
		}
		if (itemName == EQteItem.RingTapItem.ToEnumString())
		{
			return new CommonQteRingTapItem();
		}
		if (itemName == EQteItem.RingMatchTapItem.ToEnumString())
		{
			return new CommonQteRingMatchTapItem();
		}
		if (itemName == EQteItem.IntervalTapItem.ToEnumString())
		{
			return new CommonQteIntervalTapItem();
		}
		if (itemName == EQteItem.CompassRotateItem.ToEnumString())
		{
			return new CommonQteCompassRotateItem();
		}
		if (itemName == EQteItem.FullScreenLongPressItem.ToEnumString())
		{
			return new CommonQteFullScreenLongPress();
		}
		if (itemName == EQteItem.SingleTap37Item.ToEnumString())
		{
			return new CommonQteSingleTap37View();
		}
		if (itemName == EQteItem.RightScreenDragItem.ToEnumString())
		{
			return new CommonQteRightScreenDragItem();
		}
		if (itemName == EQteItem.SuisuiSlideItem.ToEnumString())
		{
			return new CommonQteSuisuiSlideItem();
		}
		if (itemName == EQteItem.PlotQteDragItem.ToEnumString())
		{
			return new CommonQteCenterDragItem();
		}
		if (itemName == EQteItem.HuntBulbsItem.ToEnumString())
		{
			return new CommonQteHuntBulbsItem();
		}
		if (itemName == EQteItem.HuntBulbsComboItem.ToEnumString())
		{
			return new CommonQteHuntBulbsComboItem();
		}
		return null;
	}

	public int GetQteHandleId()
	{
		return HandleId;
	}

	public void ClearQteHandleId(int? qteHandleId = null)
	{
		int key = qteHandleId ?? HandleId;
		CommonQteContextBase commonQteContextBase = null;
		if (Contexts != null && Contexts.TryGetValue(key, out CommonQteContextBase value))
		{
			commonQteContextBase = value;
		}
		int num = commonQteContextBase?.QteId ?? 0;
		if (num != 0)
		{
			QteConfigCache?.Remove(num);
			QteResources?.Remove(num);
		}
		HandleId = -1;
	}

	public CommonQteContextBase? GetQteContext(int qteHandleId)
	{
		if (Contexts != null && Contexts.TryGetValue(qteHandleId, out CommonQteContextBase value))
		{
			return value;
		}
		return null;
	}

	public IQteResource? GetQteResource(int qteId, bool init = false)
	{
		if (!init)
		{
			if (QteResources != null && QteResources.TryGetValue(qteId, out IQteResource value))
			{
				return value;
			}
			return null;
		}
		if (QteResources == null)
		{
			QteResources = new Dictionary<int, IQteResource>();
		}
		if (!QteResources.TryGetValue(qteId, out IQteResource value2))
		{
			value2 = new QteResource();
			QteResources[qteId] = value2;
		}
		return value2;
	}

	public List<UniTask<bool>> LoadQteResource(int qteId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (QteResources != null && QteResources.ContainsKey(qteId))
		{
			return new List<UniTask<bool>>();
		}
		List<UniTask<bool>> list = new List<UniTask<bool>>();
		string qteIconPath = GetQteIconPath(qteId);
		if (!string.IsNullOrEmpty(qteIconPath))
		{
			list.Add(LoadQteIcon(qteId, qteIconPath));
		}
		string qteScreenEffectPath = GetQteScreenEffectPath(qteId, EQteScreenEffectType.Type1);
		if (!string.IsNullOrEmpty(qteScreenEffectPath))
		{
			list.Add(LoadQteScreenEffectType1(qteId, qteScreenEffectPath));
		}
		qteScreenEffectPath = GetQteScreenEffectPath(qteId, EQteScreenEffectType.Type2);
		if (!string.IsNullOrEmpty(qteScreenEffectPath))
		{
			list.Add(LoadQteScreenEffectType2(qteId, qteScreenEffectPath));
		}
		string qteCameraShakePath = GetQteCameraShakePath(qteId);
		if (!string.IsNullOrEmpty(qteCameraShakePath))
		{
			list.Add(LoadQteCameraShake(qteId, qteCameraShakePath));
		}
		string qteGamepadShakePath = GetQteGamepadShakePath(qteId);
		if (!string.IsNullOrEmpty(qteGamepadShakePath))
		{
			list.Add(LoadQteGamepadShake(qteId, qteGamepadShakePath));
		}
		string qteScaleCurvePath = GetQteScaleCurvePath(qteId);
		if (!string.IsNullOrEmpty(qteScaleCurvePath))
		{
			list.Add(LoadQteScaleCurve(qteId, qteScaleCurvePath));
		}
		return list;
	}

	public string? GetQteIconPath(int qteId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(qteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		FName val = FName.NAME_None;
		if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮点击型))
		{
			val = ((FSoftObjectPtr)commonQteConfig.BaseConfig.SingleClickConfig.UIConfig.Icon).GetAssetPathName();
		}
		else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮连击型))
		{
			val = FName.op_Implicit(ConfigCommonParamById.GetStringConfig("ContinuousClickQTEIcon"));
		}
		else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮连续输入型))
		{
			val = ((FSoftObjectPtr)commonQteConfig.BaseConfig.ContinuousInputConfig.UIConfig.Icon).GetAssetPathName();
		}
		else if (commonQteConfig.BaseConfig.QteType == TEnumAsByte<ECommonQteType>.op_Implicit(ECommonQteType.单按钮长按型))
		{
			val = ((FSoftObjectPtr)commonQteConfig.BaseConfig.LongPressConfig.UIConfig.Icon).GetAssetPathName();
		}
		if (val != FName.NAME_None)
		{
			string text = ((object)val/*cast due to constrained. prefix*/).ToString();
			if (text.Contains("UIEditor"))
			{
				text = text.Replace("UIEditor", "UIResources");
			}
			return text;
		}
		return null;
	}

	public string? GetQteScreenEffectPath(int qteId, EQteScreenEffectType effectType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(qteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		FName val = ((effectType == EQteScreenEffectType.Type1) ? ((FSoftObjectPtr)commonQteConfig.ExtraConfig.ScreenEffectType1).GetAssetPathName() : ((FSoftObjectPtr)commonQteConfig.ExtraConfig.ScreenEffectType2).GetAssetPathName());
		if (val != FName.NAME_None)
		{
			return ((object)val/*cast due to constrained. prefix*/).ToString();
		}
		return null;
	}

	public string? GetQteCameraShakePath(int qteId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(qteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		FName assetPathName = ((FSoftObjectPtr)commonQteConfig.ExtraConfig.CameraShake).GetAssetPathName();
		if (assetPathName != FName.NAME_None)
		{
			return ((object)assetPathName/*cast due to constrained. prefix*/).ToString();
		}
		return null;
	}

	public string? GetQteGamepadShakePath(int qteId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(qteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		FName assetPathName = ((FSoftObjectPtr)commonQteConfig.ExtraConfig.GamepadShake).GetAssetPathName();
		if (assetPathName != FName.NAME_None)
		{
			return ((object)assetPathName/*cast due to constrained. prefix*/).ToString();
		}
		return null;
	}

	public string? GetQteScaleCurvePath(int qteId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte commonQteConfig = GetCommonQteConfig(qteId);
		if ((UnrealScriptStructProxy)(object)commonQteConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		FName assetPathName = ((FSoftObjectPtr)commonQteConfig.ExtraConfig.UiScaleCurve).GetAssetPathName();
		if (assetPathName != FName.NAME_None)
		{
			return ((object)assetPathName/*cast due to constrained. prefix*/).ToString();
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CLoadQteIcon_003Ed__33))]
	private UniTask<bool> LoadQteIcon(int qteId, string iconPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadQteIcon_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteId = qteId;
		obj.iconPath = iconPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadQteIcon_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadQteScreenEffectType1_003Ed__34))]
	private UniTask<bool> LoadQteScreenEffectType1(int qteId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadQteScreenEffectType1_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteId = qteId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadQteScreenEffectType1_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadQteScreenEffectType2_003Ed__35))]
	private UniTask<bool> LoadQteScreenEffectType2(int qteId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadQteScreenEffectType2_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteId = qteId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadQteScreenEffectType2_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadQteCameraShake_003Ed__36))]
	private UniTask<bool> LoadQteCameraShake(int qteId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadQteCameraShake_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteId = qteId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadQteCameraShake_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadQteGamepadShake_003Ed__37))]
	private UniTask<bool> LoadQteGamepadShake(int qteId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadQteGamepadShake_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteId = qteId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadQteGamepadShake_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadQteScaleCurve_003Ed__38))]
	private UniTask<bool> LoadQteScaleCurve(int qteId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadQteScaleCurve_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteId = qteId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadQteScaleCurve_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPreloadCache(int? qteId = null)
	{
		if (qteId.HasValue)
		{
			QteConfigCache?.Remove(qteId.Value);
			QteResources?.Remove(qteId.Value);
		}
		else
		{
			QteConfigCache?.Clear();
			QteResources?.Clear();
		}
	}

	public static CommonQteModel GetOrCreateInstance()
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
		_Instance = new CommonQteModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonQteModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
