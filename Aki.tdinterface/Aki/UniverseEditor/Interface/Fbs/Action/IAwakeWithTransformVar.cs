using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAwakeWithTransformVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAwakePosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAwakePosType.TransformVar;
			}
			return (EAwakePosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef TransformVarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAwakeWithTransformVar GetRootAsIAwakeWithTransformVar(ByteBuffer _bb)
	{
		return GetRootAsIAwakeWithTransformVar(_bb, default);
	}

	public static IAwakeWithTransformVar GetRootAsIAwakeWithTransformVar(ByteBuffer _bb, IAwakeWithTransformVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAwakeWithTransformVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransformVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef TransformVarAsIConstVarRef()
	{
		return this.TransformVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef TransformVarAsIGlobalVarRef()
	{
		return this.TransformVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef TransformVarAsIOtherVarRef()
	{
		return this.TransformVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef TransformVarAsISelfVarRef()
	{
		return this.TransformVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef TransformVarAsISystemVarRef()
	{
		return this.TransformVar<ISystemVarRef>().Value;
	}

	public static Offset<IAwakeWithTransformVar> CreateIAwakeWithTransformVar(FlatBufferBuilder builder, EAwakePosType Type = EAwakePosType.TransformVar, TVarRef TransformVar_type = TVarRef.NONE, int TransformVarOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTransformVar(builder, TransformVarOffset);
		AddTransformVarType(builder, TransformVar_type);
		AddType(builder, Type);
		return EndIAwakeWithTransformVar(builder);
	}

	public static void StartIAwakeWithTransformVar(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EAwakePosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTransformVarType(FlatBufferBuilder builder, TVarRef transformVarType)
	{
		builder.AddByte(1, (byte)transformVarType, (byte)0);
	}

	public static void AddTransformVar(FlatBufferBuilder builder, int transformVarOffset)
	{
		builder.AddOffset(2, transformVarOffset, 0);
	}

	public static Offset<IAwakeWithTransformVar> EndIAwakeWithTransformVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAwakeWithTransformVar>(builder.EndTable());
	}

	public IAwakeWithTransformVarT UnPack()
	{
		IAwakeWithTransformVarT awakeWithTransformVarT = new IAwakeWithTransformVarT();
		UnPackTo(awakeWithTransformVarT);
		return awakeWithTransformVarT;
	}

	public void UnPackTo(IAwakeWithTransformVarT _o)
	{
		_o.Type = Type;
		_o.TransformVar = new TVarRefUnion();
		_o.TransformVar.Type = TransformVarType;
		switch (TransformVarType)
		{
		case TVarRef.IConstVarRef:
			_o.TransformVar.Value = (this.TransformVar<IConstVarRef>().HasValue ? this.TransformVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.TransformVar.Value = (this.TransformVar<IGlobalVarRef>().HasValue ? this.TransformVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.TransformVar.Value = (this.TransformVar<IOtherVarRef>().HasValue ? this.TransformVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.TransformVar.Value = (this.TransformVar<ISelfVarRef>().HasValue ? this.TransformVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.TransformVar.Value = (this.TransformVar<ISystemVarRef>().HasValue ? this.TransformVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IAwakeWithTransformVar> Pack(FlatBufferBuilder builder, IAwakeWithTransformVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef transformVar_type = ((_o.TransformVar != null) ? _o.TransformVar.Type : TVarRef.NONE);
		int transformVarOffset = ((_o.TransformVar != null) ? TVarRefUnion.Pack(builder, _o.TransformVar) : 0);
		return CreateIAwakeWithTransformVar(builder, _o.Type, transformVar_type, transformVarOffset);
	}
}
