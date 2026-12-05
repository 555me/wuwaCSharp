using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;
using CSharpScript.Game.Common;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class GuqinSubModel : MusicalInstrumentSubModel
{
	private const int GUQIN_CONFIG_ID = 800001;

	private const int GUQIN_KEY_CONFIGS_FB_LRU_CAPACITY = 50;

	private readonly List<List<GuqinKeyConfig>> Configs = new List<List<GuqinKeyConfig>>();

	private readonly CacheLru<int, IInstrumentKeyConfigs> KeyConfigsFbLru = new CacheLru<int, IInstrumentKeyConfigs>(50, (Func<int, IInstrumentKeyConfigs>)((int configId) =>
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes($"{UBlueprintPathsLibrary.ProjectContentDir()}Aki/Config/UniverseEditorConfig/MusicalInstruments/{configId}.bytes");
		if (val == null)
		{
			return (IInstrumentKeyConfigs?)null;
		}
		IInstrumentConfig rootAsIInstrumentConfig = IInstrumentConfig.GetRootAsIInstrumentConfig(val);
		return IInstrumentKeyConfigs.Create(IInstrumentKeyConfigs.Create(rootAsIInstrumentConfig.KeyConfigs));
	}));

	public override EInstrumentType GetType()
	{
		return (EInstrumentType)0;
	}

	public override void OnRegister()
	{
		IInstrumentKeyConfigs val = KeyConfigsFbLru.Get(800001);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)340, (ELogAuthor)88, "古琴玩法:读取古琴按键配置FB数据失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IInstrumentKeyConfigs val2 = val;
		List<IInstrumentKeyAttribute> grids = val2.Grids;
		IInstrumentBoardSize boardSize = val2.BoardSize;
		for (int i = 0; i < boardSize.Y; i++)
		{
			List<GuqinKeyConfig> list = new List<GuqinKeyConfig>();
			for (int j = 0; j < boardSize.X; j++)
			{
				IInstrumentKeyAttribute val3 = grids[i * boardSize.X + j];
				list.Add(new GuqinKeyConfig
				{
					FundamentalToneAudioEvent = AudioSystem.Instance.parseAudioEventPath(val3.FundamentalToneAssetPath),
					OverToneAudioEvent = AudioSystem.Instance.parseAudioEventPath(val3.OverToneAssetPath),
					KeyIconPath = val3.TextureAssetPath
				});
			}
			Configs.Add(list);
		}
	}

	public GuqinKeyConfig? GetKeyConfig(int rowIndex, int columnIndex)
	{
		if (rowIndex < 0 || rowIndex >= Configs.Count || columnIndex < 0 || columnIndex >= Configs[rowIndex].Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("rowIndex", rowIndex);
			buffer[1] = ("columnIndex", columnIndex);
			instance.Error((ELogModule)340, (ELogAuthor)88, "古琴玩法:获取古琴按键配置数组越界", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return Configs[rowIndex][columnIndex];
	}

	public override void OnClear()
	{
		Configs.Clear();
	}
}
