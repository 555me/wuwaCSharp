using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BattleLinkCharacter : IFlatbufferObject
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

	public int NeedLoadMesh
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

	public string CharacterDataAsset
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

	public string Seq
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

	public string Pose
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

	public string RogueSkillIcon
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

	public string RogueSkillDesc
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

	public int RogueSkillDescParamLength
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

	public string RogueSkillTitle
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

	public string RoleLinkAudio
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

	public int FormationSkillListLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsShowInTeamView
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BattleLinkCharacter GetRootAsBattleLinkCharacter(ByteBuffer _bb)
	{
		return GetRootAsBattleLinkCharacter(_bb, default);
	}

	public static BattleLinkCharacter GetRootAsBattleLinkCharacter(ByteBuffer _bb, BattleLinkCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BattleLinkCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCharacterDataAssetBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCharacterDataAssetArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSeqBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSeqArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPoseBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPoseArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRogueSkillIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRogueSkillIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRogueSkillDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetRogueSkillDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string RogueSkillDescParam(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetRogueSkillTitleBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetRogueSkillTitleArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleLinkAudioBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetRoleLinkAudioArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public int FormationSkillList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFormationSkillListBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetFormationSkillListArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int[] FormationSkillList()
	{
		return GetFormationSkillListArray();
	}

	public IEnumerable<int> FormationSkillListIter()
	{
		int length = FormationSkillListLength;
		for (int i = 0; i < length; i++)
		{
			yield return FormationSkillList(i);
		}
	}

	public string[] RogueSkillDescParam()
	{
		return RogueSkillDescParamIter().ToArray();
	}

	public IEnumerable<string> RogueSkillDescParamIter()
	{
		int length = RogueSkillDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = RogueSkillDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
