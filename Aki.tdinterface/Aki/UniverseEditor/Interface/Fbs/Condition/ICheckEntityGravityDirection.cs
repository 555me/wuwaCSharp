using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityGravityDirection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckTarget.NONE;
			}
			return (TCheckTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TGravityDirection GravityDirectionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TGravityDirection.NONE;
			}
			return (TGravityDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsNotInTargetDirection
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static ICheckEntityGravityDirection GetRootAsICheckEntityGravityDirection(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityGravityDirection(_bb, default);
	}

	public static ICheckEntityGravityDirection GetRootAsICheckEntityGravityDirection(ByteBuffer _bb, ICheckEntityGravityDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityGravityDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckOnlinePlayer TargetAsICheckOnlinePlayer()
	{
		return this.Target<ICheckOnlinePlayer>().Value;
	}

	public ICheckTargetEntity TargetAsICheckTargetEntity()
	{
		return this.Target<ICheckTargetEntity>().Value;
	}

	public TTable? GravityDirection<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGravityDirectionByEntityGravity GravityDirectionAsIGravityDirectionByEntityGravity()
	{
		return this.GravityDirection<IGravityDirectionByEntityGravity>().Value;
	}

	public IGravityDirectionSelfRotation GravityDirectionAsIGravityDirectionSelfRotation()
	{
		return this.GravityDirection<IGravityDirectionSelfRotation>().Value;
	}

	public IGravityDirectionVectorInfo GravityDirectionAsIGravityDirectionVectorInfo()
	{
		return this.GravityDirection<IGravityDirectionVectorInfo>().Value;
	}

	public IGravityDirectionWorldAxis GravityDirectionAsIGravityDirectionWorldAxis()
	{
		return this.GravityDirection<IGravityDirectionWorldAxis>().Value;
	}

	public static Offset<ICheckEntityGravityDirection> CreateICheckEntityGravityDirection(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TCheckTarget Target_type = TCheckTarget.NONE, int TargetOffset = 0, TGravityDirection GravityDirection_type = TGravityDirection.NONE, int GravityDirectionOffset = 0, bool IsNotInTargetDirection = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddGravityDirection(builder, GravityDirectionOffset);
		AddTarget(builder, TargetOffset);
		AddNullMask(builder, NullMask);
		AddIsNotInTargetDirection(builder, IsNotInTargetDirection);
		AddGravityDirectionType(builder, GravityDirection_type);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndICheckEntityGravityDirection(builder);
	}

	public static void StartICheckEntityGravityDirection(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCheckTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddGravityDirectionType(FlatBufferBuilder builder, TGravityDirection gravityDirectionType)
	{
		builder.AddByte(3, (byte)gravityDirectionType, (byte)0);
	}

	public static void AddGravityDirection(FlatBufferBuilder builder, int gravityDirectionOffset)
	{
		builder.AddOffset(4, gravityDirectionOffset, 0);
	}

	public static void AddIsNotInTargetDirection(FlatBufferBuilder builder, bool isNotInTargetDirection)
	{
		builder.AddBool(5, isNotInTargetDirection, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ICheckEntityGravityDirection> EndICheckEntityGravityDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityGravityDirection>(builder.EndTable());
	}

	public ICheckEntityGravityDirectionT UnPack()
	{
		ICheckEntityGravityDirectionT checkEntityGravityDirectionT = new ICheckEntityGravityDirectionT();
		UnPackTo(checkEntityGravityDirectionT);
		return checkEntityGravityDirectionT;
	}

	public void UnPackTo(ICheckEntityGravityDirectionT _o)
	{
		_o.Type = Type;
		_o.Target = new TCheckTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCheckTarget.ICheckOnlinePlayer:
			_o.Target.Value = (this.Target<ICheckOnlinePlayer>().HasValue ? this.Target<ICheckOnlinePlayer>().Value.UnPack() : null);
			break;
		case TCheckTarget.ICheckTargetEntity:
			_o.Target.Value = (this.Target<ICheckTargetEntity>().HasValue ? this.Target<ICheckTargetEntity>().Value.UnPack() : null);
			break;
		}
		_o.GravityDirection = new TGravityDirectionUnion();
		_o.GravityDirection.Type = GravityDirectionType;
		switch (GravityDirectionType)
		{
		case TGravityDirection.IGravityDirectionByEntityGravity:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionByEntityGravity>().HasValue ? this.GravityDirection<IGravityDirectionByEntityGravity>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionSelfRotation:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionSelfRotation>().HasValue ? this.GravityDirection<IGravityDirectionSelfRotation>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionVectorInfo:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionVectorInfo>().HasValue ? this.GravityDirection<IGravityDirectionVectorInfo>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionWorldAxis:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionWorldAxis>().HasValue ? this.GravityDirection<IGravityDirectionWorldAxis>().Value.UnPack() : null);
			break;
		}
		_o.IsNotInTargetDirection = IsNotInTargetDirection;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckEntityGravityDirection> Pack(FlatBufferBuilder builder, ICheckEntityGravityDirectionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCheckTarget target_type = ((_o.Target != null) ? _o.Target.Type : TCheckTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TCheckTargetUnion.Pack(builder, _o.Target) : 0);
		TGravityDirection gravityDirection_type = ((_o.GravityDirection != null) ? _o.GravityDirection.Type : TGravityDirection.NONE);
		int gravityDirectionOffset = ((_o.GravityDirection != null) ? TGravityDirectionUnion.Pack(builder, _o.GravityDirection) : 0);
		return CreateICheckEntityGravityDirection(builder, _o.Type, target_type, targetOffset, gravityDirection_type, gravityDirectionOffset, _o.IsNotInTargetDirection, _o.NullMask);
	}
}
