using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GachaViewInfo : IFlatbufferObject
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

	public int Type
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

	public string SummaryTitle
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

	public string SummaryDescribe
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

	public string ThemeColor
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

	public Vector? EffectLocation
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string EffectPath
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

	public string TextTexture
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

	public string ContentTexturePath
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

	public string ContentTextureBgPath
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

	public string UnderBgTexturePath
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

	public string TagNotSelectedSpritePath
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

	public string TagSelectedSpritePath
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

	public string WeaponPrefabPath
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

	public string SpinePrefabResource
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

	public int UpListLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowIdListLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PreviewIdListLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TrialActivityId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TrialRoleId
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int JumpId
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ShopPrefabPath
	{
		get
		{
			int num = __p.__offset(46);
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

	public static GachaViewInfo GetRootAsGachaViewInfo(ByteBuffer _bb)
	{
		return GetRootAsGachaViewInfo(_bb, default);
	}

	public static GachaViewInfo GetRootAsGachaViewInfo(ByteBuffer _bb, GachaViewInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GachaViewInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSummaryTitleBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSummaryTitleArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSummaryDescribeBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSummaryDescribeArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetThemeColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetThemeColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextTextureBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTextTextureArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetContentTexturePathArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentTextureBgPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetContentTextureBgPathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnderBgTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetUnderBgTexturePathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTagNotSelectedSpritePathBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTagNotSelectedSpritePathArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTagSelectedSpritePathBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetTagSelectedSpritePathArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWeaponPrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetWeaponPrefabPathArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpinePrefabResourceBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSpinePrefabResourceArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public int UpList(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUpListBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetUpListArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public int ShowIdList(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowIdListBytes()
	{
		return __p.__vector_as_span<int>(36, 4);
	}

	public int[] GetShowIdListArray()
	{
		return __p.__vector_as_array<int>(36) ?? Array.Empty<int>();
	}

	public int PreviewIdList(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreviewIdListBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetPreviewIdListArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public Span<byte> GetShopPrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetShopPrefabPathArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public int[] PreviewIdList()
	{
		return GetPreviewIdListArray();
	}

	public IEnumerable<int> PreviewIdListIter()
	{
		int length = PreviewIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreviewIdList(i);
		}
	}

	public int[] ShowIdList()
	{
		return GetShowIdListArray();
	}

	public IEnumerable<int> ShowIdListIter()
	{
		int length = ShowIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowIdList(i);
		}
	}

	public int[] UpList()
	{
		return GetUpListArray();
	}

	public IEnumerable<int> UpListIter()
	{
		int length = UpListLength;
		for (int i = 0; i < length; i++)
		{
			yield return UpList(i);
		}
	}
}
