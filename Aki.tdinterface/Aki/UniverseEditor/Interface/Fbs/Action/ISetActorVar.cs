using System;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetActorVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActorRef? ActorRef
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string VarLeft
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

	public TVarRef VarRightType
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISetActorVar GetRootAsISetActorVar(ByteBuffer _bb)
	{
		return GetRootAsISetActorVar(_bb, default);
	}

	public static ISetActorVar GetRootAsISetActorVar(ByteBuffer _bb, ISetActorVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetActorVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVarLeftBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetVarLeftArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? VarRight<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarRightAsIConstVarRef()
	{
		return this.VarRight<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarRightAsIGlobalVarRef()
	{
		return this.VarRight<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarRightAsIOtherVarRef()
	{
		return this.VarRight<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarRightAsISelfVarRef()
	{
		return this.VarRight<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarRightAsISystemVarRef()
	{
		return this.VarRight<ISystemVarRef>().Value;
	}

	public static Offset<ISetActorVar> CreateISetActorVar(FlatBufferBuilder builder, Offset<IActorRef> ActorRefOffset = default(Offset<IActorRef>), StringOffset VarLeftOffset = default(StringOffset), TVarRef VarRight_type = TVarRef.NONE, int VarRightOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddVarRight(builder, VarRightOffset);
		AddVarLeft(builder, VarLeftOffset);
		AddActorRef(builder, ActorRefOffset);
		AddVarRightType(builder, VarRight_type);
		return EndISetActorVar(builder);
	}

	public static void StartISetActorVar(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddActorRef(FlatBufferBuilder builder, Offset<IActorRef> actorRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actorRefOffset.Value, 0);
	}

	public static void AddVarLeft(FlatBufferBuilder builder, StringOffset varLeftOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, varLeftOffset.Value, 0);
	}

	public static void AddVarRightType(FlatBufferBuilder builder, TVarRef varRightType)
	{
		builder.AddByte(2, (byte)varRightType, (byte)0);
	}

	public static void AddVarRight(FlatBufferBuilder builder, int varRightOffset)
	{
		builder.AddOffset(3, varRightOffset, 0);
	}

	public static Offset<ISetActorVar> EndISetActorVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetActorVar>(builder.EndTable());
	}

	public ISetActorVarT UnPack()
	{
		ISetActorVarT setActorVarT = new ISetActorVarT();
		UnPackTo(setActorVarT);
		return setActorVarT;
	}

	public void UnPackTo(ISetActorVarT _o)
	{
		_o.ActorRef = (ActorRef.HasValue ? ActorRef.Value.UnPack() : null);
		_o.VarLeft = VarLeft;
		_o.VarRight = new TVarRefUnion();
		_o.VarRight.Type = VarRightType;
		switch (VarRightType)
		{
		case TVarRef.IConstVarRef:
			_o.VarRight.Value = (this.VarRight<IConstVarRef>().HasValue ? this.VarRight<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarRight.Value = (this.VarRight<IGlobalVarRef>().HasValue ? this.VarRight<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarRight.Value = (this.VarRight<IOtherVarRef>().HasValue ? this.VarRight<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarRight.Value = (this.VarRight<ISelfVarRef>().HasValue ? this.VarRight<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarRight.Value = (this.VarRight<ISystemVarRef>().HasValue ? this.VarRight<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetActorVar> Pack(FlatBufferBuilder builder, ISetActorVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorRef> actorRefOffset = ((_o.ActorRef == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.ActorRef));
		StringOffset varLeftOffset = ((_o.VarLeft == null) ? default(StringOffset) : builder.CreateString(_o.VarLeft));
		TVarRef varRight_type = ((_o.VarRight != null) ? _o.VarRight.Type : TVarRef.NONE);
		int varRightOffset = ((_o.VarRight != null) ? TVarRefUnion.Pack(builder, _o.VarRight) : 0);
		return CreateISetActorVar(builder, actorRefOffset, varLeftOffset, varRight_type, varRightOffset);
	}
}
