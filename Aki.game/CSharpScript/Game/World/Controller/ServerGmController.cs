using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller;

[Controller(0)]
public class ServerGmController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__5_0;

		internal void _003COnServerCommandNotify_003Eb__5_0(float _)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.CheckBoneNan false", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.PrintSkeletalMeshText false", (APlayerController)null);
			Log.Instance.Info((ELogModule)84, (ELogAuthor)6, "AnimErrorCheck End", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool AnimalDebug;

	public bool MingzhongzhiguiDebug;

	public bool ShowConfigVersion = true;

	private static ServerGmController? _Instance;

	public static ServerGmController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)27430, (Action<IMessage, CallbackStatus>)OnServerCommandNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27430);
		return true;
	}

	protected void OnServerCommandNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		ServerCommandNotify val = (ServerCommandNotify)msg;
		if (val.Cmd.StartsWith("GM "))
		{
			EventSystem.Instance.Emit(EEventName.RunGm, val.Cmd.Substring(3));
			return;
		}
		if (val.Cmd.StartsWith("AnimalDebug"))
		{
			AnimalDebug = true;
		}
		else if (val.Cmd.StartsWith("MingzhongzhiguiDebug"))
		{
			MingzhongzhiguiDebug = true;
		}
		else if (val.Cmd.StartsWith("AnimErrorCheck"))
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)6, "AnimErrorCheck Begin", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.CheckBoneNan true", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.PrintSkeletalMeshText true", (APlayerController)null);
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val2 = _003C_003Ec._003C_003E9__5_0;
			if (val2 == null)
			{
				TTimerAction val3 = (float _) =>
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.CheckBoneNan false", (APlayerController)null);
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.PrintSkeletalMeshText false", (APlayerController)null);
					Log.Instance.Info((ELogModule)84, (ELogAuthor)6, "AnimErrorCheck End", default(ReadOnlySpan<(string, object)>));
				};
				_003C_003Ec._003C_003E9__5_0 = val3;
				val2 = val3;
			}
			instance.Delay(val2, 3000f, (Stat)null, (string)null, true, 1f);
		}
		if (val.Cmd == "DumpLoadingAssets")
		{
			ResourceSystem.Instance.DebugDumpLoadingAssets();
		}
	}

	public static ServerGmController GetOrCreateInstance()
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
		_Instance = new ServerGmController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ServerGmController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
