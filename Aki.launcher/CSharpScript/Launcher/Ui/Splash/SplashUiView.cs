using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.Splash;

public class SplashUiView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int NameA = 0;

		public const int NameB = 1;

		public const int LogoItem = 2;

		public const int LogoTexture = 3;

		public const int TipItem = 4;

		public const int TxtTipTitle = 5;

		public const int TxtTip = 6;

		public const int TxtLoading = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UObject worldContext;

		public SplashUiView _003C_003E4__this;

		private Awaiter<AActor> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SplashUiView splashUiView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					if (CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform())
					{
						UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
						gameUserSettings.SetFrameRateLimit(30f);
						gameUserSettings.SetFramePace(30);
						gameUserSettings.ApplySettings(true);
						UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "r.DepthOfFieldQuality 0", (APlayerController)null);
						UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "r.ScreenPercentage 80", (APlayerController)null);
					}
					splashUiView.WorldContext = worldContext;
					val2 = LaunchUtil.LoadResourceAsync("/Game/Aki/UI/Module/HotFix/Prefab/ScreenSpaceUIRoot.ScreenSpaceUIRoot", splashUiView.WorldContext, null, splashUiView.OnUiRootLoadCallback, "Launch.Ui").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitAsync_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_00eb;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00eb:
					val2.GetResult();
					val2 = LaunchUtil.LoadResourceAsync("/Game/Aki/UI/Module/HotFix/Prefab/UiView_LoginLogo.UiView_LoginLogo", splashUiView.WorldContext, splashUiView.UiRoot.RootComponent, splashUiView.OnViewLoadCallback, "Launch.Ui").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitAsync_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_0170;
					IL_0170:
					val2.GetResult();
					val3 = splashUiView.LoadResourceAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				splashUiView.OnInitAndShow();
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
	private struct _003CInitTextureAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SplashUiView _003C_003E4__this;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SplashUiView splashUiView = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				string name;
				UTexture result;
				switch (num)
				{
				default:
					val = splashUiView.LoadTextureAsync(splashUiView.LogoName + splashUiView.LanguageSuffixName).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CInitTextureAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0090;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019e;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0113:
					result = val.GetResult();
					splashUiView.GameSplashTexture = result;
					goto IL_0122;
					IL_0090:
					result = val.GetResult();
					splashUiView.GameSplashTexture = result;
					if (splashUiView.GameSplashTexture == null)
					{
						val = splashUiView.LoadTextureAsync(splashUiView.LogoName + splashUiView.DefaultLanguageSuffixName).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CInitTextureAsync_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_0113;
					}
					goto IL_0122;
					IL_0122:
					name = splashUiView.CompanyName + splashUiView.LanguageSuffixName;
					if (splashUiView.GetIfGlobal())
					{
						name = "Company_en";
					}
					val = splashUiView.LoadTextureAsync(name).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CInitTextureAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_019e;
					IL_019e:
					result = val.GetResult();
					splashUiView.LogoTexture = result;
					if (splashUiView.LogoTexture == null)
					{
						val = splashUiView.LoadTextureAsync(splashUiView.CompanyName + splashUiView.DefaultLanguageSuffixName).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CInitTextureAsync_003Ed__30>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				result = val.GetResult();
				splashUiView.LogoTexture = result;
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
	private struct _003CLoadResourceAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SplashUiView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SplashUiView splashUiView = _003C_003E4__this;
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
						goto IL_00cf;
					}
					val2 = splashUiView.LoadTableAsync("/Game/Aki/HotPatch/Splash/SplashTable.SplashTable");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadResourceAsync_003Ed__15>(ref val, ref this);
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
				val2 = splashUiView.InitTextureAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadResourceAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_00cf;
				IL_00cf:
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
	private struct _003CLoadTableAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SplashUiView _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					SplashUiView splashUiView = _003C_003E4__this;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					LauncherResourceLib.Instance.LoadAsync<UDataTable>(path, (Action<UDataTable?, string>)((UDataTable? prefabAsset, string p) =>
					{
						splashUiView.DataTable = prefabAsset;
						splashUiView.DataMap = LaunchUtil.GetDataTableMap(splashUiView.DataTable, "path");
						tcs.TrySetResult();
					}), 0, "Launch.Ui");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTableAsync_003Ed__33>(ref val, ref this);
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
	private struct _003CLoadTextureAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UTexture> _003C_003Et__builder;

		public SplashUiView _003C_003E4__this;

		public string name;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SplashUiView splashUiView = _003C_003E4__this;
			UTexture result;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (splashUiView.DataMap != null && splashUiView.DataMap.TryGetValue(name, out string value))
				{
					UniTaskCompletionSource<UTexture?> tcs = new UniTaskCompletionSource<UTexture>();
					LauncherResourceLib.Instance.LoadAsync<UTexture>(value, (Action<UTexture?, string>)((UTexture? texture, string p) =>
					{
						if (texture != null)
						{
							tcs.TrySetResult(texture);
						}
						else
						{
							tcs.TrySetResult((UTexture)null);
						}
					}), 0, "Launch.Ui");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CLoadTextureAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00c7;
				}
				result = null;
				goto end_IL_000e;
				IL_00c7:
				result = val.GetResult();
				end_IL_000e:;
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

	private const string ENCOMPANYNAME = "Company_en";

	private AActor? UiRoot;

	private AUIBaseActor? UiActor;

	private UObject? WorldContext;

	private string? CurrentSequenceName;

	private string? LanguageSuffixName;

	private string? DefaultLanguageSuffixName;

	private readonly string CompanyName = "Company_";

	private readonly string LogoName = "WutheringWave_";

	private UTexture? LogoTexture;

	private UTexture? GameSplashTexture;

	private UDataTable? DataTable;

	private Dictionary<string, string>? DataMap = new Dictionary<string, string>();

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__14))]
	public UniTask InitAsync(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadResourceAsync_003Ed__15))]
	protected UniTask LoadResourceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadResourceAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadResourceAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnUiRootLoadCallback(AActor actor)
	{
		UiRoot = actor;
	}

	private void OnViewLoadCallback(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
		AActor owner = ((UActorComponent)RootItem).GetOwner();
		UiActor = (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
	}

	protected override void OnStart()
	{
		LanguageSuffixName = LauncherLanguageLib.Instance.PackageLanguage;
		DefaultLanguageSuffixName = LauncherLanguageLib.Instance.GetDefaultCulture(LanguageSuffixName);
	}

	protected override void OnBeforeDestroy()
	{
		if (DataTable != null)
		{
			DataTable = null;
		}
		UiActor = null;
		DataMap = null;
		LogoTexture = null;
		GameSplashTexture = null;
		LanguageSuffixName = null;
		DefaultLanguageSuffixName = null;
	}

	private void OnInitAndShow()
	{
		UpdateTexture();
		UpdateText();
	}

	private void UpdateTexture()
	{
		((UUITextureBase)GetTexture(3)).SetTexture(LogoTexture);
		((UUITextureBase)GetTexture(3)).SetSizeFromTexture();
		if (GetIfGlobal())
		{
			((UUIItem)GetTexture(3)).SetUIActive(true);
		}
	}

	private bool GetIfGlobal()
	{
		return BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	private void UpdateText()
	{
		bool ifGlobal = GetIfGlobal();
		LauncherLog.Instance.Info("TsSplash", ("ifglobal", (object)ifGlobal));
		string localText = GetLocalText(LanguageSuffixName, "SplashCautionTitle");
		if (localText == "" || localText == null)
		{
			localText = GetLocalText(DefaultLanguageSuffixName, "SplashCautionTitle");
		}
		GetText(5).SetText(localText, true);
		string localText2 = GetLocalText(LanguageSuffixName, "SplashCautionContent");
		if (localText2 == "" || localText2 == null)
		{
			localText2 = GetLocalText(DefaultLanguageSuffixName, "SplashCautionContent");
		}
		GetText(6).SetText(localText2, true);
		string localText3 = GetLocalText(LanguageSuffixName, "SplashLoading");
		if (localText3 == "" || localText3 == null)
		{
			localText3 = GetLocalText(DefaultLanguageSuffixName, "SplashLoading");
		}
		GetText(7).SetText(localText3, true);
		string text = "";
		if (!ifGlobal)
		{
			text = GetLocalText(LanguageSuffixName, "SplashHealthyGamingAdvisory");
			if (text == "" || text == null)
			{
				text = GetLocalText(DefaultLanguageSuffixName, "SplashHealthyGamingAdvisory");
			}
		}
		GetText(0).SetText(text, true);
		string text2 = "";
		if (!ifGlobal)
		{
			text2 = GetLocalText(LanguageSuffixName, "SplashCopyrightInformation");
			if (text2 == "" || text2 == null)
			{
				text2 = GetLocalText(DefaultLanguageSuffixName, "SplashCopyrightInformation");
			}
		}
		GetText(1).SetText(text2, true);
	}

	public void PlayAnimationLogo(Action? finishCallback = null)
	{
		if (GetIfGlobal())
		{
			PlaySequenceByName("LogoAnimation", finishCallback);
		}
		else
		{
			PlaySequenceByName("LogoAnimationMain", finishCallback);
		}
	}

	public void PlayWuthering(Action? finishCallback = null)
	{
		PlaySequenceByName("WutheringWaveAnimation", finishCallback);
	}

	public void PlayCautionAnimation(Action? finishCallback = null)
	{
		PlaySequenceByName("CautionAnimation", finishCallback);
	}

	public void PlayPreventAddictionAnimation(Action? finishCallback = null)
	{
		PlaySequenceByName("PreventAddiction", finishCallback);
	}

	public void StopCurrentAnimation()
	{
		StopCurrentSequence();
	}

	private string GetLocalText(string culture, string textTableId)
	{
		return LauncherConfigLib.Instance.GetHotPatchText(textTableId) ?? "";
	}

	[AsyncStateMachine(typeof(_003CInitTextureAsync_003Ed__30))]
	private UniTask InitTextureAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTextureAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTextureAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySequenceByName(string name, Action? finishCallback = null)
	{
		StopCurrentSequence();
		USequencePlayContext sequencePlayContextOfKey = UiActor.GetSequencePlayContextOfKey(name);
		if (sequencePlayContextOfKey != null)
		{
			sequencePlayContextOfKey.OnFinish.Bind((Action)(() =>
			{
				CurrentSequenceName = null;
				finishCallback?.Invoke();
			}));
			CurrentSequenceName = name;
			sequencePlayContextOfKey.ExecutePlay();
		}
	}

	private void StopCurrentSequence()
	{
		if (CurrentSequenceName != null)
		{
			ALevelSequenceActor sequencePlayerByKey = UiActor.GetSequencePlayerByKey(CurrentSequenceName);
			if (sequencePlayerByKey != null)
			{
				AUIBaseActor? uiActor = UiActor;
				string? currentSequenceName = CurrentSequenceName;
				FFrameTime time = ((UMovieSceneSequencePlayer)sequencePlayerByKey.SequencePlayer).GetDuration().Time;
				uiActor.SequenceJumpToSecondByKey(currentSequenceName, ref time);
				UiActor.StopSequenceByKey(CurrentSequenceName);
			}
			CurrentSequenceName = null;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadTableAsync_003Ed__33))]
	private UniTask LoadTableAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTableAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTableAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTextureAsync_003Ed__34))]
	private UniTask<UTexture?> LoadTextureAsync(string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTextureAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UTexture>.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTextureAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Destroy()
	{
		base.Destroy();
		if (UiRoot != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(UiRoot, true);
			UiRoot = null;
		}
		if (WorldContext != null)
		{
			WorldContext = null;
		}
	}
}
