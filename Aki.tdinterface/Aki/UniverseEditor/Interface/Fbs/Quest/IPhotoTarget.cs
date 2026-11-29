using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotoTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public string TidDescription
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

	public bool IsOptionalTarget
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

	public ISetVar? SetVar
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISetVar).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPhotoTarget GetRootAsIPhotoTarget(ByteBuffer _bb)
	{
		return GetRootAsIPhotoTarget(_bb, default);
	}

	public static IPhotoTarget GetRootAsIPhotoTarget(ByteBuffer _bb, IPhotoTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotoTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidDescriptionArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPhotoTarget> CreateIPhotoTarget(FlatBufferBuilder builder, int EntityId = 0, StringOffset TidDescriptionOffset = default(StringOffset), bool IsOptionalTarget = false, Offset<ISetVar> SetVarOffset = default(Offset<ISetVar>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSetVar(builder, SetVarOffset);
		AddTidDescription(builder, TidDescriptionOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddIsOptionalTarget(builder, IsOptionalTarget);
		return EndIPhotoTarget(builder);
	}

	public static void StartIPhotoTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddTidDescription(FlatBufferBuilder builder, StringOffset tidDescriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidDescriptionOffset.Value, 0);
	}

	public static void AddIsOptionalTarget(FlatBufferBuilder builder, bool isOptionalTarget)
	{
		builder.AddBool(2, isOptionalTarget, false);
	}

	public static void AddSetVar(FlatBufferBuilder builder, Offset<ISetVar> setVarOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, setVarOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPhotoTarget> EndIPhotoTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotoTarget>(builder.EndTable());
	}

	public IPhotoTargetT UnPack()
	{
		IPhotoTargetT photoTargetT = new IPhotoTargetT();
		UnPackTo(photoTargetT);
		return photoTargetT;
	}

	public void UnPackTo(IPhotoTargetT _o)
	{
		_o.EntityId = EntityId;
		_o.TidDescription = TidDescription;
		_o.IsOptionalTarget = IsOptionalTarget;
		_o.SetVar = (SetVar.HasValue ? SetVar.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotoTarget> Pack(FlatBufferBuilder builder, IPhotoTargetT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidDescriptionOffset = ((_o.TidDescription == null) ? default(StringOffset) : builder.CreateString(_o.TidDescription));
		Offset<ISetVar> setVarOffset = ((_o.SetVar == null) ? default(Offset<ISetVar>) : ISetVar.Pack(builder, _o.SetVar));
		return CreateIPhotoTarget(builder, _o.EntityId, tidDescriptionOffset, _o.IsOptionalTarget, setVarOffset, _o.NullMask);
	}
}
