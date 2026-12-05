using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcLookAtConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNpcLookAtType TargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNpcLookAtType.NONE;
			}
			return (TNpcLookAtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsKeepOverAngle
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

	public float MaxDistance
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxAngle
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static INpcLookAtConfig GetRootAsINpcLookAtConfig(ByteBuffer _bb)
	{
		return GetRootAsINpcLookAtConfig(_bb, default);
	}

	public static INpcLookAtConfig GetRootAsINpcLookAtConfig(ByteBuffer _bb, INpcLookAtConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcLookAtConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcLookAtEntity TargetAsINpcLookAtEntity()
	{
		return this.Target<INpcLookAtEntity>().Value;
	}

	public INpcLookAtPlayer TargetAsINpcLookAtPlayer()
	{
		return this.Target<INpcLookAtPlayer>().Value;
	}

	public INpcLookAtPosition TargetAsINpcLookAtPosition()
	{
		return this.Target<INpcLookAtPosition>().Value;
	}

	public static Offset<INpcLookAtConfig> CreateINpcLookAtConfig(FlatBufferBuilder builder, TNpcLookAtType Target_type = TNpcLookAtType.NONE, int TargetOffset = 0, bool IsKeepOverAngle = false, float MaxDistance = 0f, float MaxAngle = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddMaxAngle(builder, MaxAngle);
		AddMaxDistance(builder, MaxDistance);
		AddTarget(builder, TargetOffset);
		AddNullMask(builder, NullMask);
		AddIsKeepOverAngle(builder, IsKeepOverAngle);
		AddTargetType(builder, Target_type);
		return EndINpcLookAtConfig(builder);
	}

	public static void StartINpcLookAtConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TNpcLookAtType targetType)
	{
		builder.AddByte(0, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(1, targetOffset, 0);
	}

	public static void AddIsKeepOverAngle(FlatBufferBuilder builder, bool isKeepOverAngle)
	{
		builder.AddBool(2, isKeepOverAngle, false);
	}

	public static void AddMaxDistance(FlatBufferBuilder builder, float maxDistance)
	{
		builder.AddFloat(3, maxDistance, 0.0);
	}

	public static void AddMaxAngle(FlatBufferBuilder builder, float maxAngle)
	{
		builder.AddFloat(4, maxAngle, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<INpcLookAtConfig> EndINpcLookAtConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcLookAtConfig>(builder.EndTable());
	}

	public INpcLookAtConfigT UnPack()
	{
		INpcLookAtConfigT npcLookAtConfigT = new INpcLookAtConfigT();
		UnPackTo(npcLookAtConfigT);
		return npcLookAtConfigT;
	}

	public void UnPackTo(INpcLookAtConfigT _o)
	{
		_o.Target = new TNpcLookAtTypeUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TNpcLookAtType.INpcLookAtEntity:
			_o.Target.Value = (this.Target<INpcLookAtEntity>().HasValue ? this.Target<INpcLookAtEntity>().Value.UnPack() : null);
			break;
		case TNpcLookAtType.INpcLookAtPlayer:
			_o.Target.Value = (this.Target<INpcLookAtPlayer>().HasValue ? this.Target<INpcLookAtPlayer>().Value.UnPack() : null);
			break;
		case TNpcLookAtType.INpcLookAtPosition:
			_o.Target.Value = (this.Target<INpcLookAtPosition>().HasValue ? this.Target<INpcLookAtPosition>().Value.UnPack() : null);
			break;
		}
		_o.IsKeepOverAngle = IsKeepOverAngle;
		_o.MaxDistance = MaxDistance;
		_o.MaxAngle = MaxAngle;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcLookAtConfig> Pack(FlatBufferBuilder builder, INpcLookAtConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TNpcLookAtType target_type = ((_o.Target != null) ? _o.Target.Type : TNpcLookAtType.NONE);
		int targetOffset = ((_o.Target != null) ? TNpcLookAtTypeUnion.Pack(builder, _o.Target) : 0);
		return CreateINpcLookAtConfig(builder, target_type, targetOffset, _o.IsKeepOverAngle, _o.MaxDistance, _o.MaxAngle, _o.NullMask);
	}
}
