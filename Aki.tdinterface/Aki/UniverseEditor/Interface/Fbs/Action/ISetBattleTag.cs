using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBattleTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetBattleStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return (ESetBattleStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SetTagsLength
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

	public static ISetBattleTag GetRootAsISetBattleTag(ByteBuffer _bb)
	{
		return GetRootAsISetBattleTag(_bb, default);
	}

	public static ISetBattleTag GetRootAsISetBattleTag(ByteBuffer _bb, ISetBattleTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBattleTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISetEntityTag? SetTags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISetEntityTag).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISetBattleTag> CreateISetBattleTag(FlatBufferBuilder builder, ESetBattleStateType Type = ESetBattleStateType.SetBattleTag, VectorOffset SetTagsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSetTags(builder, SetTagsOffset);
		AddType(builder, Type);
		return EndISetBattleTag(builder);
	}

	public static void StartISetBattleTag(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESetBattleStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSetTags(FlatBufferBuilder builder, VectorOffset setTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, setTagsOffset.Value, 0);
	}

	public static VectorOffset CreateSetTagsVector(FlatBufferBuilder builder, Offset<ISetEntityTag>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSetTagsVectorBlock(FlatBufferBuilder builder, Offset<ISetEntityTag>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISetEntityTag>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSetTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISetEntityTag>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISetEntityTag>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSetTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISetEntityTag>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSetTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISetBattleTag> EndISetBattleTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetBattleTag>(builder.EndTable());
	}

	public ISetBattleTagT UnPack()
	{
		ISetBattleTagT setBattleTagT = new ISetBattleTagT();
		UnPackTo(setBattleTagT);
		return setBattleTagT;
	}

	public void UnPackTo(ISetBattleTagT _o)
	{
		_o.Type = Type;
		_o.SetTags = new List<ISetEntityTagT>();
		for (int i = 0; i < SetTagsLength; i++)
		{
			_o.SetTags.Add(SetTags(i).HasValue ? SetTags(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISetBattleTag> Pack(FlatBufferBuilder builder, ISetBattleTagT _o)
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
		VectorOffset setTagsOffset = default;
		if (_o.SetTags != null)
		{
			Offset<ISetEntityTag>[] array = new Offset<ISetEntityTag>[_o.SetTags.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISetEntityTag.Pack(builder, _o.SetTags[i]);
			}
			setTagsOffset = CreateSetTagsVector(builder, array);
		}
		return CreateISetBattleTag(builder, _o.Type, setTagsOffset);
	}
}
