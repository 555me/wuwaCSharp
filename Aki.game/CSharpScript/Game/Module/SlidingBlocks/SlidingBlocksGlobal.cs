using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Data.Gameplay.Tetris;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksGlobal : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSettingData_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Bp_Tetris_C> _003C_003Et__builder;

		private Awaiter<Bp_Tetris_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Bp_Tetris_C settingDataAsset2;
			try
			{
				Awaiter<Bp_Tetris_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				Bp_Tetris_C? settingDataAsset = _settingDataAsset;
				if (settingDataAsset == null || !((UnrealObject)settingDataAsset).IsValid())
				{
					CustomPromise<Bp_Tetris_C?> loadType = new CustomPromise<Bp_Tetris_C>();
					ResourceSystem.Instance.LoadTypeAsync("Bp_Tetris_C", (Action)(() =>
					{
						ResourceSystem.Instance.LoadAsync<Bp_Tetris_C>("/Game/Aki/Data/Gameplay/Tetris/DA_TetrisSetting.DA_TetrisSetting", (Action<Bp_Tetris_C, string>)((Bp_Tetris_C? result, string _) =>
						{
							loadType.SetResult(result);
						}), 100, "js_undefined");
					}), "js_undefined");
					val = loadType.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Bp_Tetris_C>, _003CLoadSettingData_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00bc;
				}
				settingDataAsset2 = _settingDataAsset;
				goto end_IL_0007;
				IL_00bc:
				_settingDataAsset = val.GetResult();
				Bp_Tetris_C? settingDataAsset3 = _settingDataAsset;
				if (settingDataAsset3 == null || !((UnrealObject)settingDataAsset3).IsValid())
				{
					Log.Instance.Error((ELogModule)326, (ELogAuthor)19, "Load Setting Failed", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Data/Gameplay/Tetris/DA_TetrisSetting.DA_TetrisSetting")));
				}
				settingDataAsset2 = _settingDataAsset;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(settingDataAsset2);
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

	private const string SETTING_DA_PATH = "/Game/Aki/Data/Gameplay/Tetris/DA_TetrisSetting.DA_TetrisSetting";

	private static Bp_Tetris_C? _settingDataAsset;

	public static Bp_Tetris_C? Setting
	{
		get
		{
			if (_settingDataAsset != null)
			{
				return _settingDataAsset;
			}
			Log.Instance.Error((ELogModule)326, (ELogAuthor)19, "SettingDataAsset is null", default(ReadOnlySpan<(string, object)>));
			return null;
		}
	}

	static SlidingBlocksGlobal()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[AsyncStateMachine(typeof(_003CLoadSettingData_003Ed__5))]
	public static UniTask<Bp_Tetris_C?> LoadSettingData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSettingData_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Bp_Tetris_C>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSettingData_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void ClearSettingData()
	{
		_settingDataAsset = null;
	}

	public static string? GetMoveTrailEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModeTetrominoMoveTrailEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModeTetrominoMoveTrailEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetLineClearEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModeLineClearEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModeLineClearEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetTetrominoLockEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModeTetrominoLockEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModeTetrominoLockEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetTetrominoSpawnEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModeTetrominoSpawnEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModeTetrominoSpawnEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetPlayerDeadEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode <= 2)
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModePlayerDeadEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetPlayerOutlineEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModePlayerOutlineEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModePlayerOutlineEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetDeadFailEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModeFailEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModeFailEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static string? GetMinoDestroyEffectPath(ETetrisPlayMode mode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (Setting == null)
		{
			return result;
		}
		if ((int)mode > 1)
		{
			if ((int)mode == 2)
			{
				result = ((object)((FSoftObjectPtr)Setting.MainLineModeMinoDestroyEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			result = ((object)((FSoftObjectPtr)Setting.NormalModeMinoDestroyEffect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
		}
		return result;
	}

	public static void CreateStaticDefaultValue()
	{
		_settingDataAsset = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_settingDataAsset = null;
	}
}
