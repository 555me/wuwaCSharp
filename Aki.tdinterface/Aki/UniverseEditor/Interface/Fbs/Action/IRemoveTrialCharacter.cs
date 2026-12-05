using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveTrialCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CharacterId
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

	public int CharacterGroupLength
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

	public bool IsRemoveTips
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableSeamlessTeamSwitch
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

	public bool OnlyLowMemoryDeviceExecute
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemoveTrialCharacter GetRootAsIRemoveTrialCharacter(ByteBuffer _bb)
	{
		return GetRootAsIRemoveTrialCharacter(_bb, default);
	}

	public static IRemoveTrialCharacter GetRootAsIRemoveTrialCharacter(ByteBuffer _bb, IRemoveTrialCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveTrialCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int CharacterGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCharacterGroupBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetCharacterGroupArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IRemoveTrialCharacter> CreateIRemoveTrialCharacter(FlatBufferBuilder builder, int CharacterId = 0, VectorOffset CharacterGroupOffset = default(VectorOffset), bool IsRemoveTips = false, bool EnableSeamlessTeamSwitch = false, bool OnlyLowMemoryDeviceExecute = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddCharacterGroup(builder, CharacterGroupOffset);
		AddCharacterId(builder, CharacterId);
		AddNullMask(builder, NullMask);
		AddOnlyLowMemoryDeviceExecute(builder, OnlyLowMemoryDeviceExecute);
		AddEnableSeamlessTeamSwitch(builder, EnableSeamlessTeamSwitch);
		AddIsRemoveTips(builder, IsRemoveTips);
		return EndIRemoveTrialCharacter(builder);
	}

	public static void StartIRemoveTrialCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddCharacterId(FlatBufferBuilder builder, int characterId)
	{
		builder.AddInt(0, characterId, 0);
	}

	public static void AddCharacterGroup(FlatBufferBuilder builder, VectorOffset characterGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, characterGroupOffset.Value, 0);
	}

	public static VectorOffset CreateCharacterGroupVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCharacterGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsRemoveTips(FlatBufferBuilder builder, bool isRemoveTips)
	{
		builder.AddBool(2, isRemoveTips, false);
	}

	public static void AddEnableSeamlessTeamSwitch(FlatBufferBuilder builder, bool enableSeamlessTeamSwitch)
	{
		builder.AddBool(3, enableSeamlessTeamSwitch, false);
	}

	public static void AddOnlyLowMemoryDeviceExecute(FlatBufferBuilder builder, bool onlyLowMemoryDeviceExecute)
	{
		builder.AddBool(4, onlyLowMemoryDeviceExecute, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IRemoveTrialCharacter> EndIRemoveTrialCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveTrialCharacter>(builder.EndTable());
	}

	public IRemoveTrialCharacterT UnPack()
	{
		IRemoveTrialCharacterT removeTrialCharacterT = new IRemoveTrialCharacterT();
		UnPackTo(removeTrialCharacterT);
		return removeTrialCharacterT;
	}

	public void UnPackTo(IRemoveTrialCharacterT _o)
	{
		_o.CharacterId = CharacterId;
		_o.CharacterGroup = new List<int>();
		for (int i = 0; i < CharacterGroupLength; i++)
		{
			_o.CharacterGroup.Add(CharacterGroup(i));
		}
		_o.IsRemoveTips = IsRemoveTips;
		_o.EnableSeamlessTeamSwitch = EnableSeamlessTeamSwitch;
		_o.OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute;
		_o.NullMask = NullMask;
	}

	public static Offset<IRemoveTrialCharacter> Pack(FlatBufferBuilder builder, IRemoveTrialCharacterT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset characterGroupOffset = default;
		if (_o.CharacterGroup != null)
		{
			int[] data = _o.CharacterGroup.ToArray();
			characterGroupOffset = CreateCharacterGroupVector(builder, data);
		}
		return CreateIRemoveTrialCharacter(builder, _o.CharacterId, characterGroupOffset, _o.IsRemoveTips, _o.EnableSeamlessTeamSwitch, _o.OnlyLowMemoryDeviceExecute, _o.NullMask);
	}
}
