using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GamePlayScanComposite : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int UId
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

	public int ScanInfosLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ItemMaterialDataPath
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

	public string NearVoiceEffectPath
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

	public string FarVoiceEffectPath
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

	public string ScanConcealEffectPath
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

	public float InteractionEffectInterval
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 8f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool ShowDistance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowInteractionEffect
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ClampToEllipse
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

	public string ScanAudioEvent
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

	public bool TriggerRoleAudio
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GamePlayScanComposite GetRootAsGamePlayScanComposite(ByteBuffer _bb)
	{
		return GetRootAsGamePlayScanComposite(_bb, default);
	}

	public static GamePlayScanComposite GetRootAsGamePlayScanComposite(ByteBuffer _bb, GamePlayScanComposite obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GamePlayScanComposite __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ScanInfos(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetScanInfosBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetScanInfosArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public Span<byte> GetItemMaterialDataPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetItemMaterialDataPathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNearVoiceEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNearVoiceEffectPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFarVoiceEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetFarVoiceEffectPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetScanConcealEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetScanConcealEffectPathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetScanAudioEventBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetScanAudioEventArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public int[] ScanInfos()
	{
		return GetScanInfosArray();
	}

	public IEnumerable<int> ScanInfosIter()
	{
		int length = ScanInfosLength;
		for (int i = 0; i < length; i++)
		{
			yield return ScanInfos(i);
		}
	}
}
