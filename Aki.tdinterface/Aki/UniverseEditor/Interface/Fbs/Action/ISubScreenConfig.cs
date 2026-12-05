using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVector2? Anchor
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVector2? Size
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsSeamlessScreen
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

	public static ISubScreenConfig GetRootAsISubScreenConfig(ByteBuffer _bb)
	{
		return GetRootAsISubScreenConfig(_bb, default);
	}

	public static ISubScreenConfig GetRootAsISubScreenConfig(ByteBuffer _bb, ISubScreenConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISubScreenConfig> CreateISubScreenConfig(FlatBufferBuilder builder, Offset<IVector2> AnchorOffset = default(Offset<IVector2>), Offset<IVector2> SizeOffset = default(Offset<IVector2>), bool IsSeamlessScreen = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSize(builder, SizeOffset);
		AddAnchor(builder, AnchorOffset);
		AddNullMask(builder, NullMask);
		AddIsSeamlessScreen(builder, IsSeamlessScreen);
		return EndISubScreenConfig(builder);
	}

	public static void StartISubScreenConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddAnchor(FlatBufferBuilder builder, Offset<IVector2> anchorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, anchorOffset.Value, 0);
	}

	public static void AddSize(FlatBufferBuilder builder, Offset<IVector2> sizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sizeOffset.Value, 0);
	}

	public static void AddIsSeamlessScreen(FlatBufferBuilder builder, bool isSeamlessScreen)
	{
		builder.AddBool(2, isSeamlessScreen, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISubScreenConfig> EndISubScreenConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenConfig>(builder.EndTable());
	}

	public ISubScreenConfigT UnPack()
	{
		ISubScreenConfigT subScreenConfigT = new ISubScreenConfigT();
		UnPackTo(subScreenConfigT);
		return subScreenConfigT;
	}

	public void UnPackTo(ISubScreenConfigT _o)
	{
		_o.Anchor = (Anchor.HasValue ? Anchor.Value.UnPack() : null);
		_o.Size = (Size.HasValue ? Size.Value.UnPack() : null);
		_o.IsSeamlessScreen = IsSeamlessScreen;
		_o.NullMask = NullMask;
	}

	public static Offset<ISubScreenConfig> Pack(FlatBufferBuilder builder, ISubScreenConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVector2> anchorOffset = ((_o.Anchor == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Anchor));
		Offset<IVector2> sizeOffset = ((_o.Size == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Size));
		return CreateISubScreenConfig(builder, anchorOffset, sizeOffset, _o.IsSeamlessScreen, _o.NullMask);
	}
}
