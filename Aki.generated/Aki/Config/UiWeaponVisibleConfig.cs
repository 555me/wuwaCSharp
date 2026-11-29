using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct UiWeaponVisibleConfig : IFlatbufferObject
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

	public int VisibleListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static UiWeaponVisibleConfig GetRootAsUiWeaponVisibleConfig(ByteBuffer _bb)
	{
		return GetRootAsUiWeaponVisibleConfig(_bb, default);
	}

	public static UiWeaponVisibleConfig GetRootAsUiWeaponVisibleConfig(ByteBuffer _bb, UiWeaponVisibleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public UiWeaponVisibleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public bool VisibleList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return false;
		}
		return __p.bb.Get(__p.__vector(num) + j) != 0;
	}

	public Span<bool> GetVisibleListBytes()
	{
		return __p.__vector_as_span<bool>(6, 1);
	}

	public bool[] GetVisibleListArray()
	{
		return __p.__vector_as_array<bool>(6) ?? Array.Empty<bool>();
	}

	public bool[] VisibleList()
	{
		return GetVisibleListArray();
	}

	public IEnumerable<bool> VisibleListIter()
	{
		int length = VisibleListLength;
		for (int i = 0; i < length; i++)
		{
			yield return VisibleList(i);
		}
	}
}
