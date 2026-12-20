using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct VehicleIntegration : IFlatbufferObject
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

	public int UsableCountryIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UsableStateIdsLength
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

	public int SortId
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

	public int PermittedTagsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static VehicleIntegration GetRootAsVehicleIntegration(ByteBuffer _bb)
	{
		return GetRootAsVehicleIntegration(_bb, default);
	}

	public static VehicleIntegration GetRootAsVehicleIntegration(ByteBuffer _bb, VehicleIntegration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public VehicleIntegration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int UsableCountryIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUsableCountryIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetUsableCountryIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int UsableStateIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUsableStateIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetUsableStateIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public string PermittedTags(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] PermittedTags()
	{
		return PermittedTagsIter().ToArray();
	}

	public IEnumerable<string> PermittedTagsIter()
	{
		int length = PermittedTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = PermittedTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] UsableCountryIds()
	{
		return GetUsableCountryIdsArray();
	}

	public IEnumerable<int> UsableCountryIdsIter()
	{
		int length = UsableCountryIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return UsableCountryIds(i);
		}
	}

	public int[] UsableStateIds()
	{
		return GetUsableStateIdsArray();
	}

	public IEnumerable<int> UsableStateIdsIter()
	{
		int length = UsableStateIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return UsableStateIds(i);
		}
	}
}
