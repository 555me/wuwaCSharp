using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/Sequence/PlotActorBlueprintFunctionLibrary.PlotActorBlueprintFunctionLibrary_C")]
public class PlotActorBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetI18nBillboardComponentSpriteById_FunctionParams
	{
		[FieldOffset(0)]
		public nint sprite;

		[FieldOffset(8)]
		public FString id;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PlayFromStartForActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StopForActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UiTextureAttachToActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint target;

		[FieldOffset(8)]
		public FString textureKey;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __TextNiagaraSetTextureAndLength_FunctionParams
	{
		[FieldOffset(0)]
		public nint target;

		[FieldOffset(8)]
		public FString textureKey;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetMediaNameByKey_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __PostAudioEventAtActor_FunctionParams
	{
		[FieldOffset(0)]
		public FString eventName;

		[FieldOffset(16)]
		public FString externalName;

		[FieldOffset(32)]
		public FString mediaName;

		[FieldOffset(48)]
		public nint target;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StopAllAudioByPostAudioEventAtActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __AddSuffixByGender_FunctionParams
	{
		[FieldOffset(0)]
		public FString baseContent;

		[FieldOffset(16)]
		public FString addedMaleString;

		[FieldOffset(32)]
		public FString addedFemaleString;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __AddPrefixByGender_FunctionParams
	{
		[FieldOffset(0)]
		public FString baseContent;

		[FieldOffset(16)]
		public FString addedMaleString;

		[FieldOffset(32)]
		public FString addedFemaleString;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public FString __Result;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public NpcIconComponentView view;

		internal void _003CUiAttachToActorImpAsync_003Eb__0(bool _)
		{
			view.SnapSizeFromTexture();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUiAttachToActorImpAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AActor target;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		public string key;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				Awaiter<UiPoolActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0145;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_NPCIcon_Prefab");
					val2 = UiActorPool.Instance.GetAsync(resourcePath, UiLayer.Instance.WorldSpaceUiRootItem).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CUiAttachToActorImpAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor val3 = val2.GetResult()?.Actor;
				if (val3 != null)
				{
					val3.K2_AttachToActor(target, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)0, (EAttachmentRule)1, false, true);
					val3.SetActorHiddenInGame(false);
					_003C_003E8__1.view = new NpcIconComponentView();
					UniTask val4 = _003C_003E8__1.view.CreateThenShowByActorAsync(val3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUiAttachToActorImpAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0145;
				}
				goto end_IL_0007;
				IL_0145:
				val.GetResult();
				_003C_003E8__1.view.SetHeadInfoNameState(bState: false);
				_003C_003E8__1.view.SetDialogueActive(bActive: false);
				_003C_003E8__1.view.SetFunctionIcon(I18nUtils.GetI18nPathAtCurrentLanguage(key), (bool _) =>
				{
					_003C_003E8__1.view.SnapSizeFromTexture();
				});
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

	private static List<int>? AudioHandleCache;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/Sequence/PlotActorBlueprintFunctionLibrary.PlotActorBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static PlotActorBlueprintFunctionLibrary()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetI18nBillboardComponentSpriteById(UBillboardComponent sprite, string id)
	{
		I18nUtils.SetI18nBillboardComponentSpriteById(sprite, id);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlayFromStartForActor(ALevelSequenceActor actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid() && actor.SequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)actor.SequencePlayer).Play();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StopForActor(ALevelSequenceActor actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = actor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void UiTextureAttachToActor(AActor target, string textureKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UiAttachToActorImpAsync(target, textureKey));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TextNiagaraSetTextureAndLength(AActor target, string textureKey)
	{
		TextSetTextureAndLengthToNiagara(target, textureKey);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetMediaNameByKey(string key)
	{
		return I18nUtils.GetI18nPlotAudioMediaName(key) ?? "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PostAudioEventAtActor(string eventName, string? externalName, string? mediaName, AActor? target)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(eventName))
		{
			int num = 0;
			num = ((!string.IsNullOrEmpty(externalName) && !string.IsNullOrEmpty(mediaName)) ? AudioSystem.Instance.PostEvent(eventName, target, (Nullable)new PostEventArgs
			{
				ExternalSourceName = externalName,
				ExternalSourceMediaName = mediaName
			}) : AudioSystem.Instance.PostEvent(eventName, target, (Nullable)null));
			AudioHandleCache.Add(num);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StopAllAudioByPostAudioEventAtActor()
	{
		foreach (int item in AudioHandleCache)
		{
			AudioSystem.Instance.ExecuteAction(item, (EAudioActionType)0, (Nullable)null);
		}
		AudioHandleCache.Clear();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string AddSuffixByGender(string baseContent, string? addedMaleString, string? addedFemaleString)
	{
		return baseContent + ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? (addedMaleString ?? "") : (addedFemaleString ?? ""));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string AddPrefixByGender(string baseContent, string? addedMaleString, string? addedFemaleString)
	{
		return ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? (addedMaleString ?? "") : (addedFemaleString ?? "")) + baseContent;
	}

	[AsyncStateMachine(typeof(_003CUiAttachToActorImpAsync_003Ed__12))]
	private static UniTask UiAttachToActorImpAsync(AActor target, string key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUiAttachToActorImpAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.target = target;
		obj.key = key;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUiAttachToActorImpAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void TextSetTextureAndLengthToNiagara(AActor target, string key)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (target == null)
		{
			return;
		}
		UActorComponent componentByClass = target.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()));
		UNiagaraComponent niagaraComp = (UNiagaraComponent)(object)((componentByClass is UNiagaraComponent) ? componentByClass : null);
		if (niagaraComp == null)
		{
			return;
		}
		string i18nPathAtCurrentLanguage = I18nUtils.GetI18nPathAtCurrentLanguage(key);
		if (i18nPathAtCurrentLanguage == null)
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UTexture2D>(i18nPathAtCurrentLanguage, (Action<UTexture2D, string>)((UTexture2D? texture, string _) =>
		{
			if (texture == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)84, "[LLX]加载贴图失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				niagaraComp.SetKuroNiagaraEmitterCustomTexture("TextTex", "Mask", (UTexture)(object)texture);
				niagaraComp.SetNiagaraVariableFloat("TexSize", (float)(texture.Blueprint_GetSizeX() / texture.Blueprint_GetSizeY()));
			}
		}), (EResourceLoadPriority)102, "js_undefined");
	}

	public static void CreateStaticDefaultValue()
	{
		AudioHandleCache = new List<int>();
	}

	public static void ResetStaticDefaultValue()
	{
		AudioHandleCache = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/Sequence/PlotActorBlueprintFunctionLibrary.PlotActorBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PlotActorBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PlotActorBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PlotActorBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_SetI18nBillboardComponentSpriteById_Implementation(__SetI18nBillboardComponentSpriteById_FunctionParams* __Params)
	{
		UBillboardComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UBillboardComponent>(__Params->sprite);
		string id = FString.ToString((void*)(&__Params->id));
		SetI18nBillboardComponentSpriteById(orCreateUObjectByNativePointer, id);
	}

	protected unsafe static void __CPPCALL_PlayFromStartForActor_Implementation(__PlayFromStartForActor_FunctionParams* __Params)
	{
		PlayFromStartForActor(BuiltinUtils.GetOrCreateUObjectByNativePointer<ALevelSequenceActor>(__Params->actor));
	}

	protected unsafe static void __CPPCALL_StopForActor_Implementation(__StopForActor_FunctionParams* __Params)
	{
		StopForActor(BuiltinUtils.GetOrCreateUObjectByNativePointer<ALevelSequenceActor>(__Params->actor));
	}

	protected unsafe static void __CPPCALL_UiTextureAttachToActor_Implementation(__UiTextureAttachToActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		string textureKey = FString.ToString((void*)(&__Params->textureKey));
		UiTextureAttachToActor(orCreateUObjectByNativePointer, textureKey);
	}

	protected unsafe static void __CPPCALL_TextNiagaraSetTextureAndLength_Implementation(__TextNiagaraSetTextureAndLength_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		string textureKey = FString.ToString((void*)(&__Params->textureKey));
		TextNiagaraSetTextureAndLength(orCreateUObjectByNativePointer, textureKey);
	}

	protected unsafe static void __CPPCALL_GetMediaNameByKey_Implementation(__GetMediaNameByKey_FunctionParams* __Params)
	{
		string key = FString.ToString((void*)(&__Params->key));
		FString.CopyFrom((void*)(&__Params->__Result), GetMediaNameByKey(key));
	}

	protected unsafe static void __CPPCALL_PostAudioEventAtActor_Implementation(__PostAudioEventAtActor_FunctionParams* __Params)
	{
		string eventName = FString.ToString((void*)(&__Params->eventName));
		string externalName = FString.ToString((void*)(&__Params->externalName));
		string mediaName = FString.ToString((void*)(&__Params->mediaName));
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		PostAudioEventAtActor(eventName, externalName, mediaName, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_StopAllAudioByPostAudioEventAtActor_Implementation(__StopAllAudioByPostAudioEventAtActor_FunctionParams* __Params)
	{
		StopAllAudioByPostAudioEventAtActor();
	}

	protected unsafe static void __CPPCALL_AddSuffixByGender_Implementation(__AddSuffixByGender_FunctionParams* __Params)
	{
		string baseContent = FString.ToString((void*)(&__Params->baseContent));
		string addedMaleString = FString.ToString((void*)(&__Params->addedMaleString));
		string addedFemaleString = FString.ToString((void*)(&__Params->addedFemaleString));
		FString.CopyFrom((void*)(&__Params->__Result), AddSuffixByGender(baseContent, addedMaleString, addedFemaleString));
	}

	protected unsafe static void __CPPCALL_AddPrefixByGender_Implementation(__AddPrefixByGender_FunctionParams* __Params)
	{
		string baseContent = FString.ToString((void*)(&__Params->baseContent));
		string addedMaleString = FString.ToString((void*)(&__Params->addedMaleString));
		string addedFemaleString = FString.ToString((void*)(&__Params->addedFemaleString));
		FString.CopyFrom((void*)(&__Params->__Result), AddPrefixByGender(baseContent, addedMaleString, addedFemaleString));
	}
}
