using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelSequenceFrameEventComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ForwardSectionsLength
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

	public int BackWardSectionsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ILevelSequenceFrameEventComponent GetRootAsILevelSequenceFrameEventComponent(ByteBuffer _bb)
	{
		return GetRootAsILevelSequenceFrameEventComponent(_bb, default);
	}

	public static ILevelSequenceFrameEventComponent GetRootAsILevelSequenceFrameEventComponent(ByteBuffer _bb, ILevelSequenceFrameEventComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelSequenceFrameEventComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelSequenceSectionInfo? ForwardSections(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelSequenceSectionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ILevelSequenceSectionInfo? BackWardSections(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelSequenceSectionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelSequenceFrameEventComponent> CreateILevelSequenceFrameEventComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ForwardSectionsOffset = default(VectorOffset), VectorOffset BackWardSectionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBackWardSections(builder, BackWardSectionsOffset);
		AddForwardSections(builder, ForwardSectionsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndILevelSequenceFrameEventComponent(builder);
	}

	public static void StartILevelSequenceFrameEventComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddForwardSections(FlatBufferBuilder builder, VectorOffset forwardSectionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, forwardSectionsOffset.Value, 0);
	}

	public static VectorOffset CreateForwardSectionsVector(FlatBufferBuilder builder, Offset<ILevelSequenceSectionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateForwardSectionsVectorBlock(FlatBufferBuilder builder, Offset<ILevelSequenceSectionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelSequenceSectionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateForwardSectionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelSequenceSectionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelSequenceSectionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateForwardSectionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelSequenceSectionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartForwardSectionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBackWardSections(FlatBufferBuilder builder, VectorOffset backWardSectionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, backWardSectionsOffset.Value, 0);
	}

	public static VectorOffset CreateBackWardSectionsVector(FlatBufferBuilder builder, Offset<ILevelSequenceSectionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBackWardSectionsVectorBlock(FlatBufferBuilder builder, Offset<ILevelSequenceSectionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelSequenceSectionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBackWardSectionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelSequenceSectionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelSequenceSectionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBackWardSectionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelSequenceSectionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBackWardSectionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ILevelSequenceFrameEventComponent> EndILevelSequenceFrameEventComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelSequenceFrameEventComponent>(builder.EndTable());
	}

	public ILevelSequenceFrameEventComponentT UnPack()
	{
		ILevelSequenceFrameEventComponentT levelSequenceFrameEventComponentT = new ILevelSequenceFrameEventComponentT();
		UnPackTo(levelSequenceFrameEventComponentT);
		return levelSequenceFrameEventComponentT;
	}

	public void UnPackTo(ILevelSequenceFrameEventComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ForwardSections = new List<ILevelSequenceSectionInfoT>();
		for (int i = 0; i < ForwardSectionsLength; i++)
		{
			_o.ForwardSections.Add(ForwardSections(i).HasValue ? ForwardSections(i).Value.UnPack() : null);
		}
		_o.BackWardSections = new List<ILevelSequenceSectionInfoT>();
		for (int j = 0; j < BackWardSectionsLength; j++)
		{
			_o.BackWardSections.Add(BackWardSections(j).HasValue ? BackWardSections(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelSequenceFrameEventComponent> Pack(FlatBufferBuilder builder, ILevelSequenceFrameEventComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset forwardSectionsOffset = default;
		if (_o.ForwardSections != null)
		{
			Offset<ILevelSequenceSectionInfo>[] array = new Offset<ILevelSequenceSectionInfo>[_o.ForwardSections.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelSequenceSectionInfo.Pack(builder, _o.ForwardSections[i]);
			}
			forwardSectionsOffset = CreateForwardSectionsVector(builder, array);
		}
		VectorOffset backWardSectionsOffset = default;
		if (_o.BackWardSections != null)
		{
			Offset<ILevelSequenceSectionInfo>[] array2 = new Offset<ILevelSequenceSectionInfo>[_o.BackWardSections.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ILevelSequenceSectionInfo.Pack(builder, _o.BackWardSections[j]);
			}
			backWardSectionsOffset = CreateBackWardSectionsVector(builder, array2);
		}
		return CreateILevelSequenceFrameEventComponent(builder, _o.Disabled, forwardSectionsOffset, backWardSectionsOffset, _o.NullMask);
	}
}
