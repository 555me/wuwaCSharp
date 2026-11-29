using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CalabashMesh : IFlatbufferObject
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

	public int MeshId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OldEffectsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NewEffectsLength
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

	public int HideParaglider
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CalabashMesh GetRootAsCalabashMesh(ByteBuffer _bb)
	{
		return GetRootAsCalabashMesh(_bb, default);
	}

	public static CalabashMesh GetRootAsCalabashMesh(ByteBuffer _bb, CalabashMesh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CalabashMesh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string OldEffects(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string NewEffects(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] NewEffects()
	{
		return NewEffectsIter().ToArray();
	}

	public IEnumerable<string> NewEffectsIter()
	{
		int length = NewEffectsLength;
		for (int i = 0; i < length; i++)
		{
			string text = NewEffects(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] OldEffects()
	{
		return OldEffectsIter().ToArray();
	}

	public IEnumerable<string> OldEffectsIter()
	{
		int length = OldEffectsLength;
		for (int i = 0; i < length; i++)
		{
			string text = OldEffects(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
