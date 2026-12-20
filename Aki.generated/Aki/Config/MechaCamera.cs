using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaCamera : IFlatbufferObject
{
	private Table __p;

	private Dictionary<string, string>? OverviewUiCameraBlendNameMapCache;

	private Dictionary<string, string>? UiCameraBlendNameMapCache;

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

	public string UiCamera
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

	public bool AllowUiCameraRotate
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string UiCameraSettings
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UiCameraOffsetConfig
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

	public int UiCameraBlendNameMapLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DefaultUiCameraBlendName
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OverviewUiCamera
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool AllowOverviewUiCameraRotate
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string OverviewCameraSettings
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OverviewCameraOffsetConfig
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int OverviewUiCameraBlendNameMapLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DefaultOverviewUiCameraBlendName
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaCamera GetRootAsMechaCamera(ByteBuffer _bb)
	{
		return GetRootAsMechaCamera(_bb, default);
	}

	public static MechaCamera GetRootAsMechaCamera(ByteBuffer _bb, MechaCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUiCameraBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetUiCameraArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiCameraSettingsBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetUiCameraSettingsArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiCameraOffsetConfigBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetUiCameraOffsetConfigArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public DicStringString? UiCameraBlendNameMap(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultUiCameraBlendNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDefaultUiCameraBlendNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOverviewUiCameraBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetOverviewUiCameraArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOverviewCameraSettingsBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetOverviewCameraSettingsArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOverviewCameraOffsetConfigBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetOverviewCameraOffsetConfigArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public DicStringString? OverviewUiCameraBlendNameMap(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDefaultOverviewUiCameraBlendNameBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetDefaultOverviewUiCameraBlendNameArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Dictionary<string, string> OverviewUiCameraBlendNameMap()
	{
		return OverviewUiCameraBlendNameMapIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> OverviewUiCameraBlendNameMapIter()
	{
		int length = OverviewUiCameraBlendNameMapLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = OverviewUiCameraBlendNameMap(i);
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

	public string? GetOverviewUiCameraBlendNameMap(string key)
	{
		EnsureOverviewUiCameraBlendNameMapCacheIfNeeded();
		if (!OverviewUiCameraBlendNameMapCache.TryGetValue(key, out string value))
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

	private void EnsureOverviewUiCameraBlendNameMapCacheIfNeeded()
	{
		if (OverviewUiCameraBlendNameMapCache == null)
		{
			OverviewUiCameraBlendNameMapCache = OverviewUiCameraBlendNameMapIter().ToDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureUiCameraBlendNameMapCacheIfNeeded()
	{
		if (UiCameraBlendNameMapCache == null)
		{
			UiCameraBlendNameMapCache = UiCameraBlendNameMapIter().ToDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}
}
