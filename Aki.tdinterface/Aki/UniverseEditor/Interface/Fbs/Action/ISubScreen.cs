using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EScreenType.Main;
			}
			return (EScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SubScreenKey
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

	public static ISubScreen GetRootAsISubScreen(ByteBuffer _bb)
	{
		return GetRootAsISubScreen(_bb, default);
	}

	public static ISubScreen GetRootAsISubScreen(ByteBuffer _bb, ISubScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubScreenKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubScreenKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISubScreen> CreateISubScreen(FlatBufferBuilder builder, EScreenType Type = EScreenType.Main, StringOffset SubScreenKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubScreenKey(builder, SubScreenKeyOffset);
		AddType(builder, Type);
		return EndISubScreen(builder);
	}

	public static void StartISubScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSubScreenKey(FlatBufferBuilder builder, StringOffset subScreenKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, subScreenKeyOffset.Value, 0);
	}

	public static Offset<ISubScreen> EndISubScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreen>(builder.EndTable());
	}

	public ISubScreenT UnPack()
	{
		ISubScreenT subScreenT = new ISubScreenT();
		UnPackTo(subScreenT);
		return subScreenT;
	}

	public void UnPackTo(ISubScreenT _o)
	{
		_o.Type = Type;
		_o.SubScreenKey = SubScreenKey;
	}

	public static Offset<ISubScreen> Pack(FlatBufferBuilder builder, ISubScreenT _o)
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
		StringOffset subScreenKeyOffset = ((_o.SubScreenKey == null) ? default(StringOffset) : builder.CreateString(_o.SubScreenKey));
		return CreateISubScreen(builder, _o.Type, subScreenKeyOffset);
	}
}
