using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICallFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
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

	public static ICallFunction GetRootAsICallFunction(ByteBuffer _bb)
	{
		return GetRootAsICallFunction(_bb, default);
	}

	public static ICallFunction GetRootAsICallFunction(ByteBuffer _bb, ICallFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICallFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ICallFunction> CreateICallFunction(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddName(builder, NameOffset);
		return EndICallFunction(builder);
	}

	public static void StartICallFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static Offset<ICallFunction> EndICallFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICallFunction>(builder.EndTable());
	}

	public ICallFunctionT UnPack()
	{
		ICallFunctionT callFunctionT = new ICallFunctionT();
		UnPackTo(callFunctionT);
		return callFunctionT;
	}

	public void UnPackTo(ICallFunctionT _o)
	{
		_o.Name = Name;
	}

	public static Offset<ICallFunction> Pack(FlatBufferBuilder builder, ICallFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateICallFunction(builder, nameOffset);
	}
}
