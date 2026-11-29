using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadResourceTrialCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERemovePreloadResourceObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return (ERemovePreloadResourceObjectType)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemovePreloadResourceTrialCharacter GetRootAsIRemovePreloadResourceTrialCharacter(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadResourceTrialCharacter(_bb, default);
	}

	public static IRemovePreloadResourceTrialCharacter GetRootAsIRemovePreloadResourceTrialCharacter(ByteBuffer _bb, IRemovePreloadResourceTrialCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadResourceTrialCharacter __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IRemovePreloadResourceTrialCharacter> CreateIRemovePreloadResourceTrialCharacter(FlatBufferBuilder builder, ERemovePreloadResourceObjectType Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter, VectorOffset CharacterGroupOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCharacterGroup(builder, CharacterGroupOffset);
		AddType(builder, Type);
		return EndIRemovePreloadResourceTrialCharacter(builder);
	}

	public static void StartIRemovePreloadResourceTrialCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERemovePreloadResourceObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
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

	public static Offset<IRemovePreloadResourceTrialCharacter> EndIRemovePreloadResourceTrialCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemovePreloadResourceTrialCharacter>(builder.EndTable());
	}

	public IRemovePreloadResourceTrialCharacterT UnPack()
	{
		IRemovePreloadResourceTrialCharacterT removePreloadResourceTrialCharacterT = new IRemovePreloadResourceTrialCharacterT();
		UnPackTo(removePreloadResourceTrialCharacterT);
		return removePreloadResourceTrialCharacterT;
	}

	public void UnPackTo(IRemovePreloadResourceTrialCharacterT _o)
	{
		_o.Type = Type;
		_o.CharacterGroup = new List<int>();
		for (int i = 0; i < CharacterGroupLength; i++)
		{
			_o.CharacterGroup.Add(CharacterGroup(i));
		}
	}

	public static Offset<IRemovePreloadResourceTrialCharacter> Pack(FlatBufferBuilder builder, IRemovePreloadResourceTrialCharacterT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIRemovePreloadResourceTrialCharacter(builder, _o.Type, characterGroupOffset);
	}
}
