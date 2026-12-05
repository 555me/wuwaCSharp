using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LinkCharacter : IFlatbufferObject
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

	public int RoleId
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

	public int NeedLoadMesh
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CharacterDataAsset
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

	public int WeaponMeshListLength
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

	public int WeaponAnimListLength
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

	public int CompNameListLength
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

	public string RoleLinkAudio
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LinkCharacter GetRootAsLinkCharacter(ByteBuffer _bb)
	{
		return GetRootAsLinkCharacter(_bb, default);
	}

	public static LinkCharacter GetRootAsLinkCharacter(ByteBuffer _bb, LinkCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LinkCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCharacterDataAssetBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCharacterDataAssetArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string WeaponMeshList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string WeaponAnimList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string CompNameList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetRoleLinkAudioBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetRoleLinkAudioArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public string[] CompNameList()
	{
		return CompNameListIter().ToArray();
	}

	public IEnumerable<string> CompNameListIter()
	{
		int length = CompNameListLength;
		for (int i = 0; i < length; i++)
		{
			string text = CompNameList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] WeaponAnimList()
	{
		return WeaponAnimListIter().ToArray();
	}

	public IEnumerable<string> WeaponAnimListIter()
	{
		int length = WeaponAnimListLength;
		for (int i = 0; i < length; i++)
		{
			string text = WeaponAnimList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] WeaponMeshList()
	{
		return WeaponMeshListIter().ToArray();
	}

	public IEnumerable<string> WeaponMeshListIter()
	{
		int length = WeaponMeshListLength;
		for (int i = 0; i < length; i++)
		{
			string text = WeaponMeshList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
