using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ChildUiCameraMapping : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? BodyCameraSettingsNameMapCache;

	private FrozenDictionary<string, string>? UiCameraBlendNameMapCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ViewName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DefaultUiCameraSettingsName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsCheckSpecialState
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string SpecialStateCameraSettingName
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool BPlayLoadingCameraAnimation
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BodyTargetType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BodyCameraSettingsNameMapLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DefaultCameraBlendName
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int UiCameraBlendNameMapLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UiCameraDelayTime
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ChildUiCameraMapping GetRootAsChildUiCameraMapping(ByteBuffer _bb)
	{
		return GetRootAsChildUiCameraMapping(_bb, default);
	}

	public static ChildUiCameraMapping GetRootAsChildUiCameraMapping(ByteBuffer _bb, ChildUiCameraMapping obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ChildUiCameraMapping __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetViewNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetViewNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDefaultUiCameraSettingsNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDefaultUiCameraSettingsNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpecialStateCameraSettingNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSpecialStateCameraSettingNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public DicStringString? BodyCameraSettingsNameMap(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultCameraBlendNameBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDefaultCameraBlendNameArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public DicStringString? UiCameraBlendNameMap(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> BodyCameraSettingsNameMap()
	{
		return BodyCameraSettingsNameMapIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> BodyCameraSettingsNameMapIter()
	{
		int length = BodyCameraSettingsNameMapLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = BodyCameraSettingsNameMap(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> UiCameraBlendNameMap()
	{
		return UiCameraBlendNameMapIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> UiCameraBlendNameMapIter()
	{
		int length = UiCameraBlendNameMapLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = UiCameraBlendNameMap(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetBodyCameraSettingsNameMap(string key)
	{
		EnsureBodyCameraSettingsNameMapCacheIfNeeded();
		if (!BodyCameraSettingsNameMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetUiCameraBlendNameMap(string key)
	{
		EnsureUiCameraBlendNameMapCacheIfNeeded();
		if (!UiCameraBlendNameMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBodyCameraSettingsNameMapCacheIfNeeded()
	{
		if (BodyCameraSettingsNameMapCache == null)
		{
			BodyCameraSettingsNameMapCache = BodyCameraSettingsNameMapIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureUiCameraBlendNameMapCacheIfNeeded()
	{
		if (UiCameraBlendNameMapCache == null)
		{
			UiCameraBlendNameMapCache = UiCameraBlendNameMapIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetBodyCameraSettingsNameMapFrozenDict()
	{
		EnsureBodyCameraSettingsNameMapCacheIfNeeded();
		return BodyCameraSettingsNameMapCache;
	}

	public FrozenDictionary<string, string> GetUiCameraBlendNameMapFrozenDict()
	{
		EnsureUiCameraBlendNameMapCacheIfNeeded();
		return UiCameraBlendNameMapCache;
	}
}
