using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlOpponent : IFlatbufferObject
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

	public string Name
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

	public int OccupationId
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

	public int WobblePlateId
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

	public string RoleIcon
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

	public string RoleBuffIcon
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

	public string SpineAtlasPath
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

	public string SpineSkeletonDataPath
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

	public string BlueprintPath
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

	public string ABpPath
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

	public string MontageIdle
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

	public string MontageAttack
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

	public string MontageAttackLoop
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

	public string MontageAttackEnd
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

	public string MontageSuccess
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

	public string MontageFail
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

	public int TrashTalkIdListLength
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

	public string AudioAttackStart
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

	public string AudioRoundWin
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

	public string HitDAPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoBrawlOpponent GetRootAsDangoBrawlOpponent(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlOpponent(_bb, default);
	}

	public static DangoBrawlOpponent GetRootAsDangoBrawlOpponent(ByteBuffer _bb, DangoBrawlOpponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlOpponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetRoleIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBuffIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRoleBuffIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineAtlasPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSpineAtlasPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonDataPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSpineSkeletonDataPathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBlueprintPathBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBlueprintPathArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetABpPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetABpPathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageIdleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMontageIdleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageAttackBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetMontageAttackArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageAttackLoopBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetMontageAttackLoopArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageAttackEndBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetMontageAttackEndArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageSuccessBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetMontageSuccessArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageFailBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetMontageFailArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public int TrashTalkIdList(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrashTalkIdListBytes()
	{
		return __p.__vector_as_span<int>(36, 4);
	}

	public int[] GetTrashTalkIdListArray()
	{
		return __p.__vector_as_array<int>(36) ?? Array.Empty<int>();
	}

	public Span<byte> GetAudioAttackStartBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetAudioAttackStartArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioRoundWinBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetAudioRoundWinArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHitDAPathBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetHitDAPathArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public int[] TrashTalkIdList()
	{
		return GetTrashTalkIdListArray();
	}

	public IEnumerable<int> TrashTalkIdListIter()
	{
		int length = TrashTalkIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrashTalkIdList(i);
		}
	}
}
