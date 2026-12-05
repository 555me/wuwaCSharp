using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenBackgroundImage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomScreenType.Spine;
			}
			return (ECustomScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BackgroundImagePath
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

	public static ICustomScreenBackgroundImage GetRootAsICustomScreenBackgroundImage(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenBackgroundImage(_bb, default);
	}

	public static ICustomScreenBackgroundImage GetRootAsICustomScreenBackgroundImage(ByteBuffer _bb, ICustomScreenBackgroundImage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenBackgroundImage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBackgroundImagePathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBackgroundImagePathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICustomScreenBackgroundImage> CreateICustomScreenBackgroundImage(FlatBufferBuilder builder, ECustomScreenType Type = ECustomScreenType.Spine, StringOffset BackgroundImagePathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBackgroundImagePath(builder, BackgroundImagePathOffset);
		AddType(builder, Type);
		return EndICustomScreenBackgroundImage(builder);
	}

	public static void StartICustomScreenBackgroundImage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBackgroundImagePath(FlatBufferBuilder builder, StringOffset backgroundImagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, backgroundImagePathOffset.Value, 0);
	}

	public static Offset<ICustomScreenBackgroundImage> EndICustomScreenBackgroundImage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScreenBackgroundImage>(builder.EndTable());
	}

	public ICustomScreenBackgroundImageT UnPack()
	{
		ICustomScreenBackgroundImageT customScreenBackgroundImageT = new ICustomScreenBackgroundImageT();
		UnPackTo(customScreenBackgroundImageT);
		return customScreenBackgroundImageT;
	}

	public void UnPackTo(ICustomScreenBackgroundImageT _o)
	{
		_o.Type = Type;
		_o.BackgroundImagePath = BackgroundImagePath;
	}

	public static Offset<ICustomScreenBackgroundImage> Pack(FlatBufferBuilder builder, ICustomScreenBackgroundImageT _o)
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
		StringOffset backgroundImagePathOffset = ((_o.BackgroundImagePath == null) ? default(StringOffset) : builder.CreateString(_o.BackgroundImagePath));
		return CreateICustomScreenBackgroundImage(builder, _o.Type, backgroundImagePathOffset);
	}
}
