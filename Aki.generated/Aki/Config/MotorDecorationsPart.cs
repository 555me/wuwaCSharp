using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorDecorationsPart : IFlatbufferObject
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

	public string Icon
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

	public string IconSelect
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

	public int CameraIdsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DetailCameraIdsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HangPointsLength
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

	public int EditCameraIdsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EditDetailCameraIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorDecorationsPart GetRootAsMotorDecorationsPart(ByteBuffer _bb)
	{
		return GetRootAsMotorDecorationsPart(_bb, default);
	}

	public static MotorDecorationsPart GetRootAsMotorDecorationsPart(ByteBuffer _bb, MotorDecorationsPart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorDecorationsPart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSelectBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconSelectArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string CameraIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DetailCameraIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string HangPoints(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string EditCameraIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string EditDetailCameraIds(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] CameraIds()
	{
		return CameraIdsIter().ToArray();
	}

	public IEnumerable<string> CameraIdsIter()
	{
		int length = CameraIdsLength;
		for (int i = 0; i < length; i++)
		{
			string text = CameraIds(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DetailCameraIds()
	{
		return DetailCameraIdsIter().ToArray();
	}

	public IEnumerable<string> DetailCameraIdsIter()
	{
		int length = DetailCameraIdsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DetailCameraIds(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] EditCameraIds()
	{
		return EditCameraIdsIter().ToArray();
	}

	public IEnumerable<string> EditCameraIdsIter()
	{
		int length = EditCameraIdsLength;
		for (int i = 0; i < length; i++)
		{
			string text = EditCameraIds(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] EditDetailCameraIds()
	{
		return EditDetailCameraIdsIter().ToArray();
	}

	public IEnumerable<string> EditDetailCameraIdsIter()
	{
		int length = EditDetailCameraIdsLength;
		for (int i = 0; i < length; i++)
		{
			string text = EditDetailCameraIds(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] HangPoints()
	{
		return HangPointsIter().ToArray();
	}

	public IEnumerable<string> HangPointsIter()
	{
		int length = HangPointsLength;
		for (int i = 0; i < length; i++)
		{
			string text = HangPoints(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
