using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAssignLoadingBackground : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOperation.DisableHLOD;
			}
			return (EOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ImagePath
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IAssignLoadingBackground GetRootAsIAssignLoadingBackground(ByteBuffer _bb)
	{
		return GetRootAsIAssignLoadingBackground(_bb, default);
	}

	public static IAssignLoadingBackground GetRootAsIAssignLoadingBackground(ByteBuffer _bb, IAssignLoadingBackground obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssignLoadingBackground __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetImagePathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetImagePathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IAssignLoadingBackground> CreateIAssignLoadingBackground(FlatBufferBuilder builder, EOperation Type = EOperation.DisableHLOD, StringOffset ImagePathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddImagePath(builder, ImagePathOffset);
		AddType(builder, Type);
		return EndIAssignLoadingBackground(builder);
	}

	public static void StartIAssignLoadingBackground(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddImagePath(FlatBufferBuilder builder, StringOffset imagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, imagePathOffset.Value, 0);
	}

	public static Offset<IAssignLoadingBackground> EndIAssignLoadingBackground(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssignLoadingBackground>(builder.EndTable());
	}

	public IAssignLoadingBackgroundT UnPack()
	{
		IAssignLoadingBackgroundT assignLoadingBackgroundT = new IAssignLoadingBackgroundT();
		UnPackTo(assignLoadingBackgroundT);
		return assignLoadingBackgroundT;
	}

	public void UnPackTo(IAssignLoadingBackgroundT _o)
	{
		_o.Type = Type;
		_o.ImagePath = ImagePath;
	}

	public static Offset<IAssignLoadingBackground> Pack(FlatBufferBuilder builder, IAssignLoadingBackgroundT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset imagePathOffset = ((_o.ImagePath == null) ? default(StringOffset) : builder.CreateString(_o.ImagePath));
		return CreateIAssignLoadingBackground(builder, _o.Type, imagePathOffset);
	}
}
