using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EdgeRunnerLordGym : IFlatbufferObject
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

	public int ActivityId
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

	public int IsHard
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

	public int InstId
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

	public int PlayId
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

	public int RewardId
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

	public int TrialRoleLength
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

	public int UpRoleLength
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

	public string LevelTitle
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

	public string Title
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

	public string BuffDesc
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

	public int BuffNumLength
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

	public int Level
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MeshId
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ZoomLength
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

	public int LocationLength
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

	public int RotatorLength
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

	public string LordUISceneEffect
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

	public string MaterialController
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

	public string StandAnim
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

	public static EdgeRunnerLordGym GetRootAsEdgeRunnerLordGym(ByteBuffer _bb)
	{
		return GetRootAsEdgeRunnerLordGym(_bb, default);
	}

	public static EdgeRunnerLordGym GetRootAsEdgeRunnerLordGym(ByteBuffer _bb, EdgeRunnerLordGym obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EdgeRunnerLordGym __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TrialRole(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrialRoleBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetTrialRoleArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int UpRole(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUpRoleBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetUpRoleArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelTitleBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetLevelTitleArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBuffDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public string BuffNum(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public float Zoom(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetZoomBytes()
	{
		return __p.__vector_as_span<float>(32, 4);
	}

	public float[] GetZoomArray()
	{
		return __p.__vector_as_array<float>(32) ?? Array.Empty<float>();
	}

	public float Location(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetLocationBytes()
	{
		return __p.__vector_as_span<float>(34, 4);
	}

	public float[] GetLocationArray()
	{
		return __p.__vector_as_array<float>(34) ?? Array.Empty<float>();
	}

	public float Rotator(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRotatorBytes()
	{
		return __p.__vector_as_span<float>(36, 4);
	}

	public float[] GetRotatorArray()
	{
		return __p.__vector_as_array<float>(36) ?? Array.Empty<float>();
	}

	public Span<byte> GetLordUISceneEffectBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetLordUISceneEffectArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMaterialControllerBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetMaterialControllerArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStandAnimBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetStandAnimArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public string[] BuffNum()
	{
		return BuffNumIter().ToArray();
	}

	public IEnumerable<string> BuffNumIter()
	{
		int length = BuffNumLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffNum(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public float[] Location()
	{
		return GetLocationArray();
	}

	public IEnumerable<float> LocationIter()
	{
		int length = LocationLength;
		for (int i = 0; i < length; i++)
		{
			yield return Location(i);
		}
	}

	public float[] Rotator()
	{
		return GetRotatorArray();
	}

	public IEnumerable<float> RotatorIter()
	{
		int length = RotatorLength;
		for (int i = 0; i < length; i++)
		{
			yield return Rotator(i);
		}
	}

	public int[] TrialRole()
	{
		return GetTrialRoleArray();
	}

	public IEnumerable<int> TrialRoleIter()
	{
		int length = TrialRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrialRole(i);
		}
	}

	public int[] UpRole()
	{
		return GetUpRoleArray();
	}

	public IEnumerable<int> UpRoleIter()
	{
		int length = UpRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return UpRole(i);
		}
	}

	public float[] Zoom()
	{
		return GetZoomArray();
	}

	public IEnumerable<float> ZoomIter()
	{
		int length = ZoomLength;
		for (int i = 0; i < length; i++)
		{
			yield return Zoom(i);
		}
	}
}
