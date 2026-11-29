using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Who
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Param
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

	public static IInteract GetRootAsIInteract(ByteBuffer _bb)
	{
		return GetRootAsIInteract(_bb, default);
	}

	public static IInteract GetRootAsIInteract(ByteBuffer _bb, IInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetParamBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetParamArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IInteract> CreateIInteract(FlatBufferBuilder builder, int Who = 0, StringOffset ParamOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddParam(builder, ParamOffset);
		AddWho(builder, Who);
		return EndIInteract(builder);
	}

	public static void StartIInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWho(FlatBufferBuilder builder, int who)
	{
		builder.AddInt(0, who, 0);
	}

	public static void AddParam(FlatBufferBuilder builder, StringOffset paramOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, paramOffset.Value, 0);
	}

	public static Offset<IInteract> EndIInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteract>(builder.EndTable());
	}

	public IInteractT UnPack()
	{
		IInteractT interactT = new IInteractT();
		UnPackTo(interactT);
		return interactT;
	}

	public void UnPackTo(IInteractT _o)
	{
		_o.Who = Who;
		_o.Param = Param;
	}

	public static Offset<IInteract> Pack(FlatBufferBuilder builder, IInteractT _o)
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
		StringOffset paramOffset = ((_o.Param == null) ? default(StringOffset) : builder.CreateString(_o.Param));
		return CreateIInteract(builder, _o.Who, paramOffset);
	}
}
