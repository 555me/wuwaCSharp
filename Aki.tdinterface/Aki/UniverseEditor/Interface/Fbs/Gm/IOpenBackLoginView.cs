using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IOpenBackLoginView : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Account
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

	public static IOpenBackLoginView GetRootAsIOpenBackLoginView(ByteBuffer _bb)
	{
		return GetRootAsIOpenBackLoginView(_bb, default);
	}

	public static IOpenBackLoginView GetRootAsIOpenBackLoginView(ByteBuffer _bb, IOpenBackLoginView obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenBackLoginView __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAccountBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAccountArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IOpenBackLoginView> CreateIOpenBackLoginView(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, StringOffset AccountOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAccount(builder, AccountOffset);
		AddType(builder, Type);
		return EndIOpenBackLoginView(builder);
	}

	public static void StartIOpenBackLoginView(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAccount(FlatBufferBuilder builder, StringOffset accountOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, accountOffset.Value, 0);
	}

	public static Offset<IOpenBackLoginView> EndIOpenBackLoginView(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenBackLoginView>(builder.EndTable());
	}

	public IOpenBackLoginViewT UnPack()
	{
		IOpenBackLoginViewT openBackLoginViewT = new IOpenBackLoginViewT();
		UnPackTo(openBackLoginViewT);
		return openBackLoginViewT;
	}

	public void UnPackTo(IOpenBackLoginViewT _o)
	{
		_o.Type = Type;
		_o.Account = Account;
	}

	public static Offset<IOpenBackLoginView> Pack(FlatBufferBuilder builder, IOpenBackLoginViewT _o)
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
		StringOffset accountOffset = ((_o.Account == null) ? default(StringOffset) : builder.CreateString(_o.Account));
		return CreateIOpenBackLoginView(builder, _o.Type, accountOffset);
	}
}
