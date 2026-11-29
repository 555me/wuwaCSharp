using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsTargetHoldElementalBox : IFlatbufferObject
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

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsHolding
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EElementalType TargetElementalType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ElementalBoxId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static ICheckIsTargetHoldElementalBox GetRootAsICheckIsTargetHoldElementalBox(ByteBuffer _bb)
	{
		return GetRootAsICheckIsTargetHoldElementalBox(_bb, default);
	}

	public static ICheckIsTargetHoldElementalBox GetRootAsICheckIsTargetHoldElementalBox(ByteBuffer _bb, ICheckIsTargetHoldElementalBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsTargetHoldElementalBox __assign(int _i, ByteBuffer _bb)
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

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}

	public static Offset<ICheckIsTargetHoldElementalBox> CreateICheckIsTargetHoldElementalBox(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, bool IsHolding = false, EElementalType TargetElementalType = EElementalType.Fire, int ElementalBoxId = 0, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddElementalBoxId(builder, ElementalBoxId);
		AddTarget(builder, TargetOffset);
		AddNullMask(builder, NullMask);
		AddTargetElementalType(builder, TargetElementalType);
		AddIsHolding(builder, IsHolding);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndICheckIsTargetHoldElementalBox(builder);
	}

	public static void StartICheckIsTargetHoldElementalBox(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddIsHolding(FlatBufferBuilder builder, bool isHolding)
	{
		builder.AddBool(3, isHolding, false);
	}

	public static void AddTargetElementalType(FlatBufferBuilder builder, EElementalType targetElementalType)
	{
		builder.AddByte(4, (byte)targetElementalType, (byte)0);
	}

	public static void AddElementalBoxId(FlatBufferBuilder builder, int elementalBoxId)
	{
		builder.AddInt(5, elementalBoxId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ICheckIsTargetHoldElementalBox> EndICheckIsTargetHoldElementalBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsTargetHoldElementalBox>(builder.EndTable());
	}

	public ICheckIsTargetHoldElementalBoxT UnPack()
	{
		ICheckIsTargetHoldElementalBoxT checkIsTargetHoldElementalBoxT = new ICheckIsTargetHoldElementalBoxT();
		UnPackTo(checkIsTargetHoldElementalBoxT);
		return checkIsTargetHoldElementalBoxT;
	}

	public void UnPackTo(ICheckIsTargetHoldElementalBoxT _o)
	{
		_o.Type = Type;
		_o.Target = new TTargetEntityUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Target.Value = (this.Target<IPlayerEntity>().HasValue ? this.Target<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Target.Value = (this.Target<ISelfEntity>().HasValue ? this.Target<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Target.Value = (this.Target<ITargetEntity>().HasValue ? this.Target<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Target.Value = (this.Target<ITriggeredEntity>().HasValue ? this.Target<ITriggeredEntity>().Value.UnPack() : null);
			break;
		}
		_o.IsHolding = IsHolding;
		_o.TargetElementalType = TargetElementalType;
		_o.ElementalBoxId = ElementalBoxId;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckIsTargetHoldElementalBox> Pack(FlatBufferBuilder builder, ICheckIsTargetHoldElementalBoxT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		return CreateICheckIsTargetHoldElementalBox(builder, _o.Type, target_type, targetOffset, _o.IsHolding, _o.TargetElementalType, _o.ElementalBoxId, _o.NullMask);
	}
}
