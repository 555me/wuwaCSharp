using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCustomSystemVarFloat : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string VarName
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

	public string VarParams
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IBvbCustomSystemVarFloat GetRootAsIBvbCustomSystemVarFloat(ByteBuffer _bb)
	{
		return GetRootAsIBvbCustomSystemVarFloat(_bb, default);
	}

	public static IBvbCustomSystemVarFloat GetRootAsIBvbCustomSystemVarFloat(ByteBuffer _bb, IBvbCustomSystemVarFloat obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCustomSystemVarFloat __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVarNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetVarNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetVarParamsBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetVarParamsArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IBvbCustomSystemVarFloat> CreateIBvbCustomSystemVarFloat(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar, StringOffset VarNameOffset = default(StringOffset), StringOffset VarParamsOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddVarParams(builder, VarParamsOffset);
		AddVarName(builder, VarNameOffset);
		AddType(builder, Type);
		return EndIBvbCustomSystemVarFloat(builder);
	}

	public static void StartIBvbCustomSystemVarFloat(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVarName(FlatBufferBuilder builder, StringOffset varNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, varNameOffset.Value, 0);
	}

	public static void AddVarParams(FlatBufferBuilder builder, StringOffset varParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, varParamsOffset.Value, 0);
	}

	public static Offset<IBvbCustomSystemVarFloat> EndIBvbCustomSystemVarFloat(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCustomSystemVarFloat>(builder.EndTable());
	}

	public IBvbCustomSystemVarFloatT UnPack()
	{
		IBvbCustomSystemVarFloatT bvbCustomSystemVarFloatT = new IBvbCustomSystemVarFloatT();
		UnPackTo(bvbCustomSystemVarFloatT);
		return bvbCustomSystemVarFloatT;
	}

	public void UnPackTo(IBvbCustomSystemVarFloatT _o)
	{
		_o.Type = Type;
		_o.VarName = VarName;
		_o.VarParams = VarParams;
	}

	public static Offset<IBvbCustomSystemVarFloat> Pack(FlatBufferBuilder builder, IBvbCustomSystemVarFloatT _o)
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset varNameOffset = ((_o.VarName == null) ? default(StringOffset) : builder.CreateString(_o.VarName));
		StringOffset varParamsOffset = ((_o.VarParams == null) ? default(StringOffset) : builder.CreateString(_o.VarParams));
		return CreateIBvbCustomSystemVarFloat(builder, _o.Type, varNameOffset, varParamsOffset);
	}
}
