using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFightMusicsSwitchByTagList : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFightMusicsSwitchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFightMusicsSwitchType.SwitchByTag;
			}
			return (EFightMusicsSwitchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ElementLength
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

	public static IFightMusicsSwitchByTagList GetRootAsIFightMusicsSwitchByTagList(ByteBuffer _bb)
	{
		return GetRootAsIFightMusicsSwitchByTagList(_bb, default);
	}

	public static IFightMusicsSwitchByTagList GetRootAsIFightMusicsSwitchByTagList(ByteBuffer _bb, IFightMusicsSwitchByTagList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFightMusicsSwitchByTagList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFightMusicSwitchByTag? Element(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IFightMusicSwitchByTag).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFightMusicsSwitchByTagList> CreateIFightMusicsSwitchByTagList(FlatBufferBuilder builder, EFightMusicsSwitchType Type = EFightMusicsSwitchType.SwitchByTag, VectorOffset ElementOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddElement(builder, ElementOffset);
		AddType(builder, Type);
		return EndIFightMusicsSwitchByTagList(builder);
	}

	public static void StartIFightMusicsSwitchByTagList(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFightMusicsSwitchType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddElement(FlatBufferBuilder builder, VectorOffset elementOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, elementOffset.Value, 0);
	}

	public static VectorOffset CreateElementVector(FlatBufferBuilder builder, Offset<IFightMusicSwitchByTag>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateElementVectorBlock(FlatBufferBuilder builder, Offset<IFightMusicSwitchByTag>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFightMusicSwitchByTag>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateElementVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFightMusicSwitchByTag>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFightMusicSwitchByTag>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateElementVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFightMusicSwitchByTag>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartElementVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFightMusicsSwitchByTagList> EndIFightMusicsSwitchByTagList(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFightMusicsSwitchByTagList>(builder.EndTable());
	}

	public IFightMusicsSwitchByTagListT UnPack()
	{
		IFightMusicsSwitchByTagListT fightMusicsSwitchByTagListT = new IFightMusicsSwitchByTagListT();
		UnPackTo(fightMusicsSwitchByTagListT);
		return fightMusicsSwitchByTagListT;
	}

	public void UnPackTo(IFightMusicsSwitchByTagListT _o)
	{
		_o.Type = Type;
		_o.Element = new List<IFightMusicSwitchByTagT>();
		for (int i = 0; i < ElementLength; i++)
		{
			_o.Element.Add(Element(i).HasValue ? Element(i).Value.UnPack() : null);
		}
	}

	public static Offset<IFightMusicsSwitchByTagList> Pack(FlatBufferBuilder builder, IFightMusicsSwitchByTagListT _o)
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
		VectorOffset elementOffset = default;
		if (_o.Element != null)
		{
			Offset<IFightMusicSwitchByTag>[] array = new Offset<IFightMusicSwitchByTag>[_o.Element.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFightMusicSwitchByTag.Pack(builder, _o.Element[i]);
			}
			elementOffset = CreateElementVector(builder, array);
		}
		return CreateIFightMusicsSwitchByTagList(builder, _o.Type, elementOffset);
	}
}
