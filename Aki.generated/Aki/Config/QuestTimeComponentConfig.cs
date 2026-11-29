using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuestTimeComponentConfig : IFlatbufferObject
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

	public IntVector2D? Location
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IntVector2D).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Type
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

	public int StatusType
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

	public int ComponentIconLength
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

	public int MultiPersonAvatarLength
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

	public string ComponentQualityFrame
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

	public string ComponentQualityFrameHold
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

	public string HeadIconBgInTip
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

	public string TipsQualityBg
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

	public string TipsTitle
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

	public string TipsDesc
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

	public string TipsArea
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

	public string TipsStatusDesc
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

	public int AnimMovePointLength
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

	public int BranchFinishQuestNodeLength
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

	public string OnGoingDesc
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

	public int MoveSpeed
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 2000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PathSpeed
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 2000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string HeadLoopEffect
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

	public static QuestTimeComponentConfig GetRootAsQuestTimeComponentConfig(ByteBuffer _bb)
	{
		return GetRootAsQuestTimeComponentConfig(_bb, default);
	}

	public static QuestTimeComponentConfig GetRootAsQuestTimeComponentConfig(ByteBuffer _bb, QuestTimeComponentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuestTimeComponentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string ComponentIcon(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MultiPersonAvatar(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetComponentQualityFrameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetComponentQualityFrameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetComponentQualityFrameHoldBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetComponentQualityFrameHoldArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHeadIconBgInTipBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetHeadIconBgInTipArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTipsQualityBgArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsTitleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTipsTitleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsDescBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTipsDescArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsAreaBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetTipsAreaArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTipsStatusDescBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetTipsStatusDescArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public IntVector2D? AnimMovePoint(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(IntVector2D).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int BranchFinishQuestNode(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBranchFinishQuestNodeBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetBranchFinishQuestNodeArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public Span<byte> GetOnGoingDescBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetOnGoingDescArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHeadLoopEffectBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetHeadLoopEffectArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public IntVector2D[] AnimMovePoint()
	{
		return AnimMovePointIter().ToArray();
	}

	public IEnumerable<IntVector2D> AnimMovePointIter()
	{
		int length = AnimMovePointLength;
		for (int i = 0; i < length; i++)
		{
			IntVector2D? intVector2D = AnimMovePoint(i);
			if (intVector2D.HasValue)
			{
				yield return intVector2D.Value;
			}
		}
	}

	public int[] BranchFinishQuestNode()
	{
		return GetBranchFinishQuestNodeArray();
	}

	public IEnumerable<int> BranchFinishQuestNodeIter()
	{
		int length = BranchFinishQuestNodeLength;
		for (int i = 0; i < length; i++)
		{
			yield return BranchFinishQuestNode(i);
		}
	}

	public string[] ComponentIcon()
	{
		return ComponentIconIter().ToArray();
	}

	public IEnumerable<string> ComponentIconIter()
	{
		int length = ComponentIconLength;
		for (int i = 0; i < length; i++)
		{
			string text = ComponentIcon(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MultiPersonAvatar()
	{
		return MultiPersonAvatarIter().ToArray();
	}

	public IEnumerable<string> MultiPersonAvatarIter()
	{
		int length = MultiPersonAvatarLength;
		for (int i = 0; i < length; i++)
		{
			string text = MultiPersonAvatar(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
