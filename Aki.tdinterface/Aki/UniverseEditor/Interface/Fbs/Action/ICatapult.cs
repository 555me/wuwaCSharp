using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICatapult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICatapultParam? Param
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICatapultParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TCommonTarget TargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TCommonTarget.NONE;
			}
			return (TCommonTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICatapult GetRootAsICatapult(ByteBuffer _bb)
	{
		return GetRootAsICatapult(_bb, default);
	}

	public static ICatapult GetRootAsICatapult(ByteBuffer _bb, ICatapult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICatapult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterTarget TargetAsIAssistCharacterTarget()
	{
		return this.Target<IAssistCharacterTarget>().Value;
	}

	public IPlayerTarget TargetAsIPlayerTarget()
	{
		return this.Target<IPlayerTarget>().Value;
	}

	public static Offset<ICatapult> CreateICatapult(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, Offset<ICatapultParam> ParamOffset = default(Offset<ICatapultParam>), TCommonTarget Target_type = TCommonTarget.NONE, int TargetOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTarget(builder, TargetOffset);
		AddParam(builder, ParamOffset);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndICatapult(builder);
	}

	public static void StartICatapult(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddParam(FlatBufferBuilder builder, Offset<ICatapultParam> paramOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, paramOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCommonTarget targetType)
	{
		builder.AddByte(2, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(3, targetOffset, 0);
	}

	public static Offset<ICatapult> EndICatapult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICatapult>(builder.EndTable());
	}

	public ICatapultT UnPack()
	{
		ICatapultT catapultT = new ICatapultT();
		UnPackTo(catapultT);
		return catapultT;
	}

	public void UnPackTo(ICatapultT _o)
	{
		_o.Type = Type;
		_o.Param = (Param.HasValue ? Param.Value.UnPack() : null);
		_o.Target = new TCommonTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCommonTarget.IAssistCharacterTarget:
			_o.Target.Value = (this.Target<IAssistCharacterTarget>().HasValue ? this.Target<IAssistCharacterTarget>().Value.UnPack() : null);
			break;
		case TCommonTarget.IPlayerTarget:
			_o.Target.Value = (this.Target<IPlayerTarget>().HasValue ? this.Target<IPlayerTarget>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICatapult> Pack(FlatBufferBuilder builder, ICatapultT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICatapultParam> paramOffset = ((_o.Param == null) ? default(Offset<ICatapultParam>) : ICatapultParam.Pack(builder, _o.Param));
		TCommonTarget target_type = ((_o.Target != null) ? _o.Target.Type : TCommonTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TCommonTargetUnion.Pack(builder, _o.Target) : 0);
		return CreateICatapult(builder, _o.Type, paramOffset, target_type, targetOffset);
	}
}
