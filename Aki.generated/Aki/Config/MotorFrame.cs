using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFrame : IFlatbufferObject
{
	private Table __p;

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

	public bool DefaultFlag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Show
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int GroupId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int QualityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SortIndex
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ModelId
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

	public int Wing
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ModelBuffLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ModelAnim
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

	public string ModelIconPath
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

	public string IconBig
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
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

	public string PresetIcon
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconMiddle
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Title
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SubTitle
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TypeDescription
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgDescription
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ObtainedShowDescription
	{
		get
		{
			int num = __p.__offset(50);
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

	public static MotorFrame GetRootAsMotorFrame(ByteBuffer _bb)
	{
		return GetRootAsMotorFrame(_bb, default);
	}

	public static MotorFrame GetRootAsMotorFrame(ByteBuffer _bb, MotorFrame obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFrame __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long ModelBuff(int j)
	{
		int num = __p.__offset(20);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetModelBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(20, 8));
	}

	public long[] GetModelBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(20) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetModelAnimBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetModelAnimArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModelIconPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetModelIconPathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBigBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetIconBigArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPresetIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetPresetIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubTitleBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSubTitleArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public int[] ItemAccess()
	{
		return GetItemAccessArray();
	}

	public IEnumerable<int> ItemAccessIter()
	{
		int length = ItemAccessLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemAccess(i);
		}
	}

	public long[] ModelBuff()
	{
		return GetModelBuffArray();
	}

	public IEnumerable<long> ModelBuffIter()
	{
		int length = ModelBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return ModelBuff(i);
		}
	}
}
