using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.Splash;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Launcher/TsSplash.TsSplash_C")]
public class TsSplash : UObject, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Init_FunctionParams
	{
		[FieldOffset(0)]
		public nint worldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetDelay_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CShowSplashView_003Eg__InitAndPrepareAsync_007C11_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TsSplash _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TsSplash tsSplash = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d2;
					}
					val2 = KuroSplashVideo.InitAsync(WorldContext);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CShowSplashView_003Eg__InitAndPrepareAsync_007C11_0_003Ed>(ref val, ref this);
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
				val2 = SplashRegionBlockLib.PrepareAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CShowSplashView_003Eg__InitAndPrepareAsync_007C11_0_003Ed>(ref val, ref this);
					return;
				}
				goto IL_00d2;
				IL_00d2:
				val.GetResult();
				tsSplash.ChangeToPhaseOne();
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

	public static SplashPhase CurrentPhase;

	public static UObject? WorldContext;

	private static SplashUiView? KuroSplashVideo;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Launcher/TsSplash.TsSplash_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static TsSplash()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CurrentPhase = SplashPhase.SplashPhaseOne;
		WorldContext = null;
		KuroSplashVideo = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CurrentPhase = SplashPhase.SplashPhaseOne;
		WorldContext = null;
		KuroSplashVideo = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public void Init(UObject worldContext)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (UKismetSystemLibrary.GetCommandLine().Contains("-SkipSplash"))
		{
			UGameplayStatics.OpenLevel(worldContext, new FName("/Game/Aki/Map/Launch/Bootstrap"), true, "");
			return;
		}
		WorldContext = worldContext;
		DoInit(worldContext);
		UObjectExtensions.GetWorld(worldContext).AuthorityGameMode.bUseSeamlessTravel = true;
		ShowSplashView();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public float GetDelay()
	{
		return 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	private void ChangeToPhaseOne()
	{
		if (SplashRegionBlockLib.ShouldBlockPhaseOne())
		{
			if (LauncherLanguageLib.Instance.GetPackageLanguage() == "ko")
			{
				ChangeToPhaseSpecial();
			}
			else
			{
				ChangeToPhaseThree();
			}
			return;
		}
		CurrentPhase = SplashPhase.SplashPhaseOne;
		KuroSplashVideo.PlayAnimationLogo(() =>
		{
			if (LauncherLanguageLib.Instance.GetPackageLanguage() == "ko")
			{
				ChangeToPhaseSpecial();
			}
			else
			{
				ChangeToPhaseThree();
			}
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	private void ChangeToPhaseSpecial()
	{
		CurrentPhase = SplashPhase.SplashPhaseSpecial;
		KuroSplashVideo.PlayPreventAddictionAnimation(ChangeToPhaseThree);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	private void ChangeToPhaseThree()
	{
		CurrentPhase = SplashPhase.SplashPhaseThree;
		KuroSplashVideo.PlayCautionAnimation(ChangeScene);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public void ShowSplashView()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		KuroSplashVideo = new SplashUiView();
		InitAndPrepareAsync();
		[AsyncStateMachine(typeof(_003C_003CShowSplashView_003Eg__InitAndPrepareAsync_007C11_0_003Ed))]
		UniTask InitAndPrepareAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CShowSplashView_003Eg__InitAndPrepareAsync_007C11_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CShowSplashView_003Eg__InitAndPrepareAsync_007C11_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public void ChangeScene()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		KuroSplashVideo.StopCurrentAnimation();
		KuroSplashVideo.Destroy();
		UGameplayStatics.OpenLevel(WorldContext, new FName("/Game/Aki/Map/Launch/Bootstrap"), true, "");
	}

	private static void DoInit(UObject worldContext)
	{
		AppUtil.SetWorldContext(worldContext);
		CloudGameManagerLauncher.Instance.Init();
		LauncherStorageLib.Instance.Initialize();
		LauncherResourceLib.Instance.Initialize();
		LauncherConfigLib.Instance.Initialize();
		LauncherLanguageLib.Instance.Initialize(UKuroStaticLibrary.IsEditor(worldContext));
		LauncherGameSettingLib.Instance.Initialize();
		SplashRegionBlockLib.Initialize();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Launcher/TsSplash.TsSplash_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSplash()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSplash(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSplash(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_Init_Implementation(__Init_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->worldContext);
		Init(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_GetDelay_Implementation(__GetDelay_FunctionParams* __Params)
	{
		__Params->__Result = GetDelay();
	}

	protected virtual void __CPPCALL_ChangeToPhaseOne_Implementation()
	{
		ChangeToPhaseOne();
	}

	protected virtual void __CPPCALL_ChangeToPhaseSpecial_Implementation()
	{
		ChangeToPhaseSpecial();
	}

	protected virtual void __CPPCALL_ChangeToPhaseThree_Implementation()
	{
		ChangeToPhaseThree();
	}

	protected virtual void __CPPCALL_ShowSplashView_Implementation()
	{
		ShowSplashView();
	}

	protected virtual void __CPPCALL_ChangeScene_Implementation()
	{
		ChangeScene();
	}
}
