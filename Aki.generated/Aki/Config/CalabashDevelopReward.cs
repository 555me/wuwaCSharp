using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CalabashDevelopReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MonsterId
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

	public int InteractAreaId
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

	public int DevelopConditionLength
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

	public int MonsterInfoId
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

	public int AllExp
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

	public int SortId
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

	public int MonsterProbeId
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

	public string HandBookBp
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

	public int MonsterBodyType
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

	public string HandBookCamera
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

	public string MonsterNumber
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

	public int InteractionRadius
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

	public bool IsShow
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AllowVision
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsWorldInteractable
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string SpecialSkillName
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

	public string SpecialSkillDescription
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpecialSkillPicturePath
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

	public int VisionCoolDown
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

	public int InteractAreaListLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ItemAccess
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CalabashDevelopReward GetRootAsCalabashDevelopReward(ByteBuffer _bb)
	{
		return GetRootAsCalabashDevelopReward(_bb, default);
	}

	public static CalabashDevelopReward GetRootAsCalabashDevelopReward(ByteBuffer _bb, CalabashDevelopReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CalabashDevelopReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DevelopCondition(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDevelopConditionBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetDevelopConditionArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetHandBookBpBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetHandBookBpArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHandBookCameraBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetHandBookCameraArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMonsterNumberBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMonsterNumberArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpecialSkillNameBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetSpecialSkillNameArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpecialSkillDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSpecialSkillDescriptionArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpecialSkillPicturePathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSpecialSkillPicturePathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int InteractAreaList(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInteractAreaListBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetInteractAreaListArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int[] DevelopCondition()
	{
		return GetDevelopConditionArray();
	}

	public IEnumerable<int> DevelopConditionIter()
	{
		int length = DevelopConditionLength;
		for (int i = 0; i < length; i++)
		{
			yield return DevelopCondition(i);
		}
	}

	public int[] InteractAreaList()
	{
		return GetInteractAreaListArray();
	}

	public IEnumerable<int> InteractAreaListIter()
	{
		int length = InteractAreaListLength;
		for (int i = 0; i < length; i++)
		{
			yield return InteractAreaList(i);
		}
	}
}
