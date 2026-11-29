using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhotoFightActivity : IFlatbufferObject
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

	public int InstId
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

	public int PreInstId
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

	public int TrailRoleLength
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

	public int PreSelectRoleListLength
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

	public int TargetRolesLength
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

	public string LevelName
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

	public string LevelSimpleName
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

	public bool IsDifficulty
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string RoleBigTexture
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

	public int TaskDescriptionTextLength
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

	public string NpcHeadIcon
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

	public string NpcDialogue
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

	public int LoadingId
	{
		get
		{
			int num = __p.__offset(32);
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

	public static PhotoFightActivity GetRootAsPhotoFightActivity(ByteBuffer _bb)
	{
		return GetRootAsPhotoFightActivity(_bb, default);
	}

	public static PhotoFightActivity GetRootAsPhotoFightActivity(ByteBuffer _bb, PhotoFightActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhotoFightActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TrailRole(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrailRoleBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetTrailRoleArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int PreSelectRoleList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreSelectRoleListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPreSelectRoleListArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int TargetRoles(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetRolesBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetTargetRolesArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetLevelNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelSimpleNameBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetLevelSimpleNameArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBigTextureBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetRoleBigTextureArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public string TaskDescriptionText(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetNpcHeadIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetNpcHeadIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcDialogueBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetNpcDialogueArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int[] PreSelectRoleList()
	{
		return GetPreSelectRoleListArray();
	}

	public IEnumerable<int> PreSelectRoleListIter()
	{
		int length = PreSelectRoleListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreSelectRoleList(i);
		}
	}

	public int[] TargetRoles()
	{
		return GetTargetRolesArray();
	}

	public IEnumerable<int> TargetRolesIter()
	{
		int length = TargetRolesLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetRoles(i);
		}
	}

	public string[] TaskDescriptionText()
	{
		return TaskDescriptionTextIter().ToArray();
	}

	public IEnumerable<string> TaskDescriptionTextIter()
	{
		int length = TaskDescriptionTextLength;
		for (int i = 0; i < length; i++)
		{
			string text = TaskDescriptionText(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TrailRole()
	{
		return GetTrailRoleArray();
	}

	public IEnumerable<int> TrailRoleIter()
	{
		int length = TrailRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrailRole(i);
		}
	}
}
