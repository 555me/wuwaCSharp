using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DrinksRoleInvite : IFlatbufferObject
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

	public int EntityId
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

	public int UnlockLevelConfigId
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

	public string LockTxt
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

	public int FirstAward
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

	public int DrinksFavor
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

	public int DrinksFavorBatchingLength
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

	public int DrinksFavorOrnament
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string DrinksLock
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

	public string DrinksUnlock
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

	public int CameraId
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string DrinkSequence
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

	public string AfterTalk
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

	public int AfterTalkStateIdLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string CupMesh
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

	public int CupZOffset
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string OrnamentCamera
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

	public int FlowRotationLength
	{
		get
		{
			int num = __p.__offset(40);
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

	public static DrinksRoleInvite GetRootAsDrinksRoleInvite(ByteBuffer _bb)
	{
		return GetRootAsDrinksRoleInvite(_bb, default);
	}

	public static DrinksRoleInvite GetRootAsDrinksRoleInvite(ByteBuffer _bb, DrinksRoleInvite obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DrinksRoleInvite __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLockTxtBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetLockTxtArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int DrinksFavorBatching(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDrinksFavorBatchingBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetDrinksFavorBatchingArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetDrinksLockBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDrinksLockArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDrinksUnlockBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetDrinksUnlockArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDrinkSequenceBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetDrinkSequenceArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAfterTalkBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetAfterTalkArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int AfterTalkStateId(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAfterTalkStateIdBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetAfterTalkStateIdArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetCupMeshBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetCupMeshArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOrnamentCameraBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetOrnamentCameraArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int FlowRotation(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFlowRotationBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetFlowRotationArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public int[] AfterTalkStateId()
	{
		return GetAfterTalkStateIdArray();
	}

	public IEnumerable<int> AfterTalkStateIdIter()
	{
		int length = AfterTalkStateIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return AfterTalkStateId(i);
		}
	}

	public int[] DrinksFavorBatching()
	{
		return GetDrinksFavorBatchingArray();
	}

	public IEnumerable<int> DrinksFavorBatchingIter()
	{
		int length = DrinksFavorBatchingLength;
		for (int i = 0; i < length; i++)
		{
			yield return DrinksFavorBatching(i);
		}
	}

	public int[] FlowRotation()
	{
		return GetFlowRotationArray();
	}

	public IEnumerable<int> FlowRotationIter()
	{
		int length = FlowRotationLength;
		for (int i = 0; i < length; i++)
		{
			yield return FlowRotation(i);
		}
	}
}
