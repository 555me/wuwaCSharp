using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Module.QuickTimeAction.Context;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction;

[Model(0)]
public class QtaModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBaseResources_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public QtaModel _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QtaModel qtaModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					QtaModel qtaModel2 = _003C_003E4__this;
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					if (qtaModel.QtaDt == null)
					{
						CustomPromise<bool> promise = new CustomPromise<bool>();
						ResourceSystem.Instance.LoadAsync<UDataTable>("/Game/Aki/Data/QuickTimeAction/DT_Qta.DT_Qta", (Action<UDataTable, string>)((UDataTable? res, string _) =>
						{
							if (res == null)
							{
								Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "Qta初始资源加载失败", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/Data/QuickTimeAction/DT_Qta.DT_Qta")));
							}
							else
							{
								qtaModel2.QtaDt = res;
							}
							promise.SetResult(res != null);
						}), (EResourceLoadPriority)100, "js_undefined");
						list.Add(promise.Promise);
					}
					List<string>.Enumerator enumerator = new List<string> { "BP_QtaCustomization_LimitedHold_C", "EffectModelPostProcess_C" }.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							CustomPromise<bool> promise2 = new CustomPromise<bool>();
							ResourceSystem.Instance.LoadTypeAsync(current, (Action)(() =>
							{
								promise2.SetResult(true);
							}), "js_undefined");
							list.Add(promise2.Promise);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CLoadBaseResources_003Ed__14>(ref val, ref this);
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
				result = true;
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
	private struct _003CLoadPromptAssetToCache_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int qtaId;

		public string path;

		public QtaModel _003C_003E4__this;

		public int px;

		public UClass type;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					int qtaId = this.qtaId;
					string path = this.path;
					QtaModel qtaModel = _003C_003E4__this;
					int px = this.px;
					UClass type = this.type;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UObject>(path, (Action<UObject, string>)((UObject? res, string _) =>
					{
						//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
						if (res == null)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("qtaId", qtaId);
							buffer[1] = ("path", path);
							instance.Error((ELogModule)35, (ELogAuthor)97, "Qta资源加载失败", (ReadOnlySpan<(string, object)>)buffer);
							promise.SetResult(false);
						}
						else
						{
							IQtaPromptResource qtaPromptResource = qtaModel.GetQtaPromptResource(qtaId, (EQtaPromptType)px, init: true);
							if (qtaPromptResource != null)
							{
								if (res is EffectScreenPlayData_C screenEffect)
								{
									qtaPromptResource.ScreenEffect1 = screenEffect;
								}
								else if (res is EffectModelPostProcess screenEffect2)
								{
									qtaPromptResource.ScreenEffect2 = screenEffect2;
									qtaPromptResource.ScreenEffect2Path = path;
								}
								else if (type.IsChildOf(UCameraShakeBase.StaticClass()))
								{
									qtaPromptResource.CameraShake = (UClass?)(object)((res is UClass) ? res : null);
								}
								else
								{
									UKuroForceFeedbackEffect val2 = (UKuroForceFeedbackEffect)(object)((res is UKuroForceFeedbackEffect) ? res : null);
									if (val2 != null)
									{
										qtaPromptResource.GamepadShake = val2;
									}
								}
							}
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadPromptAssetToCache_003Ed__28>(ref val, ref this);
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
	private struct _003CLoadUiAssetToCache_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int qtaId;

		public string path;

		public QtaModel _003C_003E4__this;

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
					int qtaId = this.qtaId;
					string path = this.path;
					QtaModel qtaModel = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UObject>(path, (Action<UObject, string>)((UObject? res, string _) =>
					{
						if (res == null)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("qtaId", qtaId);
							buffer[1] = ("path", path);
							instance.Error((ELogModule)35, (ELogAuthor)97, "Qta资源加载失败", (ReadOnlySpan<(string, object)>)buffer);
						}
						else
						{
							IQtaUiResource qtaUiResource = qtaModel.GetQtaUiResource(qtaId, init: true);
							if (qtaUiResource != null)
							{
								ULGUITexturePackerSpriteData val2 = (ULGUITexturePackerSpriteData)(object)((res is ULGUITexturePackerSpriteData) ? res : null);
								if (val2 != null)
								{
									qtaUiResource.Icon = val2;
								}
								else if (res is BP_QtaCustomizationBase_C da)
								{
									qtaUiResource.Da = da;
								}
							}
						}
						promise.SetResult(res != null);
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadUiAssetToCache_003Ed__27>(ref val, ref this);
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

	private const string DT_QTA_PATH = "/Game/Aki/Data/QuickTimeAction/DT_Qta.DT_Qta";

	private const string UI_EDITOR_PATH = "UIEditor";

	private const string UI_RESOURCES_PATH = "UIResources";

	private int HandleId = -1;

	private int HandleIdCounter;

	private UDataTable? QtaDt;

	private Dictionary<int, QtaContextBase>? Contexts;

	private readonly Dictionary<int, IQtaUiResource> QtaUiResources = new Dictionary<int, IQtaUiResource>();

	private readonly Dictionary<int, Dictionary<int, IQtaPromptResource>> QtaPromptResources = new Dictionary<int, Dictionary<int, IQtaPromptResource>>();

	private readonly Dictionary<int, SQta> QtaConfigCache = new Dictionary<int, SQta>();

	private static QtaModel? _Instance;

	public static QtaModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(LoadBaseResources());
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		HandleIdCounter = 0;
		ClearPreloadCache();
		Contexts?.Clear();
		return true;
	}

	public QtaContextBase? CreateQtaContext(int qtaId, TQtaCallback? onResult = null, EQtaSource source = EQtaSource.Battle, IQtaExtraParams? extraParams = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SQta qtaConfig = GetQtaConfig(qtaId);
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		QtaContextBase qtaContextBase = null;
		if (TEnumAsByte<EQtaType>.op_Implicit(qtaConfig.BaseConfig.QtaType) == 0)
		{
			qtaContextBase = new QtaCustomizationContext();
			qtaContextBase.QtaId = qtaId;
			qtaContextBase.Source = source;
			qtaContextBase.HandleId = ++HandleIdCounter;
			qtaContextBase.ResultCallback = onResult;
			qtaContextBase.ExtraParams = extraParams;
			qtaContextBase.SetConfig(qtaConfig);
			if (extraParams != null && extraParams.IsPendingExternalCompletion == true)
			{
				qtaContextBase.EnableExternalConditionMet(EQtaExternalReason.Default);
			}
			return qtaContextBase;
		}
		return null;
	}

	public void SetCurrentQta(QtaContextBase context)
	{
		HandleId = context.HandleId;
		if (Contexts == null)
		{
			Contexts = new Dictionary<int, QtaContextBase>();
		}
		Contexts[context.HandleId] = context;
	}

	[AsyncStateMachine(typeof(_003CLoadBaseResources_003Ed__14))]
	private UniTask<bool> LoadBaseResources()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBaseResources_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBaseResources_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public SQta? GetQtaConfig(int qtaId)
	{
		if (QtaConfigCache.TryGetValue(qtaId, out SQta value))
		{
			return value;
		}
		SQta dataTableRow = DataTableUtil.GetDataTableRow<SQta>(QtaDt, qtaId.ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
		{
			QtaConfigCache[qtaId] = dataTableRow;
			return dataTableRow;
		}
		Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "找不到Qta配置", new ReadOnlySpan<(string, object)>(("QtaId", (object)qtaId)));
		return null;
	}

	public int GetQtaHandleId()
	{
		return HandleId;
	}

	public void ClearQtaHandleId(int? qtaHandleId = null)
	{
		int key = qtaHandleId ?? HandleId;
		int? num = Contexts?.GetValueOrDefault(key)?.QtaId;
		if (num.GetValueOrDefault() != 0)
		{
			QtaConfigCache.Remove(num.Value);
			QtaPromptResources.Remove(num.Value);
		}
		HandleId = -1;
	}

	public QtaContextBase? GetQtaContext(int qtaHandleId)
	{
		return Contexts?.GetValueOrDefault(qtaHandleId);
	}

	public void GetQtaDa(int qtaId, List<string> daPaths)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SQta qtaConfig = GetQtaConfig(qtaId);
		if (!((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null) && qtaConfig.BaseConfig.QtaType == TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型) && qtaConfig.BaseConfig.CustomizationConfig.DaConfig != (TSoftObjectPtr<BP_QtaCustomizationBase_C>)null)
		{
			daPaths.Add(((FSoftObjectPtr)qtaConfig.BaseConfig.CustomizationConfig.DaConfig).ToAssetPathName());
		}
	}

	public string? GetQtaItemName(int qtaId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		SQta qtaConfig = GetQtaConfig(qtaId);
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		if (qtaConfig.BaseConfig.QtaType == TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型))
		{
			SQtaCustomization customizationConfig = qtaConfig.BaseConfig.CustomizationConfig;
			if (customizationConfig.ViewType == TEnumAsByte<EQtaCustomizationViewType>.op_Implicit(EQtaCustomizationViewType.限次长按洛瑟菈技能交互指示器界面))
			{
				if (customizationConfig.ViewName.Length > 4)
				{
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("", customizationConfig.ViewName);
					buffer[1] = ("qtaId", qtaId);
					QtaLog.Info(null, "使用配置指定的ui", buffer);
					return customizationConfig.ViewName;
				}
				return "UiItem_CircularLimitedLongPress";
			}
		}
		return null;
	}

	public EUiViewName? GetQtaViewName(int qtaId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		SQta qtaConfig = GetQtaConfig(qtaId);
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		if (qtaConfig.BaseConfig.QtaType == TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型))
		{
			SQtaCustomization customizationConfig = qtaConfig.BaseConfig.CustomizationConfig;
			if (customizationConfig.ViewType == TEnumAsByte<EQtaCustomizationViewType>.op_Implicit(EQtaCustomizationViewType.拍照并收集物品))
			{
				return EUiViewName.CaptureCollectView;
			}
			if (customizationConfig.ViewType == TEnumAsByte<EQtaCustomizationViewType>.op_Implicit(EQtaCustomizationViewType.打开指定界面) && customizationConfig.ViewName.Length > 4)
			{
				return (EUiViewName)customizationConfig.ViewName;
			}
		}
		return null;
	}

	public IQtaUiResource? GetQtaUiResource(int qtaId, bool init = false)
	{
		if (!init)
		{
			return QtaUiResources.GetValueOrDefault(qtaId);
		}
		IQtaUiResource qtaUiResource = QtaUiResources.GetValueOrDefault(qtaId);
		if (qtaUiResource == null)
		{
			qtaUiResource = new IQtaUiResource();
			QtaUiResources[qtaId] = qtaUiResource;
		}
		return qtaUiResource;
	}

	public Dictionary<int, IQtaPromptResource>? GetQtaPromptObj(int qtaId)
	{
		return QtaPromptResources.GetValueOrDefault(qtaId);
	}

	public IQtaPromptResource? GetQtaPromptResource(int qtaId, EQtaPromptType px, bool init = false)
	{
		if (!init)
		{
			return QtaPromptResources.GetValueOrDefault(qtaId)?.GetValueOrDefault((int)px);
		}
		Dictionary<int, IQtaPromptResource> dictionary = QtaPromptResources.GetValueOrDefault(qtaId);
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, IQtaPromptResource>();
			QtaPromptResources[qtaId] = dictionary;
		}
		IQtaPromptResource qtaPromptResource = dictionary.GetValueOrDefault((int)px);
		if (qtaPromptResource == null)
		{
			qtaPromptResource = (dictionary[(int)px] = new IQtaPromptResource());
		}
		qtaPromptResource.CueIds = new List<long>();
		return qtaPromptResource;
	}

	public List<UniTask<bool>> LoadQtaResource(int qtaId)
	{
		if (QtaPromptResources.ContainsKey(qtaId))
		{
			return new List<UniTask<bool>>();
		}
		List<UniTask<bool>> list = new List<UniTask<bool>>();
		TryLoadQtaResource(list, qtaId);
		return list;
	}

	private void TryLoadQtaResource(List<UniTask<bool>> promises, int qtaId)
	{
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		SQta qtaConfig = GetQtaConfig(qtaId);
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null)
		{
			return;
		}
		string text = null;
		for (int i = 0; i < qtaConfig.BaseConfig.InputConfig.Num(); i++)
		{
			text = ((FSoftObjectPtr)qtaConfig.BaseConfig.InputConfig.Get(i).Icon).ToAssetPathName();
			if (!string.IsNullOrEmpty(text) && text != "None")
			{
				if (text.Contains("UIEditor"))
				{
					text = text.Replace("UIEditor", "UIResources");
				}
				promises.Add(LoadUiAssetToCache(qtaId, text));
			}
		}
		for (int j = 0; j < qtaConfig.Prompt.Num(); j++)
		{
			SQtaPrompt sQtaPrompt = qtaConfig.Prompt.Get(j);
			if (!((UnrealScriptStructProxy)(object)sQtaPrompt.PromptContent != (UnrealScriptStructProxy)null))
			{
				continue;
			}
			EQtaPromptType px = TEnumAsByte<EQtaPromptType>.op_Implicit(sQtaPrompt.PromptType);
			IQtaPromptResource qtaPromptResource = GetQtaPromptResource(qtaId, px, init: true);
			if (qtaPromptResource != null)
			{
				qtaPromptResource.Audio = ((FSoftObjectPtr)sQtaPrompt.PromptContent.Audio).ToAssetPathName();
				for (int k = 0; k < sQtaPrompt.PromptContent.Cue.Num(); k++)
				{
					long num = sQtaPrompt.PromptContent.Cue.Get(k);
					if (num > 0)
					{
						qtaPromptResource.CueIds.Add(num);
					}
				}
			}
			text = ((FSoftObjectPtr)sQtaPrompt.PromptContent.ScreenEffectType1).ToAssetPathName();
			UClassStackOnlyPtr val;
			if (!string.IsNullOrEmpty(text) && text != "None")
			{
				List<UniTask<bool>> list = promises;
				int qtaId2 = qtaId;
				EQtaPromptType px2 = px;
				string path = text;
				val = EffectScreenPlayData_C.StaticClass();
				list.Add(LoadPromptAssetToCache(qtaId2, (int)px2, path, val.ToUClass()));
			}
			text = ((FSoftObjectPtr)sQtaPrompt.PromptContent.ScreenEffectType2).ToAssetPathName();
			string screenEffectPath;
			if (!string.IsNullOrEmpty(text) && text != "None")
			{
				screenEffectPath = text;
				ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)17), (Action)LoadEffect, "js_undefined");
			}
			text = ((FSoftObjectPtr)sQtaPrompt.PromptContent.CameraShake).ToAssetPathName();
			if (!string.IsNullOrEmpty(text) && text != "None")
			{
				List<UniTask<bool>> list2 = promises;
				int qtaId3 = qtaId;
				EQtaPromptType px3 = px;
				string path2 = text;
				val = UClass.StaticClass();
				list2.Add(LoadPromptAssetToCache(qtaId3, (int)px3, path2, val.ToUClass()));
			}
			text = ((FSoftObjectPtr)sQtaPrompt.PromptContent.GamepadShake).ToAssetPathName();
			if (!string.IsNullOrEmpty(text) && text != "None")
			{
				List<UniTask<bool>> list3 = promises;
				int qtaId4 = qtaId;
				EQtaPromptType px4 = px;
				string path3 = text;
				val = UKuroForceFeedbackEffect.StaticClass();
				list3.Add(LoadPromptAssetToCache(qtaId4, (int)px4, path3, val.ToUClass()));
			}
			void LoadEffect()
			{
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				List<UniTask<bool>> list4 = promises;
				QtaModel qtaModel = this;
				int qtaId5 = qtaId;
				EQtaPromptType px5 = px;
				string path4 = screenEffectPath;
				UClassStackOnlyPtr val3 = EffectModelPostProcess.StaticClass();
				list4.Add(qtaModel.LoadPromptAssetToCache(qtaId5, (int)px5, path4, val3.ToUClass()));
			}
		}
		if (!(qtaConfig.BaseConfig.QtaType == TEnumAsByte<EQtaType>.op_Implicit(EQtaType.定制型)))
		{
			return;
		}
		TSoftObjectPtr<BP_QtaCustomizationBase_C> val2 = qtaConfig.BaseConfig.CustomizationConfig?.DaConfig;
		if (val2 != (TSoftObjectPtr<BP_QtaCustomizationBase_C>)null)
		{
			string text2 = ((FSoftObjectPtr)val2).ToAssetPathName();
			if (!string.IsNullOrEmpty(text2) && text2 != "None")
			{
				promises.Add(LoadUiAssetToCache(qtaId, text2));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadUiAssetToCache_003Ed__27))]
	private UniTask<bool> LoadUiAssetToCache(int qtaId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadUiAssetToCache_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qtaId = qtaId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadUiAssetToCache_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadPromptAssetToCache_003Ed__28))]
	private UniTask<bool> LoadPromptAssetToCache(int qtaId, int px, string path, UClass type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPromptAssetToCache_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qtaId = qtaId;
		obj.px = px;
		obj.path = path;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPromptAssetToCache_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPreloadCache(int? qtaId = null)
	{
		if (qtaId.HasValue)
		{
			QtaConfigCache.Remove(qtaId.Value);
			QtaUiResources.Remove(qtaId.Value);
			QtaPromptResources.Remove(qtaId.Value);
		}
		else
		{
			QtaConfigCache.Clear();
			QtaUiResources.Clear();
			QtaPromptResources.Clear();
		}
	}

	public static QtaModel GetOrCreateInstance()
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
		_Instance = new QtaModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QtaModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
