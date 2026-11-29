using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KeySetting : IFlatbufferObject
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

	public int TypeId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExclusiveType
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

	public int InputControllerType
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

	public int SortId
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

	public string Name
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

	public int OpenViewType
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

	public string ButtonTextId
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

	public int ActionOrAxis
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

	public string ActionOrAxisName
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

	public bool CanCombination
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PcKeyIndex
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

	public int XBoxKeyIndex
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

	public int ConnectedKeySettingId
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

	public int ConnectedKeySettingIdListLength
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

	public int FollowConnectedKeySettingId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubKeySetting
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

	public float PcAxisValue
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float XBoxAxisValue
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsLock
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BothActionNameLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool BothActionSyncAllExclusive
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsCheckSameKey
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CanDisable
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int AllowKeysLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AllowMainKeysLength
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AllowSecondKeysLength
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string AllowKeysPool
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AllowMainKeysPool
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AllowSecondKeysPool
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DetailTextId
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool ShowLongPress
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlyWorkNotShow
	{
		get
		{
			int num = __p.__offset(68);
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

	public static KeySetting GetRootAsKeySetting(ByteBuffer _bb)
	{
		return GetRootAsKeySetting(_bb, default);
	}

	public static KeySetting GetRootAsKeySetting(ByteBuffer _bb, KeySetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KeySetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetButtonTextIdBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetButtonTextIdArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetActionOrAxisNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetActionOrAxisNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public int ConnectedKeySettingIdList(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConnectedKeySettingIdListBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetConnectedKeySettingIdListArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public string BothActionName(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string AllowKeys(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string AllowMainKeys(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string AllowSecondKeys(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetAllowKeysPoolBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetAllowKeysPoolArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAllowMainKeysPoolBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetAllowMainKeysPoolArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAllowSecondKeysPoolBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetAllowSecondKeysPoolArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailTextIdBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetDetailTextIdArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public string[] AllowKeys()
	{
		return AllowKeysIter().ToArray();
	}

	public IEnumerable<string> AllowKeysIter()
	{
		int length = AllowKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = AllowKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] AllowMainKeys()
	{
		return AllowMainKeysIter().ToArray();
	}

	public IEnumerable<string> AllowMainKeysIter()
	{
		int length = AllowMainKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = AllowMainKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] AllowSecondKeys()
	{
		return AllowSecondKeysIter().ToArray();
	}

	public IEnumerable<string> AllowSecondKeysIter()
	{
		int length = AllowSecondKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = AllowSecondKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] BothActionName()
	{
		return BothActionNameIter().ToArray();
	}

	public IEnumerable<string> BothActionNameIter()
	{
		int length = BothActionNameLength;
		for (int i = 0; i < length; i++)
		{
			string text = BothActionName(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ConnectedKeySettingIdList()
	{
		return GetConnectedKeySettingIdListArray();
	}

	public IEnumerable<int> ConnectedKeySettingIdListIter()
	{
		int length = ConnectedKeySettingIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConnectedKeySettingIdList(i);
		}
	}
}
