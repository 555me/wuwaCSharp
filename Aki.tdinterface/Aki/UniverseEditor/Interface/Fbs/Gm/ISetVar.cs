using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISetVar : IFlatbufferObject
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

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string VarName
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

	public string VarValue
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EVar VarTypeParam
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERefType TargetRefType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ERefType.Entity;
			}
			return (ERefType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetRefId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetVar GetRootAsISetVar(ByteBuffer _bb)
	{
		return GetRootAsISetVar(_bb, default);
	}

	public static ISetVar GetRootAsISetVar(ByteBuffer _bb, ISetVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVarNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetVarNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetVarValueBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetVarValueArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ISetVar> CreateISetVar(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, EVarRefSource Source = EVarRefSource.Constant, StringOffset VarNameOffset = default(StringOffset), StringOffset VarValueOffset = default(StringOffset), EVar VarTypeParam = EVar.Boolean, ERefType TargetRefType = ERefType.Entity, int TargetRefId = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTargetRefId(builder, TargetRefId);
		AddVarValue(builder, VarValueOffset);
		AddVarName(builder, VarNameOffset);
		AddTargetRefType(builder, TargetRefType);
		AddVarTypeParam(builder, VarTypeParam);
		AddSource(builder, Source);
		AddType(builder, Type);
		return EndISetVar(builder);
	}

	public static void StartISetVar(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSource(FlatBufferBuilder builder, EVarRefSource source)
	{
		builder.AddByte(1, (byte)source, (byte)0);
	}

	public static void AddVarName(FlatBufferBuilder builder, StringOffset varNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, varNameOffset.Value, 0);
	}

	public static void AddVarValue(FlatBufferBuilder builder, StringOffset varValueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, varValueOffset.Value, 0);
	}

	public static void AddVarTypeParam(FlatBufferBuilder builder, EVar varTypeParam)
	{
		builder.AddByte(4, (byte)varTypeParam, (byte)0);
	}

	public static void AddTargetRefType(FlatBufferBuilder builder, ERefType targetRefType)
	{
		builder.AddByte(5, (byte)targetRefType, (byte)0);
	}

	public static void AddTargetRefId(FlatBufferBuilder builder, int targetRefId)
	{
		builder.AddInt(6, targetRefId, 0);
	}

	public static Offset<ISetVar> EndISetVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetVar>(builder.EndTable());
	}

	public ISetVarT UnPack()
	{
		ISetVarT setVarT = new ISetVarT();
		UnPackTo(setVarT);
		return setVarT;
	}

	public void UnPackTo(ISetVarT _o)
	{
		_o.Type = Type;
		_o.Source = Source;
		_o.VarName = VarName;
		_o.VarValue = VarValue;
		_o.VarTypeParam = VarTypeParam;
		_o.TargetRefType = TargetRefType;
		_o.TargetRefId = TargetRefId;
	}

	public static Offset<ISetVar> Pack(FlatBufferBuilder builder, ISetVarT _o)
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
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset varNameOffset = ((_o.VarName == null) ? default(StringOffset) : builder.CreateString(_o.VarName));
		StringOffset varValueOffset = ((_o.VarValue == null) ? default(StringOffset) : builder.CreateString(_o.VarValue));
		return CreateISetVar(builder, _o.Type, _o.Source, varNameOffset, varValueOffset, _o.VarTypeParam, _o.TargetRefType, _o.TargetRefId);
	}
}
