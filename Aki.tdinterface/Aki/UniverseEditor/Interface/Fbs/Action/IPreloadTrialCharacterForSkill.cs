using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPreloadTrialCharacterForSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPreloadObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return (EPreloadObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CharacterGroupNewLength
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

	public static IPreloadTrialCharacterForSkill GetRootAsIPreloadTrialCharacterForSkill(ByteBuffer _bb)
	{
		return GetRootAsIPreloadTrialCharacterForSkill(_bb, default);
	}

	public static IPreloadTrialCharacterForSkill GetRootAsIPreloadTrialCharacterForSkill(ByteBuffer _bb, IPreloadTrialCharacterForSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreloadTrialCharacterForSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICharacterGroupNew? CharacterGroupNew(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICharacterGroupNew).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPreloadTrialCharacterForSkill> CreateIPreloadTrialCharacterForSkill(FlatBufferBuilder builder, EPreloadObjectType Type = EPreloadObjectType.PreloadTrialCharacterForSkill, VectorOffset CharacterGroupNewOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCharacterGroupNew(builder, CharacterGroupNewOffset);
		AddType(builder, Type);
		return EndIPreloadTrialCharacterForSkill(builder);
	}

	public static void StartIPreloadTrialCharacterForSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPreloadObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCharacterGroupNew(FlatBufferBuilder builder, VectorOffset characterGroupNewOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, characterGroupNewOffset.Value, 0);
	}

	public static VectorOffset CreateCharacterGroupNewVector(FlatBufferBuilder builder, Offset<ICharacterGroupNew>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupNewVectorBlock(FlatBufferBuilder builder, Offset<ICharacterGroupNew>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICharacterGroupNew>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupNewVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICharacterGroupNew>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICharacterGroupNew>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupNewVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICharacterGroupNew>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCharacterGroupNewVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPreloadTrialCharacterForSkill> EndIPreloadTrialCharacterForSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreloadTrialCharacterForSkill>(builder.EndTable());
	}

	public IPreloadTrialCharacterForSkillT UnPack()
	{
		IPreloadTrialCharacterForSkillT preloadTrialCharacterForSkillT = new IPreloadTrialCharacterForSkillT();
		UnPackTo(preloadTrialCharacterForSkillT);
		return preloadTrialCharacterForSkillT;
	}

	public void UnPackTo(IPreloadTrialCharacterForSkillT _o)
	{
		_o.Type = Type;
		_o.CharacterGroupNew = new List<ICharacterGroupNewT>();
		for (int i = 0; i < CharacterGroupNewLength; i++)
		{
			_o.CharacterGroupNew.Add(CharacterGroupNew(i).HasValue ? CharacterGroupNew(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPreloadTrialCharacterForSkill> Pack(FlatBufferBuilder builder, IPreloadTrialCharacterForSkillT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset characterGroupNewOffset = default;
		if (_o.CharacterGroupNew != null)
		{
			Offset<ICharacterGroupNew>[] array = new Offset<ICharacterGroupNew>[_o.CharacterGroupNew.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICharacterGroupNew.Pack(builder, _o.CharacterGroupNew[i]);
			}
			characterGroupNewOffset = CreateCharacterGroupNewVector(builder, array);
		}
		return CreateIPreloadTrialCharacterForSkill(builder, _o.Type, characterGroupNewOffset);
	}
}
