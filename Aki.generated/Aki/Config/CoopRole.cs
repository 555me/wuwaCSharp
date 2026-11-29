using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CoopRole : IFlatbufferObject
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

	public string RoleName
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

	public string RoleInfo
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

	public bool Show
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

	public int UnlockQuestId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LevelUpRolePortrait
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RolePortrait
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

	public string RoleBG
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

	public string RoleHeadIcon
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

	public string PhotoPath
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

	public string BigPhotoPathM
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

	public string BigPhotoPathF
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

	public string SmallPhotoPathM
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

	public string SmallPhotoPathF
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CoopRole GetRootAsCoopRole(ByteBuffer _bb)
	{
		return GetRootAsCoopRole(_bb, default);
	}

	public static CoopRole GetRootAsCoopRole(ByteBuffer _bb, CoopRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CoopRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoleNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRoleNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleInfoBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRoleInfoArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelUpRolePortraitBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetLevelUpRolePortraitArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRolePortraitBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetRolePortraitArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBGBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetRoleBGArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetRoleHeadIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPhotoPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetPhotoPathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBigPhotoPathMBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBigPhotoPathMArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBigPhotoPathFBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBigPhotoPathFArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallPhotoPathMBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetSmallPhotoPathMArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallPhotoPathFBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetSmallPhotoPathFArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}
}
